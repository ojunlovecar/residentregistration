using MySql.Data;
using MySqlConnector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace 住民登録
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        string connectionString = "Server=localhost;Port=3306;Uid=root;Database=kfd;";
        string str_query = "";

        protected void Page_Load(object sender, EventArgs e)
        {

            // ポストバック時は再バインドしない（選択値が消えないように）
            if (!IsPostBack)
            {

                // 住所地・本籍地の都道府県を初期化
                LoadPrefectures(ddlJushochiPref);
                LoadPrefectures(ddlHonsekiPref);
                LoadBirthYear();
                LoadBirthMonth();
                LoadRelationship();

                // 住所地：市町村・字・番地号を無効化
                ddlJushochiCity.Enabled = false;
                tbxJushochiAza.Enabled = false;
                tbxJushochiBanchiGou.Enabled = false;

                // 本籍地：市町村・字・番地号を無効化
                ddlHonsekiCity.Enabled = false;
                tbxHonsekiAza.Enabled = false;
                tbxHonsekiBanchiGou.Enabled = false;

                ddl_birthmonth.Enabled = false;
                ddl_birthnichi.Enabled = false;
            }

        }


        // -------------------------------------------------------
        // DB取得・バインド共通処理
        // -------------------------------------------------------

        /// <summary>
        /// pref テーブルから都道府県一覧を取得し、指定の DropDownList にバインドする
        /// </summary>
        private void LoadPrefectures(DropDownList ddl)
        {
            DataTable dt = GetPrefecturesFromDb();

            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("-- 都道府県を選択してください --", ""));

            foreach (DataRow row in dt.Rows)
            {
                string prefName = row["pref_name"].ToString();
                ddl.Items.Add(new ListItem(prefName, prefName));
            }
        }

        /// <summary>
        /// DB から pref テーブルのデータを取得する
        /// </summary>
        private DataTable GetPrefecturesFromDb()
        {
            DataTable dt = new DataTable();
            string sql = "SELECT pref_name, pref_yomi FROM pref";

            MySqlConnection conn = new MySqlConnection(connectionString);
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);

            try
            {
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DB エラー (pref): {ex.Message}");
                throw;
            }
            finally
            {
                conn.Close();
            }

            return dt;
        }

        /// <summary>
        /// 選択された都道府県に対応する市町村一覧を取得し、指定の DropDownList にバインドする
        /// city_name と district を結合して表示する（district が NULL の場合は city_name のみ）
        /// </summary>
        private void LoadCities(DropDownList ddl, string prefName)
        {
            DataTable dt = GetCitiesFromDb(prefName);

            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("-- 市町村を選択してください --", ""));

            foreach (DataRow row in dt.Rows)
            {
                string cityName = row["city_name"].ToString();
                string district = (row["district"] == DBNull.Value) ? "" : row["district"].ToString();

                string displayName = string.IsNullOrEmpty(district) ? cityName : $"{cityName}{district}";

                ddl.Items.Add(new ListItem(displayName, displayName));
            }
        }

        /// <summary>
        /// DB から city テーブルの市町村データを取得する（都道府県で絞り込み）
        /// </summary>
        private DataTable GetCitiesFromDb(string prefName)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT city_name, city_yomi, district, district_yomi
                FROM city
                WHERE pref = @pref";

            MySqlConnection conn = new MySqlConnection(connectionString);
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            try
            {
                cmd.Parameters.Add("@pref", MySqlDbType.VarChar).Value = prefName;
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DB エラー (city): {ex.Message}");
                throw;
            }
            finally
            {
                conn.Close();
            }

            return dt;
        }

        protected void ddlJushochiPref_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlJushochiCity.Items.Clear();

            if (string.IsNullOrEmpty(ddlJushochiPref.SelectedValue))
            {
                ddlJushochiCity.Enabled = false;
            }
            else
            {
                ddlJushochiCity.Enabled = true;
                LoadCities(ddlJushochiCity, ddlJushochiPref.SelectedValue);
            }
        }

        protected void ddlJushochiCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlJushochiCity.SelectedValue) || ddlJushochiCity.SelectedValue == "-- 市町村を選択してください --")
            {
                tbxJushochiAza.Enabled = false;
                tbxJushochiBanchiGou.Enabled = false;

            }
            else
            {
                tbxJushochiAza.Enabled = true;
                tbxJushochiBanchiGou.Enabled = true;
            }
        }

        protected void ddlHonsekiPref_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlHonsekiCity.Items.Clear();

            if (string.IsNullOrEmpty(ddlHonsekiPref.SelectedValue))
            {
                ddlHonsekiCity.Enabled = false;
            }
            else
            {
                ddlHonsekiCity.Enabled = true;
                LoadCities(ddlHonsekiCity, ddlHonsekiPref.SelectedValue);
            }
        }

        protected void ddlHonsekiCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlHonsekiCity.SelectedValue) || ddlHonsekiCity.SelectedValue == "-- 市町村を選択してください --")
            {
                tbxHonsekiAza.Enabled = false;
                tbxHonsekiBanchiGou.Enabled = false;
            }
            else
            {
                tbxHonsekiAza.Enabled = true;
                tbxHonsekiBanchiGou.Enabled = true;
            }
        }

        /// <summary>
        /// 誕生日の年DropDownListを初期化する（1900年〜今年）
        /// 新しい年が上に来るよう降順で追加
        /// </summary>
        private void LoadBirthYear()
        {
            ddl_birthyear.Items.Clear();
            ddl_birthyear.Items.Add(new ListItem("-- 年を選択してください --", ""));

            for (int year = 1900; year <= DateTime.Now.Year; year++)
            {
                ddl_birthyear.Items.Add(new ListItem($"{year}年", year.ToString()));
            }
        }

        private void LoadBirthMonth()
        {
            ddl_birthmonth.Items.Clear();
            ddl_birthmonth.Enabled = false;
            ddl_birthmonth.Items.Add(new ListItem("-- 月を選択してください --", ""));

            for (int month = 1; month <= 12; month++)
            {
                ddl_birthmonth.Items.Add(new ListItem($"{month}月", month.ToString()));
            }
        }

        private void LoadBirthDay()
        {
            ddl_birthnichi.Items.Clear();
            ddl_birthnichi.Enabled = false;

            // 年・月どちらかが未選択なら無効化
            if (string.IsNullOrEmpty(ddl_birthyear.SelectedValue) || string.IsNullOrEmpty(ddl_birthmonth.SelectedValue))
            {
                ddl_birthnichi.Items.Add(new ListItem("-- 日を選択してください --", ""));
                return;
            }


            int year = int.Parse(ddl_birthyear.SelectedValue);
            int month = int.Parse(ddl_birthmonth.SelectedValue);

            // DateTime.DaysInMonth で閏年を自動判定（例：閏年の2月→29、平年→28）
            int daysInMonth = DateTime.DaysInMonth(year, month);

            ddl_birthnichi.Enabled = true;
            ddl_birthnichi.Items.Add(new ListItem("-- 日を選択してください --", ""));

            for (int day = 1; day <= daysInMonth; day++)
            {
                ddl_birthnichi.Items.Add(new ListItem($"{day}日", day.ToString()));
            }

        }

        /// <summary>
        /// 続柄DropDownListを初期化する
        /// </summary>
        private void LoadRelationship()
        {
            ddl_relship.Items.Clear();
            ddl_relship.Items.Add(new ListItem("-- 続柄を選択してください --", ""));
            ddl_relship.Items.Add(new ListItem("世帯主", "世帯主"));
            ddl_relship.Items.Add(new ListItem("夫", "夫"));
            ddl_relship.Items.Add(new ListItem("妻", "妻"));
            ddl_relship.Items.Add(new ListItem("長男", "長男"));
            ddl_relship.Items.Add(new ListItem("二男", "二男"));
            ddl_relship.Items.Add(new ListItem("三男", "三男"));
            ddl_relship.Items.Add(new ListItem("四男", "四男"));
            ddl_relship.Items.Add(new ListItem("五男", "五男"));
            ddl_relship.Items.Add(new ListItem("長女", "長女"));
            ddl_relship.Items.Add(new ListItem("次女", "次女"));
            ddl_relship.Items.Add(new ListItem("三女", "三女"));
            ddl_relship.Items.Add(new ListItem("四女", "四女"));
            ddl_relship.Items.Add(new ListItem("五女", "五女"));
        }

        protected void ddl_birthmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddl_birthyear.SelectedValue == "-- 年を選択してください --")
            {
                ddl_birthmonth.Enabled = false;
            }
            else
            {
                ddl_birthmonth.Enabled = true;
                LoadBirthDay();
            }
        }

        protected void ddl_birthyear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddl_birthyear.SelectedValue))
            {
                // 年が選択されたら月を有効化
                // ※月が既に選択済みの場合は日を再計算（2月の閏年対応）
                ddl_birthmonth.Enabled = true;
                if (!string.IsNullOrEmpty(ddl_birthmonth.SelectedValue))
                {
                    LoadBirthDay();
                }
            }
            else
            {
                // 年を未選択に戻したら月・日をリセット・無効化
                ddl_birthmonth.SelectedIndex = 0;
                ddl_birthmonth.Enabled = false;

                ddl_birthnichi.Items.Clear();
                ddl_birthnichi.Items.Add(new ListItem("-- 日を選択してください --", ""));
                ddl_birthnichi.Enabled = false;
            }
        }

        // -------------------------------------------------------
        // 入力バリデーション
        // -------------------------------------------------------

        /// <summary>
        /// 全項目の入力チェック。エラーメッセージのリストを返す。
        /// </summary>
        private List<string> ValidateInputs()
        {
            List<string> errors = new List<string>();

            // 氏名
            if (string.IsNullOrWhiteSpace(tbx_uji.Text)) errors.Add("氏を入力してください。");
            if (string.IsNullOrWhiteSpace(tbx_mei.Text)) errors.Add("名を入力してください。");
            if (string.IsNullOrWhiteSpace(tbx_ujifurigana.Text)) errors.Add("氏のフリガナを入力してください。");
            if (string.IsNullOrWhiteSpace(tbx_meifurigana.Text)) errors.Add("名のフリガナを入力してください。");
            if (string.IsNullOrEmpty(rbl_last_frg_flg.SelectedValue)) errors.Add("氏フリガナの公証の有無を選択してください。");
            if (string.IsNullOrEmpty(rbl_first_frg_flg.SelectedValue)) errors.Add("名フリガナの公証の有無を選択してください。");

            // 続柄・性別
            if (string.IsNullOrEmpty(ddl_relship.SelectedValue)) errors.Add("続柄を選択してください。");
            if (rbl_gender.SelectedValue == "") errors.Add("性別を選択してください。");

            // 世帯主
            if (string.IsNullOrWhiteSpace(tbx_hhuji.Text)) errors.Add("世帯主の氏を入力してください。");
            if (string.IsNullOrWhiteSpace(tbx_hhmei.Text)) errors.Add("世帯主の名を入力してください。");

            // 誕生日
            if (string.IsNullOrEmpty(ddl_birthyear.SelectedValue)) errors.Add("誕生日の年を選択してください。");
            if (string.IsNullOrEmpty(ddl_birthmonth.SelectedValue)) errors.Add("誕生日の月を選択してください。");
            if (string.IsNullOrEmpty(ddl_birthnichi.SelectedValue)) errors.Add("誕生日の日を選択してください。");

            // 住所地
            if (string.IsNullOrEmpty(ddlJushochiPref.SelectedValue)) errors.Add("住所地の都道府県を選択してください。");
            if (string.IsNullOrEmpty(ddlJushochiCity.SelectedValue) ||
                ddlJushochiCity.SelectedValue == "-- 市町村を選択してください --")
                errors.Add("住所地の市町村を選択してください。");
            if (string.IsNullOrWhiteSpace(tbxJushochiAza.Text)) errors.Add("住所地の字を入力してください。");
            if (string.IsNullOrWhiteSpace(tbxJushochiBanchiGou.Text)) errors.Add("住所地の番地・号を入力してください。");

            // 本籍地
            if (string.IsNullOrEmpty(ddlHonsekiPref.SelectedValue)) errors.Add("本籍地の都道府県を選択してください。");
            if (string.IsNullOrEmpty(ddlHonsekiCity.SelectedValue) ||
                ddlHonsekiCity.SelectedValue == "-- 市町村を選択してください --")
                errors.Add("本籍地の市町村を選択してください。");
            if (string.IsNullOrWhiteSpace(tbxHonsekiAza.Text)) errors.Add("本籍地の字を入力してください。");
            if (string.IsNullOrWhiteSpace(tbxHonsekiBanchiGou.Text)) errors.Add("本籍地の番地・号を入力してください。");

            return errors;
        }

        protected void btn_register_Click(object sender, EventArgs e)
        {
            // バリデーション
            List<string> errors = ValidateInputs();
            if (errors.Count > 0)
            {
                lbl_error.Text = string.Join("<br />", errors);
                return;
            }

            lbl_error.Text = "";

            // 入力値を変数に格納
            string lastName = tbx_uji.Text.Trim();
            string firstName = tbx_mei.Text.Trim();
            string gender = rbl_gender.SelectedValue;           // "男" or "女"
            string relationship = ddl_relship.SelectedValue;
            string hhLastName = tbx_hhuji.Text.Trim();
            string hhFirstName = tbx_hhmei.Text.Trim();

            // 住所地
            string addrPref = ddlJushochiPref.SelectedValue;
            string addrCity = ddlJushochiCity.SelectedValue;
            string addrTown = tbxJushochiAza.Text.Trim();
            string addrBlock = tbxJushochiBanchiGou.Text.Trim();

            // 本籍地
            string regPref = ddlHonsekiPref.SelectedValue;
            string regCity = ddlHonsekiCity.SelectedValue;
            string regTown = tbxHonsekiAza.Text.Trim();
            string regBlock = tbxHonsekiBanchiGou.Text.Trim();

            // 誕生日
            int birthYear = int.Parse(ddl_birthyear.SelectedValue);
            int birthMonth = int.Parse(ddl_birthmonth.SelectedValue);
            int birthDay = int.Parse(ddl_birthnichi.SelectedValue);

            // 旧氏
            string kyuuji    = tbx_kyuuji.Text.Trim();
            string kyuujiFrg = tbx_kyuujikana.Text.Trim();
            // 旧氏・ふりがなが両方未入力の場合は3項目をNULLで登録
            bool   kyuujiEmpty  = string.IsNullOrEmpty(kyuuji) && string.IsNullOrEmpty(kyuujiFrg);
            object kyuujiVal    = kyuujiEmpty ? (object)DBNull.Value : kyuuji;
            object kyuujiFrgVal = kyuujiEmpty ? (object)DBNull.Value : kyuujiFrg;
            object kyuujiFrgFlg = kyuujiEmpty ? (object)DBNull.Value : (object)rbl_kyuuji_flg.SelectedValue;

            // 振り仮名
            string lastFrg = tbx_ujifurigana.Text.Trim();
            string firstFrg = tbx_meifurigana.Text.Trim();
            // 振り仮名公証フラグ：ラジオボタンの選択値をそのまま使用（"*"=有 / ""(空欄)=無）
            string lastFrgFlg = rbl_last_frg_flg.SelectedValue;
            string firstFrgFlg = rbl_first_frg_flg.SelectedValue;

            MySqlConnection conn = new MySqlConnection(connectionString);

            try
            {
                conn.Open();

                // トランザクション開始
                using (MySqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // ① fuhyo_person テーブル
                        string sqlPerson = @"
                            INSERT INTO fuhyo_person
                                (last_name, first_name, gender, relationship,
                                 hhhead_last_name, hhhead_first_name,
                                 addr_pref, addr_city, addr_town, addr_block,
                                 reg_pref,  reg_city,  reg_town,  reg_block)
                            VALUES
                                (@last_name, @first_name, @gender, @relationship,
                                 @hhhead_last_name, @hhhead_first_name,
                                 @addr_pref, @addr_city, @addr_town, @addr_block,
                                 @reg_pref,  @reg_city,  @reg_town,  @reg_block)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlPerson, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@last_name", lastName);
                            cmd.Parameters.AddWithValue("@first_name", firstName);
                            cmd.Parameters.AddWithValue("@gender", gender);
                            cmd.Parameters.AddWithValue("@relationship", relationship);
                            cmd.Parameters.AddWithValue("@hhhead_last_name", hhLastName);
                            cmd.Parameters.AddWithValue("@hhhead_first_name", hhFirstName);
                            cmd.Parameters.AddWithValue("@addr_pref", addrPref);
                            cmd.Parameters.AddWithValue("@addr_city", addrCity);
                            cmd.Parameters.AddWithValue("@addr_town", addrTown);
                            cmd.Parameters.AddWithValue("@addr_block", addrBlock);
                            cmd.Parameters.AddWithValue("@reg_pref", regPref);
                            cmd.Parameters.AddWithValue("@reg_city", regCity);
                            cmd.Parameters.AddWithValue("@reg_town", regTown);
                            cmd.Parameters.AddWithValue("@reg_block", regBlock);
                            cmd.ExecuteNonQuery();
                        }

                        // ② kyuuji テーブル
                        string sqlKyuuji = @"
                            INSERT INTO kyuuji
                                (last_name, first_name, kyuuji, kyuuji_frg, kyuuji_frg_flg)
                            VALUES
                                (@last_name, @first_name, @kyuuji, @kyuuji_frg, @kyuuji_frg_flg)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlKyuuji, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@last_name", lastName);
                            cmd.Parameters.AddWithValue("@first_name", firstName);
                            cmd.Parameters.AddWithValue("@kyuuji",        kyuujiVal);
                            cmd.Parameters.AddWithValue("@kyuuji_frg",    kyuujiFrgVal);
                            cmd.Parameters.AddWithValue("@kyuuji_frg_flg", kyuujiFrgFlg);
                            cmd.ExecuteNonQuery();
                        }

                        // ③ furigana テーブル
                        string sqlFurigana = @"
                            INSERT INTO furigana
                                (last_name, first_name, last_frg, first_frg, last_frg_flg, first_frg_flg)
                            VALUES
                                (@last_name, @first_name, @last_frg, @first_frg, @last_frg_flg, @first_frg_flg)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlFurigana, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@last_name", lastName);
                            cmd.Parameters.AddWithValue("@first_name", firstName);
                            cmd.Parameters.AddWithValue("@last_frg", lastFrg);
                            cmd.Parameters.AddWithValue("@first_frg", firstFrg);
                            cmd.Parameters.AddWithValue("@last_frg_flg", lastFrgFlg);
                            cmd.Parameters.AddWithValue("@first_frg_flg", firstFrgFlg);
                            cmd.ExecuteNonQuery();
                        }

                        // ④ birthday テーブル
                        string sqlBirthday = @"
                            INSERT INTO birthday
                                (last_name, first_name, birth_year, birth_month, birth_day)
                            VALUES
                                (@last_name, @first_name, @birth_year, @birth_month, @birth_day)";

                        using (MySqlCommand cmd = new MySqlCommand(sqlBirthday, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@last_name", lastName);
                            cmd.Parameters.AddWithValue("@first_name", firstName);
                            cmd.Parameters.AddWithValue("@birth_year", birthYear);
                            cmd.Parameters.AddWithValue("@birth_month", birthMonth);
                            cmd.Parameters.AddWithValue("@birth_day", birthDay);
                            cmd.ExecuteNonQuery();
                        }

                        // 全テーブルの登録が成功したらコミット
                        tran.Commit();

                        lbl_error.ForeColor = System.Drawing.Color.Green;
                        lbl_error.Text = "登録が完了しました。";
                    }
                    catch (Exception ex)
                    {
                        // いずれかのINSERTが失敗した場合はロールバック
                        tran.Rollback();
                        System.Diagnostics.Debug.WriteLine($"登録エラー（ロールバック済み）: {ex.Message}");
                        lbl_error.ForeColor = System.Drawing.Color.Red;
                        lbl_error.Text = "登録に失敗しました。管理者に連絡してください。";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DB接続エラー: {ex.Message}");
                throw;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}