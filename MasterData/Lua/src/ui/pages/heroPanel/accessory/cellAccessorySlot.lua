local this = class("cellAccessorySlot", G_UIModuleBase)

function this.bind()
  return {
    go_equipped = false,
    go_empty = false,
    img_quality_angle = nil,
    img_icon = nil,
    img_staticIcon = nil,
    txt_level = nil,
    go_headRank = false,
    img_headRank = "",
    go_animRoot = false,
    go_animRoot_Empty = true
  }
end

function this.methods()
  return {
    onClick_item = function(self)
      local notShowAccess = self:GetSourceLuaPageOptions("failure_jump")
      local _guid = self.bind.go_equipped and self.bind.guid or nil
      local data = {
        accessoryType = self.bind.type,
        selectHeroGuid = self.bind.heroId,
        equipType = self.bind.type,
        guid = _guid,
        notShowAccess = notShowAccess
      }
      self:emit("onClick_item", data)
    end,
    onPointEnter_item = function(self)
      if not L_DeviceTpl:getIsPc() then
        return
      end
      L_AudioUtil.playSound("Play_SFX_System_UI_Equip_Hover")
      self:getPosState(self.bind.type, true)
    end,
    onPointExit_item = function(self)
      if not L_DeviceTpl:getIsPc() then
        return
      end
      self:getPosState(self.bind.type, false)
    end
  }
end

function this:close()
  self:unbindRedDot()
end

function this:setData(data)
  data = data or {}
  self.bind.type = data.type
  self.bind.index = data.index
  self.bind.heroId = data.heroId
  self.bind.guid = data.guid
  self.bind.accessoryId = data.accessoryId
  self.bind.isPreview = data.isPreview == true
  self.bind.go_equipped = data.go_equipped == true
  self.bind.go_empty = data.go_empty ~= false
  self.bind.img_quality_angle = data.img_quality_angle
  self.bind.img_icon = data.img_icon
  self.bind.img_staticIcon = nil
  self.bind.txt_level = data.txt_level
  self.bind.go_headRank = data.go_headRank == true
  self.bind.img_headRank = data.img_headRank or ""
  self.bind.go_animRoot = false
  self.bind.go_animRoot_Empty = true
  self:refresh()
end

function this:unbindRedDot()
  if self._redDotKey then
    AzurWorld.RedDotMgr:UnBindRedDotRenderer(self._redDotKey)
    self._redDotKey = nil
  end
end

function this:refresh()
  self:unbindRedDot()
  local heroId = self.bind.heroId
  if self.bind.type and self.bind.isPreview == false then
    self.bind.img_staticIcon = string.format("UI/Atlas/Accessory/tex_equipment_btn_newempty%s.png", tostring(self.bind.type))
    self._redDotKey = string.format("HeroAccessorySlot_%s_%s", heroId, self.bind.type)
    AzurWorld.RedDotMgr:BindRedDotRenderer(self._redDotKey, self.bindComponents.reddotNormal.gameObject)
  else
    self.bindComponents.reddotNormal.gameObject:SetActive(false)
  end
end

function this:getPosState(type, state)
  self.bind.go_animRoot = state
  self.bind.go_animRoot_Empty = not state
end

return this
