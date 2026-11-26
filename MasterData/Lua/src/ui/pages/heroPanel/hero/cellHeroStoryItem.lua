local module = class("cellHeroStoryItem", G_UIModuleBase)

function module.bind()
  return {
    name = "",
    lock = false,
    new = false,
    info = false,
    infoText = "",
    openText = false,
    choice = false,
    heroStory = Unity.Vector2(520, 60)
  }
end

function module.methods()
  return {
    onClick_btn = function(self)
      if not self.bind.info then
        self:emit("storyToggle", self.bind.id, self.bind.new)
      end
      self.bind.new = false
      self.bind.isInfoOpen = not self.bind.isInfoOpen
      self:emit("storyToggle_Gamepad", self.bind.isInfoOpen)
      self:refresh()
      FrameScheduler.add(function()
        local parentItem = self.parent
        if parentItem then
          parentItem:checkItemPos(self.uiBinding, self.bind.isInfoOpen, "storyScroll")
        end
      end, 1, self.uiBinding)
    end
  }
end

function module:refresh()
  if not self.isBind then
    return
  end
  self.bind.info = self.bind.isInfoOpen
  self.bind.choice = self.bind.isInfoOpen
  AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroCharDataTypeItem_%s_%s_%s", self.bind.heroId, L_Const.heroData.story, self.bind.id), self.bindComponents.reddotNew.gameObject)
end

function module:open()
  if L_CommonUtil.isValid(self.bindComponents.toggle) then
    self.storySelectHandler = self.storySelectHandler or handler(self, self.onSelect_btn)
    self.bindComponents.toggle.onSelected:AddListener(self.storySelectHandler)
  end
end

function module:close()
  if L_CommonUtil.isValid(self.bindComponents.toggle) and self.storySelectHandler then
    self.bindComponents.toggle.onSelected:RemoveListener(self.storySelectHandler)
    self.storySelectHandler = nil
  end
end

function module:onSelect_btn()
  self:emit("storySelect", self.bind.isInfoOpen)
end

return module
