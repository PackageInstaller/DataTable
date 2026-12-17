local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 15,
  rows = {
    ["101102"] = {
      Name = "101102",
      CharID = "101",
      PlaceID = "102",
      FavorRank = 6,
      QuestionList = {
        10101,
        10102,
        10103,
        10104,
        10105,
        10106
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "101102_LOC_CoverText", "多亏了领航员，以后也要多多拜托你了。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Nana_Dating/tujian/T_IMG_EndGuide_Nana_02_2.T_IMG_EndGuide_Nana_02_2"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Nana_05.T_Dynamic_CharaFav_Nana_05"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "101102_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Nana_05.T_Dynamic_CharaFav_Nana_05"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "101102_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Nana_05.T_Dynamic_CharaFav_Nana_05"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "101102_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["107102"] = {
      Name = "107102",
      CharID = "107",
      PlaceID = "102",
      FavorRank = 1,
      QuestionList = {
        10701,
        10702,
        10703,
        10704,
        10705,
        10706
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "107102_LOC_CoverText", "如果领航员也有想要倾诉的时刻，我会随时在保健室等候光临的。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/IMG/T_Mini_IMG_107.T_Mini_IMG_107"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Hazuki_01.T_Dynamic_CharaFav_Hazuki_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "107102_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Hazuki_01.T_Dynamic_CharaFav_Hazuki_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "107102_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Hazuki_01.T_Dynamic_CharaFav_Hazuki_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "107102_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["120103"] = {
      Name = "120103",
      CharID = "120",
      PlaceID = "103",
      FavorRank = 1,
      QuestionList = {
        12001,
        12002,
        12003,
        12004,
        12005,
        12006
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "120103_LOC_CoverText", "——芽早承诺过，会为领航员带来最完美的约会。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/IMG/T_Mini_IMG_120.T_Mini_IMG_120"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Mehaya_01.T_Dynamic_CharaFav_Mehaya_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "120103_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Mehaya_01.T_Dynamic_CharaFav_Mehaya_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "120103_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Mehaya_01.T_Dynamic_CharaFav_Mehaya_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "120103_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["115104"] = {
      Name = "115104",
      CharID = "115",
      PlaceID = "104",
      FavorRank = 1,
      QuestionList = {
        11501,
        11502,
        11503,
        11504,
        11505,
        11506
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "115104_LOC_CoverText", "世罗真的很感谢有领航员在身边的……每一天。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/IMG/T_Mini_IMG_115.T_Mini_IMG_115"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Sera_01.T_Dynamic_CharaFav_Sera_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "115104_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Sera_01.T_Dynamic_CharaFav_Sera_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "115104_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Sera_01.T_Dynamic_CharaFav_Sera_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "115104_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["127100"] = {
      Name = "127100",
      CharID = "127",
      PlaceID = "100",
      FavorRank = 1,
      QuestionList = {
        12701,
        12702,
        12703,
        12704,
        12705,
        12706
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "127100_LOC_CoverText", "新做了一些手工……下回见面，送给领航员吧。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/IMG/T_Mini_IMG_127.T_Mini_IMG_127"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Metis_01.T_Dynamic_CharaFav_Metis_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "127100_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Metis_01.T_Dynamic_CharaFav_Metis_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "127100_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Metis_01.T_Dynamic_CharaFav_Metis_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "127100_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["110103"] = {
      Name = "110103",
      CharID = "110",
      PlaceID = "103",
      FavorRank = 1,
      QuestionList = {
        11001,
        11002,
        11003,
        11004,
        11005,
        11006
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "110103_LOC_CoverText", "与领航员在一块，就能体验到幸福这种心情。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Haru_01.T_Dynamic_CharaFav_Haru_01"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Haru_01.T_Dynamic_CharaFav_Haru_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "110103_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Haru_01.T_Dynamic_CharaFav_Haru_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "110103_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Haru_01.T_Dynamic_CharaFav_Haru_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "110103_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["124101"] = {
      Name = "124101",
      CharID = "124",
      PlaceID = "101",
      FavorRank = 1,
      QuestionList = {
        12401,
        12402,
        12403,
        12404,
        12405,
        12406
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "124101_LOC_CoverText", "来吧，让我们去征服特米纳尔所有的秘密。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/IMG/T_Mini_IMG_124.T_Mini_IMG_124"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Rico_01.T_Dynamic_CharaFav_Rico_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "124101_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Rico_01.T_Dynamic_CharaFav_Rico_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "124101_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Rico_01.T_Dynamic_CharaFav_Rico_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "124101_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["121101"] = {
      Name = "121101",
      CharID = "121",
      PlaceID = "101",
      FavorRank = 1,
      QuestionList = {
        12101,
        12102,
        12103,
        12104,
        12105,
        12106
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "121101_LOC_CoverText", "要是每天都能这么轻松地度过，那该有多好。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/IMG/T_Mini_IMG_121.T_Mini_IMG_121"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Giselle_01.T_Dynamic_CharaFav_Giselle_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "121101_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Giselle_01.T_Dynamic_CharaFav_Giselle_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "121101_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Giselle_01.T_Dynamic_CharaFav_Giselle_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "121101_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["125100"] = {
      Name = "125100",
      CharID = "125",
      PlaceID = "100",
      FavorRank = 1,
      QuestionList = {
        12501,
        12502,
        12503,
        12504,
        12505,
        12506
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "125100_LOC_CoverText", "这可是比上班要重要得多的事情。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/Textures/IMG/T_Mini_IMG_125.T_Mini_IMG_125"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Lucinia_01.T_Dynamic_CharaFav_Lucinia_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "125100_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Lucinia_01.T_Dynamic_CharaFav_Lucinia_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "125100_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Lucinia_01.T_Dynamic_CharaFav_Lucinia_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "125100_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["104100"] = {
      Name = "104100",
      CharID = "104",
      PlaceID = "100",
      FavorRank = 6,
      QuestionList = {
        10401,
        10402,
        10403,
        10404,
        10405,
        10406
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "104100_LOC_CoverText", "多亏了领航员，以后也要多多拜托你了。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Add_Dating/ADD_tujian/T_IMG_EndGuide_Add_00_2.T_IMG_EndGuide_Add_00_2"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Add_end01.T_Dynamic_CharaFav_Add_end01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "104100_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Add_end01.T_Dynamic_CharaFav_Add_end01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "104100_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Add_end01.T_Dynamic_CharaFav_Add_end01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "104100_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["105103"] = {
      Name = "105103",
      CharID = "105",
      PlaceID = "103",
      FavorRank = 6,
      QuestionList = {
        10501,
        10502,
        10503,
        10504,
        10505,
        10506
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "105103_LOC_CoverText", "多亏了领航员，以后也要多多拜托你了。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Prome/tujian/T_IMG_Date_Prome_tujian_03_42.T_IMG_Date_Prome_tujian_03_42"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Prome_end05.T_Dynamic_CharaFav_Prome_end05"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "105103_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Prome_end05.T_Dynamic_CharaFav_Prome_end05"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "105103_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Prome_end05.T_Dynamic_CharaFav_Prome_end05"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "105103_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["106100"] = {
      Name = "106100",
      CharID = "106",
      PlaceID = "100",
      FavorRank = 6,
      QuestionList = {
        10601,
        10602,
        10603,
        10604,
        10605,
        10606
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "106100_LOC_CoverText", "多亏了领航员，以后也要多多拜托你了。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Akiko_Dating/tujian/T_IMG_EndGuide_Akiko_00_2.T_IMG_EndGuide_Akiko_00_2"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Akiko_end01.T_Dynamic_CharaFav_Akiko_end01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "106100_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Akiko_end01.T_Dynamic_CharaFav_Akiko_end01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "106100_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Akiko_end01.T_Dynamic_CharaFav_Akiko_end01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "106100_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["109102"] = {
      Name = "109102",
      CharID = "109",
      PlaceID = "102",
      FavorRank = 6,
      QuestionList = {
        10901,
        10902,
        10903,
        10904,
        10905,
        10906
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "109102_LOC_CoverText", "多亏了领航员，以后也要多多拜托你了。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Mista_Dating/Mista_tujian/T_IMG_EndGuide_Mista_02_1.T_IMG_EndGuide_Mista_02_1"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Mista_Dating/Mista_tujian/T_Dynamic_CharaFav_Mista_01.T_Dynamic_CharaFav_Mista_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "109102_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Mista_Dating/Mista_tujian/T_Dynamic_CharaFav_Mista_01.T_Dynamic_CharaFav_Mista_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "109102_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Mista_Dating/Mista_tujian/T_Dynamic_CharaFav_Mista_01.T_Dynamic_CharaFav_Mista_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "109102_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["102102"] = {
      Name = "102102",
      CharID = "102",
      PlaceID = "102",
      FavorRank = 6,
      QuestionList = {
        10201,
        10202,
        10203,
        10204,
        10205,
        10206
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "102102_LOC_CoverText", "多亏了领航员，以后也要多多拜托你了。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Uc_Dating/tujian/T_IMG_EndGuide_UC_02_2.T_IMG_EndGuide_UC_02_2"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Uc_Dating/tujian/T_Dynamic_CharaFav_UC_02_02.T_Dynamic_CharaFav_UC_02_02"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "102102_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Uc_Dating/tujian/T_Dynamic_CharaFav_UC_02_02.T_Dynamic_CharaFav_UC_02_02"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "102102_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Uc_Dating/tujian/T_Dynamic_CharaFav_UC_02_02.T_Dynamic_CharaFav_UC_02_02"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "102102_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    },
    ["112100"] = {
      Name = "112100",
      CharID = "112",
      PlaceID = "100",
      FavorRank = 6,
      QuestionList = {
        11201,
        11202,
        11203,
        11204,
        11205,
        11206
      },
      LOC_CoverText = FLocText("DatingQuickCfgClient", "112100_LOC_CoverText", "多亏了领航员，以后也要多多拜托你了。"),
      QuestionPic = FGameAssetID("/Game/SMG/Art/Mini/DLG/Dating/Mauriat_Dating/Mauriat_tujian/T_IMG_EndGuide_Mauriat_00_1.T_IMG_EndGuide_Mauriat_00_1"),
      UnlockImg = FGameAssetID(""),
      DatingBonus = {
        {
          ScoreRange = {0, 699},
          ResultType = 2,
          BonusID = 2,
          DropID = 191042,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Mauriat_01.T_Dynamic_CharaFav_Mauriat_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "112100_DatingBonus_Index0_LOC_PhotoDes", "不愧是我！表现得应该还算不错？")
        },
        {
          ScoreRange = {700, 999},
          ResultType = 3,
          BonusID = 3,
          DropID = 191043,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Mauriat_01.T_Dynamic_CharaFav_Mauriat_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "112100_DatingBonus_Index1_LOC_PhotoDes", "心满意足的约会……下次，也一起吧！")
        },
        {
          ScoreRange = {1000, 3000},
          ResultType = 4,
          BonusID = 4,
          DropID = 191044,
          Pic = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/CharaFav/T_Dynamic_CharaFav_Mauriat_01.T_Dynamic_CharaFav_Mauriat_01"),
          LOC_PhotoDes = FLocText("DatingQuickCfgClient", "112100_DatingBonus_Index2_LOC_PhotoDes", "这会是属于我们两人的、独一无二的珍贵回忆……")
        }
      }
    }
  }
}
