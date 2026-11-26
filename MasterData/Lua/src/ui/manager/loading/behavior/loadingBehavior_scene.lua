local this = class("loadingBehavior_scene", require("ui.manager.loading.behavior.loadingBehavior_default"))
local _tipTpl = L_GameTpl:getTipsTpl()
local _tipGroupTpl = L_GameTpl:getTipsGroupTpl()
local XIAO_YU_GROUP_ID = 107
local QIAN_DAI_GROUP_ID = 108

function this:bind()
  return {
    imgScene = "",
    imgMiddleBg = "",
    imgMiddle = "",
    fillImg = 0,
    txtTip = "",
    colorBg = C_Color(1, 1, 1, 1)
  }
end

function this.methods()
  return {
    onClick_next = function(self)
    end
  }
end

function this:initConfig()
  local tpl = _tipTpl:getDefaultTpl()
  if AzurWorldInstance.inGame then
    local sceneId = AzurWorldInstance.CurWorldId
    tpl = _tipTpl:getTplBySceneIdOrDefault(sceneId)
  end
  self.gId = _tipTpl:getGroupId(tpl)
  self.index = 1
end

function this:updateProgress(progress, options)
  self.bind.fillImg = progress
end

function this:refreshView(gId, index)
  local tpl = this.super.refreshView(self, gId, index)
  local bgType = _tipGroupTpl:getBgType(tpl)
  if bgType ~= L_Const.loadingBgType.none then
    local isMask = bgType == L_Const.loadingBgType.mask
    if C_AppConfigManager.Platform == C_EAppPlatform.Harmony then
      self.bind.imgScene = _tipGroupTpl:getBg_01(tpl)
    else
      self.bind.imgScene = _tipGroupTpl:getBg(tpl)
    end
    self.bindComponents.rTransMaskBottom.gameObject:ActiveTrans(not isMask)
    self.bindComponents.rTransMaskUpBottom.gameObject:ActiveTrans(isMask)
  end
  self.bind.imgMiddleBg = tpl.Tipsicon
  self.bind.imgMiddle = tpl.Tipsicon
  self.tplGroup = tpl
  return tpl
end

function this:getBgColor()
  local tpl = self.tplGroup
  local isDay = self:getIsDay()
  local day_color = C_Color(1, 1, 1, 1)
  local night_color = C_Color(0.06666666666666667, 0.10196078431372549, 0.13333333333333333, 1)
  if tpl == nil then
    return isDay and day_color or night_color
  elseif tpl.loadingtype == "1" then
    return day_color
  elseif tpl.loadingtype == "2" then
    return night_color
  end
  return isDay and day_color or night_color
end

function this:refreshColor()
  local color = self:getBgColor()
  self.bind.colorBg = color
  self:refreshChildColor(self.bindComponents.rTransMaskBottom, color)
  self:refreshChildColor(self.bindComponents.rTransMaskUpBottom, color)
end

function this:refreshChildColor(trans, color)
  local imgs = trans:GetComponentsInChildren(typeof(C_LImage))
  if imgs.Length == 0 then
    return
  end
  for i = 0, imgs.Length - 1 do
    local img = imgs[i]
    img.color = color
  end
end

return this
