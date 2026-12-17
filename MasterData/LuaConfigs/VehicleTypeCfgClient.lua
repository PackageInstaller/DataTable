local FGameAssetID = UE.FGameAssetID
local FLocText = UE.FLocText
return {
  count = 4,
  rows = {
    ["1"] = {
      Name = "1",
      Type = 1,
      LOC_Name = FLocText("VehicleTypeCfgClient", "1_LOC_Name", "冲击型"),
      LOC_Desc = FLocText("VehicleTypeCfgClient", "1_LOC_Desc", "【<Chara_Pink_Regular_20>冲击型</>】开启机车总攻技能后机车会以不同方式对敌方造成伤害"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MotorIcon/Motor_Speed/T_Dynamic_Motor_Speed_F.T_Dynamic_Motor_Speed_F")
    },
    ["2"] = {
      Name = "2",
      Type = 2,
      LOC_Name = FLocText("VehicleTypeCfgClient", "2_LOC_Name", "增幅型"),
      LOC_Desc = FLocText("VehicleTypeCfgClient", "2_LOC_Desc", "【<Chara_Pink_Regular_20>增幅型</>】开启机车总攻技能后机车会提供一定的增益效果"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MotorIcon/Motor_Speed/T_Dynamic_Motor_Speed_S.T_Dynamic_Motor_Speed_S")
    },
    ["3"] = {
      Name = "3",
      Type = 3,
      LOC_Name = FLocText("VehicleTypeCfgClient", "3_LOC_Name", "重装型"),
      LOC_Desc = FLocText("VehicleTypeCfgClient", "3_LOC_Desc", "【<Chara_Pink_Regular_20>重装型</>】开启机车总攻技能后机车会增强我方队员的生存能力"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MotorIcon/Motor_Speed/T_Dynamic_Motor_Speed_N.T_Dynamic_Motor_Speed_N")
    },
    ["4"] = {
      Name = "4",
      Type = 4,
      LOC_Name = FLocText("VehicleTypeCfgClient", "4_LOC_Name", "专业型"),
      LOC_Desc = FLocText("VehicleTypeCfgClient", "4_LOC_Desc", "【<Chara_Pink_Regular_20>专业型</>】开启机车总攻技能后机车会提供一些特殊的功能，协助战斗"),
      Icon = FGameAssetID("/Game/SMG/Art/UI/Texture/Dynamic/MotorIcon/Motor_Speed/T_Dynamic_Motor_Speed_SP.T_Dynamic_Motor_Speed_SP")
    }
  }
}
