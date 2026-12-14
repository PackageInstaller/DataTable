local EmojiItemWidget, Super = NewViewComponent("EmojiItemWidget")

function EmojiItemWidget:ctor(uiNode, view, data, uiResource)
  Super.ctor(self, uiNode, view)
  self.ui = uiResource(uiNode)
  self.data = data
end

function EmojiItemWidget:RegisterNotifications()
end

function EmojiItemWidget:OnEnterComponent()
  self:UpdateShow()
  self:UpdateRed()
end

function EmojiItemWidget:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, function()
    if self.data.clickCB then
      local iconId = self.data.iconId
      self.data.clickCB(iconId)
    end
  end)
end

function EmojiItemWidget:UpdateRed()
  self:AddViewComponentOnce(self.ui.Com_RedDot_Daily, UICompRedDot, nil, nil, function()
    if self.data.uid ~= nil then
      return RedPointDataUtils.IsEmojiNew(self.data.uid)
    else
      return false
    end
  end)
end

function EmojiItemWidget:UpdateShow()
  self:UpdateGray()
  self:UpdateSelected()
  self:UpdateIcon()
  self:UpdateEmojiName()
  self:UpdateSelecting()
end

function EmojiItemWidget:UpdateSelected()
  self.ui.Image_Quantity:SetActive(self.data.selected == true)
end

function EmojiItemWidget:UpdateSelecting()
  self.ui.Image_Choose:SetActive(self.data.selecting == true)
end

function EmojiItemWidget:UpdateGray()
  self.ui.Image_Ash:SetActive(false)
  local curTime = TimeUtils.GetServerTime()
  local showGray = self.data.showGray
  if showGray then
    local inCD = EmojiController.Instance:ShowEmojiInCD()
    if inCD then
      local grayEndTime = EmojiModel.Instance:GetLastReqShowTime()
      local duration = grayEndTime - curTime
      self:BindTimer(duration, 0, nil, function()
        self.ui.Image_Ash:SetActive(false)
      end)
    end
    self.ui.Image_Ash:SetActive(inCD)
  end
end

function EmojiItemWidget:UpdateIcon()
  self.ui.Image_Bg:SetActive(false)
  local itemCfg = DT.Item[self.data.iconId]
  if itemCfg then
    self:SetImage(self.ui.Image_Icon, itemCfg.Icon)
  end
  self.ui.Image_Bg:SetActive(nil ~= itemCfg)
  self.ui.Image_Icon:SetActive(nil ~= itemCfg)
end

function EmojiItemWidget:UpdateEmojiName()
  if not self.ui.Text_Name then
    return
  end
  local itemCfg = DT.Item[self.data.iconId]
  self:SetText(self.ui.Text_Name, itemCfg and itemCfg.EmojiName or "")
end

return EmojiItemWidget
