using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Color("FBFF88")]
[Name("通用玩法 获取玩法内对象", 0)]
[Category("世界/玩法")]
[Description("有Tag按和index查找，没Tag直接index查找;")]
public class GetPlayableEntity : WorldFlowNode
{
	private ValueInput<int> m_puzzleObjectId;

	private ValueInput<bool> m_WaitCreated;

	private int m_entityId;

	private List<int> m_EntityIds = new List<int>();

	private ValueInput<int> m_Index;

	private ValueInput<string> m_Tag;

	public override string name => "获取玩法内对象";

	protected override void RegisterPorts()
	{
		m_Index = AddValueInput<int>("Index");
		m_Tag = AddValueInput<string>("Tag");
		AddValueOutput("Entity", () => GetEntity());
		AddValueOutput("EntityId", () =>
		{
			EntityHandle entityHandle = GetEntity();
			return (entityHandle != null && entityHandle.IsValid()) ? entityHandle.entity.data.entityId : 0;
		});
		AddValueOutput("所有满足Tag的EntityId", () =>
		{
			GetEntity();
			return m_EntityIds;
		});
	}

	private EntityHandle GetEntity()
	{
		m_EntityIds.Clear();
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return null;
		}
		IPlayableObject iPlayableObject = GetIPlayableObject(playableUnit);
		EntityHandle entityHandle = HandleEnemyGroup(iPlayableObject);
		if (entityHandle != null)
		{
			return entityHandle;
		}
		if (iPlayableObject.TryGetWorldEntity(out var entityHandle2))
		{
			return entityHandle2;
		}
		return null;
	}

	private IPlayableObject GetIPlayableObject(PlayableUnit playableUnit)
	{
		if (string.IsNullOrEmpty(m_Tag.value))
		{
			return playableUnit.FindIPlayableObject(m_Index.value);
		}
		List<IPlayableObject> value;
		using (AzurCollectionPool<List<IPlayableObject>, IPlayableObject>.Get(out value))
		{
			playableUnit.FindIPlayableObjects(m_Tag.value, ref value);
			foreach (IPlayableObject item in value)
			{
				if (item.TryGetWorldEntity(out var entityHandle))
				{
					m_EntityIds.Add(entityHandle.entity.data.entityId);
				}
			}
			if (m_Index.value < 0 && value.Count > 0)
			{
				return value.get_Item(0);
			}
			return value.SafeGetData(m_Index.value);
		}
	}

	private EntityHandle HandleEnemyGroup(IPlayableObject iPlayableObject)
	{
		if (iPlayableObject == null)
		{
			return null;
		}
		if (!iPlayableObject.TryGetEnemyGroupUnit(out var enemyGroupUnit))
		{
			return null;
		}
		EnemyUnit enemyUnit = enemyGroupUnit.GetEnemyUnitList().First();
		m_EntityIds = new List<int> { enemyUnit.EntityID };
		return enemyUnit.Entity;
	}
}
