local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 7,
  rows = {
    ["100"] = {
      Name = "100",
      PlaceID = 100,
      bTutorial = false,
      LOC_PlaceName = FLocText("DatingPlaceCfgClient", "100_LOC_PlaceName", "水族馆"),
      LOC_PlaceDesc = FLocText("DatingPlaceCfgClient", "100_LOC_PlaceDesc", "水族馆描述"),
      PlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_03.T_Dynamic_Dating_Location_03"),
      CameraPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Entrance/New/T_Dynamic_Dating_Entrance_New_03.T_Dynamic_Dating_Entrance_New_03"),
      BigPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_Big_03.T_Dynamic_Dating_Location_Big_03"),
      bSpecial = false,
      MusicAction = "Music_Date_Aquarium_Enter",
      MusicAction_Leave = "Music_Date_Aquarium_Leave",
      ChoosePlaceSound = "Play_AMB_System_Date_Aquarium",
      ChoosePlaceSound_Leave = "Play_AMB_System_Date_Exit",
      BestPlaceCharaID = {
        101,
        105,
        111
      }
    },
    ["101"] = {
      Name = "101",
      PlaceID = 101,
      bTutorial = false,
      LOC_PlaceName = FLocText("DatingPlaceCfgClient", "101_LOC_PlaceName", "商业广场"),
      LOC_PlaceDesc = FLocText("DatingPlaceCfgClient", "101_LOC_PlaceDesc", "商业广场描述"),
      PlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_04.T_Dynamic_Dating_Location_04"),
      CameraPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Entrance/New/T_Dynamic_Dating_Entrance_New_04.T_Dynamic_Dating_Entrance_New_04"),
      BigPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_Big_04.T_Dynamic_Dating_Location_Big_04"),
      bSpecial = false,
      MusicAction = "Music_Date_ShoppingPlaza_Enter",
      MusicAction_Leave = "Music_Date_ShoppingPlaza_Leave",
      ChoosePlaceSound = "Play_AMB_System_Date_Pedestrian",
      ChoosePlaceSound_Leave = "Play_AMB_System_Date_Exit",
      BestPlaceCharaID = {106, 112}
    },
    ["102"] = {
      Name = "102",
      PlaceID = 102,
      bTutorial = false,
      LOC_PlaceName = FLocText("DatingPlaceCfgClient", "102_LOC_PlaceName", "复古街"),
      LOC_PlaceDesc = FLocText("DatingPlaceCfgClient", "102_LOC_PlaceDesc", "复古街描述"),
      PlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_02.T_Dynamic_Dating_Location_02"),
      CameraPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Entrance/New/T_Dynamic_Dating_Entrance_New_02.T_Dynamic_Dating_Entrance_New_02"),
      BigPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_Big_02.T_Dynamic_Dating_Location_Big_02"),
      bSpecial = false,
      MusicAction = "Music_Date_RetroStreet_Enter",
      MusicAction_Leave = "Music_Date_RetroStreet_Leave",
      ChoosePlaceSound = "Play_AMB_System_Date_RetroDistrict",
      ChoosePlaceSound_Leave = "Play_AMB_System_Date_Exit",
      BestPlaceCharaID = {
        108,
        117,
        123
      }
    },
    ["103"] = {
      Name = "103",
      PlaceID = 103,
      bTutorial = false,
      LOC_PlaceName = FLocText("DatingPlaceCfgClient", "103_LOC_PlaceName", "游乐园"),
      LOC_PlaceDesc = FLocText("DatingPlaceCfgClient", "103_LOC_PlaceDesc", "游乐园描述"),
      PlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_01.T_Dynamic_Dating_Location_01"),
      CameraPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Entrance/New/T_Dynamic_Dating_Entrance_New_01.T_Dynamic_Dating_Entrance_New_01"),
      BigPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_Big_01.T_Dynamic_Dating_Location_Big_01"),
      bSpecial = false,
      MusicAction = "Music_Date_AmusemenPark_Enter",
      MusicAction_Leave = "Music_Date_AmusemenPark_Leave",
      ChoosePlaceSound = "Play_AMB_System_Date_Amusement",
      ChoosePlaceSound_Leave = "Play_AMB_System_Date_Exit",
      BestPlaceCharaID = {102, 104}
    },
    ["104"] = {
      Name = "104",
      PlaceID = 104,
      bTutorial = false,
      LOC_PlaceName = FLocText("DatingPlaceCfgClient", "104_LOC_PlaceName", "户外"),
      LOC_PlaceDesc = FLocText("DatingPlaceCfgClient", "104_LOC_PlaceDesc", "户外描述"),
      PlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_05.T_Dynamic_Dating_Location_05"),
      CameraPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Entrance/New/T_Dynamic_Dating_Entrance_New_05.T_Dynamic_Dating_Entrance_New_05"),
      BigPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_Big_05.T_Dynamic_Dating_Location_Big_05"),
      bSpecial = false,
      MusicAction = "Music_Date_Outdoor_Enter",
      MusicAction_Leave = "Music_Date_Outdoor_Leave",
      ChoosePlaceSound = "Play_AMB_System_Date_Outdoors",
      ChoosePlaceSound_Leave = "Play_AMB_System_Date_Exit",
      BestPlaceCharaID = {109}
    },
    ["105"] = {
      Name = "105",
      PlaceID = 105,
      bTutorial = false,
      LOC_PlaceName = FLocText("DatingPlaceCfgClient", "105_LOC_PlaceName", "游乐园·冬"),
      LOC_PlaceDesc = FLocText("DatingPlaceCfgClient", "105_LOC_PlaceDesc", "游乐园描述"),
      PlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_01.T_Dynamic_Dating_Location_01"),
      CameraPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Entrance/New/T_Dynamic_Dating_Entrance_New_01.T_Dynamic_Dating_Entrance_New_01"),
      BigPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_Big_01.T_Dynamic_Dating_Location_Big_01"),
      bSpecial = true,
      MusicAction = "Music_Date_AmusemenParkWinter_Enter",
      MusicAction_Leave = "Music_Date_AmusemenParkWinter_Leave",
      ChoosePlaceSound = "Play_AMB_System_Date_AmusementWinter",
      ChoosePlaceSound_Leave = "Play_AMB_System_Date_Exit",
      BestPlaceCharaID = {103}
    },
    ["106"] = {
      Name = "106",
      PlaceID = 106,
      bTutorial = true,
      LOC_PlaceName = FLocText("DatingPlaceCfgClient", "106_LOC_PlaceName", "灵泊巴士"),
      LOC_PlaceDesc = FLocText("DatingPlaceCfgClient", "106_LOC_PlaceDesc", "新手约会地点"),
      PlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_06.T_Dynamic_Dating_Location_06"),
      CameraPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Entrance/New/T_Dynamic_Dating_Entrance_New_06.T_Dynamic_Dating_Entrance_New_06"),
      BigPlaceImg = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Dating/Location/T_Dynamic_Dating_Location_Big_04.T_Dynamic_Dating_Location_Big_04"),
      bSpecial = false,
      MusicAction = "Music_Date_Aquarium_Enter",
      MusicAction_Leave = "Music_Date_Aquarium_Leave",
      ChoosePlaceSound = "Play_AMB_System_Date_Aquarium",
      ChoosePlaceSound_Leave = "Play_AMB_System_Date_Exit",
      BestPlaceCharaID = {}
    }
  }
}
