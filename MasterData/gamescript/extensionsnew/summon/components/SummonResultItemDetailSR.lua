local SummonResultItemDetailSR, Super = NewViewComponent("SummonResultItemDetailSR", SummonResultItemDetail)

function SummonResultItemDetailSR:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Popup_Show_RareResource(uiNode)
  self.animName = "UI_Summon_Popup_Show_Rare_Open_01"
end

return SummonResultItemDetailSR
