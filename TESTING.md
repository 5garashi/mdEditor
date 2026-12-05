<!--
  ファイル名 / File: TESTING.md
  概要 / Description: mdEditor を変えたときに、どのテストを動かし、どう報告するか / Which tests to run when mdEditor changes, and how to report them
  作成者 / Author: 5garashi.com設計事務所 / 5garashi.com Design Office
  作成日 / Created: 2026-11-02
  版 / Version: 1.0.27
  ライセンス / License: MIT
  SPDX-License-Identifier: MIT
-->
# mdEditor のテスト

mdEditor のファイルを変えたら、この文書に従ってテストを選び、動かし、結果を報告する。変更を始める前に読む。

## テストの置き場所

- テストは、隣のフォルダー `..\appAutoTester`（非公開のリポジトリ 5garashi/appAutoTester）の `targets\mdeditor` にある。本物の画面を操作して確かめる。
- **どのテストを動かすかの決まりの正本**は、`..\appAutoTester\docs\test-selection-proposal.md` である。決まりは改版されるので、表や件数をこの文書に書き写さず、作業のたびに正本を読む。

## 手順

1. **範囲を決めて伝える**: 変えたファイルと差分から、正本の表で範囲を決める。動かす前に、どのファイルがどの行に当たり、どの範囲になるかを伝える。
2. **全体テストの前に確認する**: 全体テスト（`..\appAutoTester\run.cmd mdeditor`、約 15 分、画面が開いたり閉じたりする）を動かす前に、理由と時間を伝えて、ユーザーの返事を待つ（正本の規則 8）。ユーザーがその作業で全体テストを明示的に頼んだときだけ、確認を省く。
3. **動かす**: `run.cmd` は、フルパスで呼ぶ。テストのファイルだけを変えたときは、appAutoTester のフォルダーで `.venv\Scripts\python.exe -m pytest targets\mdeditor\<ファイル名>` で動かす（`run.cmd` にファイル名を渡すと、全体が選ばれる）。
4. **報告する**: 動かしたテストと結果（例: 「サンプルのテスト 7 件が通った。全体テストは動かしていない」）を書く。ビルドが通っただけで、確かめたと書かない。
5. **版を出す前**: リリースの PR を出す前には、全体テストを 1 回動かす（これも、始める前に確認する）。

## 不具合を直したとき

- 表示を合わせる書き方か、自動修正のルールを足すかは、README の「対応する書き方の方針」で決める。ほかの環境では正しい書き方と、主流の AI チャットが出す Markdown だけに合わせ、どこでも正しくない書き方や、前の版の不具合で崩れて保存された文書には合わせない。

- 共通のルール「不具合を直したら、水平展開する」の例集めの自動テストは、`targets\mdeditor\test_written_elsewhere.py` である。ほかの環境では正しい書き方を、mdEditor が書き換えず、意図どおりに表示することを確かめる。
- 表示の読み取り・自動修正のルール・HTML などからの変換を変えたときは、見つけた例をこのファイルに足し、`run.cmd mdeditor -k test_written_elsewhere`（約 2 分）で動かす。
- 一覧の項目・引用の中で開いた `$$` の数式が、下げの足りない行や `>` のない行に続くときは、閉じる `$$` まで項目・引用の中の数式として読む（`GfmExtensions.cs` の `LazyListMathExtension`、GitHub と同じ）。一覧の中のものは、開くときに組み込みの自動修正のルール（`wwwroot/app.js` の `findListMathIndent`）が下げをそろえる。変えたときは `test_release_1027.py` と `test_written_elsewhere.py` の `list-math`・`quote-math` の例を動かす。
- 複数行の `$$ … $$` は、区切りと式が同じ行にあるもの、引用・リスト内、従来の区切りだけの行をコーパスで確認する。コード内・金額・閉じていない式・空行をまたぐ式は、数式と取り違えず本文を保つことも確認する。`test_multiline_dollar_math_exports` では HTML・Word・PDF に数式として保存されることを確認する。

## GitHub 変換と GitHub 表示を変えたとき

- `targets\mdeditor\test_release_1023.py` と `test_release_1024.py`（GitHub 変換が先に当てる自動修正のルール）を動かす（`run.cmd mdeditor -k "test_release_1023 or test_release_1024"`、約 2 分）。
- GitHub 表示のテストは、GitHub に送らない。環境変数 `MDEDITOR_GITHUB_RESPONSE_FILE` に、GitHub の答えを保存したファイルを指定すると、アプリはそれを GitHub の答えとして使う（テストのためだけの仕組み）。
- 本物の GitHub に送って確かめるテストは、ふだんは動かない。GitHub の答えの形が変わっていないかを確かめるときだけ、環境変数 `MDEDITOR_LIVE_GITHUB=1` を付けて動かす（短い見本の文字を api.github.com に送る）。
- 書き換え方の根拠は、GitHub の Markdown API で確かめた結果である。書き換え方を足す・変えるときは、変換の前と後を API で確かめ、結果をテストの見本に足す。
- 別ウィンドウのプレビューでの GitHub 表示は、テストの道具が別ウィンドウを操作できないため、自動では確かめていない。

## 目次と見出しの id を変えたとき

- 目次の文は `TextFormats.cs` の `TableOfContents` が作る（呼び出し元は `MainWindow.xaml.cs` の「目次」の 1 か所）。`test_release_1011.py` の目次のテスト（`-k toc`）、`test_release_1018.py::test_section_numbers_key`、`test_release_1024.py` の `test_contents_` で始まる 2 件（見出しの数式・コード・文字参照・括弧・アドレス）と、`test_startup.py` 全体を動かす。
- 数式のある見出しの id と、見出しの `{ }` を属性として読むかは、`GfmExtensions.cs` の `HeadingMathExtension` が決める。プレビュー・書き出し・目次・GitHub 変換が共通に使うため、変えたときは上のテストに加えて、`test_release_1024.py` 全体（`test_heading_ids_keep_the_math_as_github_does` と `test_braces_in_heading_math_do_not_cut_the_heading` を含む）、`test_release_1023.py`、`test_written_elsewhere.py` を動かす。id は「書き方の問題」の確認（markdownlint の MD051）と、`wwwroot/app.js` の `headingSlugs`（`](#` の入力の候補）の作り方と同じにする。
- 見出しに新しい種類の書き方を足して確かめたときは、`test_release_1024.py` の目次と見出しの id のテストに例を足す。

## 保存のダイアログを変えたとき

- 保存のダイアログ（「名前を付けて保存」「PDFに保存」「HTMLに保存」「PNGに保存」「Wordに保存」、自動修正のルールの「書き出す…」）は、`SaveDialogName.Show` で開く。ファイル名の拡張子より前を選ぶ。新しく保存のダイアログを足すときも、これで開く。
- `test_release_1025.py`（`run.cmd mdeditor -k test_release_1025`、約 1 分）を動かす。開いたとき、「ファイルの種類」の一覧で選んだとき、クリックと Alt+N で入ったときの選び方を確かめる。テストの間は、マウスとキーボードに触らない（本物の操作でダイアログを動かすため）。
- 選ぶ範囲を変えたときは、拡大した画面の写しでも確かめる（選んだ部分は、色の付いた背景で見える）。

## 「名前_files」へのリンクの書き方を変えたとき

- mdEditor が書くファイルへのリンク（PDF・Word・HTML・メール・ノートブックの取り込み、画像を開いたとき、別名で保存、配布用 ZIP）は、`LinkPath.cs` で作る。名前はそのまま書き、リンクを壊す文字（空白・括弧・%・#・& など）だけを %XX にする（VS Code の Markdown 拡張機能と同じ考え方。`<…>` で囲まないのは、同じパスを HTML の `src` にも書くため）。新しくリンクを書く所を足すときも、これを使う。
- `test_release_1026.py` の `name_as_it_is` を含む 7 件（`run.cmd mdeditor -k name_as_it_is`、約 1 分）と `test_sharing_zip_links_copied_files_with_the_name_as_it_is` を動かす。日本語と記号の名前で、書いたリンクと、プレビューで画像が読み込まれることを確かめる。1.0.25 までの %XX のリンクを読めることも確かめる。
- 読む側（`ResolveLocalFile` など）は %XX を元に戻してから探すため、どちらの書き方も読める。読む側を変えたときは、前の版の書き方のリンクも確かめる。

## 印刷を変えたとき

- 印刷は、`MainWindow.xaml.cs` の `PrintDocumentAsync` がプレビューを昼の配色で描き直し、`wwwroot/app.js` の `startPrint` が Edge の印刷画面を開く（`window.print()`。印刷画面を閉じるまで戻らない）。閉じたら、ページが `printClosed` を送り、画面を元に戻す。
- `test_release_1026.py`（`run.cmd mdeditor -k test_release_1026`、約 1 分）を動かす。本物のキーの Ctrl+P（どの表示でも、別ウィンドウのプレビューでも）、ダークでも印刷画面のページが白いこと、閉じた後に画面が戻ること、ショートカットをオフにしたときとダイアログを開いているときの Ctrl+P が何もしないことを確かめる。プリンターには送らない（印刷画面の「キャンセル」で閉じる）。テストの間は、マウスとキーボードに触らない。
- 印刷の見た目（ブラウザーのヘッダーとフッターが出ないこと、ページ番号、余白）を変えたときは、印刷画面の写しを拡大して確かめる。Edge は、ページが余白を埋めないと、日付・題名・アドレスを余白に入れる。

## 訳を変えたとき

英語・中国語の文を変えたら、`test_translations.py` を動かし、[docs/translation-review.md](docs/translation-review.md) の手順 4・5 のとおり、見直しをほかの AI に共通の道具で頼み、指摘を判断して直し、報告する。

---

**作成者 / Author**: 5garashi.com設計事務所 / 5garashi.com Design Office
**最終更新 / Last updated**: 2026-11-15 JST
