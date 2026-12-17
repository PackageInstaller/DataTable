local FGameAssetClass = UE.FGameAssetClass
return {
  count = 73,
  rows = {
    ["101"] = {
      Name = "101",
      ID = 101,
      Desc = "游戏开始",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGLevelEventCondition"),
      TypeParam = [[
{
    "Name":"LevelEvent.BattleStart"
}]]
    },
    ["102"] = {
      Name = "102",
      ID = 102,
      Desc = "wave结束",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGLevelEventCondition"),
      TypeParam = [[
 {
    "Name":"LevelEvent.EnemyClear"
}]]
    },
    ["103"] = {
      Name = "103",
      ID = 103,
      Desc = "总攻开始",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGLevelStateCondition"),
      TypeParam = [[
 {
    "Name":"State.Level.GeneralAttack"
}]]
    },
    ["1010101"] = {
      Name = "1010101",
      ID = 1010101,
      Desc = "娜娜处于主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"Team.Player.Main",
    "CheckType":2
}]]
    },
    ["1010102"] = {
      Name = "1010102",
      ID = 1010102,
      Desc = "娜娜进入主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"Team.Player.Main",
    "CheckType":0
}]]
    },
    ["1010103"] = {
      Name = "1010103",
      ID = 1010103,
      Desc = "娜娜进入瞄准",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"State.PreFire",
    "CheckType":0
}]]
    },
    ["1010104"] = {
      Name = "1010104",
      ID = 1010104,
      Desc = "娜娜进入普通换弹",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"State.Reload",
    "CheckType":0
}]]
    },
    ["1010105"] = {
      Name = "1010105",
      ID = 1010105,
      Desc = "娜娜进入击杀换弹（没做）",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"State.Reload.TargetDeath",
    "CheckType":0
}]]
    },
    ["1010106"] = {
      Name = "1010106",
      ID = 1010106,
      Desc = "娜娜低血量",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.4
}]]
    },
    ["1010107"] = {
      Name = "1010107",
      ID = 1010107,
      Desc = "娜娜低血量恢复",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"HP",
    "CheckType":0,
    "Percent":0.7
}]]
    },
    ["1010108"] = {
      Name = "1010108",
      ID = 1010108,
      Desc = "娜娜死亡",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"State.Death",
    "CheckType":0
}]]
    },
    ["1010109"] = {
      Name = "1010109",
      ID = 1010109,
      Desc = "娜娜特殊攻击",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"State.SpecialAttack",
    "CheckType":0
}]]
    },
    ["1010110"] = {
      Name = "1010110",
      ID = 1010110,
      Desc = "娜娜濒死",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":101,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.15
}]]
    },
    ["1020101"] = {
      Name = "1020101",
      ID = 1020101,
      Desc = "游希处于主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"Team.Player.Main",
    "CheckType":2
}]]
    },
    ["1020102"] = {
      Name = "1020102",
      ID = 1020102,
      Desc = "游希进入主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"Team.Player.Main",
    "CheckType":0
}]]
    },
    ["1020103"] = {
      Name = "1020103",
      ID = 1020103,
      Desc = "游希进入瞄准",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"State.PreFire",
    "CheckType":0
}]]
    },
    ["1020104"] = {
      Name = "1020104",
      ID = 1020104,
      Desc = "游希进入普通换弹",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"State.Reload",
    "CheckType":0
}]]
    },
    ["1020105"] = {
      Name = "1020105",
      ID = 1020105,
      Desc = "游希进入击杀换弹（没做）",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"State.Reload.TargetDeath",
    "CheckType":0
}]]
    },
    ["1020106"] = {
      Name = "1020106",
      ID = 1020106,
      Desc = "游希低血量",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.4
}]]
    },
    ["1020107"] = {
      Name = "1020107",
      ID = 1020107,
      Desc = "游希低血量恢复",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"HP",
    "CheckType":0,
    "Percent":0.6
}]]
    },
    ["1020108"] = {
      Name = "1020108",
      ID = 1020108,
      Desc = "游希死亡",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"State.Death",
    "CheckType":0
}]]
    },
    ["1020109"] = {
      Name = "1020109",
      ID = 1020109,
      Desc = "游希特殊攻击",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"State.SpecialAttack",
    "CheckType":0
}]]
    },
    ["1020110"] = {
      Name = "1020110",
      ID = 1020110,
      Desc = "游希濒死",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":102,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.15
}]]
    },
    ["1040101"] = {
      Name = "1040101",
      ID = 1040101,
      Desc = "艾冻冻处于主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"Team.Player.Main",
    "CheckType":2
}]]
    },
    ["1040102"] = {
      Name = "1040102",
      ID = 1040102,
      Desc = "艾冻冻进入主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"Team.Player.Main",
    "CheckType":0
}]]
    },
    ["1040103"] = {
      Name = "1040103",
      ID = 1040103,
      Desc = "艾冻冻进入瞄准",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"State.PreFire",
    "CheckType":0
}]]
    },
    ["1040104"] = {
      Name = "1040104",
      ID = 1040104,
      Desc = "艾冻冻进入普通换弹",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"State.Reload",
    "CheckType":0
}]]
    },
    ["1040105"] = {
      Name = "1040105",
      ID = 1040105,
      Desc = "艾冻冻进入击杀换弹（没做）",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"State.Reload.TargetDeath",
    "CheckType":0
}]]
    },
    ["1040106"] = {
      Name = "1040106",
      ID = 1040106,
      Desc = "艾冻冻低血量",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.4
}]]
    },
    ["1040107"] = {
      Name = "1040107",
      ID = 1040107,
      Desc = "艾冻冻低血量恢复",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"HP",
    "CheckType":0,
    "Percent":0.6
}]]
    },
    ["1040108"] = {
      Name = "1040108",
      ID = 1040108,
      Desc = "艾冻冻死亡",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"State.Death",
    "CheckType":0
}]]
    },
    ["1040109"] = {
      Name = "1040109",
      ID = 1040109,
      Desc = "艾冻冻特殊攻击",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"State.SpecialAttack",
    "CheckType":0
}]]
    },
    ["1040110"] = {
      Name = "1040110",
      ID = 1040110,
      Desc = "艾冻冻濒死",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":104,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.15
}]]
    },
    ["1150101"] = {
      Name = "1150101",
      ID = 1150101,
      Desc = "世罗处于主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"Team.Player.Main",
    "CheckType":2
}]]
    },
    ["1150102"] = {
      Name = "1150102",
      ID = 1150102,
      Desc = "世罗进入主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"Team.Player.Main",
    "CheckType":0
}]]
    },
    ["1150103"] = {
      Name = "1150103",
      ID = 1150103,
      Desc = "世罗进入瞄准",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"State.PreFire",
    "CheckType":0
}]]
    },
    ["1150104"] = {
      Name = "1150104",
      ID = 1150104,
      Desc = "世罗进入普通换弹",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"State.Reload",
    "CheckType":0
}]]
    },
    ["1150105"] = {
      Name = "1150105",
      ID = 1150105,
      Desc = "世罗进入击杀换弹（没做）",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"State.Reload.TargetDeath",
    "CheckType":0
}]]
    },
    ["1150106"] = {
      Name = "1150106",
      ID = 1150106,
      Desc = "世罗低血量",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.4
}]]
    },
    ["1150107"] = {
      Name = "1150107",
      ID = 1150107,
      Desc = "世罗低血量恢复",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"HP",
    "CheckType":0,
    "Percent":0.6
}]]
    },
    ["1150108"] = {
      Name = "1150108",
      ID = 1150108,
      Desc = "世罗死亡",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"State.Death",
    "CheckType":0
}]]
    },
    ["1150109"] = {
      Name = "1150109",
      ID = 1150109,
      Desc = "世罗特殊攻击",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"State.SpecialAttack",
    "CheckType":0
}]]
    },
    ["1150110"] = {
      Name = "1150110",
      ID = 1150110,
      Desc = "世罗濒死",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":115,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.15
}]]
    },
    ["1030101"] = {
      Name = "1030101",
      ID = 1030101,
      Desc = "佐拉处于主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"Team.Player.Main",
    "CheckType":2
}]]
    },
    ["1030102"] = {
      Name = "1030102",
      ID = 1030102,
      Desc = "佐拉进入主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"Team.Player.Main",
    "CheckType":0
}]]
    },
    ["1030103"] = {
      Name = "1030103",
      ID = 1030103,
      Desc = "佐拉进入瞄准",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"State.PreFire",
    "CheckType":0
}]]
    },
    ["1030104"] = {
      Name = "1030104",
      ID = 1030104,
      Desc = "佐拉进入普通换弹",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"State.Reload",
    "CheckType":0
}]]
    },
    ["1030105"] = {
      Name = "1030105",
      ID = 1030105,
      Desc = "佐拉进入击杀换弹（没做）",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"State.Reload.TargetDeath",
    "CheckType":0
}]]
    },
    ["1030106"] = {
      Name = "1030106",
      ID = 1030106,
      Desc = "佐拉低血量",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.4
}]]
    },
    ["1030107"] = {
      Name = "1030107",
      ID = 1030107,
      Desc = "佐拉低血量恢复",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"HP",
    "CheckType":0,
    "Percent":0.6
}]]
    },
    ["1030108"] = {
      Name = "1030108",
      ID = 1030108,
      Desc = "佐拉死亡",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"State.Death",
    "CheckType":0
}]]
    },
    ["1030109"] = {
      Name = "1030109",
      ID = 1030109,
      Desc = "佐拉特殊攻击",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"State.SpecialAttack",
    "CheckType":0
}]]
    },
    ["1030110"] = {
      Name = "1030110",
      ID = 1030110,
      Desc = "佐拉濒死",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":103,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.15
}]]
    },
    ["1060101"] = {
      Name = "1060101",
      ID = 1060101,
      Desc = "亚纪子处于主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"Team.Player.Main",
    "CheckType":2
}]]
    },
    ["1060102"] = {
      Name = "1060102",
      ID = 1060102,
      Desc = "亚纪子进入主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"Team.Player.Main",
    "CheckType":0
}]]
    },
    ["1060103"] = {
      Name = "1060103",
      ID = 1060103,
      Desc = "亚纪子进入瞄准",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"State.PreFire",
    "CheckType":0
}]]
    },
    ["1060104"] = {
      Name = "1060104",
      ID = 1060104,
      Desc = "亚纪子进入普通换弹",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"State.Reload",
    "CheckType":0
}]]
    },
    ["1060105"] = {
      Name = "1060105",
      ID = 1060105,
      Desc = "亚纪子进入击杀换弹（没做）",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"State.Reload.TargetDeath",
    "CheckType":0
}]]
    },
    ["1060106"] = {
      Name = "1060106",
      ID = 1060106,
      Desc = "亚纪子低血量",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.4
}]]
    },
    ["1060107"] = {
      Name = "1060107",
      ID = 1060107,
      Desc = "亚纪子低血量恢复",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"HP",
    "CheckType":0,
    "Percent":0.6
}]]
    },
    ["1060108"] = {
      Name = "1060108",
      ID = 1060108,
      Desc = "亚纪子死亡",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"State.Death",
    "CheckType":0
}]]
    },
    ["1060109"] = {
      Name = "1060109",
      ID = 1060109,
      Desc = "亚纪子特殊攻击",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"State.SpecialAttack",
    "CheckType":0
}]]
    },
    ["1060110"] = {
      Name = "1060110",
      ID = 1060110,
      Desc = "亚纪子濒死",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":106,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.15
}]]
    },
    ["1070101"] = {
      Name = "1070101",
      ID = 1070101,
      Desc = "叶月处于主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"Team.Player.Main",
    "CheckType":2
}]]
    },
    ["1070102"] = {
      Name = "1070102",
      ID = 1070102,
      Desc = "叶月进入主控",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"Team.Player.Main",
    "CheckType":0
}]]
    },
    ["1070103"] = {
      Name = "1070103",
      ID = 1070103,
      Desc = "叶月进入瞄准",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"State.PreFire",
    "CheckType":0
}]]
    },
    ["1070104"] = {
      Name = "1070104",
      ID = 1070104,
      Desc = "叶月进入普通换弹",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"State.Reload",
    "CheckType":0
}]]
    },
    ["1070105"] = {
      Name = "1070105",
      ID = 1070105,
      Desc = "叶月进入击杀换弹（没做）",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"State.Reload.TargetDeath",
    "CheckType":0
}]]
    },
    ["1070106"] = {
      Name = "1070106",
      ID = 1070106,
      Desc = "叶月低血量",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.4
}]]
    },
    ["1070107"] = {
      Name = "1070107",
      ID = 1070107,
      Desc = "叶月低血量恢复",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"HP",
    "CheckType":0,
    "Percent":0.6
}]]
    },
    ["1070108"] = {
      Name = "1070108",
      ID = 1070108,
      Desc = "叶月死亡",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"State.Death",
    "CheckType":0
}]]
    },
    ["1070109"] = {
      Name = "1070109",
      ID = 1070109,
      Desc = "叶月特殊攻击",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerStateCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"State.SpecialAttack",
    "CheckType":0
}]]
    },
    ["1070110"] = {
      Name = "1070110",
      ID = 1070110,
      Desc = "叶月濒死",
      FunctionBP = FGameAssetClass("/Script/SMG.SMGPlayerAttributePercentCondition"),
      TypeParam = [[
{
    "PlayerID":107,
    "Name":"HP",
    "CheckType":1,
    "Percent":0.15
}]]
    }
  }
}
