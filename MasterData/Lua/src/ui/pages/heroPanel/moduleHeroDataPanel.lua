local this = class("moduleHeroDataPanel", G_UIModuleBase)
local bindings = require("ui.pages.heroPanel.moduleHeroDataPanelBindings")

function this.bind()
  return bindings.bind()
end

local function forward(name, event)
  return function(self, ...)
    local callback = self.parent.methods[name]
    if event then
      callback = callback[event]
    end
    return callback(self.parent, ...)
  end
end

function this.methods()
  return {
    storyItemList = {
      storyToggle = forward("storyItemList", "storyToggle"),
      storyToggle_Gamepad = forward("storyItemList", "storyToggle_Gamepad"),
      storySelect = forward("storyItemList", "storySelect")
    },
    voiceItemList = {
      voiceToggle = forward("voiceItemList", "voiceToggle"),
      voiceToggle_Gamepad = forward("voiceItemList", "voiceToggle_Gamepad"),
      voiceSelect = forward("voiceItemList", "voiceSelect")
    },
    dramaItemList = {
      cellSelect = forward("dramaItemList", "cellSelect")
    },
    onValueChanged_storyItemList = forward("onValueChanged_storyItemList"),
    onValueChanged_voiceItemList = forward("onValueChanged_voiceItemList")
  }
end

function this:open()
  self:applyGamepadBindings(true)
  if self.bind.panelName == "infoPanel" then
    self.parent._infoAnimationNeedsRebind = true
  end
end

function this:close()
  self:applyGamepadBindings(false)
  if self.bind.panelName == "infoPanel" then
    L_PhotoManager:releaseHead(self.parent)
  end
end

function this:applyGamepadBindings(active)
  local cleared = {}
  for _, binding in ipairs(bindings.gamepad[self.bind.panelName]) do
    local component = self.parent.bindComponents[binding.component]
    if L_CommonUtil.isValid(component) then
      local area = component:FindAreaByName(binding.areaName)
      if area then
        local areaKey = binding.component .. ":" .. binding.areaName
        if not cleared[areaKey] then
          area:Clear()
          cleared[areaKey] = true
        end
        local target = area
        for i = 1, #binding.path - 1 do
          target = target[binding.path[i]]
        end
        local bindObject = active and self.bindComponents[binding.target] or nil
        if bindObject and binding.useGameObject then
          bindObject = bindObject.gameObject
        end
        target[binding.path[#binding.path]] = bindObject
      end
    end
  end
end

function this:checkItemPos(uiBinding, isInfoOpen, scrollName)
  self.parent:checkItemPos(uiBinding, isInfoOpen, scrollName)
end

return this
