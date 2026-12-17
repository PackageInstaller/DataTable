return {
  count = 5,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      Level = 0,
      CharLevelLimit = 0,
      BaseLevelLimit = 0,
      BaseLevelLimits = {
        {CharLevelLimit = 0, MaxBaseLevel = 0}
      },
      Costs = {}
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      Level = 1,
      CharLevelLimit = 0,
      BaseLevelLimit = 0,
      BaseLevelLimits = {
        {CharLevelLimit = 0, MaxBaseLevel = 10}
      },
      Costs = {
        {ItemId = 1, Count = 0},
        {ItemId = 7101, Count = 5}
      }
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      Level = 2,
      CharLevelLimit = 40,
      BaseLevelLimit = 10,
      BaseLevelLimits = {
        {CharLevelLimit = 40, MaxBaseLevel = 20}
      },
      Costs = {
        {ItemId = 1, Count = 10000},
        {ItemId = 7101, Count = 20}
      }
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      Level = 3,
      CharLevelLimit = 50,
      BaseLevelLimit = 20,
      BaseLevelLimits = {
        {CharLevelLimit = 50, MaxBaseLevel = 30}
      },
      Costs = {
        {ItemId = 1, Count = 20000},
        {ItemId = 7101, Count = 40}
      }
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      Level = 4,
      CharLevelLimit = 60,
      BaseLevelLimit = 30,
      BaseLevelLimits = {
        {CharLevelLimit = 60, MaxBaseLevel = 40},
        {CharLevelLimit = 70, MaxBaseLevel = 50},
        {CharLevelLimit = 80, MaxBaseLevel = 60}
      },
      Costs = {
        {ItemId = 1, Count = 50000},
        {ItemId = 7101, Count = 100}
      }
    }
  }
}
