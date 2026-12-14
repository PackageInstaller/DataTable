local RedDotPvpCareerLevelWork, Super = System.NewPoolClass("RedDotPvpCareerLevelWork", RedDotSingleFlow)

function RedDotPvpCareerLevelWork:ctor(args)
  Super.ctor(self, "PVP生涯等级奖励检查节点")
  self.args = args or {}
end

function RedDotPvpCareerLevelWork:Execute()
  if RedPointDataUtils.IsShowCareerLevelReward(self.args.careerLevelType) then
    return RedDotDefine.RedDotType.Red
  end
  return false
end

return RedDotPvpCareerLevelWork
