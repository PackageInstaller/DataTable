local SummonResultItemDetailSSR, Super = NewViewComponent("SummonResultItemDetailSSR", SummonResultItemDetail)

function SummonResultItemDetailSSR:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Popup_Show_LegendResource(uiNode)
  self.animName = "UI_Summon_Popup_Show_Legend_Open_01"
end

return SummonResultItemDetailSSR
