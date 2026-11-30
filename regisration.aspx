<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="regisration.aspx.cs" Inherits="住民登録.WebForm1" EnableViewState="True" %>
<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>住民登録</title>
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+JP:wght@400;500;700&display=swap" rel="stylesheet" />
    <style>
        *, *::before, *::after { box-sizing: border-box; margin: 0; padding: 0; }

        :root {
            --bg:        #f0f2f5;
            --card:      #ffffff;
            --primary:   #1a3a5c;
            --accent:    #2e7dd1;
            --accent2:   #e8f1fb;
            --border:    #d0d8e4;
            --label:     #374151;
            --sublabel:  #6b7280;
            --input-bg:  #f8fafc;
            --disabled:  #e9ecef;
            --radius:    8px;
            --shadow:    0 2px 12px rgba(26,58,92,.08);
        }

        body {
            font-family: 'Noto Sans JP', sans-serif;
            background: var(--bg);
            min-height: 100vh;
            display: flex;
            align-items: flex-start;
            justify-content: center;
            padding: 40px 16px 60px;
        }

        .page-wrap {
            width: 100%;
            max-width: 780px;
        }

        /* ヘッダー */
        .page-header {
            background: var(--primary);
            border-radius: var(--radius) var(--radius) 0 0;
            padding: 24px 32px;
            display: flex;
            align-items: center;
            gap: 14px;
        }
        .page-header .icon {
            width: 36px; height: 36px;
            background: rgba(255,255,255,.15);
            border-radius: 50%;
            display: flex; align-items: center; justify-content: center;
            font-size: 18px;
        }
        .page-header h1 {
            color: #fff;
            font-size: 20px;
            font-weight: 700;
            letter-spacing: .05em;
        }

        /* カード */
        .card {
            background: var(--card);
            box-shadow: var(--shadow);
            padding: 0 32px 32px;
        }
        .card:last-of-type {
            border-radius: 0 0 var(--radius) var(--radius);
        }

        /* セクション */
        .section {
            border-top: 1px solid var(--border);
            padding-top: 24px;
            margin-top: 24px;
        }
        .section:first-of-type {
            border-top: none;
            padding-top: 28px;
            margin-top: 0;
        }
        .section-title {
            font-size: 13px;
            font-weight: 700;
            color: var(--accent);
            letter-spacing: .1em;
            text-transform: uppercase;
            margin-bottom: 18px;
            padding-left: 10px;
            border-left: 3px solid var(--accent);
        }

        /* フィールドグリッド */
        .field-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 16px 24px;
        }
        .field-grid.single { grid-template-columns: 1fr; }
        .field-grid.triple { grid-template-columns: 1fr 1fr 1fr; }

        .field {
            display: flex;
            flex-direction: column;
            gap: 6px;
        }
        .field.full { grid-column: 1 / -1; }

        label {
            font-size: 12px;
            font-weight: 700;
            color: var(--label);
            letter-spacing: .03em;
        }
        label .sub {
            font-weight: 400;
            color: var(--sublabel);
            margin-left: 4px;
        }

        /* 入力コントロール共通 */
        input[type="text"],
        select {
            width: 100%;
            height: 40px;
            padding: 0 12px;
            background: var(--input-bg);
            border: 1px solid var(--border);
            border-radius: var(--radius);
            font-family: inherit;
            font-size: 14px;
            color: #1f2937;
            transition: border-color .15s, box-shadow .15s;
            appearance: none;
            -webkit-appearance: none;
        }
        input[type="text"]:focus,
        select:focus {
            outline: none;
            border-color: var(--accent);
            box-shadow: 0 0 0 3px rgba(46,125,209,.15);
            background: #fff;
        }
        input[type="text"]:disabled,
        select:disabled {
            background: var(--disabled);
            color: #9ca3af;
            cursor: not-allowed;
            border-color: #e5e7eb;
        }

        /* select矢印 */
        .select-wrap {
            position: relative;
        }
        .select-wrap::after {
            content: '▾';
            position: absolute;
            right: 12px;
            top: 50%;
            transform: translateY(-50%);
            color: var(--sublabel);
            pointer-events: none;
            font-size: 12px;
        }
        .select-wrap select { padding-right: 32px; }

        /* ラジオ */
        .radio-group {
            display: flex;
            gap: 16px;
            align-items: center;
            height: 40px;
        }
        .radio-group label {
            display: flex;
            align-items: center;
            gap: 6px;
            font-size: 14px;
            font-weight: 500;
            cursor: pointer;
            color: var(--label);
        }
        .radio-group input[type="radio"] {
            width: 16px; height: 16px;
            accent-color: var(--accent);
        }

        /* 誕生日横並び */
        .birth-row {
            display: flex;
            gap: 12px;
            align-items: flex-end;
        }
        .birth-row .birth-field {
            display: flex;
            flex:1;
            flex-direction: column;
            gap: 6px;
        }

        /* 登録ボタン */
        .btn-area {
            margin-top: 32px;
            display: flex;
            justify-content: center;
        }
        .btn-register {
            background: var(--accent);
            color: #fff;
            border: none;
            border-radius: var(--radius);
            padding: 0 48px;
            height: 46px;
            font-family: inherit;
            font-size: 15px;
            font-weight: 700;
            letter-spacing: .05em;
            cursor: pointer;
            transition: background .15s, transform .1s, box-shadow .15s;
            box-shadow: 0 3px 8px rgba(46,125,209,.3);
        }
        .btn-register:hover {
            background: #1a6bbf;
            box-shadow: 0 4px 14px rgba(46,125,209,.4);
        }
        .btn-register:active { transform: translateY(1px); }

        @media (max-width: 560px) {
            .card { padding: 0 16px 24px; }
            .page-header { padding: 18px 16px; }
            .field-grid { grid-template-columns: 1fr; }
            .birth-row { flex-direction: column; align-items: stretch; }
            .birth-row .birth-field { width: 100%; }
        }
    </style>
</head>
<body>
<div class="page-wrap">
    <div class="page-header">
        <div class="icon">📋</div>
        <h1>住民登録</h1>
    </div>

    <div class="card">
        <form id="form1" runat="server">

            <%-- ① 氏名 --%>
            <div class="section">
                <div class="section-title">氏名</div>
                <div class="field-grid">
                    <div class="field">
                        <label>氏（フリガナ）</label>
                        <asp:TextBox ID="tbx_ujifurigana" runat="server" CssClass="form-ctrl" />
                    </div>
                    <div class="field">
                        <label>名（フリガナ）</label>
                        <asp:TextBox ID="tbx_meifurigana" runat="server" CssClass="form-ctrl" />
                    </div>
                    <div class="field">
                        <label>氏フリガナ 公証の有無</label>
                        <div class="radio-group">
                            <asp:RadioButtonList ID="rbl_last_frg_flg" runat="server"
                                RepeatDirection="Horizontal"
                                RepeatLayout="Flow"
                                CssClass="radio-group">
                                <asp:ListItem Value="*" Selected="True">有</asp:ListItem>
                                <asp:ListItem Value="">無</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="field">
                        <label>名フリガナ 公証の有無</label>
                        <div class="radio-group">
                            <asp:RadioButtonList ID="rbl_first_frg_flg" runat="server"
                                RepeatDirection="Horizontal"
                                RepeatLayout="Flow"
                                CssClass="radio-group">
                                <asp:ListItem Value="*" Selected="True">有</asp:ListItem>
                                <asp:ListItem Value="">無</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="field">
                        <label>氏</label>
                        <asp:TextBox ID="tbx_uji" runat="server" CssClass="form-ctrl" />
                    </div>
                    <div class="field">
                        <label>名</label>
                        <asp:TextBox ID="tbx_mei" runat="server" CssClass="form-ctrl" />
                    </div>
                </div>
            </div>

            <%-- ② 続柄 / 性別 --%>
            <div class="section">
                <div class="section-title">基本情報</div>
                <div class="field-grid">
                    <div class="field">
                        <label>続柄</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddl_relship" runat="server" />
                        </div>
                    </div>
                    <div class="field">
                        <label>性別</label>
                        <div class="radio-group">
                            <asp:RadioButtonList ID="rbl_gender" runat="server"
                                RepeatDirection="Horizontal"
                                RepeatLayout="Flow"
                                CssClass="radio-group">
                                <asp:ListItem Value="男" Selected="True">男</asp:ListItem>
                                <asp:ListItem Value="女">女</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                </div>
            </div>

            <%-- ④ 旧氏 --%>
            <div class="section">
                <div class="section-title">旧氏</div>
                <div class="field-grid">
                    <div class="field">
                        <label>旧氏</label>
                        <asp:TextBox ID="tbx_kyuuji" runat="server" />
                    </div>
                    <div class="field">
                        <label>旧氏（フリガナ）</label>
                        <asp:TextBox ID="tbx_kyuujikana" runat="server" />
                    </div>
                    <div class="field">
                        <label>公証の有無</label>
                        <div class="radio-group">
                            <asp:RadioButtonList ID="rbl_kyuuji_flg" runat="server"
                                RepeatDirection="Horizontal"
                                RepeatLayout="Flow"
                                CssClass="radio-group">
                                <asp:ListItem Value="*" Selected="True">有</asp:ListItem>
                                <asp:ListItem Value="">無</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                </div>
            </div>

            <%-- ⑤ 世帯主 --%>
            <div class="section">
                <div class="section-title">世帯主</div>
                    <div class="field-grid">
                        <div class="field">
                            <label>氏</label>
                            <asp:TextBox ID="tbx_hhuji" runat="server" CssClass="form-ctrl"></asp:TextBox>
                        </div>
                        <div class="field">
                            <label>名</label>
                            <asp:TextBox ID="tbx_hhmei" runat="server" CssClass="form-ctrl"></asp:TextBox>
                        </div>
                    </div>
            </div>

            <%-- ⑥ 誕生日 --%>
            <div class="section">
                <div class="section-title">誕生日</div>
                <div class="field-grid triple">
                    <div class="field">
                        <label>年</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddl_birthyear" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddl_birthyear_SelectedIndexChanged" />
                        </div>
                    </div>
                    <div class="field">
                        <label>月</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddl_birthmonth" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddl_birthmonth_SelectedIndexChanged" />
                        </div>
                    </div>
                    <div class="birth-field day">
                        <label>日</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddl_birthnichi" runat="server"
                                AutoPostBack="true" />
                        </div>
                    </div>
                </div>
            </div>

            <%-- ⑦ 住所地 --%>
            <div class="section">
                <div class="section-title">住所地</div>
                <div class="field-grid">
                    <div class="field">
                        <label>都道府県</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddlJushochiPref" runat="server"
                                AutoPostBack="True"
                                OnSelectedIndexChanged="ddlJushochiPref_SelectedIndexChanged" />
                        </div>
                    </div>
                    <div class="field">
                        <label>市町村</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddlJushochiCity" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlJushochiCity_SelectedIndexChanged" />
                        </div>
                    </div>
                    <div class="field">
                        <label>字<span class="sub">（あざ）</span></label>
                        <asp:TextBox ID="tbxJushochiAza" runat="server" Enabled="false" />
                    </div>
                    <div class="field">
                        <label>番地・号</label>
                        <asp:TextBox ID="tbxJushochiBanchiGou" runat="server" Enabled="false" />
                    </div>
                </div>
            </div>

            <%-- ⑧ 本籍地 --%>
            <div class="section">
                <div class="section-title">本籍地</div>
                <div class="field-grid">
                    <div class="field">
                        <label>都道府県</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddlHonsekiPref" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlHonsekiPref_SelectedIndexChanged" />
                        </div>
                    </div>
                    <div class="field">
                        <label>市町村</label>
                        <div class="select-wrap">
                            <asp:DropDownList ID="ddlHonsekiCity" runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlHonsekiCity_SelectedIndexChanged" />
                        </div>
                    </div>
                    <div class="field">
                        <label>字</label>
                        <asp:TextBox ID="tbxHonsekiAza" runat="server" Enabled="false" />
                    </div>
                    <div class="field">
                        <label>番地・号</label>
                        <asp:TextBox ID="tbxHonsekiBanchiGou" runat="server" />
                    </div>
                </div>
            </div>

            <%-- 登録ボタン --%>
            <div class="btn-area">
                <asp:Button ID="btn_register" runat="server" Text="登　録"
                    CssClass="btn-register" OnClick="btn_register_Click" />
            </div>


            <div class="section">
                <asp:Label ID="lbl_error" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
            </div>
        </form>
        
    </div>
</div>
</body>
</html>
