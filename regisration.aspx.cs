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
            ddl_city.Enabled = false;
            tbx_banchi.Enabled = false;
            tbx_gou.Enabled = false;

            // ポストバック時は再バインドしない（選択値が消えないように）
            if (!IsPostBack)
            {
                LoadPrefectures();
            }
        }

        protected void ddl_pref_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedPref = ddl_pref.SelectedValue;

            ddl_city.Items.Clear();

            if (ddl_pref.SelectedItem.Value== "-- 都道府県を選択してください --")
            {
                // 未選択時は市町村を無効化
                ddl_city.Enabled = false;
                //ddl_city.Items.Add(new ListItem("-- 都道府県を先に選択してください --", ""));
            }
            else
            {
                // 選択済みの場合は市町村を有効化してバインド
                ddl_city.Enabled = true;
                LoadCities(selectedPref);
            }
        }

        protected void ddl_city_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// DB から pref テーブルのデータを取得する
        /// </summary>
        /// <returns>pref_name, pref_yomi を含む DataTable</returns>
        private DataTable GetPrefecturesFromDb()
        {
            DataTable dt = new DataTable();

            string sql = @"
                SELECT pref_name, pref_yomi
                FROM pref"; // 必要に応じて ORDER BY を変更してください

            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                {
                    conn.Open();
                    adapter.Fill(dt);
                }
            }
            catch (SqlException ex)
            {
                // エラーログ出力（本番環境では適切なロギング処理に変更してください）
                System.Diagnostics.Debug.WriteLine($"DB エラー: {ex.Message}");
                throw;
            }

            return dt;
        }

        /// <summary>
        /// pref テーブルから都道府県一覧を取得し、DropDownList にバインドする
        /// </summary>
        private void LoadPrefectures()
        {
            DataTable dt = GetPrefecturesFromDb();

            // 先頭に「選択してください」を追加
            ddl_pref.Items.Clear();
            ddl_pref.Items.Add(new ListItem("-- 都道府県を選択してください --", ""));

            foreach (DataRow row in dt.Rows)
            {
                string prefName = row["pref_name"].ToString();
                string prefYomi = row["pref_yomi"].ToString();

                // Value に pref_name、Text に「都道府県名（読み）」を設定
                ddl_pref.Items.Add(new ListItem(prefName, prefName));
            }
        }

        /// <summary>
        /// 選択された都道府県に対応する市町村一覧を取得し、DropDownList にバインドする
        /// city_name と district を結合して表示する（district が NULL の場合は city_name のみ）
        /// </summary>
        private void LoadCities(string prefName)
        {
            DataTable dt = GetCitiesFromDb(prefName);

            ddl_city.Items.Add(new ListItem("-- 市町村を選択してください --", ""));

            foreach (DataRow row in dt.Rows)
            {
                string cityName = row["city_name"].ToString();
                string district = (row["district"] == DBNull.Value) ? "" : row["district"].ToString();

                // city_name と district を結合（district が空の場合は city_name のみ）
                string displayName = string.IsNullOrEmpty(district)
                    ? cityName
                    : $"{cityName}{district}";

                // Value はそのまま結合した表示名を使用（必要に応じて ID などに変更可）
                ddl_city.Items.Add(new ListItem(displayName, displayName));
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

            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                {
                    // SQLインジェクション対策のためパラメータを使用
                    cmd.Parameters.Add("@pref", MySqlDbType.VarChar).Value = prefName;

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    {
                        conn.Open();
                        adapter.Fill(dt);
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"DB エラー (city): {ex.Message}");
                throw;
            }

            return dt;
        }

    }
}