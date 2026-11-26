using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class ToggleObstacleCrossingAction : BaseCommonAction
{
	protected override void OnExecute()
	{
		ToggleObstacleCrossingData toggleObstacleCrossingData = GetConfigData<ToggleObstacleCrossingData>();
		if (toggleObstacleCrossingData == null)
		{
			MJLog.LogError("[ToggleObstacleCrossingAction] actionData 为空，无法设置攀墙跳开关");
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (toggleObstacleCrossingData.onlyMainPlayer && !CheckIsMainPlayerTriggered())
		{
			SetStatus(ECommonActionStatus.Success);
			return;
		}
		if (m_CommonBlackBoard.GetValue<int>("entityId", out var value))
		{
			EntityHandle entity = EntityManager.GetEntity(value);
			if (entity != null && entity.entity is AliveEntity aliveEntity)
			{
				aliveEntity.data.characterControlProperty.openObstacleCrossing = toggleObstacleCrossingData.isOpen;
				SetStatus(ECommonActionStatus.Success);
				return;
			}
		}
		if (m_CommonBlackBoard.GetValue<List<IAreaUint>>("listIAreaUnit", out var value2) && value2 != null)
		{
			foreach (IAreaUint item in value2)
			{
				if (item is AliveEntity aliveEntity2)
				{
					aliveEntity2.data.characterControlProperty.openObstacleCrossing = toggleObstacleCrossingData.isOpen;
				}
			}
			SetStatus(ECommonActionStatus.Success);
		}
		else
		{
			MJLog.LogError("[ToggleObstacleCrossingAction] 无法从黑板获取有效的触发对象");
			SetStatus(ECommonActionStatus.Fail);
		}
	}

	private bool CheckIsMainPlayerTriggered()
	{
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || heroEntity.data == null)
		{
			return false;
		}
		int entityId = heroEntity.data.entityId;
		if (m_CommonBlackBoard.GetValue<int>("entityIdTarget", out var value))
		{
			return value == entityId;
		}
		if (m_CommonBlackBoard.GetValue<int>("entityId", out var value2))
		{
			return value2 == entityId;
		}
		if (m_CommonBlackBoard.GetValue<List<IAreaUint>>("listIAreaUnit", out var value3))
		{
			if (value3 != null)
			{
				foreach (IAreaUint item in value3)
				{
					if (item is HeroEntity { data: not null } heroEntity2 && heroEntity2.data.entityId == entityId)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}
}
