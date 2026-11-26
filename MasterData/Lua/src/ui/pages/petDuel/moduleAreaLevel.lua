local module = class("moduleAreaLevel", G_UIModuleBase)
local _areaLeveTpl = L_GameTpl:getKiboDuelAreaLevelTpl()
local _areaTypeTpl = L_GameTpl:getKiboDuelAreaTypeTpl()
local _ExpTextTweenSpeed = 20
local _ExpTextTweenMaxTime = 3
local _ExpTextTweenMinTime = 1

function module:ctor(...)
  module.super.ctor(self, ...)
  self.data = {areaType = nil}
end

function module.bind()
  return {
    imgLevelIcon = "",
    txtAreaName = "",
    sliderExp = 0,
    txtExp = "",
    imgTargetLock = false
  }
end

function module.methods()
  return {}
end

function module:initModule(data)
  self.data.areaType = data.areaType
  self._lastLv = data.lastLv
  self._lastExp = data.lastExp
  self._curLv = data.curLv
  self._curExp = data.curExp
  self:refresh()
end

function module:refresh()
  local areaType = self.data.areaType
  if not areaType then
    return
  end
  local areaInfo = L_PetDuelStore:getAreaInfo(areaType)
  local level = self._curLv or areaInfo:getlvl()
  self.maxLevel = _areaLeveTpl:getMaxLevel(areaType)
  local areaTypeTpl = _areaTypeTpl:getTplById(areaType)
  local areaName = _areaTypeTpl:getName(areaTypeTpl)
  self._areaName = L_Lang:get(areaName)
  self.bind.imgLevelIcon = _areaTypeTpl:getUIIcon(areaTypeTpl)
  local lastLv = self._lastLv or areaInfo:getLastlvl()
  local tpl = _areaLeveTpl:getTpl(areaType, lastLv)
  local taskId = _areaLeveTpl:getTaskId(tpl)
  local isLimitTask = false
  if taskId and taskId ~= 0 then
    isLimitTask = not AzurWorld.TaskMgr:IsFinishTask(taskId)
    self.bind.imgTargetLock = isLimitTask
  else
    self.bind.imgTargetLock = false
  end
  if lastLv >= self.maxLevel then
    self:showMaxLevel()
    self:refreshAreaLevelName(self.maxLevel)
  else
    local lastExp = self._lastExp or areaInfo:getlastExp()
    local exp = self._curExp or areaInfo:getExp()
    local addExp = areaInfo:getExpDelta()
    self:refreshAreaLevelName(lastLv)
    local totalDuration = math.clamp(addExp / _ExpTextTweenSpeed, _ExpTextTweenMinTime, _ExpTextTweenMaxTime)
    self._animSpeed = 0 < addExp and addExp / totalDuration or _ExpTextTweenSpeed
    self:handerExpAnim(lastLv, level, lastExp, exp, addExp, function()
      if level >= self.maxLevel then
        self:showMaxLevel()
      end
      self:refreshAreaLevelName(level)
    end)
    self:newOrResetTimer("onTimerShowAreaLevelUp", function()
      C_KiBoDuelLuaWrapper.ToNextAreaLevelUp()
    end, 2.5)
  end
end

function module:showMaxLevel()
  self.bind.sliderExp = 1
  self.bind.txtExp = "MAX"
end

function module:setExpDisplay(expValue, maxExp, addExp)
  self.bind.sliderExp = 0 < maxExp and math.clamp(expValue / maxExp, 0, 1) or 1
  self.bind.txtExp = string.format("%d/%d<color=#96F9FF>(+%d)</color>", math.floor(expValue), maxExp, addExp)
end

function module:refreshAreaLevelName(level)
  self.bind.txtAreaName = table.concat({
    self._areaName,
    L_Const.Number2Roma[level]
  })
end

function module:handerExpAnim(fromLv, toLv, txtFromExp, txtToExp, addExp, complete)
  if toLv == fromLv then
    local maxExp = _areaLeveTpl:getMaxExp(self.data.areaType, fromLv)
    self:playExpDotween(txtFromExp, txtToExp, maxExp, addExp, complete)
  elseif fromLv < toLv then
    local maxExp = _areaLeveTpl:getMaxExp(self.data.areaType, fromLv)
    local txtFrom = math.min(txtFromExp, maxExp)
    self:playExpDotween(txtFrom, maxExp, maxExp, addExp, function()
      if fromLv + 1 >= self.maxLevel then
        complete()
        return
      end
      self:refreshAreaLevelName(fromLv + 1)
      self:handerExpAnim(fromLv + 1, toLv, 0, txtToExp, addExp, complete)
    end)
  else
    complete()
  end
end

function module:playExpDotween(txtFrom, txtTo, txtMax, addExp, complete)
  self:killExpTween()
  local txtRange = txtTo - txtFrom
  local txtDelta = math.abs(txtRange)
  if txtDelta <= 0 or _ExpTextTweenSpeed <= 0 then
    self:setExpDisplay(txtTo, txtMax, addExp)
    complete()
    return
  end
  local duration = txtDelta / self._animSpeed
  self:setExpDisplay(txtFrom, txtMax, addExp)
  local elapsed = 0
  
  local function getter()
    return elapsed
  end
  
  local function setter(e)
    elapsed = e
    self:setExpDisplay(txtFrom + txtRange * (e / duration), txtMax, addExp)
  end
  
  self.expTween = DOTween.To(getter, setter, duration, duration)
  self.expTween:SetEase(Tweening.Ease.Linear)
  self.expTween:OnComplete(complete)
end

function module:killExpTween()
  if L_CommonUtil.isValid(self.expTween) then
    self.expTween:Kill()
    self.expTween = nil
  end
end

function module:close()
  self.data.areaType = nil
  self:killExpTween()
end

return module
