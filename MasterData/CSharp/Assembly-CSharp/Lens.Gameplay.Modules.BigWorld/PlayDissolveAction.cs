using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayDissolveAction : EntityAction
{
	public bool isShow { get; set; }

	public float dissolveTime { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		if (m_entity.IsValid())
		{
			using (DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>())
			{
				dissolveArgs.dissolveTime = dissolveTime;
				dissolveArgs.isShow = isShow;
				m_entity.entity.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
			}
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
