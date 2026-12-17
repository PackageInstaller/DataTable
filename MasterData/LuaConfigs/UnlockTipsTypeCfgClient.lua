local FLocText = UE.FLocText
return {
  count = 8,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "1_LOC_Title", ""),
      bIsChara = false,
      bPopAnywhere = false,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "1_LOC_SubTitle", ""),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "1_LOC_Desc", ""),
      JumpKey = "",
      JumpParamString = "",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "1_LOC_JumpBtn", "前往"),
      Order = 0
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "2_LOC_Title", "解锁新故事"),
      bIsChara = true,
      bPopAnywhere = false,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "2_LOC_SubTitle", "$CharaName·卡蕾多物语"),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "2_LOC_Desc", "属于她的专属故事"),
      JumpKey = "ToStorySelect",
      JumpParamString = "{PageIndex = 2, ShowChapterId = $ContentId}",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "2_LOC_JumpBtn", "前往"),
      Order = 30
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "3_LOC_Title", "解锁新陪伴"),
      bIsChara = true,
      bPopAnywhere = true,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "3_LOC_SubTitle", "$CharaName·时光"),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "3_LOC_Desc", "与她亲密互动的时光"),
      JumpKey = "ToLobbyAccompany",
      JumpParamString = "{CharaId = $CharaId}",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "3_LOC_JumpBtn", "前往"),
      Order = 50
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "4_LOC_Title", "解锁新陪伴"),
      bIsChara = true,
      bPopAnywhere = false,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "4_LOC_SubTitle", "$CharaName·耳语"),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "4_LOC_Desc", "沉浸式互动语音"),
      JumpKey = "ToLobbyASMR",
      JumpParamString = "{CharaId = $CharaId, SceneId = $ContentId}",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "4_LOC_JumpBtn", "前往"),
      Order = 60
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "5_LOC_Title", "解锁新约会"),
      bIsChara = true,
      bPopAnywhere = false,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "5_LOC_SubTitle", "$CharaName·$Name"),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "5_LOC_Desc", "全新的约会地点"),
      JumpKey = "ToDatingScene",
      JumpParamString = "{CharID = $CharaId}",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "5_LOC_JumpBtn", "前往"),
      Order = 10
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "6_LOC_Title", "解锁新功能"),
      bIsChara = true,
      bPopAnywhere = false,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "6_LOC_SubTitle", "$CharaName·约会快闪"),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "6_LOC_Desc", ""),
      JumpKey = "",
      JumpParamString = "",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "6_LOC_JumpBtn", ""),
      Order = 20
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "7_LOC_Title", "解锁新内容"),
      bIsChara = true,
      bPopAnywhere = false,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "7_LOC_SubTitle", "$CharaName·告白"),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "7_LOC_Desc", "向她告白的时刻"),
      JumpKey = "ToConfessionScene",
      JumpParamString = "{CharID = $CharaId}",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "7_LOC_JumpBtn", "前往"),
      Order = 40
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      LOC_Title = FLocText("UnlockTipsTypeCfgClient", "8_LOC_Title", "解锁新系统"),
      bIsChara = true,
      bPopAnywhere = false,
      LOC_SubTitle = FLocText("UnlockTipsTypeCfgClient", "8_LOC_SubTitle", "$CharaName·同行"),
      LOC_Desc = FLocText("UnlockTipsTypeCfgClient", "8_LOC_Desc", ""),
      JumpKey = "",
      JumpParamString = "",
      LOC_JumpBtn = FLocText("UnlockTipsTypeCfgClient", "8_LOC_JumpBtn", ""),
      Order = 45
    }
  }
}
