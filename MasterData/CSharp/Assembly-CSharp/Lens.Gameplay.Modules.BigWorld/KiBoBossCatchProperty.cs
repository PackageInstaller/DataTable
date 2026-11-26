using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoBossCatchProperty : IClass
{
	public MonsterCatchProperty.ECatchState catchState { get; private set; }

	public List<MonsterCatchProperty.ECantExcuteElement> cantExcuteElement { get; private set; }

	public TDPet catchPet { get; private set; }

	public float catchAngle { get; private set; }

	public float catchDistance { get; private set; }

	public KiBoBossData monsterData { get; private set; }

	public int catchModulus
	{
		get
		{
			if (!(catchPet == null))
			{
				return catchPet.catchModulus;
			}
			return 0;
		}
	}

	public int catchHP
	{
		get
		{
			if (!(catchPet == null))
			{
				return catchPet.catchHP;
			}
			return 0;
		}
	}

	public int catchRadianModulus
	{
		get
		{
			if (!(catchPet == null))
			{
				return catchPet.catchRadianModulus;
			}
			return 0;
		}
	}

	public bool skillCatchCatch { get; private set; }

	public bool IsCatchMonster
	{
		get
		{
			if (catchPet == null)
			{
				return false;
			}
			return catchPet.isCatch;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetMonsterData(KiBoBossData _monsterData)
	{
		monsterData = _monsterData;
	}

	public bool CheckLevelCanCatch(int petLevel)
	{
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("PETCATCH_DELTA_LEVEL"));
		if (readOnlyList.Count != 3)
		{
			return true;
		}
		int num = readOnlyList.get_Item(0);
		int num2 = readOnlyList.get_Item(1);
		int num3 = readOnlyList.get_Item(2);
		int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		if (!monsterData.config.TryGetBasePet(out var _))
		{
			return false;
		}
		EMonsterType enemyType = (EMonsterType)monsterData.config.enemyType;
		if (petLevel - level >= num3)
		{
			if (enemyType == EMonsterType.BOSS || enemyType == EMonsterType.Elite || enemyType == EMonsterType.Normal)
			{
				return false;
			}
		}
		else if (petLevel - level >= num2)
		{
			if (enemyType == EMonsterType.BOSS || enemyType == EMonsterType.Elite)
			{
				return false;
			}
		}
		else if (petLevel - level >= num && enemyType == EMonsterType.BOSS)
		{
			return false;
		}
		return true;
	}

	public float GetCatchSucessPer(TDPetCatchitem config, KiBoBossData monsterData, int foodFortuneVal)
	{
		int nestCoopVal = 0;
		int currentLevel = AzurWorld.NestCoopKiboDuelMgr.GetCurrentLevel();
		if (currentLevel != 0)
		{
			TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(currentLevel);
			if (data != null)
			{
				nestCoopVal = data.starLinkPowered;
			}
		}
		return PetCatchUtility.GetCatchSucessPer(config, catchModulus, catchRadianModulus, monsterData, foodFortuneVal, nestCoopVal);
	}

	public VarList GetCatchRateInfos(KiBoBossData monsterData, int foodFortuneVal)
	{
		int nestCoopVal = 0;
		int currentLevel = AzurWorld.NestCoopKiboDuelMgr.GetCurrentLevel();
		if (currentLevel != 0)
		{
			TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(currentLevel);
			if (data != null)
			{
				nestCoopVal = data.starLinkPowered;
			}
		}
		return PetCatchUtility.GetCatchRateInfos(monsterData, catchModulus, catchRadianModulus, foodFortuneVal, nestCoopVal, catchPet);
	}

	public VarList GetCatchRateBaseContribution(KiBoBossData monsterData)
	{
		return PetCatchUtility.GetCatchRateBaseContribution(monsterData, catchModulus, catchRadianModulus);
	}

	public void SetCatchState(MonsterCatchProperty.ECatchState _catchState)
	{
		catchState = _catchState;
	}

	public void SetCatchPetConfig(TDPet _pet)
	{
		catchPet = _pet;
	}

	public void SetCatchAngle(float _catchAngle)
	{
		catchAngle = _catchAngle;
	}

	public void SetCatchDistance(float _catchDistance)
	{
		catchDistance = _catchDistance;
	}

	public void SetSkillCanCatch(bool _skillCanCatch)
	{
		skillCatchCatch = _skillCanCatch;
	}

	public void OnReset()
	{
		catchPet = default;
		catchState = MonsterCatchProperty.ECatchState.Normal;
		skillCatchCatch = true;
		monsterData = null;
	}

	private (MyFloat, MyFloat) GetCurTotalHp(AliveProperty aliveProperty)
	{
		int hpCount = aliveProperty.hpCount;
		int hpIndex = aliveProperty.hpIndex;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < hpCount; i++)
		{
			AttrInfo multipleHpByHpIndex = monsterData.GetMultipleHpByHpIndex(i);
			num += multipleHpByHpIndex.baseValue;
			if (i > hpIndex)
			{
				num2 += multipleHpByHpIndex.baseValue;
			}
		}
		return (num2, num);
	}
}
