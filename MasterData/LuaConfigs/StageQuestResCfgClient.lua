local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 7,
  is_array = true,
  rows = {
    {
      Name = "2010",
      ID = 2010,
      LOC_Name = FLocText("StageQuestResCfgClient", "2010_LOC_Name", "新手执照"),
      StageIncluded = {1},
      LicenseIcon = FGameAssetID(""),
      LOC_StageLockDesc = FLocText("StageQuestResCfgClient", "2010_LOC_StageLockDesc", ""),
      LOC_StageUnLockDesc = FLocText("StageQuestResCfgClient", "2010_LOC_StageUnLockDesc", "")
    },
    {
      Name = "2020",
      ID = 2020,
      LOC_Name = FLocText("StageQuestResCfgClient", "2020_LOC_Name", "见习执照"),
      StageIncluded = {
        1,
        2,
        3
      },
      LicenseIcon = FGameAssetID(""),
      LOC_StageLockDesc = FLocText("StageQuestResCfgClient", "2020_LOC_StageLockDesc", "完成所有<Pink_Regular_24>新手执照</>必修任务解锁"),
      LOC_StageUnLockDesc = FLocText("StageQuestResCfgClient", "2020_LOC_StageUnLockDesc", "已解锁\n见习执照")
    },
    {
      Name = "2030",
      ID = 2030,
      LOC_Name = FLocText("StageQuestResCfgClient", "2030_LOC_Name", "初级执照"),
      StageIncluded = {
        1,
        2,
        3,
        4,
        5
      },
      LicenseIcon = FGameAssetID(""),
      LOC_StageLockDesc = FLocText("StageQuestResCfgClient", "2030_LOC_StageLockDesc", "完成所有<Pink_Regular_24>见习执照</>必修任务解锁"),
      LOC_StageUnLockDesc = FLocText("StageQuestResCfgClient", "2030_LOC_StageUnLockDesc", "已解锁\n初级执照")
    },
    {
      Name = "2040",
      ID = 2040,
      LOC_Name = FLocText("StageQuestResCfgClient", "2040_LOC_Name", "中级执照"),
      StageIncluded = {
        1,
        2,
        3,
        4
      },
      LicenseIcon = FGameAssetID(""),
      LOC_StageLockDesc = FLocText("StageQuestResCfgClient", "2040_LOC_StageLockDesc", "完成所有<Pink_Regular_24>初级执照</>必修任务解锁"),
      LOC_StageUnLockDesc = FLocText("StageQuestResCfgClient", "2040_LOC_StageUnLockDesc", "已解锁\n中级执照")
    },
    {
      Name = "2050",
      ID = 2050,
      LOC_Name = FLocText("StageQuestResCfgClient", "2050_LOC_Name", "高级执照"),
      StageIncluded = {
        1,
        2,
        3,
        4,
        5
      },
      LicenseIcon = FGameAssetID(""),
      LOC_StageLockDesc = FLocText("StageQuestResCfgClient", "2050_LOC_StageLockDesc", "完成所有<Pink_Regular_24>中级执照</>必修任务解锁"),
      LOC_StageUnLockDesc = FLocText("StageQuestResCfgClient", "2050_LOC_StageUnLockDesc", "已解锁\n高级执照")
    },
    {
      Name = "2060",
      ID = 2060,
      LOC_Name = FLocText("StageQuestResCfgClient", "2060_LOC_Name", "专家执照"),
      StageIncluded = {
        1,
        2,
        3,
        4,
        5,
        6
      },
      LicenseIcon = FGameAssetID(""),
      LOC_StageLockDesc = FLocText("StageQuestResCfgClient", "2060_LOC_StageLockDesc", "完成所有<Pink_Regular_24>高级执照</>必修任务解锁"),
      LOC_StageUnLockDesc = FLocText("StageQuestResCfgClient", "2060_LOC_StageUnLockDesc", "已解锁\n专家执照")
    },
    {
      Name = "2070",
      ID = 2070,
      LOC_Name = FLocText("StageQuestResCfgClient", "2070_LOC_Name", "传奇执照"),
      StageIncluded = {
        1,
        2,
        3,
        4,
        7,
        8
      },
      LicenseIcon = FGameAssetID(""),
      LOC_StageLockDesc = FLocText("StageQuestResCfgClient", "2070_LOC_StageLockDesc", "完成所有<Pink_Regular_24>专家执照</>必修任务解锁"),
      LOC_StageUnLockDesc = FLocText("StageQuestResCfgClient", "2070_LOC_StageUnLockDesc", "已解锁\n传奇执照")
    }
  }
}
