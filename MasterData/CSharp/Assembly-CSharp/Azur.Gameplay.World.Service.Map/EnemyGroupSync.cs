using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public class EnemyGroupSync : SyncData
{
	public List<int> VisibleEnemies { get; protected set; }

	public List<int> AllEnemies { get; protected set; }

	public int SpecialIndex { get; protected set; }

	public int SpecialType { get; protected set; }

	public int SpecialValue { get; protected set; }

	public int ColorfulId { get; protected set; }

	public List<uint[]> MonsterRandPropSkills { get; protected set; }

	public bool HaveSpecial
	{
		get
		{
			if (SpecialValue > 0 && SpecialIndex >= 0)
			{
				return SpecialIndex < VisibleEnemies.Count;
			}
			return false;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		VisibleEnemies?.Clear();
		VisibleEnemies = null;
		AllEnemies?.Clear();
		AllEnemies = null;
		SpecialIndex = -1;
		SpecialType = 0;
		SpecialValue = 0;
		ColorfulId = 0;
		MonsterRandPropSkills?.Clear();
		MonsterRandPropSkills = null;
	}

	public override void GenDefault()
	{
		base.GenDefault();
		VisibleEnemies?.Clear();
		VisibleEnemies = null;
		AllEnemies?.Clear();
		AllEnemies = null;
		SpecialIndex = -1;
		SpecialType = 0;
		SpecialValue = 0;
		ColorfulId = 0;
		MonsterRandPropSkills?.Clear();
		MonsterRandPropSkills = null;
	}

	public override void ParseExpand(WorldObj.ExpandData expandData)
	{
		VisibleEnemies = new List<int>();
		WorldObj.BattleGroup battleGroup = expandData.battleGroup;
		if (battleGroup == null)
		{
			MJLog.LogError("[服务器下发怪物组数据为空] 怪物组 WorldMapId : {0} MapId : {1}", worldMapId, mapId);
			return;
		}
		if (MonsterRandPropSkills == null)
		{
			MonsterRandPropSkills = new List<uint[]>();
		}
		else
		{
			MonsterRandPropSkills.Clear();
		}
		if (battleGroup.monsters != null)
		{
			for (int i = 0; i < battleGroup.monsters.Count; i++)
			{
				uint[] array = battleGroup.monsters.get_Item(i)?.randPropSkills;
				MonsterRandPropSkills.Add((array != null && array.Length != 0) ? ((uint[])array.Clone()) : null);
			}
		}
		if (battleGroup.worldIndexes == null)
		{
			return;
		}
		for (int j = 0; j < battleGroup.worldIndexes.Length; j++)
		{
			VisibleEnemies.Add((int)battleGroup.worldIndexes[j]);
		}
		if (GetGroupCustomAppearanceData(out var customData))
		{
			SpecialIndex = customData.specialIndex;
			SpecialType = customData.specialType;
			SpecialValue = customData.color;
			ColorfulId = customData.colorful;
		}
		else
		{
			SpecialIndex = (int)battleGroup.specialIndex;
			SpecialType = (int)battleGroup.specialType;
			SpecialValue = (int)battleGroup.color;
			ColorfulId = (int)battleGroup.colorful;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data != null && data.referObject)
		{
			return;
		}
		bool flag = true;
		if (SpecialType != 0)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterDataAdd, VarList.Get() < worldMapId);
			flag = false;
		}
		if (data != null && data.expandParams.ContainsKey("specialRandomBornPos"))
		{
			AzurWorld.service.map.MarkObjectActiveState(worldMapId, isActive: true);
			if (flag)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterDataAdd, VarList.Get() < worldMapId);
			}
		}
	}

	private bool GetGroupCustomAppearanceData(out EnemyGroupCustomAppearanceData customData)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data == null)
		{
			customData = default;
			return false;
		}
		return EnemyCustomizationUtility.GetGroupCustomAppearanceData(data.expandId, out customData);
	}
}
