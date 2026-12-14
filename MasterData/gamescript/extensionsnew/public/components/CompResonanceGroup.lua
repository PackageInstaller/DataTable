local FindChild = CS.Framework.GameObjectUtil.FindChild
local CompResonanceGroup, Super = NewViewComponent("CompResonanceGroup")

function CompResonanceGroup:ctor(uiNode, view, params)
  Super.ctor(self, uiNode, view)
  self.resonanceGroupId = params.resonanceGroupId
  self.btnGo = params.btnGo
  self.textProgressGo = params.textProgressGo
  self.textTotalGo = params.textTotalGo
  self.redGo = params.redGo
  self.activityId = params.activityId
  self.isActivityResonance = params.isActivityResonance
end

function CompResonanceGroup:RegisterNotifications()
  self:RegisterNotify(NotifyId.OnResonanceDataChanged, self._OnResonanceDataChanged, self)
end

function CompResonanceGroup:RegisterEvents()
  if self.btnGo then
    self:AddButtonClickListener(self.btnGo, System.fn(self, self._OnClickBtnProgress))
  end
end

function CompResonanceGroup:OnEnterComponent()
  ResonanceDataUtils.ReqResonanceData(self.resonanceGroupId, function()
    self:_RefreshProgress()
    self:_RefreshRedDot()
  end)
end

function CompResonanceGroup:_OnClickBtnProgress()
  UIManager.Instance:Reopen(Urls.ResonanceMainPanel, {
    resonanceGroupId = self.resonanceGroupId,
    isActivity = self.isActivityResonance,
    activityId = self.activityId
  })
end

function CompResonanceGroup:_OnResonanceDataChanged(resonanceGroupId)
  if resonanceGroupId ~= self.resonanceGroupId then
    return
  end
  self:_RefreshProgress()
  self:_RefreshRedDot()
end

function CompResonanceGroup:_RefreshProgress()
  if not self.textProgressGo and not self.textTotalGo then
    return
  end
  local curLevel = ResonanceDataUtils.GetResonanceGroupTotalLevel(self.resonanceGroupId)
  local totalLevel = ResonanceDataUtils.GetResonanceGroupMaxLevel(self.resonanceGroupId)
  if self.textProgressGo then
    if self.textTotalGo then
      self:SetText(self.textProgressGo, curLevel)
    else
      self:SetText(self.textProgressGo, string.format("%s/%s", curLevel, totalLevel))
    end
  end
  if self.textTotalGo then
    if self.textProgressGo then
      self:SetText(self.textTotalGo, totalLevel)
    else
      self:SetText(self.textTotalGo, string.format("%s/%s", curLevel, totalLevel))
    end
  end
end

function CompResonanceGroup:_RefreshRedDot()
  if not self.redGo then
    return
  end
  if self._redDotAdded then
    return
  end
  self._redDotAdded = true
  local image = self.redGo:GetComponent(typeof(CS.UnityEngine.UI.Image))
  if image then
    image.enabled = false
  end
  local imageRedDot = FindChild(self.redGo, "Image_RedDot")
  if imageRedDot then
    self:SetActive(imageRedDot, false)
  end
  self:AddRedPoint(self.redGo, RedDotDefine.DynamicRedDotID.ResonanceGroupRedDot, {
    resonanceGroupTid = self.resonanceGroupId
  })
end

return CompResonanceGroup
