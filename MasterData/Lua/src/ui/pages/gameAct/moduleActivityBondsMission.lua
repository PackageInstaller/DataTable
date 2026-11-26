local this = class("moduleActivityBondsMission", G_UIModuleBase)
local _GameEventTpl = L_GameTpl:getGameEventsTpl()
local _TaskTpl = L_GameTpl:getTaskTpl()

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {}
end

function this.bind()
  return {
    textDate = "",
    textTitle = "",
    textDesc = "",
    bg_img = "",
    title_img = "",
    showView = true,
    showComplete = false,
    showLock = false,
    moduleLockCondition = {
      moduleName = "pages/gameAct/cellLockCondition"
    },
    listReward = {
      moduleName = "modulePages/cellIconBag"
    }
  }
end

function this.methods()
  return {
    OnClick_Go = function(self)
      if not self.isUnlock or self.commonJump == nil then
        return
      end
      L_JumpMgr:jumpTo(self.commonJump)
    end,
    onClick_help = function(self)
      if math.isEmpty(self.helpGroupId) then
        return
      end
      L_UI:open("PageCommonIntroductionNew", {
        groupId = self.helpGroupId
      })
    end
  }
end

function this:setActId(id)
  self.actId = id
  self:init()
end

function this:closeFx()
end

function this:init()
  self.tpl = _GameEventTpl:getTplById(self.actId)
  local gameEventCompanionTpl = L_GameTpl:getGameEventsCompanionTpl()
  local companionTpl = gameEventCompanionTpl:getTplById(self.actId)
  local taskId = companionTpl and gameEventCompanionTpl:getTaskId(companionTpl)
  local taskTpl = _TaskTpl:getTplById(taskId)
  if taskTpl then
    self.bind.textTitle = _TaskTpl:getName(taskTpl)
    self.bind.textDesc = _TaskTpl:getDesc(taskTpl)
  else
    self.bind.textTitle = ""
    self.bind.textDesc = ""
  end
  if companionTpl then
    self.bind.bg_img = gameEventCompanionTpl:getBgImg(companionTpl)
    self.bind.title_img = gameEventCompanionTpl:getTitleImg(companionTpl)
  else
    self.bind.bg_img = ""
    self.bind.title_img = ""
  end
  local rewards = _GameEventTpl:getRewardShow(self.tpl)
  self.helpGroupId = _GameEventTpl:getHelp(self.tpl)
  self.commonJump = _GameEventTpl:getCommonJump(self.tpl)
  local rewards = _GameEventTpl:getRewardShow(self.tpl)
  local rewardsData = L_DataUtil.parseRewardConfig(rewards)
  self.bind.listReward:clear()
  self.bind.listReward:insert_array(rewardsData)
  local conditions = _GameEventTpl:getCondition(self.tpl)
  self.isUnlock = L_ConditionManager:singleIsComplete(conditions[1])
  self.bind.showLock = not self.isUnlock
  if not self.isUnlock then
    self.modules.moduleLockCondition:updateView({
      _GameEventTpl:getLockJump(self.tpl)[1]
    }, L_Lang:get(_GameEventTpl:getLockText(self.tpl)[1]))
  end
  local isFinish = AzurWorld.TaskMgr:IsFinishTask(taskId)
  self.bind.showView = self.isUnlock and not isFinish
  self.bind.showComplete = isFinish
  self.endTime = C_CommonTimerMgr.GetEndTime(_GameEventTpl:getTimeLimit(self.tpl))
  self.bind.textDate = L_TimeUtil.getLeftTimeFormatString(self.endTime)
  local EndTime = self.endTime - L_TimeUtil.getServerTime()
  if EndTime <= 0 then
    self.timer = L_GameTimer.repeated(1, self.repeatShowTime, self)
  else
    self:disposeTimer()
  end
end

function this:repeatShowTime()
  local isChange, str = L_TimeUtil.tryGetLeftTimeFormatString(self.endTime, 1)
  if isChange then
    self.bind.textDate = str
  end
end

function this:initRedPoint()
end

function this:preOpen(options)
  self.timer = nil
  self.helpGroupId = 1
  self.isUnlock = false
end

function this:open()
  if L_DeviceTpl:getIsMobile() then
    return
  end
  local width, height = C_Screen.width, C_Screen.height
  local ratio = 0 < height and width / height or 0
  if 2.3333333333333335 <= ratio then
    local scaleTransform = self.gameObject.transform:Find("bg/root/Bg/m_scale")
    local bgOffset = self.gameObject.transform:Find("bg/root/Bg/m_scale/m_bgOffset")
    local offset = self.gameObject.transform:Find("board/content/m_offset")
    if scaleTransform and bgOffset and offset then
      local scale = scaleTransform.localScale
      bgOffset = bgOffset:GetComponent(typeof(C_RectTransform))
      offset = offset:GetComponent(typeof(C_RectTransform))
      scaleTransform.localScale = C_Vector3(scale.x * 1.2, scale.y * 1.2, scale.z * 1.2)
      bgOffset.offsetMin = C_Vector2(-1079, bgOffset.offsetMin.y)
      bgOffset.offsetMax = C_Vector2(-1079, bgOffset.offsetMax.y)
      offset.offsetMin = C_Vector2(-823, offset.offsetMin.y)
      offset.offsetMax = C_Vector2(-823, offset.offsetMax.y)
    end
  end
end

function this:show()
  if self.actId ~= nil then
    self.bindComponents.rewardList.horizontalNormalizedPosition = 0
  end
end

function this:close()
  self:disposeTimer()
end

function this:disposeTimer()
  if self.timer ~= nil then
    self.timer:stop()
    Timer.remove(self.timer)
    self.timer = nil
  end
end

return this
