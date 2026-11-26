using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Table;

public struct TDSkillsubLogic
{
	public int rowOffset;

	public int skillId => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 0);

	public int skillLogicType => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> skillTag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 2));

	public string petSkillLogicTag => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString petSkillLogicTagVStr => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 3);

	public List<int> skillValidityCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> cleanupElementsOnSkillEnd => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 5));

	public float kiBoAttackSp => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 6);

	public int kiBoInitialSp => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 7);

	public int kiBoSpMax => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 8);

	public int kiBoCoolDownDefault => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 9);

	public int kiBoVersusCoolDown => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 10);

	public int coolDown => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 11);

	public int mountCoolDown => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 12);

	public int rndCoolDownMax => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 13);

	public int coolDownHint => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 14);

	public int coolDownCount => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 15);

	public int coolDownDefault => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 16);

	public int rndCoolDownDefaultMax => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 17);

	public int coolDownCountDefault => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 18);

	public int spCost => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 19);

	public int startSkillListShape => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 20);

	public List<float> startSkillListParameter => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 21));

	public List<float> startSkillListOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 22));

	public int targetType => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 23);

	public List<int> battleLockPriority => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 24));

	public List<int> worldLockPriority => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 25));

	public List<int> lockCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 26));

	public float lockRange => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 27);

	public float lockRangeAngle => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 28);

	public float lockAlertRange => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 29);

	public float lockAngle => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 30);

	public List<int> lockTargetSortType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 31));

	public float worldLockRange => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 32);

	public float worldLockRangeAngle => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 33);

	public float worldLockAngle => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 34);

	public int allowSprint => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 35);

	public float sprintMin => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 36);

	public float sprintMax => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 37);

	public int directionType => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 38);

	public int indicator => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 39);

	public List<int> indicatorValue => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 40));

	public int conditionType => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 41);

	public List<int> conditionValue => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 42));

	public int inputTriggerType => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 43);

	public int holdTriggerTime => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 44);

	public int priority => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 45);

	public int castPriority => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 46);

	public int castPriorityWeight => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 47);

	public float attackCheckMinDirection => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 48);

	public float attackCheckMaxDirection => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 49);

	public float attackCheckAngleL => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 50);

	public float attackCheckAngleR => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 51);

	public float useDirection => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 52);

	public int selfCDGroup => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 53);

	public int selfCD => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 54);

	public int publicCDGroup => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 55);

	public int publicCD => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 56);

	public int gCD => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 57);

	public int aiToken => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 58);

	public int aiTokenResetCD => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 59);

	public int aiTokenType => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 60);

	public List<string> petWorkPos => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 61));

	public int emotionIndex => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 62);

	public int streamLoadPriority => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetInt(rowOffset, 63);

	public float kiboNestCoopScale => TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetFloat(rowOffset, 64);

	public List<int> nestCoopIgnoreEntity => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 65));

	public List<float> lockAlertRangeY => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetInstance().GetVString(rowOffset, 66));

	public List<int> GetSkillTag()
	{
		return skillTag;
	}

	public List<int> GetBattleLockPriority()
	{
		return battleLockPriority;
	}

	public List<int> GetWorldLockPriority()
	{
		return worldLockPriority;
	}

	public List<int> GetLockCondition()
	{
		return lockCondition;
	}

	public List<int> GetIndicatorValue()
	{
		return indicatorValue;
	}

	public List<int> GetConditionValue()
	{
		return conditionValue;
	}

	public Dictionary<int, float> GetPetSkillLogicTag()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(petSkillLogicTagVStr);
	}

	public List<int> GetSkillValidityCondition()
	{
		return skillValidityCondition;
	}

	public List<int> GetLockTargetSortType()
	{
		return lockTargetSortType;
	}

	public List<float> GetStartSkillListParameter()
	{
		return startSkillListParameter;
	}

	public List<float> GetStartSkillListOffset()
	{
		return startSkillListOffset;
	}

	public List<int> GetCleanupElementsOnSkillEndCache()
	{
		return cleanupElementsOnSkillEnd;
	}

	public EEntityTypeFilter GetNestCoopIgnoreEntityFilter()
	{
		EEntityTypeFilter eEntityTypeFilter = EEntityTypeFilter.NONE;
		for (int i = 0; i < nestCoopIgnoreEntity.Count; i++)
		{
			switch (nestCoopIgnoreEntity.get_Item(i))
			{
			case 1:
				eEntityTypeFilter |= EEntityTypeFilter.Player;
				break;
			case 2:
				eEntityTypeFilter |= EEntityTypeFilter.Hero;
				break;
			case 3:
				eEntityTypeFilter |= EEntityTypeFilter.DefenseTower;
				break;
			case 4:
				eEntityTypeFilter |= EEntityTypeFilter.BaseTower;
				break;
			}
		}
		return eEntityTypeFilter;
	}

	public void GetSkillWorkPara(out string nodeName, out float distance, out bool isUseScale)
	{
		nodeName = null;
		distance = 0f;
		isUseScale = false;
		if (petWorkPos.Count >= 3)
		{
			nodeName = petWorkPos.get_Item(0);
			distance = float.Parse(petWorkPos.get_Item(1));
			isUseScale = int.Parse(petWorkPos.get_Item(2)) == 1;
		}
	}

	public static bool operator ==(TDSkillsubLogic left, TDSkillsubLogic right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSkillsubLogic left, TDSkillsubLogic right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSkillsubLogic? left, TDSkillsubLogic? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDSkillsubLogic? left, TDSkillsubLogic? right)
	{
		return !(left == right);
	}
}
