using System.Collections.Generic;
using Azur.Gameplay.Config;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterData : WorldEntityData, IMultipleHpInfoHandlerOwner
{
	public struct BreakCombinePlayerInfo
	{
		public ulong playerUuid;

		public ulong heroUUID;

		public uint heroId;
	}

	public enum ECatchType
	{
		None = -1,
		Normal,
		FierceMonster,
		StoryEnemy,
		God,
		Max
	}

	public EMonsterType monsterType { get; private set; }

	public TDEnemy config { get; private set; }

	public MonsterCatchProperty catchProperty { get; private set; }

	public WorldProperty worldProperty { get; private set; }

	public int lookAtCameraIndex { get; set; }

	public int flashParamMediaPackId { get; set; }

	public bool IsWeaknessPointBreak { get; set; }

	public int WeaknessPointIdx { get; set; } = -1;

	public float WeaknessIdxCoolDownTime { get; set; }

	public bool IsJointStrikeSkillLocked { get; set; }

	public bool IsReleaseJointStrike { get; set; }

	public bool IsJointStrikeRequesting { get; set; }

	public HashSet<ulong> JointStrikeHeros { get; set; } = new HashSet<ulong>(4);

	public ulong EnterBreakStateStartTime { get; set; }

	public ulong ServerCoolDownEndTime { get; set; }

	public ulong TeamCombineCoolDownEndTime { get; private set; }

	public EMonsterCreateState createState { get; private set; }

	public bool IsInBreakCombineState { get; set; }

	public int BreakCombinePlayerNum { get; set; }

	public ulong BreakCombineCoolDownEndTime { get; private set; }

	private List<BreakCombinePlayerInfo> BreakCombineTriggeredPlayers { get; set; } = new List<BreakCombinePlayerInfo>(4);

	public bool IsBreakCombineFinished { get; set; }

	public bool IsWorldMonster { get; private set; }

	public EnemyGroupUnit BelongGroup => BelongUnit?.BelongGroup;

	public EnemyUnit BelongUnit { get; private set; }

	public int EnemyPackId { get; private set; }

	public float CorpseTimeOverride { get; private set; }

	public bool HasCorpseTimeOverride => CorpseTimeOverride > 0f;

	public EMonsterSpecialType SpecialTypeParam { get; private set; }

	public int SpecialParam { get; private set; }

	public int ColorfulId { get; private set; }

	public bool IsFlash
	{
		get
		{
			if (SpecialTypeParam != EMonsterSpecialType.Flash && SpecialTypeParam != EMonsterSpecialType.FlashAndColor)
			{
				return SpecialTypeParam == EMonsterSpecialType.FlashAndColorful;
			}
			return true;
		}
	}

	public ECatchType CatchType { get; private set; } = ECatchType.None;

	public bool CanBeChosen => CatchType == ECatchType.Normal;

	public bool isAOIManaged { get; private set; }

	public MultipleHpInfoHandler MultipleHpInfoHandler { get; } = new MultipleHpInfoHandler();

	public void SetTeamCombineCoolDownEndTime(ulong teamCombineCoolDownEndTime)
	{
		TeamCombineCoolDownEndTime = teamCombineCoolDownEndTime;
	}

	public void SetMonsterCreateState(EMonsterCreateState monsterCreateState)
	{
		createState = monsterCreateState;
	}

	public void SetBreakCombineCoolDownEndTime(ulong endTime)
	{
		BreakCombineCoolDownEndTime = endTime;
	}

	public bool HasPlayerTriggeredBreakCombine(ulong playerUuid)
	{
		for (int i = 0; i < BreakCombineTriggeredPlayers.Count; i++)
		{
			if (BreakCombineTriggeredPlayers.get_Item(i).playerUuid == playerUuid)
			{
				return true;
			}
		}
		return false;
	}

	public void AddPlayerTriggeredBreakCombine(ulong playerUuid, ulong heroUUID, uint heroId)
	{
		for (int i = 0; i < BreakCombineTriggeredPlayers.Count; i++)
		{
			if (BreakCombineTriggeredPlayers.get_Item(i).playerUuid == playerUuid)
			{
				BreakCombineTriggeredPlayers.set_Item(i, new BreakCombinePlayerInfo
				{
					playerUuid = playerUuid,
					heroUUID = heroUUID,
					heroId = heroId
				});
				return;
			}
		}
		BreakCombineTriggeredPlayers.Add(new BreakCombinePlayerInfo
		{
			playerUuid = playerUuid,
			heroUUID = heroUUID,
			heroId = heroId
		});
	}

	public List<BreakCombinePlayerInfo> GetBreakCombineTriggeredPlayers()
	{
		return BreakCombineTriggeredPlayers;
	}

	public void ResetBreakCombineState()
	{
		IsInBreakCombineState = false;
		BreakCombinePlayerNum = 0;
		BreakCombineCoolDownEndTime = 0uL;
		BreakCombineTriggeredPlayers.Clear();
	}

	public override void OnReset()
	{
		base.OnReset();
		config = default;
		BelongUnit = null;
		EnemyPackId = 0;
		CorpseTimeOverride = 0f;
		SpecialTypeParam = EMonsterSpecialType.Normal;
		SpecialParam = 0;
		ColorfulId = 0;
		lookAtCameraIndex = 0;
		ClearCatchProperty();
		MultipleHpInfoHandler.ClearMultipleHpInfo();
		CatchType = ECatchType.None;
		flashParamMediaPackId = 0;
		WeaknessPointIdx = -1;
		WeaknessIdxCoolDownTime = 0f;
		IsWeaknessPointBreak = false;
		IsJointStrikeSkillLocked = false;
		JointStrikeHeros.Clear();
		IsReleaseJointStrike = false;
		IsJointStrikeRequesting = false;
		EnterBreakStateStartTime = 0uL;
		ServerCoolDownEndTime = 0uL;
		ResetBreakCombineState();
		isAOIManaged = false;
		createState = EMonsterCreateState.None;
	}

	private void InitCatchProperty()
	{
		if (catchProperty == null)
		{
			catchProperty = ClassManager.Get<MonsterCatchProperty>();
		}
		if (!(config == null))
		{
			if (config.TryGetBasePet(out var pet))
			{
				catchProperty.SetCatchPetConfig(pet);
			}
			catchProperty.SetMonsterData(this);
			catchProperty.SetCatchState(MonsterCatchProperty.ECatchState.Normal);
			catchProperty.SetSkillCanCatch(_skillCanCatch: true);
		}
	}

	private void ClearCatchProperty()
	{
		if (catchProperty != null)
		{
			ClassManager.Free(catchProperty);
			catchProperty = null;
		}
	}

	public void SetEnemyType(EMonsterType monsterType)
	{
		this.monsterType = monsterType;
	}

	public void SetConfig(TDEnemy _config)
	{
		config = _config;
		InitCatchProperty();
		if (config.GetElement() != null)
		{
			for (int i = 0; i < config.GetElement().Count; i++)
			{
				elementProperty.SetElementType(config.GetElement().get_Item(i));
			}
		}
	}

	public void SetGroup(EnemyUnit unit)
	{
		BelongUnit = unit;
		SetSubDynamicsPropertyData();
	}

	public void SetWorldProperty(int enemyConfigId, EnemyUnit enemyUnit)
	{
		if (worldProperty == null)
		{
			worldProperty = new WorldProperty();
		}
		int num = 0;
		if (enemyUnit != null)
		{
			TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyUnit.BelongGroup.GroupID);
			if (data != null)
			{
				num = data.GetWorldPropertyByIndex(enemyUnit.ObjIndex);
			}
		}
		if (num == 0)
		{
			TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(enemyConfigId);
			if (data2 != null)
			{
				num = data2.worldPropertyId;
			}
		}
		if (num != 0)
		{
			TDWorldObjProperty data3 = TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>.GetData(num);
			if (null == data3)
			{
				MJLog.LogError(StringTool.Format("找不到WorldProperty配置{0}", num));
			}
			else
			{
				data3.InitPropertyBoard(worldProperty);
			}
		}
	}

	public void SetInWorldMonster(bool isWorldMonster)
	{
		IsWorldMonster = isWorldMonster;
	}

	public void SetAOIManaged(bool value)
	{
		isAOIManaged = value;
	}

	public void SetSpecialParam(int specialTypeParam, int specialColorParam, int colorfulId)
	{
		SpecialTypeParam = (EMonsterSpecialType)specialTypeParam;
		SpecialParam = specialColorParam;
		ColorfulId = colorfulId;
	}

	public void SetCatchType(int uncatchableType)
	{
		if (uncatchableType < -1 || uncatchableType >= 4)
		{
			MJLog.LogError("<EnemyPack>表[uncatchableType]字段填写错误, Enemy表ID: {0}, uncatchableType: {1}", config.id, uncatchableType);
		}
		else
		{
			CatchType = (ECatchType)uncatchableType;
		}
	}

	public void SetEnemyPackId(int enemyPackId)
	{
		EnemyPackId = enemyPackId;
	}

	public void SetCorpseTimeOverride(float value)
	{
		CorpseTimeOverride = Mathf.Max(0f, value);
		SetCorpseTime(CorpseTimeOverride);
	}

	public LangString GetMonsterNameLangString()
	{
		LangString result = config.name;
		TDPet catchPet = catchProperty.catchPet;
		if (catchPet != null)
		{
			if (ColorfulId > 0)
			{
				LangString petNameColorful = catchPet.GetPetNameColorful();
				if (petNameColorful != null)
				{
					result = petNameColorful;
				}
			}
			else if (SpecialParam > 0)
			{
				LangString petNameSp = catchPet.GetPetNameSp(SpecialParam - 1);
				if (petNameSp != null)
				{
					result = petNameSp;
				}
			}
		}
		return result;
	}

	public string GetMonsterNameString()
	{
		string result = configName;
		TDPet catchPet = catchProperty.catchPet;
		if (catchPet != null)
		{
			if (ColorfulId > 0)
			{
				string text = catchPet.GetPetNameColorful().ToString();
				if (text != null)
				{
					result = text;
				}
			}
			else if (SpecialParam > 0)
			{
				string text2 = catchPet.GetPetNameSp(SpecialParam - 1).ToString();
				if (text2 != null)
				{
					result = text2;
				}
			}
		}
		return result;
	}

	public override string GetWorldName()
	{
		if (!IsWorldMonster)
		{
			return string.Empty;
		}
		return $"EnemyGroup{BelongUnit.BelongGroup.GroupID}-index{BelongUnit.ObjIndex}-cfg{configId}-entity{entityId}-worldmap{BelongUnit.ObjID}";
	}

	public string GetWorldName(int aoiSID)
	{
		if (!IsWorldMonster)
		{
			return string.Empty;
		}
		return $"EnemyGroup{BelongUnit.BelongGroup.GroupID}-index{BelongUnit.ObjIndex}-cfg{configId}-entity{entityId}-worldmap{BelongUnit.ObjID}-{aoiSID}--EnemyGroupUUid{BelongUnit.BelongGroup.UUID}--uuid{UUID}";
	}

	public string GetDynamicWorldName(ulong uuid)
	{
		if (!IsWorldMonster)
		{
			return string.Empty;
		}
		return $"Dynamic EnemyGroup{BelongUnit.BelongGroup.GroupID}-index{BelongUnit.ObjIndex}-cfg{configId}-entity{entityId}-worldmap{BelongUnit.ObjID}-{uuid}";
	}

	protected override bool SetSubDynamicsPropertyData()
	{
		if (BelongGroup == null)
		{
			return false;
		}
		if (BelongGroup.ObjID == 0)
		{
			return false;
		}
		if (BelongGroup.ObjID != 0)
		{
			string text = StringTool.Format("Dynamics_{0}.asset", BelongGroup.ObjID);
			string path = "Config/World/DynamicsDesignConfig/WorldMap/" + text;
			DynamicsPropertySetting dynamicsPropertySetting = LoadDynamicsPropertyData(path);
			if (dynamicsPropertySetting != null)
			{
				dynamicsPropertySetting.SetToPropertyVariable(PropertyVariable);
			}
			if (!SetSubPropertyData())
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool SetSubPropertyData()
	{
		string text = StringTool.Format("Dynamics_{0}.asset", BelongUnit.ObjIndex);
		string path = "Config/World/DynamicsDesignConfig/WorldMap/" + BelongGroup.ObjID + "_Group/" + text;
		DynamicsPropertySetting dynamicsPropertySetting = LoadDynamicsPropertyData(path);
		if (dynamicsPropertySetting == null)
		{
			return false;
		}
		dynamicsPropertySetting.SetToPropertyVariable(PropertyVariable);
		return true;
	}

	public bool IsCanJointStrike()
	{
		bool flag = WeaknessPointIdx >= 0 && WeaknessIdxCoolDownTime > 0f;
		if (!IsWeaknessPointBreak)
		{
			if (flag && !IsReleaseJointStrike)
			{
				return !IsJointStrikeRequesting;
			}
			return false;
		}
		return IsWeaknessPointBreak;
	}

	public bool NotCanBePetcatchType()
	{
		if (CatchType == ECatchType.FierceMonster || CatchType == ECatchType.StoryEnemy)
		{
			return true;
		}
		if (!AzurWorld.PetCatchManagerMgr.HasMythicalBeastPetCatchCount(CatchType))
		{
			return true;
		}
		return false;
	}
}
