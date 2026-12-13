namespace AtsuMoriFatCook.Ingredient
{
    internal class IngredientList
    {
        private readonly IngredientEnum _defaultFruits;

        private const int DEFAULT_FRUITS_PRICE = 100;
        private const int IMPORTED_FRUITS_PRICE = 500;

        internal IngredientList(string defaultFruits)
        {
            _defaultFruits = ConvertFruitsName(defaultFruits);
            IngredientItems = CreateIngredientItems();
        }

        private IngredientEnum ConvertFruitsName(string fruitName)
        {
            return fruitName switch
            {
                "リンゴ" => IngredientEnum.Apple,
                "オレンジ" => IngredientEnum.Orange,
                "ナシ" => IngredientEnum.Pear,
                "モモ" => IngredientEnum.Peach,
                "さくらんぼ" => IngredientEnum.Cherry,
                _ => throw new ArgumentException("Invalid fruit name", nameof(fruitName)),
            };
        }

        private int FruitsPrice(IngredientEnum ingredient)
        {
            return ingredient == _defaultFruits ? DEFAULT_FRUITS_PRICE : IMPORTED_FRUITS_PRICE;
        }

        internal List<IngredientModel> IngredientItems { get; }

        private List<IngredientModel> CreateIngredientItems() => new List<IngredientModel>
        {
            // 基本素材
            new IngredientModel(IngredientEnum.Flour, 210),
            new IngredientModel(IngredientEnum.WholeWheatFlour, 210),
            new IngredientModel(IngredientEnum.Sugar, 210),
            new IngredientModel(IngredientEnum.BrownSugar, 210),
            new IngredientModel(IngredientEnum.TomatoPuree, 1260),
            new IngredientModel(IngredientEnum.Potato, 350),
            new IngredientModel(IngredientEnum.Carrot, 350),
            new IngredientModel(IngredientEnum.Tomato, 350),
            new IngredientModel(IngredientEnum.Pumpkin, 350),
            new IngredientModel(IngredientEnum.Apple, FruitsPrice(IngredientEnum.Apple)),
            new IngredientModel(IngredientEnum.Orange, FruitsPrice(IngredientEnum.Orange)),
            new IngredientModel(IngredientEnum.Pear, FruitsPrice(IngredientEnum.Pear)),
            new IngredientModel(IngredientEnum.Peach, FruitsPrice(IngredientEnum.Peach)),
            new IngredientModel(IngredientEnum.Cherry, FruitsPrice(IngredientEnum.Cherry)),
            new IngredientModel(IngredientEnum.Coconut, 250),
            // 魚介
            new IngredientModel(IngredientEnum.HorseMackerel, 150),
            new IngredientModel(IngredientEnum.Anchovy, 200),
            new IngredientModel(IngredientEnum.Squid, 500),
            new IngredientModel(IngredientEnum.BarredKnifejaw, 5000),
            new IngredientModel(IngredientEnum.BlueMarlin, 10000),
            new IngredientModel(IngredientEnum.Dab, 300),
            new IngredientModel(IngredientEnum.Salmon, 700),
            new IngredientModel(IngredientEnum.SeaBass, 400),
            new IngredientModel(IngredientEnum.RedSnapper, 3000),
            new IngredientModel(IngredientEnum.OliveFlounder, 800),
            new IngredientModel(IngredientEnum.ManilaClam, 100),
            new IngredientModel(IngredientEnum.SweetShrimp, 1400),
            new IngredientModel(IngredientEnum.TigerPrawn, 3000),
            new IngredientModel(IngredientEnum.Scallop, 1200),
            // キノコ・タケノコ
            new IngredientModel(IngredientEnum.SkinnyMushroom, 300),
            new IngredientModel(IngredientEnum.RoundMushroom, 200),
            new IngredientModel(IngredientEnum.FlatMushroom, 200),
            new IngredientModel(IngredientEnum.RareMushroom, 16000),
            new IngredientModel(IngredientEnum.BambooShoot, 250),
            // その他
            new IngredientModel(IngredientEnum.Weeds, 10)
        };

        internal string GetIngredientName(IngredientEnum ingredient)
        {
            return ingredient switch
            {
                IngredientEnum.Flour => "こむぎこ",
                IngredientEnum.WholeWheatFlour => "ぜんりゅうふん",
                IngredientEnum.Sugar => "さとう",
                IngredientEnum.BrownSugar => "こくとう",
                IngredientEnum.TomatoPuree => "トマトピューレ",
                IngredientEnum.Potato => "じゃがいも",
                IngredientEnum.Carrot => "にんじん",
                IngredientEnum.Tomato => "トマト",
                IngredientEnum.Pumpkin => "かぼちゃ",
                IngredientEnum.Apple => "リンゴ",
                IngredientEnum.Orange => "オレンジ",
                IngredientEnum.Pear => "ナシ",
                IngredientEnum.Peach => "モモ",
                IngredientEnum.Cherry => "さくらんぼ",
                IngredientEnum.Coconut => "ヤシのみ",
                IngredientEnum.HorseMackerel => "アジ",
                IngredientEnum.Anchovy => "アンチョビ",
                IngredientEnum.Squid => "イカ",
                IngredientEnum.BarredKnifejaw => "イシダイ",
                IngredientEnum.BlueMarlin => "カジキ",
                IngredientEnum.Dab => "カレイ",
                IngredientEnum.Salmon => "サケ",
                IngredientEnum.SeaBass => "スズキ",
                IngredientEnum.RedSnapper => "タイ",
                IngredientEnum.OliveFlounder => "ヒラメ",
                IngredientEnum.ManilaClam => "アサリ",
                IngredientEnum.SweetShrimp => "アマエビ",
                IngredientEnum.TigerPrawn => "クルマエビ",
                IngredientEnum.Scallop => "ホタテ",
                IngredientEnum.SkinnyMushroom => "ほそいキノコ",
                IngredientEnum.RoundMushroom => "まるいキノコ",
                IngredientEnum.FlatMushroom => "ひらたいキノコ",
                IngredientEnum.RareMushroom => "めずらしいキノコ",
                IngredientEnum.BambooShoot => "たけのこ",
                IngredientEnum.Weeds => "ざっそう",
                _ => throw new ArgumentException("Invalid ingredient", nameof(ingredient)),
            };
        }
    }
}
