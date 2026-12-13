using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtsuMoriFatCook.Ingredient
{
    internal enum IngredientEnum
    {
        // 基本素材
        Flour = 0,                      // こむぎこ
        WholeWheatFlour = 1,            // ぜんりゅうふん
        Sugar = 2,                      // さとう
        BrownSugar = 3,                 // こくとう
        TomatoPuree = 4,                // トマトピューレ
        Potato = 5,                     // じゃがいも
        Carrot = 6,                     // にんじん
        Tomato = 7,                     // トマト
        Pumpkin = 8,                    // かぼちゃ
        Apple = 9,                      // リンゴ
        Orange = 10,                    // オレンジ
        Pear = 11,                      // ナシ
        Peach = 12,                     // モモ
        Cherry = 13,                    // さくらんぼ
        Coconut = 14,                   // ヤシのみ
        // 魚介
        HorseMackerel = 15,             // アジ
        Anchovy = 16,                   // アンチョビ
        Squid = 17,                     // イカ
        BarredKnifejaw = 18,            // イシダイ
        BlueMarlin = 19,                // カジキ
        Dab = 20,                       // カレイ
        Salmon = 21,                    // サケ
        SeaBass = 22,                   // スズキ
        RedSnapper = 23,                // タイ
        OliveFlounder = 24,             // ヒラメ
        ManilaClam = 25,                // アサリ
        SweetShrimp = 26,               // アマエビ
        TigerPrawn = 27,                // クルマエビ
        Scallop = 28,                   // ホタテ
        // キノコ・タケノコ
        SkinnyMushroom = 29,            // ほそいキノコ
        RoundMushroom = 30,             // まるいキノコ
        FlatMushroom = 31,              // ひらたいキノコ
        RareMushroom = 32,              // めずらしいキノコ
        BambooShoot = 33,               // たけのこ
        // その他
        Weeds = 34                      // ざっそう
    }
}
