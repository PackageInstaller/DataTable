local module = class("cellPetElement", G_UIModuleBase)
local elementTypeTpl = L_GameTpl:getElementTypeTpl()

function module:ctor(...)
  module.super.ctor(self, ...)
  self.data = {}
end

function module.bind()
  return {icon = ""}
end

function module.methods()
  return {
    onClick_element = function(self)
      L_UI:open("pageElementalRestraint", {
        elements = self.bind.allElement
      })
    end
  }
end

function module:open()
  self:refreshInfo()
end

function module:refresh()
  self:refreshInfo()
end

function module:refreshInfo()
  local img = self.bindComponents.img_icon
  local go = img and img.gameObject
  if self.bind.element then
    if go and not go.activeSelf then
      go:SetActive(true)
    end
    local icon = elementTypeTpl:getPetElem(elementTypeTpl:getTplById(self.bind.element))
    if self.bind.icon ~= icon then
      self.bind.icon = icon
    end
  elseif go and go.activeSelf then
    go:SetActive(false)
  end
end

function module:close()
end

return module
