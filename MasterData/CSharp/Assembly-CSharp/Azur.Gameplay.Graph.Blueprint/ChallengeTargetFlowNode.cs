using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

public abstract class ChallengeTargetFlowNode : WorldFlowNode
{
	protected ChallengeOperateHandle m_ChallengeHandle;

	protected ChallengeMutexKey ChallengeKey => ChallengeHelper.GetSourceKey(graph.graphTarget?.GetTarget<PlayableUnit>(), graph.GetInstanceID());

	protected ChallengeOperateHandle ChallengeHandle
	{
		get
		{
			if (m_ChallengeHandle.Version == 0L)
			{
				return AzurWorld.ChallengeMgr.GetOperateHandle(ChallengeKey);
			}
			return m_ChallengeHandle;
		}
	}

	protected override void OnStart()
	{
		m_ChallengeHandle = default;
		base.OnStart();
	}
}
