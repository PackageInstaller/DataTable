local module = class("cellChatTypeMenu", G_UIModuleBase)

function module.bind()
  return {
    tabId = -1,
    go_active = false,
    go_normal = false,
    img_icon_normal = "",
    img_icon_active = "",
    txt_label = "",
    txt_lableSelect = ""
  }
end

function module.methods()
  return {
    onClick_select = function(self)
      self:emit("onClick_select", self.bind.type)
    end
  }
end

function module:open()
  module.super.open(self)
  self.bind.tabId = self.bind.type
  local lTabItemType = typeof(CS.Lens.Framework.UI.LTabItem)
  local lTabItem = self.gameObject:GetComponent(lTabItemType)
  if lTabItem then
    lTabItem.id = self.bind.type
  end
  if self.bindComponents.reddotSmall then
    if self.bind.reddotKey and not self.hasAdd then
      self:registerReddot(self.bindComponents.reddotSmall, self.bind.reddotKey)
      self.hasAdd = true
    elseif self.bindComponents.reddotSmall then
      self.bindComponents.reddotSmall.gameObject:SetActive(false)
    end
  end
end

return module
