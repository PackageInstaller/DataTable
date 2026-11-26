local runner = class("jumpBevTreeRunner")
local commonJumpTpl = L_GameTpl:getCommonJumpTpl()

function runner:ctor()
  self._curBevTree = nil
  self._curJumpId = nil
  
  function self._updateHandler()
    self:update()
  end
end

function runner:initialize()
end

function runner:onJumpComplete(jumpId)
  local tpl = commonJumpTpl:getTplById(jumpId)
  if not tpl or not tpl.bavTreePath then
    return
  end
  local path = L_Config:getPathByHash(tpl.bavTreePath)
  if string.isEmpty(path) then
    return
  end
  print(string.format("TestJump:%s", path))
  if self._curBevTree then
    self:stop()
  end
  local jsonHandle = C_LuaUtility.LoadRawTextSync(path)
  print("TestJump1")
  if string.isEmpty(jsonHandle) then
    C_MJLog.LogError(string.format("jumpBevTree load failed: jumpId=%d path=%s", jumpId, tostring(path)))
    return
  end
  local bevTree = L_BevTree:generateBevTree()
  bevTree:initialize(jsonHandle, {isJump = true})
  bevTree.jsonPath = path
  self._curBevTree = bevTree
  self._curJumpId = jumpId
  self:enableUpdate()
  C_MJLog.LogInfo(string.format("jumpBevTree start: jumpId=%d path=%s", jumpId, tostring(path)))
end

function runner:update()
  if not self._curBevTree then
    return
  end
  if L_GuideManager:isGuideOnRunning() then
    self:stop()
    return
  end
  self._curBevTree:onUpdate(C_Time.deltaTime)
  if self._curBevTree.isFinish then
    C_MJLog.LogInfo(string.format("jumpBevTree finish: jumpId=%d", self._curJumpId))
    self:stop()
  end
end

function runner:stop()
  if self._curBevTree then
    self._curBevTree:onDestroy()
    self._curBevTree = nil
    self._curJumpId = nil
    self:disableUpdate()
  end
end

function runner:enableUpdate()
  C_UpdateSource.AddUpdateEventHandler(self._updateHandler, "jumpBevTreeRunner.update")
end

function runner:disableUpdate()
  C_UpdateSource.RemoveUpdateEventHandler(self._updateHandler)
end

function runner:dispose()
  self:stop()
end

return runner
