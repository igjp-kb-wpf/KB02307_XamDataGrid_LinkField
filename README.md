# XamDataGridにリンク列を追加する方法

XamDataGrid のフィールドに、クリックできるリンクを表示するサンプルです。
`CellValuePresenter` の `ControlTemplate` を上書きして `Hyperlink` を置き、そのスタイルを `Field` の `CellValuePresenterStyle` に指定します。
リンクをクリックすると、`RequestNavigate` イベントで、既定のブラウザーが URL を開きます。

詳しい解説は、KB 記事「[XamDataGridにリンク列を追加する方法](https://kb.jp.infragistics.com/?p=2307)」を参照してください。

## ポイント

- [MainWindow.xaml](KB2307_LinkFieldInXamDataGrid/MainWindow.xaml): `CellValuePresenter` を対象にした `Style` (`LinkStyle`) で `Hyperlink` を置き、Link フィールドの `CellValuePresenterStyle` に割り当てています。
- [MainWindow.xaml.cs](KB2307_LinkFieldInXamDataGrid/MainWindow.xaml.cs): `Hyperlink_RequestNavigate` で、URL を既定のブラウザーで開きます。

## 実行方法

Visual Studio でソリューション `KB2307_LinkFieldInXamDataGrid.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics WPF 19.2 のアセンブリ (`InfragisticsWPF4.*`) を参照しています。Infragistics のアセンブリはリポジトリに含めていないため、Ultimate UI for WPF をインストールするなどして、参照を解決してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
