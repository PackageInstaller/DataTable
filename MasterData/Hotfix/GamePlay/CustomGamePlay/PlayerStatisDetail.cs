using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class PlayerStatisDetail
{
	public uint LastKillFrame;

	public uint KillStreak;

	public uint DeadStreakWithOutKill;

	public uint AliveKill;

	public BDDamageRaiseCollection BdDamageRaiseCollection = new BDDamageRaiseCollection();

	public List<AbilityStatisDetail> AbilityStatisDetailList = new List<AbilityStatisDetail>();

	public Dictionary<int, BDDamageStatisDetail> BDDamageStatisDetailDict = new Dictionary<int, BDDamageStatisDetail>();

	public PlayerStatisDetail()
	{
		OnReset();
	}

	public void AddBDKillCount()
	{
		foreach (BDDamageRaiseInfo bdDamageRaiseInfo in BdDamageRaiseCollection.BdDamageRaiseInfos)
		{
			if (bdDamageRaiseInfo.Open)
			{
				bdDamageRaiseInfo.BDExistKillCount++;
			}
		}
	}

	public void AddBDKillTotalDamage(World world, float DamageTotalVal, BDSource BDSource, Dictionary<uint, float> BDRaiseValue, uint playerEntityID, GameDamageEvent damageEvent)
	{
		if (BDRaiseValue != null && BDRaiseValue.Count != 0)
		{
			foreach (KeyValuePair<uint, float> item in BDRaiseValue)
			{
				if (!BdDamageRaiseCollection.BDIdDamagePair.ContainsKey(item.Key))
				{
					GetDamageRaiseData(world, item.Key);
				}
			}
		}
		float num = DamageTotalVal;
		foreach (BDDamageRaiseInfo bdDamageRaiseInfo in BdDamageRaiseCollection.BdDamageRaiseInfos)
		{
			if (BDRaiseValue != null && BDRaiseValue.Count != 0 && BDRaiseValue.TryGetValue(bdDamageRaiseInfo.BDSourceId, out var value))
			{
				num -= value;
				bdDamageRaiseInfo.BDRaiseDamage += value;
			}
		}
		if (BDSource.SourceType != EBDSourceType.PassiveGroup)
		{
			return;
		}
		foreach (BDDamageRaiseInfo bdDamageRaiseInfo2 in BdDamageRaiseCollection.BdDamageRaiseInfos)
		{
			if (BDSource.BDSourceId != 0 && BDSource.BDSourceId == bdDamageRaiseInfo2.BDSourceId)
			{
				bdDamageRaiseInfo2.BDExistTotalDamage += num;
			}
		}
	}

	public BDDamageRaiseInfo CloseDamageRaiseData(World world, BDSource BDSource)
	{
		if (BDSource.BDSourceId == 0 || BDSource.SourceType != EBDSourceType.PassiveGroup)
		{
			return null;
		}
		BDDamageRaiseInfo damageRaiseData = GetDamageRaiseData(world, BDSource.BDSourceId);
		if (damageRaiseData.Open)
		{
			damageRaiseData.Open = false;
			damageRaiseData.changeFrame.Add(world.CommandFrame);
		}
		return damageRaiseData;
	}

	public BDDamageRaiseInfo OpenDamageRaiseData(World world, BDSource BDSource)
	{
		if (BDSource.BDSourceId == 0 || BDSource.SourceType != EBDSourceType.PassiveGroup)
		{
			return null;
		}
		BDDamageRaiseInfo damageRaiseData = GetDamageRaiseData(world, BDSource.BDSourceId);
		if (!damageRaiseData.Open)
		{
			damageRaiseData.Open = true;
			damageRaiseData.changeFrame.Add(world.CommandFrame);
		}
		return damageRaiseData;
	}

	public BDDamageRaiseInfo GetDamageRaiseData(World world, uint BDId)
	{
		if (BdDamageRaiseCollection.BDIdDamagePair.TryGetValue(BDId, out BDDamageRaiseInfo value))
		{
			return value;
		}
		BDDamageRaiseInfo bDDamageRaiseInfo = new BDDamageRaiseInfo();
		bDDamageRaiseInfo.InitFrame = world.CommandFrame;
		bDDamageRaiseInfo.BDSourceId = BDId;
		BdDamageRaiseCollection.BDIdDamagePair.Add(BDId, bDDamageRaiseInfo);
		BdDamageRaiseCollection.BdDamageRaiseInfos.Add(bDDamageRaiseInfo);
		return bDDamageRaiseInfo;
	}

	public void AddBDUsaCount(World world, int BDid)
	{
		if (BDDamageStatisDetailDict.TryGetValue(BDid, out BDDamageStatisDetail value))
		{
			value.useCount++;
			return;
		}
		BDDamageStatisDetail bDDamageStatisDetail = new BDDamageStatisDetail();
		bDDamageStatisDetail.BDid = BDid;
		bDDamageStatisDetail.useCount = 1;
		BDDamageStatisDetailDict.Add(BDid, bDDamageStatisDetail);
	}

	public void AddBDDamage(World world, AliveCounter aliveCounter)
	{
		if (aliveCounter.BDSource.SourceType == EBDSourceType.PassiveGroup)
		{
			if (BDDamageStatisDetailDict.TryGetValue((int)aliveCounter.BDSource.BDSourceId, out BDDamageStatisDetail value))
			{
				value.ProcessDamage(aliveCounter);
				return;
			}
			BDDamageStatisDetail bDDamageStatisDetail = new BDDamageStatisDetail();
			bDDamageStatisDetail.BDid = (int)aliveCounter.BDSource.BDSourceId;
			bDDamageStatisDetail.ProcessDamage(aliveCounter);
			BDDamageStatisDetailDict.Add((int)aliveCounter.BDSource.BDSourceId, bDDamageStatisDetail);
		}
	}

	public void AddAbilityUsaCount(World world, int AbilityId)
	{
		foreach (AbilityStatisDetail abilityStatisDetail2 in AbilityStatisDetailList)
		{
			if (abilityStatisDetail2.AbilityId == AbilityId)
			{
				abilityStatisDetail2.useCount++;
				return;
			}
		}
		AbilityStatisDetail abilityStatisDetail = new AbilityStatisDetail();
		abilityStatisDetail.AbilityId = AbilityId;
		abilityStatisDetail.useCount = 1;
		AbilityStatisDetailList.Add(abilityStatisDetail);
	}

	public void AddAbilityDamage(World world, AliveCounter aliveCounter)
	{
		if (aliveCounter.BDSource.SourceType != EBDSourceType.Ability)
		{
			return;
		}
		foreach (AbilityStatisDetail abilityStatisDetail2 in AbilityStatisDetailList)
		{
			if (abilityStatisDetail2.AbilityId == (int)aliveCounter.BDSource.BDSourceId)
			{
				abilityStatisDetail2.ProcessDamage(aliveCounter);
				return;
			}
		}
		AbilityStatisDetail abilityStatisDetail = new AbilityStatisDetail();
		abilityStatisDetail.AbilityId = (int)aliveCounter.BDSource.BDSourceId;
		abilityStatisDetail.ProcessDamage(aliveCounter);
		AbilityStatisDetailList.Add(abilityStatisDetail);
	}

	public void OnReset()
	{
		LastKillFrame = 0u;
		KillStreak = 0u;
		AliveKill = 0u;
	}

	public void RoundSettleReset(World world)
	{
		for (int num = BdDamageRaiseCollection.BdDamageRaiseInfos.Count - 1; num >= 0; num--)
		{
			BDDamageRaiseInfo bDDamageRaiseInfo = BdDamageRaiseCollection.BdDamageRaiseInfos[num];
			if (!bDDamageRaiseInfo.Open)
			{
				BdDamageRaiseCollection.BdDamageRaiseInfos.RemoveAt(num);
				BdDamageRaiseCollection.BDIdDamagePair.Remove(bDDamageRaiseInfo.BDSourceId);
			}
			else
			{
				bDDamageRaiseInfo.InitFrame = world.CommandFrame;
				bDDamageRaiseInfo.BDExistKillCount = 0u;
				bDDamageRaiseInfo.Open = true;
				bDDamageRaiseInfo.BDExistTotalDamage = 0f;
				bDDamageRaiseInfo.BDRaiseDamage = 0f;
				bDDamageRaiseInfo.changeFrame.Clear();
				bDDamageRaiseInfo.changeFrame.Add(world.CommandFrame);
			}
		}
		foreach (AbilityStatisDetail abilityStatisDetail in AbilityStatisDetailList)
		{
			abilityStatisDetail.RoundSettleReset();
		}
		foreach (KeyValuePair<int, BDDamageStatisDetail> item in BDDamageStatisDetailDict)
		{
			item.Deconstruct(out var _, out var value);
			value.RoundSettleReset();
		}
		RoundSkillUseTimeReset(world);
	}

	public void RoundSkillUseTimeReset(World world)
	{
		foreach (KeyValuePair<uint, RoleStatisDetail> item in world.GetSingletonComponent<GameStaticsDetailComponent>().RoleStatisDict)
		{
			item.Value.StatisList[8] = 0;
		}
	}
}
