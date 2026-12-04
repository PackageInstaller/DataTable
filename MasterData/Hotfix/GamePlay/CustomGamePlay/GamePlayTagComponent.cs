using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class GamePlayTagComponent : BaseComponent
{
	public GamePlayTagContainerCfg m_GamePlayTagContainer = new GamePlayTagContainerCfg();

	public override void OnReset()
	{
		m_GamePlayTagContainer.Reset();
	}
}
