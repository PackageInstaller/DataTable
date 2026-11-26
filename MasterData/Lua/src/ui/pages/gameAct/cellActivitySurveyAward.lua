local this = class("cellActivitySurveyAward", G_UIModuleBase)

function this.bind()
  return {
    active_award_state1 = false,
    img_icon1 = nil,
    img_award_normal1 = nil,
    img_award_get1 = nil,
    img_award_geted1 = nil,
    txt_number1 = nil,
    txt_score1 = nil,
    img_award_geted11 = nil,
    active_award_state2 = false,
    img_award_normal2 = nil,
    img_award_get2 = nil,
    img_award_geted2 = nil,
    txt_number2 = nil,
    txt_score2 = nil,
    active_Fx = nil
  }
end

function this.methods()
  return {
    onClick_Icon = function(self)
      self.clickCall(self.gameObject.transform, self.id)
    end
  }
end

function this:show()
  self:refresh()
end

function this:refresh()
  local pos = self.gameObject.transform.localPosition
  pos.x = self.bind.posx
  self.gameObject.transform.localPosition = pos
  self.id = self.bind.id
  self.clickCall = self.bind.clickCall
  self:_SetItem(self.bind.stypeType)
end

function this:_SetItem(stypeType)
  local state = self.bind.state
  self.bind["active_award_state" .. 1] = false
  self.bind["active_award_state" .. 2] = false
  self.bind.img_award_geted11 = false
  self.bind.active_Fx = false
  self.bind["active_award_state" .. stypeType] = true
  self.bind["img_award_normal" .. stypeType] = state == L_Const.ActivityRewardState.ARS_NONE
  self.bind["img_award_get" .. stypeType] = state == L_Const.ActivityRewardState.ARS_FINISH
  self.bind["img_award_geted" .. stypeType] = state == L_Const.ActivityRewardState.ARS_REWARDED
  local count = ""
  if self.bind.isShowNum then
    count = tostring(self.bind.num)
  end
  self.bind["txt_number" .. stypeType] = count
  self.bind["txt_score" .. stypeType] = tostring(self.bind.score)
  if stypeType == 1 then
    self.bind["img_icon" .. stypeType] = tostring(self.bind.icon)
    if state == L_Const.ActivityRewardState.ARS_REWARDED then
      self.bind.img_award_geted11 = true
    end
  end
  if state == L_Const.ActivityRewardState.ARS_FINISH then
    self.bind.active_Fx = true
  end
end

return this
