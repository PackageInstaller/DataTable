local TextAlignmentOptions = CS.TMPro.TextAlignmentOptions
local WorldStageAwardItem, Super = NewViewComponent("WorldStageAwardItem")

function WorldStageAwardItem:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Dbgcopy_Item_Select_RewardResource(uiNode)
  self.tid = data.tid
  self.num = data.num
  self.itemType = data.itemType
  self.textNameFunc = data.textNameFunc
  self.textDescFunc = data.textDescFunc
end

function WorldStageAwardItem:OnEnterComponent()
  local name = self.textNameFunc()
  self:SetText(self.ui.Text_Creation_Name, name)
  local desc = self.textDescFunc()
  self:SetText(self.ui.Text_Desc, desc)
  local comp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Desc, 0)
  if comp then
    local cfgInit = {
      fontSize = 32,
      autoSizeCN = false,
      autoSizeOther = false,
      alignmentCN = TextAlignmentOptions.TopLeft,
      alignmentOther = TextAlignmentOptions.TopLeft,
      widthCN = 300,
      widthOther = 300,
      height = 600,
      x = 0,
      y = 0,
      pivotX = 0,
      pivotY = 1,
      anchorX = 0,
      anchorY = 1
    }
    local cfgAdaption = {
      fontSize = 32,
      autoSizeCN = false,
      autoSizeOther = false,
      alignmentCN = TextAlignmentOptions.TopLeft,
      alignmentOther = TextAlignmentOptions.TopLeft,
      widthCN = 300,
      widthOther = 300,
      height = 600,
      x = 0,
      y = 0,
      pivotX = 0,
      pivotY = 1,
      anchorX = 0,
      anchorY = 1,
      contentSize = 180
    }
    comp:ForceUpdate({
      limitPercent = 1,
      lineLimit = 4,
      miniFontSize = 32,
      maxFontSize = 32,
      initCfg = cfgInit,
      adaptionCfg = cfgAdaption
    })
  end
  local itemData = {
    itemTid = self.tid,
    showText = self.num,
    ifShowDesc = true,
    ifShowAppr = true,
    itemType = self.itemType
  }
  self:AddViewComponent(self.ui.Group_Article, CompItemPublicArticleCommon, itemData)
end

function WorldStageAwardItem:_OnClickArticle()
  if 0 ~= self.tid then
    ItemDataUtils.ShowItemDetailTips(self.view.binder, self.ui.uiNode, nil, self.tid)
  end
end

return WorldStageAwardItem
