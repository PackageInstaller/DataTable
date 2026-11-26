local this = L_BevTree:registClass("guide.waitKiboArenaCardSelect", L_BevTree.action)

function this:param()
  self.cardIndex = 0
end

function this:parse()
  self.cardIndex = self:getParam("cardIndex", true) or 0
end

function this:onEnter()
  self.result = L_BevTree.taskResult.Running
  self.listening = true
  self.onSelectHandle = handler(self, self.onCardSelected)
  AzurWorld.KiboArenaSystemMgr:RegisterEvent(C_EKiboArenaSystemEvent.ShowKiboDescription, self.onSelectHandle)
  AzurWorld.KiboArenaSystemMgr:Dispatch(C_EKiboArenaSystemEvent.RefreshCardListSelect)
end

function this:onCardSelected(_, varList)
  if not self.listening or self.result ~= L_BevTree.taskResult.Running or varList == nil then
    return
  end
  local index = varList:GetInt(0)
  local cardInfo = varList:GetObject(2)
  if index == self.cardIndex and cardInfo ~= nil then
    self.result = L_BevTree.taskResult.Success
  end
end

function this:execute()
  return self.result
end

function this:onFinish()
  self.listening = false
  if self.onSelectHandle ~= nil then
    AzurWorld.KiboArenaSystemMgr:UnregisterEvent(C_EKiboArenaSystemEvent.ShowKiboDescription, self.onSelectHandle)
    self.onSelectHandle = nil
  end
end

this.onReset = this.onFinish
this.onDestroy = this.onFinish
this.onSuspend = this.onFinish
return this
