using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using GamePlay;
using cfg.common;

namespace CSnap.Client;

public class ClientDropItemSystem : MonoUpdateSystemBase<Game>
{
	private Dictionary<uint, int> dropShowEntityIdList = new Dictionary<uint, int>(50);

	private Dictionary<uint, int> dropAddEntityIdList = new Dictionary<uint, int>(100);

	private List<uint> dropRemoveEntityIdList = new List<uint>(100);

	public ClientDropItemSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1008);
	}

	public override void MonoUpdate(float deltaTime)
	{
		uint localRoleEntityId = GetWorld().GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (localRoleEntityId == 0)
		{
			return;
		}
		Entity entity = GetWorld().GetEntity(localRoleEntityId);
		if (entity == null)
		{
			return;
		}
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		float3 logicPos = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		bool flag = false;
		if (PawnUtil.IsDead(entity))
		{
			if (dropRemoveEntityIdList.Count > 0)
			{
				flag = true;
			}
		}
		else
		{
			Entity[] array = entities;
			foreach (Entity entity2 in array)
			{
				DropItemShowDataComponent component = entity2.GetComponent<DropItemShowDataComponent>();
				if (!component.DropItemChangeData.CanPickUp)
				{
					continue;
				}
				if (component.FollowEntityID != 0)
				{
					if (dropShowEntityIdList.ContainsKey(entity2.ID))
					{
						dropRemoveEntityIdList.Add(entity2.ID);
					}
				}
				else
				{
					if (component.DropItemChangeData.DropItemWay != EDropItemWayEnum.HUDClickGet)
					{
						continue;
					}
					DropItemNetDataComponent component2 = entity2.GetComponent<DropItemNetDataComponent>();
					DropItemConfig dropItemConfig = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig.Get(component2.DropItemId);
					if (math.distance(logicPos, entity2.GetComponent<TransformPositionComponent>().LogicPosition) <= (float)dropItemConfig.CheckRadius)
					{
						if (!dropShowEntityIdList.ContainsKey(entity2.ID))
						{
							dropAddEntityIdList.Add(entity2.ID, component2.DropItemId);
						}
					}
					else if (dropShowEntityIdList.ContainsKey(entity2.ID))
					{
						dropRemoveEntityIdList.Add(entity2.ID);
					}
				}
			}
			flag = dropAddEntityIdList.Count > 0 || dropRemoveEntityIdList.Count > 0;
		}
		if (!flag)
		{
			return;
		}
		foreach (uint dropRemoveEntityId in dropRemoveEntityIdList)
		{
			dropShowEntityIdList.Remove(dropRemoveEntityId);
		}
		foreach (KeyValuePair<uint, int> dropAddEntityId in dropAddEntityIdList)
		{
			dropShowEntityIdList.Add(dropAddEntityId.Key, dropAddEntityId.Value);
		}
		if (dropShowEntityIdList.Count > 0 && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DropItemBtnHudPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("DropItemBtnHudPanelController");
		}
		Signals.Get<DropItemListAllSignal>().Dispatch(dropShowEntityIdList);
		dropRemoveEntityIdList.Clear();
		dropAddEntityIdList.Clear();
	}
}
