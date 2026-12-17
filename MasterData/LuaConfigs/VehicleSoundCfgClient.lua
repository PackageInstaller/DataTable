local FGameAssetClass = UE.FGameAssetClass
local FLocText = UE.FLocText
return {
  count = 1,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Name = FLocText("VehicleSoundCfgClient", "1_LOC_Name", ""),
      VehicleBP = FGameAssetClass(""),
      VehicleBPDisplay = FGameAssetClass(""),
      Loading = "Play_SFX_Battle_Motorcycle_Prome_Engine_Start",
      ChangeWave = "Play_SFX_Battle_Motorcycle_Prome_Engine_Accelerate",
      Switch = "Play_SFX_Battle_Motorcycle_Prome_Engine_Rev",
      Landing = "Play_SFX_Battle_Motorcycle_Prome_Engine_Rev",
      Jump = "Play_SFX_Battle_Motorcycle_Prome_Passby_Fast",
      DrivingLoop = "Play_SFX_Battle_Motorcycle_Prome_Engine_Speed_4000rpm",
      FastDrivingLoop = "Play_SFX_Battle_Motorcycle_Prome_Engine_Speed_6000rpm",
      EndFastDriving = "Play_SFX_Battle_Motorcycle_Prome_Engine_Gearshift",
      Evade = "Play_SFX_Battle_Motorcycle_Prome_Drift_Fast",
      FullLevelFastDrivingLoop = "Play_SFX_Battle_Motorcycle_Prome_Engine_Speed_10000rpm"
    }
  }
}
