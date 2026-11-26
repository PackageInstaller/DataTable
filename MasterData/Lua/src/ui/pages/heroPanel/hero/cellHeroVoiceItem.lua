local module = class("cellHeroVoiceItem", G_UIModuleBase)

function module.bind()
  return {
    title = "",
    lock = false,
    new = false,
    info = false,
    infoText = "",
    openText = false,
    choice = false
  }
end

function module.methods()
  return {
    onClick_btn = function(self)
      if not self.bind.info then
        self:emit("voiceToggle", self.bind.id, self.bind.new, self.bind.audioEvent)
      else
        L_HeroVoiceManager:stopHeroVoice()
      end
      self.bind.new = false
      self.bind.isInfoOpen = not self.bind.isInfoOpen
      self:emit("voiceToggle_Gamepad", self.bind.isInfoOpen)
      self:refresh()
      FrameScheduler.add(function()
        local parentItem = self.parent
        if parentItem then
          parentItem:checkItemPos(self.uiBinding, self.bind.isInfoOpen, "voiceScroll")
        end
      end, 1, self.uiBinding)
      if not string.isEmpty(self.bind.action) then
        self.parent.parent:playerAnim(self.bind.action)
      end
    end
  }
end

function module:refresh()
  if not self.isBind then
    return
  end
  self.bind.info = self.bind.isInfoOpen
  self.bind.choice = self.bind.isInfoOpen
  AzurWorld.RedDotMgr:BindRedDotRenderer(string.format("HeroCharDataTypeItem_%s_%s_%s", self.bind.heroId, L_Const.heroData.voice, self.bind.id), self.bindComponents.reddotNew.gameObject)
end

function module:open()
  if L_CommonUtil.isValid(self.bindComponents.toggle) then
    self.voiceSelectHandler = self.voiceSelectHandler or handler(self, self.onSelect_btn)
    self.bindComponents.toggle.onSelected:AddListener(self.voiceSelectHandler)
  end
end

function module:close()
  if L_CommonUtil.isValid(self.bindComponents.toggle) and self.voiceSelectHandler then
    self.bindComponents.toggle.onSelected:RemoveListener(self.voiceSelectHandler)
    self.voiceSelectHandler = nil
  end
end

function module:onSelect_btn()
  self:emit("voiceSelect", self.bind.isInfoOpen)
end

return module
