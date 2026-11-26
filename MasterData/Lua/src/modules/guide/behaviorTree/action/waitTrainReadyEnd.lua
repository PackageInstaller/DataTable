local this = L_BevTree:registClass("guide.waitTrainReadyEnd", L_BevTree.action)

function this:execute()
  local scenarioManager = AzurWorld.scenarioManager
  local stateMachine = scenarioManager and scenarioManager.StateMachine
  if stateMachine and stateMachine.curStateType == CS.Lens.Gameplay.Scenario.EStateType.StateTrainReady then
    return L_BevTree.taskResult.Running
  end
  return L_BevTree.taskResult.Success
end

return this
