using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;

namespace Azur.Gameplay.Abyss;

public class AbyssLevelController : AbyssBaseController
{
	public override void OnCreate()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, OnScenePrepared);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnScenePrepared);
	}

	public override void OnDispose()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, OnScenePrepared);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnScenePrepared);
	}

	private void OnScenePrepared(EGameFlowEvent eventEnum, VarList args)
	{
	}
}
