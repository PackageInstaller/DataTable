local RedDotStageNewTreeWork, Super = System.NewPoolClass("RedDotStageNewTreeWork", RedDotSingleFlow)

function RedDotStageNewTreeWork:ctor(args)
  Super.ctor(self, "新关卡")
  self.stageTid = args.stageTid
end

local function IsMainCopyDifficultyFeatureUnlocked(stageTid)
  local stageCfg = DT.Stage[stageTid]
  local difficulty = stageCfg and CopyDataUtils.GetMainCopyDifficultyByGroupId(stageCfg.BelongGroup)
  if nil == difficulty then
    return true
  end
  return CopyMainModel.Instance:CheckMainChapterDifficultyModeUnlocked(difficulty)
end

function RedDotStageNewTreeWork:Execute()
  if not CopyDataUtils.CheckStageIsUnlocked(self.stageTid) then
    return false
  end
  if not IsMainCopyDifficultyFeatureUnlocked(self.stageTid) then
    return false
  end
  return self:GetServerRedStatus(RedPointDataUtils.RedType.NewStageUnlock, {
    self.stageTid
  })
end

return RedDotStageNewTreeWork
