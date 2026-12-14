local System = require("System.System")
local readonly = System.readonly
local BattleAudio = readonly({
  [150866] = {
    ID = 150866,
    CnID = "战斗音频@随机规则_小怪",
    BaseSortID = 1,
    data_list = readonly({
      readonly({
        BaseSortID = 1,
        BattleType = "Common",
        BattleSubType = 17784,
        AudioList = {16189}
      })
    })
  },
  [150867] = {
    ID = 150867,
    CnID = "战斗音频@随机规则_精英",
    BaseSortID = 2,
    data_list = readonly({
      readonly({
        BaseSortID = 2,
        BattleType = "Elite",
        AudioList = {
          16203,
          16214,
          16138,
          16175,
          16017,
          16309
        }
      })
    })
  },
  [150865] = {
    ID = 150865,
    CnID = "战斗音频@随机规则_首领",
    BaseSortID = 3,
    data_list = readonly({
      readonly({
        BaseSortID = 3,
        BattleType = "Boss",
        BattleSubType = 14001,
        AudioList = {16214}
      }),
      readonly({
        BattleType = "Boss",
        BattleSubType = 13989,
        AudioList = {16070}
      }),
      readonly({
        BattleType = "Boss",
        BattleSubType = 14083,
        AudioList = {16102}
      }),
      readonly({
        BattleType = "Boss",
        AudioList = {16214}
      })
    })
  }
})
return BattleAudio
