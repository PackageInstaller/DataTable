local this = class("cellbagprop", G_UIModuleBase)
local GRP_NORMAL_NAME = "GroupNormal"
local GRP_SELECTED_NAME = "GroupSelected"

function this.bind()
  return {
    txt_name = "",
    img_icon = "",
    img_qualityBg = "",
    txt_num = "",
    txt_bag_num = "",
    txt_select_num = "",
    active_sel = false,
    active_up = false,
    btn_cancel = false
  }
end

function this.methods()
  return {
    onClick = function(self)
      if self.bind.bagUseType == L_BagConst.bagUseType.selectGift or self.bind.bagUseType == L_BagConst.bagUseType.customizedGiftPack then
        if self.bind.callback then
          self.bind.callback(self)
          self:refreshBottomCuts()
        end
      else
        self:showItemInfoTip()
      end
    end,
    onClick_cancel = function(self)
      if self.bind.cancelCallback then
        self.bind.cancelCallback(self)
        self:refreshBottomCuts()
      end
    end,
    onClick_icon = function(self)
      self:showItemInfoTip()
    end,
    onSelected = function(self)
      self.bindComponents.UIInputActionBinding.enabled = true
      self:refreshBottomCuts()
    end,
    onDeselected = function(self)
      self.bindComponents.UIInputActionBinding.enabled = false
    end
  }
end

function this:showItemInfoTip()
  if L_UI:getPage("pageInfoTip") then
    L_UI:close("pageInfoTip")
  end
  L_ItemTplManager:showInfoTip(self.bind.itemType, self.bind.itemId, self.bind.guid, nil, true)
end

function this:open()
  self:refreshView()
end

function this:refresh()
  self:refreshView()
end

function this:refreshView()
  if not self.isBind then
    return
  end
  if self.bind.itemType == nil or self.bind.itemId == nil then
    return
  end
  local conf = L_ItemTplManager:getItemConfig(self.bind.itemType, self.bind.itemId)
  self:setName(conf)
  self:setIcon(conf)
  self:setQuality(conf)
  self:setNum(self.bind.itemNum)
  self:setBagNum()
  if self.bind.selProvider then
    local isSelected, num, isFocused = self.bind.selProvider(self.bind.itemType, self.bind.itemId)
    self:setState(isSelected, isFocused)
    self:setSelectNum(isSelected and num or nil)
  end
end

function this:setName(conf)
  self.bind.txt_name = conf and conf.name or ""
end

function this:setIcon(conf)
  self.bind.img_icon = conf and conf.icon or ""
end

function this:setQuality(conf)
  local quality = (conf and conf.quality) + 1 or 1
  self.bind.img_qualityBg = string.format("UI/Atlas/CommonItem/tex_common_bg_quality_light_0%s.png", quality)
end

function this:setNum(itemNum)
  if itemNum ~= nil then
    self.bind.txt_num = C_DataNumUtil.GetNumString(itemNum)
  end
end

function this:setBagNum()
  local conf = L_ItemTplManager:getItemConfig(self.bind.itemType, self.bind.itemId)
  self.bind.txt_bag_num = L_WordsTpl:getValue("ui_zixuanlibao_item_text") .. "<color=#404040>" .. C_DataNumUtil.GetNumString(conf and conf.num or 0) .. "</color>"
end

function this:setSelectNum(num)
  self.bind.txt_select_num = num and tostring(num) or ""
end

function this:setState(isSelected, isFocused)
  self.bind.active_sel = isFocused
  self.bind.btn_cancel = isSelected
  self.bind.active_up = isSelected
  self.is_selected = isSelected
end

function this:refreshBottomCuts()
  local grpName = self.is_selected and GRP_SELECTED_NAME or GRP_NORMAL_NAME
  self.parent:setBottomCuts(grpName)
end

return this
