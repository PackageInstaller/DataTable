using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityVisibleData : IClass
{
	public enum EEntityVisibleSourceType
	{
		None,
		Debug,
		WorldControl,
		WorldUnitControl,
		StonePot,
		SpecialStateBehavior,
		PetEntitySelfControl,
		PetEntitySolveEffectEx,
		SupStoryManager,
		MonsterCatch,
		AnimatorTimelineSpecialStateBehavior,
		Formation,
		BattlePerformance,
		HideTargetBehavior,
		PhotoPlayManager,
		DefaultAvatarSystem,
		SupStoryActionManager,
		SummonSkillShow,
		ResetEntity,
		PreloadMount,
		KiBoOperateLogic,
		PopperParty,
		KiBoCardSwitch,
		PetControlHero,
		KiboPerformance,
		DisableRemoteSync,
		EggTakeup,
		OnLookTimeline,
		PetDuelSettlement
	}

	public struct EntityVisibleStruct
	{
		public EEntityVisibleSourceType sourceType;

		public int priority;

		public int count;

		public bool flag;
	}

	private bool m_show = true;

	private int m_index;

	public List<EntityVisibleStruct> entityVisibleStructs { get; private set; } = new List<EntityVisibleStruct>();

	public bool show
	{
		get
		{
			return m_show;
		}
		private set
		{
			m_show = value;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OperatorStruct(EEntityVisibleSourceType sourceType, bool flag, int priority = 0, int operaCount = 1)
	{
		bool flag2 = false;
		if (entityVisibleStructs.Count > 0)
		{
			for (int num = entityVisibleStructs.Count - 1; num >= 0; num--)
			{
				if (entityVisibleStructs.get_Item(num).sourceType == sourceType && priority == entityVisibleStructs.get_Item(num).priority)
				{
					int count = entityVisibleStructs.get_Item(num).count;
					if (flag)
					{
						count = ((!entityVisibleStructs.get_Item(num).flag) ? (count - operaCount) : (count + operaCount));
					}
					else
					{
						count = (entityVisibleStructs.get_Item(num).flag ? (count - operaCount) : (count + operaCount));
					}
					if (count == 0)
					{
						entityVisibleStructs.RemoveAt(num);
					}
					else
					{
						EntityVisibleStruct value = entityVisibleStructs.get_Item(num);
						value.count = count;
						entityVisibleStructs.set_Item(num, value);
					}
					flag2 = true;
					break;
				}
			}
		}
		if (!flag2)
		{
			EntityVisibleStruct item = new EntityVisibleStruct
			{
				priority = priority,
				sourceType = sourceType,
				flag = flag,
				count = 1
			};
			entityVisibleStructs.Add(item);
		}
		if (entityVisibleStructs.Count > 0 && entityVisibleStructs.get_Item(0).priority < priority)
		{
			entityVisibleStructs.Sort(SortEntityVisibleStruct);
		}
		RefreshShowData();
	}

	private int SortEntityVisibleStruct(EntityVisibleStruct x, EntityVisibleStruct y)
	{
		if (y.priority <= x.priority)
		{
			return -1;
		}
		return 1;
	}

	private void RefreshShowData()
	{
		if (entityVisibleStructs.Count > 0 && entityVisibleStructs.get_Item(0).priority > 0)
		{
			show = true;
			int priority = entityVisibleStructs.get_Item(0).priority;
			for (int i = 0; i < entityVisibleStructs.Count; i++)
			{
				if (entityVisibleStructs.get_Item(i).priority == priority && !entityVisibleStructs.get_Item(i).flag)
				{
					show = false;
					break;
				}
			}
			return;
		}
		show = true;
		for (int j = 0; j < entityVisibleStructs.Count; j++)
		{
			if (!entityVisibleStructs.get_Item(j).flag)
			{
				show = false;
				break;
			}
		}
	}

	public void ClearSourceType(EEntityVisibleSourceType sourceType, int priority = 0)
	{
		for (int i = 0; i < entityVisibleStructs.Count; i++)
		{
			if (entityVisibleStructs.get_Item(i).sourceType == sourceType && entityVisibleStructs.get_Item(i).priority == priority)
			{
				entityVisibleStructs.RemoveAt(i);
				break;
			}
		}
		RefreshShowData();
	}

	public void ClearEntityVisibleStruct()
	{
		entityVisibleStructs.Clear();
		RefreshShowData();
	}

	public bool CheckSourceType(EEntityVisibleSourceType sourceType, int priority = 0)
	{
		for (int i = 0; i < entityVisibleStructs.Count; i++)
		{
			if (entityVisibleStructs.get_Item(i).sourceType == sourceType && entityVisibleStructs.get_Item(i).priority == priority)
			{
				return entityVisibleStructs.get_Item(i).flag;
			}
		}
		return true;
	}

	public int GetSourceTypeCount(EEntityVisibleSourceType sourceType, out bool flag, int priority = 0)
	{
		flag = false;
		for (int i = 0; i < entityVisibleStructs.Count; i++)
		{
			if (entityVisibleStructs.get_Item(i).sourceType == sourceType && entityVisibleStructs.get_Item(i).priority == priority)
			{
				flag = entityVisibleStructs.get_Item(i).flag;
				return entityVisibleStructs.get_Item(i).count;
			}
		}
		flag = true;
		return 0;
	}

	public void OnReset()
	{
		m_index = 0;
		entityVisibleStructs.Clear();
		RefreshShowData();
	}
}
