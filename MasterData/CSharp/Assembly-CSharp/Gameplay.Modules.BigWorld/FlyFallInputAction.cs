using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld;

public class FlyFallInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnMainFlyFall(isPress);
	}

	public void OnMainFlyFall(bool isPress)
	{
		Lens.Gameplay.Modules.BigWorld.Entity entity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity;
		if (entity != null)
		{
			if (isPress)
			{
				m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
				entity.state.globalData.flyVerticalDir = -1;
			}
			else if (entity.state.globalData.flyVerticalDir == -1)
			{
				m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
				entity.state.globalData.flyVerticalDir = 0;
			}
		}
	}
}
