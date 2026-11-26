local this = class("moduleIllustrateLibraryBook", G_UIModuleBase)

function this.bind()
  return {}
end

function this:getCsModule()
  if self._csModule == nil and self.gameObject ~= nil then
    self._csModule = CS.Lens.Gameplay.UI.moduleIllustrateLibraryBook.AttachForLua(self.gameObject)
  end
  return self._csModule
end

function this:tryInitCsModule()
  if not self._pendingInit then
    return
  end
  local csModule = self:getCsModule()
  if csModule then
    self._pendingInit = false
    csModule:InitPageForLua()
  end
end

function this:initPage()
  self._pendingInit = true
  self:tryInitCsModule()
  self.isClose = false
  self.closeFunc = nil
end

function this:open()
  self.isClose = false
  self:tryInitCsModule()
end

function this:close()
  self:BeforeClose()
  this.super.close(self)
end

function this:BeforeClose()
  self._pendingInit = false
  if self._csModule then
    self._csModule:OnLuaShellClose()
  end
end

function this:setCloseFunc(closeFunc)
  self.closeFunc = closeFunc
end

function this:closeExpose()
  if self.isClose == true then
    return
  end
  if self.closeFunc then
    self.closeFunc()
  else
    L_UI:close(self.pageName)
  end
  self.isClose = true
end

function this:escHandle()
  self:closeExpose()
end

return this
