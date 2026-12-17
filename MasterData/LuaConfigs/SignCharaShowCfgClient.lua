local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 2,
  is_array = true,
  rows = {
    {
      Name = "1",
      ID = 1,
      LOC_Text = FLocText("SignCharaShowCfgClient", "1_LOC_Text", "<Pink_Regular_22>『然后，英雄踏上旅程』</>开启中"),
      CharaIcon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Illustration/Chara/Motor/T_Illustration_Chara_Motor_Mista.T_Illustration_Chara_Motor_Mista"),
      CharaName = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/Signature/T_Lobby_Image_Signature_Calendar_Mista.T_Lobby_Image_Signature_Calendar_Mista"),
      Background = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/CalendarBg/T_Dynamic_Lobby_Image_Bg_Calendar_Mista.T_Dynamic_Lobby_Image_Bg_Calendar_Mista"),
      Title = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/EventBg/T_Dynamic_Lobby_Image_Bg_Event_Mista.T_Dynamic_Lobby_Image_Bg_Event_Mista"),
      Round = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/CharaDecoration/T_Lobby_Image_Decoration_Mista.T_Lobby_Image_Decoration_Mista"),
      VerticallineColor = "FF3F15FF"
    },
    {
      Name = "2",
      ID = 2,
      LOC_Text = FLocText("SignCharaShowCfgClient", "2_LOC_Text", "<Pink_Regular_22>『天鹅之歌』</>开启中"),
      CharaIcon = FGameAssetID(""),
      CharaName = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/Signature/T_Lobby_Image_Signature_Calendar_Moliere.T_Lobby_Image_Signature_Calendar_Moliere"),
      Background = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/CalendarBg/T_Dynamic_Lobby_Image_Bg_Calendar_Moliere.T_Dynamic_Lobby_Image_Bg_Calendar_Moliere"),
      Title = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/EventBg/T_Dynamic_Lobby_Image_Bg_Event_Moliere.T_Dynamic_Lobby_Image_Bg_Event_Moliere"),
      Round = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/Lobby/Calendar/CharaDecoration/T_Lobby_Image_Decoration_Moliere.T_Lobby_Image_Decoration_Moliere"),
      VerticallineColor = "018D9FFF"
    }
  }
}
