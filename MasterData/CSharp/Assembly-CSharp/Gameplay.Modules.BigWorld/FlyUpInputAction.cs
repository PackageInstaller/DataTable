using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Gameplay.Modules.BigWorld;

public class FlyUpInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		SwitchFlyMountLogic(isPress);
		OnMainFlyUp(isPress);
	}

	private void OnMainFlyUp(bool isPress)
	{
		FlyUpLogic(isPress);
	}

	private void SwitchFlyMountLogic(bool isPress)
	{
		if (isPress)
		{
			if (AzurWorld.mountMgr.CheckLongPressSwitchFly())
			{
				AzurWorld.mountMgr.SetLongPressFlyTimer();
			}
		}
		else
		{
			AzurWorld.mountMgr.StopLongPressSwitchFlyTimer();
		}
	}

	private void FlyUpLogic(bool isPress)
	{
		Lens.Gameplay.Modules.BigWorld.Entity entity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity;
		if (entity == null)
		{
			return;
		}
		bool flag = WorldHelper.IsInFlyForbidArea();
		if (entity.data.entityType == EEntityType.Mount)
		{
			if (!(entity is MountEntity mountEntity))
			{
				return;
			}
			WorldMapPlayerMountStatusType mountStatus = mountEntity.data.mountStatus;
			bool flag2 = mountStatus == WorldMapPlayerMountStatusType.WmpmstFly || mountStatus == WorldMapPlayerMountStatusType.WmpmstHookfly;
			if (flag & flag2)
			{
				if (isPress)
				{
					WorldAdapter.ShowFlyMsg("ui_notice_mount_fly", isWordsKey: true);
				}
				return;
			}
		}
		else if (flag)
		{
			return;
		}
		if (isPress)
		{
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			entity.state.globalData.flyVerticalDir = 1;
		}
		else if (entity.state.globalData.flyVerticalDir == 1)
		{
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			entity.state.globalData.flyVerticalDir = 0;
		}
	}
}
