local UIAnimationController = CS.Z1Client.UIAnimationController
local SummonResultItemQualitySSR, Super = NewViewComponent("SummonResultItemQualitySSR")

function SummonResultItemQualitySSR:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Popup_Show_SSRLogoResource(uiNode)
end

function SummonResultItemQualitySSR:Display(tid, onEndOfAnimation)
  local normalLogo = ""
  local glowLogo = ""
  local itemCfg = DT.Item[tid]
  if itemCfg.Type == CommonDefine.ItemType.Weapon then
    local itemLogo = CommonDefine.SummonItemLogo.Orange
    normalLogo = itemLogo.Normal
    glowLogo = itemLogo.Glow
  elseif itemCfg.Type == CommonDefine.ItemType.AwakerItem then
    local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(tid)
    local awakerCfg = DT.AwakerConfig[awakerTid]
    local schoolCfg = DT.SchoolConfig[awakerCfg.School]
    local schoolLogo = CommonDefine.SummonSchoolLogo[schoolCfg.NameEn].Orange
    normalLogo = schoolLogo.Normal
    glowLogo = schoolLogo.Glow
  end
  self:SetImage(self.ui.Popup_Show_Logo01, normalLogo)
  self:SetImage(self.ui.Popup_Show_Logo, normalLogo)
  self:SetImage(self.ui.glow, glowLogo)
  local animController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  animController:PlayMultiState("UI_Summon_Popup_Show_SSRLogo", function()
    onEndOfAnimation()
  end, 1, false)
end

function SummonResultItemQualitySSR:StopDisplay()
  local animController = self.ui.uiNode:GetComponent(typeof(UIAnimationController))
  animController:ClearCompleteCb()
  animController:StopPlayableGraph()
end

return SummonResultItemQualitySSR
