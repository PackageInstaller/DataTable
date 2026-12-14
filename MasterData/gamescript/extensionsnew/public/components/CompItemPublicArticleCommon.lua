local CompItemPublicArticleCommon, Super = NewViewComponent("CompItemPublicArticleCommon")

function CompItemPublicArticleCommon:ctor(uiNode, view, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Common_Item_ArticleResource(uiNode)
  self.itemTid = data.itemTid or 0
  self.showText = data.showText
  self.ifShowDesc = data.ifShowDesc
  self.ifShowAppr = data.ifShowAppr
  self.callback = data.callback
  self.itemType = data.itemType
end

function CompItemPublicArticleCommon:OnEnterComponent()
  Super.OnEnterComponent(self)
  self:_Refresh()
end

function CompItemPublicArticleCommon:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self.OnClick))
end

function CompItemPublicArticleCommon:RegisterNotifications()
  self:RegisterNotify(NotifyId.OnItemPublicShowTextChanged, self._RefreshShowText, self)
end

function CompItemPublicArticleCommon:OnExitComponent()
  Super.OnExitComponent(self)
end

function CompItemPublicArticleCommon:_Refresh()
  local copyItemMap = {
    [CommonDefine.CurrencyType.CopiesMoney] = {
      name = "PhiloStone",
      icon = DT.GetOriginalConstant("PhiloStone")[2]
    }
  }
  if copyItemMap[self.itemTid] then
    self.itemType = CommonDefine.ItemType.CopiesItem
  end
  self:_RefreshShowText()
  local iconPath = ""
  if self.itemTid > 0 then
    if self.itemType == CommonDefine.ItemType.CopiesItem then
      iconPath = copyItemMap[self.itemTid].icon
    elseif self.itemType == CommonDefine.ItemType.Rune then
      iconPath = DT.EnchantConfig[self.itemTid].SmallIcon
    elseif self.itemType == CommonDefine.ItemType.Relic then
      iconPath = DT.RelicConfig[self.itemTid].SmallIcon
    else
      iconPath = ItemDataUtils.GetItemIcon(self.itemTid)
    end
  end
  self:SetImage(self.ui.Icon_D_Article, iconPath)
  self:SetActive(self.ui.Icon_D_Article, self.itemTid > 0)
  local bgPath = "UIResources/AtlasSource/2_Icon/ToolQuality/UI_Tool_Quality_Nil.png"
  if self.itemTid > 0 and self.itemType ~= CommonDefine.ItemType.CopiesItem then
    local cfg
    if self.itemType == CommonDefine.ItemType.Relic then
      cfg = DT.RelicConfig[self.itemTid]
    elseif self.itemType == CommonDefine.ItemType.Rune then
      cfg = DT.EnchantConfig[self.itemTid]
    else
      cfg = ItemDataUtils.GetItemConfig(self.itemTid)
    end
    assert(cfg, string.format("DT.Item[%d] is nil", self.itemTid))
    assert(DT.ItemQuality[cfg.Quality], string.format("DT.ItemQuality[DT.Item[%d].Quality] is nil", self.itemTid))
    bgPath = DT.ItemQuality[cfg.Quality].ItemQualityColor
  end
  self:SetImage(self.ui.Image_D_Bg, bgPath)
end

function CompItemPublicArticleCommon:_RefreshShowText()
  if self.showText then
    self:SetText(self.ui.Text_Count, tostring(self.showText))
  end
end

function CompItemPublicArticleCommon:OnClick()
  if self.callback then
    self.callback(self.itemTid)
  end
  if self.ifShowDesc and 0 ~= self.itemTid then
    ItemDataUtils.ShowItemDetailTips(self.view.binder, self.ui.uiNode, nil, self.itemTid)
  end
end

function CompItemPublicArticleCommon:SetNumText(text)
  self.showText = text
  self:Notify(NotifyId.OnItemPublicShowTextChanged)
end

function CompItemPublicArticleCommon:SetCallback(callback)
  self.callback = callback
end

function CompItemPublicArticleCommon:GetNumText()
  return self.showText
end

function CompItemPublicArticleCommon:SetIsShowDesc(isShowDesc, isShowAppear)
  self.ifShowDesc = isShowDesc
  self.ifShowAppr = isShowAppear
end

function CompItemPublicArticleCommon:SetVisible(show)
  self:SetActive(self.ui.uiNode, show)
end

return CompItemPublicArticleCommon
