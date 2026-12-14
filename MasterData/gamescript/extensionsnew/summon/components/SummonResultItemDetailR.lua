local SummonResultItemDetailR, Super = NewViewComponent("SummonResultItemDetailR", SummonResultItemDetail)

function SummonResultItemDetailR:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Popup_Show_OrdinaryResource(uiNode)
  self.animName = "UI_Summon_Popup_Show_Ordinary_Open_01"
end

return SummonResultItemDetailR
