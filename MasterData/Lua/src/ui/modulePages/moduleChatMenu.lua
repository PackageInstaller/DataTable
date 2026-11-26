local this = class("moduleChatMenu", G_UIModuleBase)

function this:ctor(...)
  this.super.ctor(self, ...)
  self.data = {selectType = nil, checkTypeFunc = nil}
end

function this.bind()
  return {
    selectTab = -1,
    scrollList_type = {
      moduleName = "modulePages/cellChatTypeMenu"
    }
  }
end

function this.methods()
  return {
    scrollList_type = {
      onClick_select = function(self, type)
        self.data.checkTypeFunc(type)
        self:setType(type)
        self:setTypeListActive()
        self.bind.selectTab = type
      end
    },
    onTabId = function(self, id)
      if self._suppressFirstCallback then
        self._suppressFirstCallback = false
        if self.data.checkTypeFunc then
          self.data.checkTypeFunc(id)
        end
        self:setType(id)
        self:setTypeListActive()
        return
      end
      if self.data.checkTypeFunc then
        self.data.checkTypeFunc(id)
      end
      self:setType(id)
      self:setTypeListActive()
    end
  }
end

function this:open()
  this.super.open(self)
end

function this:close()
  this.super.close(self)
end

function this:initModule(typeList, defaultSelectType, func)
  self.data.checkTypeFunc = func
  self.data.selectType = defaultSelectType
  self:initTypeList(typeList)
  self._suppressFirstCallback = true
  self.bind.selectTab = defaultSelectType
  self:setTypeListActive()
end

function this:initTypeList(typeList)
  local tmp = {}
  for i, v in pairs(typeList) do
    table.insert(tmp, {
      id = v.type,
      type = v.type,
      img_icon_normal = v.icon,
      img_icon_active = v.icon,
      reddotKey = v.reddotKey,
      txt_label = v.label,
      txt_lableSelect = v.label
    })
  end
  self.bind.scrollList_type:clear()
  self.bind.scrollList_type:insert_array(tmp)
end

function this:setType(type)
  if type ~= self.data.selectType then
    L_AudioUtil.playSound("Play_SFX_System_UI_Friends_LeftSwitch_Show")
  end
  self.data.selectType = type
  self.bind.selectTab = type
end

function this:setTypeListActive()
  for i = 1, #self.bind.scrollList_type do
    local active = false
    if self.bind.scrollList_type:getValue(i, "type") == self.data.selectType then
      active = true
    end
    self.bind.scrollList_type:change(i, {
      go_active = active,
      go_normal = not active
    })
  end
end

return this
