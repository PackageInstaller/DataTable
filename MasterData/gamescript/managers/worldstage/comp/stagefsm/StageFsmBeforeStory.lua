local StageFsmBeforeStory, Super = System.NewClass("StageFsmBeforeStory", LinearFsmState)
local HIGH_DIFFICULT_TIPS_URL = {
  [CommonDefine.StageDiffType.High] = Urls.HighDifficultTips,
  [CommonDefine.StageDiffType.Madness] = Urls.MadnessDifficultTips
}

function StageFsmBeforeStory:ctor(...)
  Super.ctor(self, ...)
end

function StageFsmBeforeStory:GetStoryId()
  local storyId = self.entity:GetStartStoryId()
  if not self.entity:IsRecover() then
    return storyId
  end
  local recoverStoryId = AvgStoryManager.Instance:GetRecoverStoryId()
  if recoverStoryId and storyId == recoverStoryId then
    return storyId
  end
end

function StageFsmBeforeStory:Enter()
  UIAudioManager.Instance:SetMainSceneMusicState(false)
  UIManager.Instance:CloseByUrl(Urls.CopyStageDetailView)
  if not self.entity:IsStoryStage() then
    UIManager.Instance:CloseAllExcept()
  end
  self:EnterStory()
end

function StageFsmBeforeStory:ShowHighDifficultTips(url, callback)
  UIManager.Instance:Reopen(url, callback)
end

function StageFsmBeforeStory:EnterStory()
  local storyId = self:GetStoryId()
  if self.entity:IsStoryStage() then
    storyId = self.entity:GetStartStoryId()
  end
  
  local function startStoryFunc()
    if not storyId then
      self:SetFinish()
      return
    end
    AvgStoryManager.Instance:StartStoryById(storyId, nil, function()
      self:SetFinish()
    end, function()
      if self.entity:IsStoryStage() then
        if not self.entity:GetEndStoryId() and not MainCopyDataUtils.IsPlayChapterFinishPlay(self.entity.stageData.stageId) then
          TimerManager.Instance:CreateTimer(CommonDefine.AvgConst.EndFadeTime - 0.2, 0, nil, function()
            AudioManager.Instance:PostSoundEvent("CHAPTER_WIN_MUSIC")
          end)
        end
        ProtoManager.Instance:ReqServer("WorldRequest", "OnPlotEnd", function()
        end)
      end
    end)
  end
  
  local tipsUrl = HIGH_DIFFICULT_TIPS_URL[CopyDataUtils.GetStageDiffType(self.entity.stageData.stageId)]
  if tipsUrl and not self.entity:IsRecover() then
    self:ShowHighDifficultTips(tipsUrl, startStoryFunc)
  elseif storyId then
    startStoryFunc()
  else
    self:SetFinish()
  end
end

return StageFsmBeforeStory
