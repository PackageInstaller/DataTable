local GratitudeView, Super = NewClass("GratitudeView", BaseView)
GratitudeView.uiResCls = UI_Community_ThanksLetterResource
local NAME_SEP = ",<space=0.4em>"

function GratitudeView:OnBuildView()
  self.ui.Text_C_Sincerely.gameObject:SetActive(Utils.IsLangEN())
end

function GratitudeView:OnEnterView()
  self.closeBtn = self:AddViewComponent(self.ui.UI_Common_Btn_Back3, UICompBtnCloseItem, function()
    self:Close()
    self.closeBtn:PlayCloseAnim()
  end)
  self:_RefreshVolunteerNames()
  self:_CalcHeight()
  self:_ResetLetterScrollToTop()
end

function GratitudeView:RegisterEvents()
end

function GratitudeView:_RefreshVolunteerNames()
  local volunteerList = DT.GetOriginalConstant("GratitudePlayerNamesList") or ""
  local nameStr = ""
  local maxTextWidth = self.ui.Text_Volunteer.gameObject.transform.sizeDelta.x
  local calOwner = self.ui.Text_Volunteer_Cal
  local calComp = self:GetTextComp(calOwner)
  local oldWordWrapping
  if calComp then
    oldWordWrapping = calComp.enableWordWrapping
    calComp.enableWordWrapping = false
    self:_SyncCalFontFromVolunteer(calComp)
  end
  if table.next(volunteerList) ~= nil then
    nameStr = volunteerList[1]
  end
  for i = 2, #volunteerList do
    if not string.isempty(volunteerList[i]) then
      local name = volunteerList[i]
      local currentLine = self:_GetCurrentLine(nameStr)
      local testLine = currentLine .. NAME_SEP .. name
      self:SetText(calOwner, testLine)
      if maxTextWidth < self:_GetTextPreferredWidth(calOwner) then
        nameStr = nameStr .. "\n" .. name
      else
        nameStr = nameStr .. NAME_SEP .. name
      end
    end
  end
  self:SetText(self.ui.Text_Volunteer, nameStr)
  if calComp and nil ~= oldWordWrapping then
    calComp.enableWordWrapping = oldWordWrapping
  end
end

function GratitudeView:_SyncCalFontFromVolunteer(calComp)
  local volunteerComp = self:GetTextComp(self.ui.Text_Volunteer)
  if not volunteerComp or not calComp then
    return
  end
  if not IsNil(volunteerComp.font) then
    calComp.font = volunteerComp.font
  end
  calComp.fontSize = volunteerComp.fontSize
  calComp.fontStyle = volunteerComp.fontStyle
  calComp.characterSpacing = volunteerComp.characterSpacing
  calComp.wordSpacing = volunteerComp.wordSpacing
end

function GratitudeView:_GetCurrentLine(nameStr)
  if string.isempty(nameStr) then
    return ""
  end
  return string.match(nameStr, [[
[^
]*$]]) or nameStr
end

function GratitudeView:_GetTextPreferredWidth(owner)
  local textComp = self:GetTextComp(owner)
  if not textComp then
    return 0
  end
  textComp:ForceMeshUpdate()
  return textComp.preferredWidth
end

function GratitudeView:_CalcHeight()
  local prefixTextHeight = StrUtils.SetPreferredHeight(self.ui.Text_Prefix, 22) or 0
  local volunteerTextHeight = StrUtils.SetPreferredHeight(self.ui.Text_Volunteer, 40) or 0
  local suffixTextHeight = StrUtils.SetPreferredHeight(self.ui.Text_Suffix) or 0
  CS.Framework.TransformUtil.SetAnchoredPos(self.ui.Text_Prefix.gameObject.transform, 0, 0)
  CS.Framework.TransformUtil.SetAnchoredPos(self.ui.Text_Volunteer.gameObject.transform, 0, prefixTextHeight * -1)
  CS.Framework.TransformUtil.SetAnchoredPos(self.ui.Text_Suffix.gameObject.transform, 0, (volunteerTextHeight + prefixTextHeight) * -1)
  local sizeDelta = self.ui.Content.gameObject.transform.sizeDelta
  local vec = CS.UnityEngine.Vector2(0, 0)
  vec.x = sizeDelta.x
  vec.y = prefixTextHeight + volunteerTextHeight + suffixTextHeight
  self.ui.Content.transform.sizeDelta = vec
end

function GratitudeView:_ResetLetterScrollToTop()
  local contentGo = self.ui.Content and self.ui.Content.gameObject
  if IsNil(contentGo) then
    return
  end
  local scrollRect = contentGo:GetComponentInParent(typeof(CS.UnityEngine.UI.ScrollRect))
  if not scrollRect then
    return
  end
  scrollRect.verticalNormalizedPosition = 1
end

return GratitudeView
