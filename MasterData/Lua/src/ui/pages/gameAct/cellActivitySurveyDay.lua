local this = class("cellActivitySurveyDay", G_UIModuleBase)

function this.bind()
  return {
    name = "",
    name2 = "",
    isNormal = false,
    isSelect = false,
    isLock = false,
    isFinish = false
  }
end

function this.methods()
  return {
    onClick_select = function(self)
      if self.bind.isLock then
        L_FlyMsgManager:showNormalMsg(L_WordsTpl:getValue("ui_game_events_kibo_survey_unlock"))
        return
      end
      self:emit("onClick_select", self.bind.id)
    end
  }
end

function this:open()
  self:registerReddot(self.bindComponents.reddotNew, string.format(L_ReddotManager.DotDef.GameAct_Events_Survey_New, self.bind.id))
  self:registerReddot(self.bindComponents.reddotNormal, string.format(L_ReddotManager.DotDef.GameAct_Events_Survey_Award, self.bind.id))
end

function this:show()
end

function this:refreshSelect(selectedId)
  self.bind.isSelect = self.bind.id == selectedId
  self.bind.isNormal = self.bind.id ~= selectedId
  local color = "#472515"
  local alpha = 1
  if self.bind.isSelect then
    color = "#c09b39"
  elseif self.bind.isLock then
    alpha = 0.8
    color = "#a5a5a5"
  elseif self.bind.state == L_Const.ActivityRewardState.ARS_REWARDED then
    color = "#c09b39"
    alpha = 1
  else
    color = "#472515"
    alpha = 0.8
  end
  if not self._colorTxt1 then
    self._colorTxt1 = self.bindComponents.colorTxt1.gameObject:GetComponent(typeof(C_LTextMeshProUGUI))
  end
  local _, value = C_ColorUtility.TryParseHtmlString(color)
  value.a = alpha
  self._colorTxt1.color = value
end

function this:PerformClick()
  self.bindComponents.content:PerformClick()
end

return this
