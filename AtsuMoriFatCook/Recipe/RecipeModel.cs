using AtsuMoriFatCook.Ingredient;
using AtsuMoriFatCook.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtsuMoriFatCook.Recipe
{
    internal class RecipeModel
    {
        internal string Name { get; private set; }
        internal int Price { get; private set; }

        // 基本素材
        internal int Flour { get; private set; } // こむぎこ
        internal int WholeWheatFlour { get; private set; } // ぜんりゅうふん
        internal int Sugar { get; private set; } // さとう
        internal int BrownSugar { get; private set; } // こくとう
        internal int TomatoPuree { get; private set; } // トマトピューレ
        internal int Potato { get; private set; } // じゃがいも
        internal int Carrot { get; private set; } // にんじん
        internal int Tomato { get; private set; } // トマト
        internal int Pumpkin { get; private set; } // かぼちゃ
        internal int Apple { get; private set; } // リンゴ
        internal int Orange { get; private set; } // オレンジ
        internal int Pear { get; private set; } // ナシ
        internal int Peach { get; private set; } // モモ
        internal int Cherry { get; private set; } // さくらんぼ
        internal int Coconut { get; private set; } // ヤシのみ

        // 魚介
        internal int HorseMackerel { get; private set; } // アジ
        internal int Anchovy { get; private set; } // アンチョビ
        internal int Squid { get; private set; } // イカ
        internal int BarredKnifejaw { get; private set; } // イシダイ
        internal int BlueMarlin { get; private set; } // カジキ
        internal int Dab { get; private set; } // カレイ
        internal int Salmon { get; private set; } // サケ
        internal int SeaBass { get; private set; } // スズキ
        internal int RedSnapper { get; private set; } // タイ
        internal int OliveFlounder { get; private set; } // ヒラメ
        internal int ManilaClam { get; private set; } // アサリ
        internal int SweetShrimp { get; private set; } // アマエビ
        internal int TigerPrawn { get; private set; } // クルマエビ
        internal int Scallop { get; private set; } // ホタテ

        // キノコ・タケノコ
        internal int SkinnyMushroom { get; private set; } // ほそいキノコ
        internal int RoundMushroom { get; private set; } // まるいキノコ
        internal int FlatMushroom { get; private set; } // ひらたいキノコ
        internal int RareMushroom { get; private set; } // めずらしいキノコ
        internal int BambooShoot { get; private set; } // たけのこ

        // その他
        internal int Weeds { get; private set; } // ざっそう

        //設定名、売値、基本素材、魚介、キノコ・タケノコ、その他
        internal RecipeModel(
            string name,
            int price,
            int flour,                          // こむぎこ
            int wholeWheatFlour,                // ぜんりゅうふん
            int sugar,                          // さとう
            int brownSugar,                     // こくとう
            int tomatoPuree,                    // トマトピューレ
            int potato,                         // じゃがいも
            int carrot,                         // にんじん
            int tomato,                         // トマト
            int pumpkin,                        // かぼちゃ
            int apple,                          // リンゴ
            int orange,                         // オレンジ
            int pear,                           // ナシ
            int peach,                          // モモ
            int cherry,                         // さくらんぼ
            int coconut,                        // ヤシのみ
            int horseMackerel,                  // アジ
            int anchovy,                        // アンチョビ
            int squid,                          // イカ
            int barredKnifejaw,                 // イシダイ
            int blueMarlin,                     // カジキ
            int dab,                            // カレイ
            int salmon,                         // サケ
            int seaBass,                        // スズキ
            int redSnapper,                     // タイ
            int oliveFlounder,                  // ヒラメ
            int manilaClam,                     // アサリ
            int sweetShrimp,                    // アマエビ
            int tigerPrawn,                     // クルマエビ
            int scallop,                        // ホタテ
            int skinnyMushroom,                 // ほそいキノコ
            int roundMushroom,                  // まるいキノコ
            int flatMushroom,                   // ひらたいキノコ
            int rareMushroom,                   // めずらしいキノコ
            int bambooShoot,                    // たけのこ
            int weeds)                          // ざっそう
        {
            Name = name;
            Price = price;
            Flour = flour;
            WholeWheatFlour = wholeWheatFlour;
            Sugar = sugar;
            BrownSugar = brownSugar;
            TomatoPuree = tomatoPuree;
            Potato = potato;
            Carrot = carrot;
            Tomato = tomato;
            Pumpkin = pumpkin;
            Apple = apple;
            Orange = orange;
            Pear = pear;
            Peach = peach;
            Cherry = cherry;
            Coconut = coconut;

            HorseMackerel = horseMackerel;
            Anchovy = anchovy;
            Squid = squid;
            BarredKnifejaw = barredKnifejaw;
            BlueMarlin = blueMarlin;
            Dab = dab;
            Salmon = salmon;
            SeaBass = seaBass;
            RedSnapper = redSnapper;
            OliveFlounder = oliveFlounder;
            ManilaClam = manilaClam;
            SweetShrimp = sweetShrimp;
            TigerPrawn = tigerPrawn;
            Scallop = scallop;

            SkinnyMushroom = skinnyMushroom;
            RoundMushroom = roundMushroom;
            FlatMushroom = flatMushroom;
            RareMushroom = rareMushroom;
            BambooShoot = bambooShoot;

            Weeds = weeds;
        }

        internal int GetCount(IngredientEnum ingredient)
        {
            return ingredient switch
            {
                IngredientEnum.Flour => Flour,
                IngredientEnum.WholeWheatFlour => WholeWheatFlour,
                IngredientEnum.Sugar => Sugar,
                IngredientEnum.BrownSugar => BrownSugar,
                IngredientEnum.TomatoPuree => TomatoPuree,
                IngredientEnum.Potato => Potato,
                IngredientEnum.Carrot => Carrot,
                IngredientEnum.Tomato => Tomato,
                IngredientEnum.Pumpkin => Pumpkin,
                IngredientEnum.Apple => Apple,
                IngredientEnum.Orange => Orange,
                IngredientEnum.Pear => Pear,
                IngredientEnum.Peach => Peach,
                IngredientEnum.Cherry => Cherry,
                IngredientEnum.Coconut => Coconut,
                IngredientEnum.HorseMackerel => HorseMackerel,
                IngredientEnum.Anchovy => Anchovy,
                IngredientEnum.Squid => Squid,
                IngredientEnum.BarredKnifejaw => BarredKnifejaw,
                IngredientEnum.BlueMarlin => BlueMarlin,
                IngredientEnum.Dab => Dab,
                IngredientEnum.Salmon => Salmon,
                IngredientEnum.SeaBass => SeaBass,
                IngredientEnum.RedSnapper => RedSnapper,
                IngredientEnum.OliveFlounder => OliveFlounder,
                IngredientEnum.ManilaClam => ManilaClam,
                IngredientEnum.SweetShrimp => SweetShrimp,
                IngredientEnum.TigerPrawn => TigerPrawn,
                IngredientEnum.Scallop => Scallop,
                IngredientEnum.SkinnyMushroom => SkinnyMushroom,
                IngredientEnum.RoundMushroom => RoundMushroom,
                IngredientEnum.FlatMushroom => FlatMushroom,
                IngredientEnum.RareMushroom => RareMushroom,
                IngredientEnum.BambooShoot => BambooShoot,
                IngredientEnum.Weeds => Weeds,
                _ => 0,
            };
        }
    }
}
