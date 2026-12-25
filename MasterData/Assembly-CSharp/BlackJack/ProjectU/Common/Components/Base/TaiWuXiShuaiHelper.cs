using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public sealed class TaiWuXiShuaiHelper
{
	private sealed class TaiWuXiShuaiBattleMatchContext
	{
		public ConfigDataTaiWuXiShuaiBattleConstInfo ConstCfg;

		public Random Random;

		public TaiWuXiShuaiBattleCalcResult Result;

		public int MatchIndex;

		public int EnemyCricketIndex;

		public int Round = 1;

		public int StepCount;

		public TaiWuXiShuaiBattleEndReason ForceEndReason;

		public TaiWuXiShuaiBattleFighter Self;

		public TaiWuXiShuaiBattleFighter Enemy;
	}

	private sealed class TaiWuXiShuaiBattleFighter
	{
		public TaiWuXiShuaiBattleCricketRuntimeInfo Runtime;

		public readonly TaiWuXiShuaiBattleSkillState SkillState = new TaiWuXiShuaiBattleSkillState();
	}

	private enum TaiWuXiShuaiBattleSkillEvent
	{
		CombatStart,
		RoundStart,
		CheckCritical,
		CheckParry,
		ExtraVigor,
		CheckDamage,
		DoDamage,
		RoundEnd,
		CombatEnd
	}

	private enum TaiWuXiShuaiBattleSkillPriority
	{
		ExtraWager,
		HalfFallenCriticalCheckCritical,
		LoopCriticalParryCheckCriticalOrParry,
		PreventSkill,
		Normal,
		CriticalRecover,
		AcceptDamageRecover,
		AvoidCriticalParry,
		AddCriticalDamage
	}

	private sealed class TaiWuXiShuaiBattleSkillEventContext
	{
		public TaiWuXiShuaiBattleMatchContext TopContext;

		public TaiWuXiShuaiBattleFighter Attacker;

		public TaiWuXiShuaiBattleFighter Defender;

		public TaiWuXiShuaiBattleFighter Winner;

		public TaiWuXiShuaiBattleDamageType? DamageType;

		public TaiWuXiShuaiBattleAttackStatus? AttackStatus;

		public TaiWuXiShuaiBattleDamage? Damage;

		public bool CheckResult;

		public TaiWuXiShuaiBattleFighter FirstSkillOwner;

		public bool SecondSkillPrechecked;
	}

	private sealed class TaiWuXiShuaiBattleSkillState
	{
		public bool ExtraWagerInvoked;

		public bool HalfFallenHpInvoked;

		public bool HalfFallenSpInvoked;

		public bool HalfFallenDurabilityInvoked;

		public bool HalfFallenCriticalAttacking;

		public bool HalfFallenAddPropertyInvoked;

		public bool AdvanceAffectHp;

		public bool AdvanceAffectSp;

		public bool MutualHpInvoked;

		public bool MutualSpInvoked;

		public bool LoopNextCritical;

		public bool LoopNextParry;

		public bool LoopIsNextCritical;

		public bool LoopIsNextParry;
	}

	public static readonly TaiWuXiShuaiHelper Instance = new TaiWuXiShuaiHelper();

	private TaiWuXiShuaiHelper()
	{
	}

	public bool _0024DKc(TaiWuXiShuaiCricketInfo p1, out TaiWuXiShuaiBattleCricketRuntimeInfo p2, out int p3)
	{
		return _0024gKc(p1, 0, out p2, out p3);
	}

	public bool _0024eKc(TaiWuXSBattleCricketInfo p1, out TaiWuXiShuaiBattleCricketRuntimeInfo p2, out int p3)
	{
		return _0024GKc(p1, 0, out p2, out p3);
	}

	public bool _0024EKc(IReadOnlyList<TaiWuXiShuaiCricketInfo> p1, ConfigDataTaiWuXiShuaiMasterNodeInfo p2, int p3, out TaiWuXiShuaiBattleCalcResult p4, out int p5)
	{
		p4 = null;
		if (p2 == null)
		{
			p5 = 16173;
			return false;
		}
		ConfigDataTaiWuXiShuaiBattleConstInfo configDataTaiWuXiShuaiBattleConstInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleConstInfo(p2.ConstId);
		if (configDataTaiWuXiShuaiBattleConstInfo == null)
		{
			p5 = 16185;
			return false;
		}
		int num = Math.Max(1, configDataTaiWuXiShuaiBattleConstInfo.MatchCount);
		int num2 = Math.Max(1, configDataTaiWuXiShuaiBattleConstInfo.WinCountToFinish);
		if (!_0024fKc(p1, num, out var p6, out p5))
		{
			return false;
		}
		if (!_0024FKc(p2.BattleCrickets, num, out var p7, out p5))
		{
			return false;
		}
		p4 = new TaiWuXiShuaiBattleCalcResult();
		p4.ReplayResult.RandomSeed = p3;
		foreach (TaiWuXiShuaiBattleCricketRuntimeInfo item in p6)
		{
			p4.ReplayResult.SelfCrickets.Add(_0024KKc(item));
		}
		foreach (TaiWuXiShuaiBattleCricketRuntimeInfo item2 in p7)
		{
			p4.ReplayResult.EnemyCrickets.Add(_0024KKc(item2));
		}
		Random random = new Random(p3);
		for (int i = 0; i < num; i++)
		{
			TaiWuXiShuaiBattleMatchContext p8 = new TaiWuXiShuaiBattleMatchContext
			{
				ConstCfg = configDataTaiWuXiShuaiBattleConstInfo,
				Random = random,
				Result = p4,
				MatchIndex = i + 1,
				EnemyCricketIndex = i + 1
			};
			TaiWuXiShuaiBattleReplayMatchResult taiWuXiShuaiBattleReplayMatchResult = _0024lKc(p8, _0024kKc(p6.get_Item(i)), _0024kKc(p7.get_Item(i)));
			p4.ReplayResult.MatchResults.Add(taiWuXiShuaiBattleReplayMatchResult);
			p4.SettlementResult.MatchInfos.Add(new TaiWuXiShuaiBattleSettlementMatchInfo
			{
				MatchIndex = taiWuXiShuaiBattleReplayMatchResult.MatchIndex,
				SelfCricketUid = taiWuXiShuaiBattleReplayMatchResult.SelfCricketUid,
				EnemyCricketIndex = taiWuXiShuaiBattleReplayMatchResult.EnemyCricketIndex,
				IsSelfWin = taiWuXiShuaiBattleReplayMatchResult.IsSelfWin,
				EndReason = taiWuXiShuaiBattleReplayMatchResult.EndReason
			});
			p4.SettlementResult.CompletedMatchCount++;
			if (taiWuXiShuaiBattleReplayMatchResult.IsSelfWin)
			{
				p4.SettlementResult.SelfWinCount++;
			}
			else
			{
				p4.SettlementResult.EnemyWinCount++;
			}
			if (p4.SettlementResult.SelfWinCount >= num2 || p4.SettlementResult.EnemyWinCount >= num2)
			{
				break;
			}
		}
		p4.SettlementResult.IsWin = p4.SettlementResult.SelfWinCount >= num2;
		p5 = 0;
		return true;
	}

	private bool _0024fKc(IReadOnlyList<TaiWuXiShuaiCricketInfo> p1, int p2, out List<TaiWuXiShuaiBattleCricketRuntimeInfo> p3, out int p4)
	{
		p3 = null;
		if (p1 == null || p1.Count != p2)
		{
			p4 = 16183;
			return false;
		}
		HashSet<long> hashSet = new HashSet<long>();
		p3 = new List<TaiWuXiShuaiBattleCricketRuntimeInfo>();
		for (int i = 0; i < p1.Count; i++)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = p1.get_Item(i);
			if (taiWuXiShuaiCricketInfo == null || taiWuXiShuaiCricketInfo.CricketUid <= 0 || !hashSet.Add(taiWuXiShuaiCricketInfo.CricketUid))
			{
				p4 = 16183;
				return false;
			}
			if (!_0024gKc(taiWuXiShuaiCricketInfo, i + 1, out var p5, out p4))
			{
				return false;
			}
			p3.Add(p5);
		}
		p4 = 0;
		return true;
	}

	private bool _0024FKc(IReadOnlyList<TaiWuXSBattleCricketInfo> p1, int p2, out List<TaiWuXiShuaiBattleCricketRuntimeInfo> p3, out int p4)
	{
		p3 = null;
		if (p1 == null || p1.Count != p2)
		{
			p4 = 16184;
			return false;
		}
		p3 = new List<TaiWuXiShuaiBattleCricketRuntimeInfo>();
		for (int i = 0; i < p1.Count; i++)
		{
			if (!_0024GKc(p1.get_Item(i), 1000 + i + 1, out var p5, out p4))
			{
				return false;
			}
			p3.Add(p5);
		}
		p4 = 0;
		return true;
	}

	private bool _0024gKc(TaiWuXiShuaiCricketInfo p1, int p2, out TaiWuXiShuaiBattleCricketRuntimeInfo p3, out int p4)
	{
		p3 = null;
		if (p1 == null)
		{
			p4 = 16183;
			return false;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId);
			if (configDataTaiWuXiShuaiCricketNormalColorInfo == null || configDataTaiWuXiShuaiCricketPartInfo == null)
			{
				p4 = 16183;
				return false;
			}
			return _0024HKc(p2, p1.CricketUid, configDataTaiWuXiShuaiCricketNormalColorInfo, configDataTaiWuXiShuaiCricketPartInfo, out p3, out p4);
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId);
			return _0024iKc(p2, p1.CricketUid, p1.CricketType, p1.SpecialId, configDataTaiWuXiShuaiTrueColorCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.IsTrash ?? false, out p3, out p4);
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId);
		return _0024iKc(p2, p1.CricketUid, p1.CricketType, p1.SpecialId, configDataTaiWuXiShuaiRareCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.IsTrash ?? false, out p3, out p4);
	}

	private bool _0024GKc(TaiWuXSBattleCricketInfo p1, int p2, out TaiWuXiShuaiBattleCricketRuntimeInfo p3, out int p4)
	{
		p3 = null;
		if (p1 == null || _0024hKc(p1) != 1)
		{
			p4 = 16184;
			return false;
		}
		if (p1.RareCricketId > 0)
		{
			ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.RareCricketId);
			return _0024iKc(p2, 0L, TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare, p1.RareCricketId, configDataTaiWuXiShuaiRareCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.IsTrash ?? false, out p3, out p4);
		}
		if (p1.TrueColorId > 0)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.TrueColorId);
			return _0024iKc(p2, 0L, TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor, p1.TrueColorId, configDataTaiWuXiShuaiTrueColorCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.IsTrash ?? false, out p3, out p4);
		}
		ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.NormalColorId);
		ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.NormalPartId);
		if (configDataTaiWuXiShuaiCricketNormalColorInfo == null || configDataTaiWuXiShuaiCricketPartInfo == null)
		{
			p4 = 16184;
			return false;
		}
		return _0024HKc(p2, 0L, configDataTaiWuXiShuaiCricketNormalColorInfo, configDataTaiWuXiShuaiCricketPartInfo, out p3, out p4);
	}

	private int _0024hKc(TaiWuXSBattleCricketInfo p1)
	{
		int num = 0;
		if (p1.RareCricketId > 0)
		{
			num++;
		}
		if (p1.TrueColorId > 0)
		{
			num++;
		}
		if (p1.NormalColorId > 0 || p1.NormalPartId > 0)
		{
			if (p1.NormalColorId <= 0 || p1.NormalPartId <= 0)
			{
				return 2;
			}
			num++;
		}
		return num;
	}

	private bool _0024HKc(int p1, long p2, ConfigDataTaiWuXiShuaiCricketNormalColorInfo p3, ConfigDataTaiWuXiShuaiCricketPartInfo p4, out TaiWuXiShuaiBattleCricketRuntimeInfo p5, out int p6)
	{
		p5 = null;
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(p3.BattleProp);
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo2 = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(p4.BattleProp);
		if (configDataTaiWuXiShuaiBattleInfo == null || configDataTaiWuXiShuaiBattleInfo2 == null)
		{
			p6 = 16186;
			return false;
		}
		TaiWuXiShuaiBattleCore p7 = _0024JKc(_0024jKc(configDataTaiWuXiShuaiBattleInfo), _0024jKc(configDataTaiWuXiShuaiBattleInfo2));
		p7.Grade = Math.Max(p3.Grade, p4.Grade);
		int num = Math.Max(1, configDataTaiWuXiShuaiBattleInfo.Durability + configDataTaiWuXiShuaiBattleInfo2.Durability);
		int p8 = Math.Max(num, configDataTaiWuXiShuaiBattleInfo.MaxDurability + configDataTaiWuXiShuaiBattleInfo2.MaxDurability);
		p5 = _0024IKc(p1, p2, TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal, p3.ID, p4.ID, 0, p3.IsTrash, p7, configDataTaiWuXiShuaiBattleInfo2.SkillType, num, p8);
		p6 = 0;
		return true;
	}

	private bool _0024iKc(int p1, long p2, TaiWuXiShuaiCricketType p3, int p4, int p5, int p6, bool p7, out TaiWuXiShuaiBattleCricketRuntimeInfo p8, out int p9)
	{
		p8 = null;
		if (p6 <= 0)
		{
			p9 = 16186;
			return false;
		}
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(p6);
		if (configDataTaiWuXiShuaiBattleInfo == null)
		{
			p9 = 16186;
			return false;
		}
		TaiWuXiShuaiBattleCore p10 = _0024jKc(configDataTaiWuXiShuaiBattleInfo);
		p10.Grade = p5;
		p8 = _0024IKc(p1, p2, p3, 0, 0, p4, p7, p10, configDataTaiWuXiShuaiBattleInfo.SkillType, Math.Max(1, configDataTaiWuXiShuaiBattleInfo.Durability), Math.Max(1, configDataTaiWuXiShuaiBattleInfo.MaxDurability));
		p9 = 0;
		return true;
	}

	private TaiWuXiShuaiBattleCricketRuntimeInfo _0024IKc(int p1, long p2, TaiWuXiShuaiCricketType p3, int p4, int p5, int p6, bool p7, TaiWuXiShuaiBattleCore p8, TaiWuXiShuaiBattleSkillType p9, int p10, int p11)
	{
		p8.Hp = Math.Max(1, p8.Hp);
		p8.Sp = Math.Max(1, p8.Sp);
		int num = Math.Max(1, p10);
		int num2 = Math.Max(num, p11);
		return new TaiWuXiShuaiBattleCricketRuntimeInfo
		{
			RuntimeId = p1,
			CricketUid = p2,
			CricketType = p3,
			ColorId = p4,
			PartId = p5,
			SpecialId = p6,
			IsTrash = p7,
			Core = p8,
			SkillType = p9,
			Hp = p8.Hp,
			Sp = p8.Sp,
			Durability = num,
			MaxDurability = num,
			DurabilityInjury = num2 - num
		};
	}

	private TaiWuXiShuaiBattleCore _0024jKc(ConfigDataTaiWuXiShuaiBattleInfo p1)
	{
		return new TaiWuXiShuaiBattleCore
		{
			Hp = p1.Hp,
			Sp = p1.Sp,
			Vigor = p1.Vigor,
			Strength = p1.Strength,
			Bite = p1.Bite,
			Deadliness = p1.Deadliness,
			Damage = p1.Damage,
			Cripple = p1.Cripple,
			Defense = p1.Defense,
			DamageReduce = p1.DamageReduce,
			Counter = p1.Counter
		};
	}

	private TaiWuXiShuaiBattleCore _0024JKc(TaiWuXiShuaiBattleCore p1, TaiWuXiShuaiBattleCore p2)
	{
		return new TaiWuXiShuaiBattleCore
		{
			Hp = p1.Hp + p2.Hp,
			Sp = p1.Sp + p2.Sp,
			Vigor = p1.Vigor + p2.Vigor,
			Strength = p1.Strength + p2.Strength,
			Bite = p1.Bite + p2.Bite,
			Deadliness = p1.Deadliness + p2.Deadliness,
			Damage = p1.Damage + p2.Damage,
			Cripple = p1.Cripple + p2.Cripple,
			Defense = p1.Defense + p2.Defense,
			DamageReduce = p1.DamageReduce + p2.DamageReduce,
			Counter = p1.Counter + p2.Counter
		};
	}

	private TaiWuXiShuaiBattleCricketRuntimeInfo _0024kKc(TaiWuXiShuaiBattleCricketRuntimeInfo p1)
	{
		return new TaiWuXiShuaiBattleCricketRuntimeInfo
		{
			RuntimeId = p1.RuntimeId,
			CricketUid = p1.CricketUid,
			CricketType = p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			IsTrash = p1.IsTrash,
			Core = p1.Core,
			Injury = p1.Injury,
			SkillType = p1.SkillType,
			Hp = p1.Hp,
			Sp = p1.Sp,
			Durability = p1.Durability,
			MaxDurability = p1.MaxDurability,
			DurabilityInjury = p1.DurabilityInjury,
			PropertyModifies = ((p1.PropertyModifies == null) ? new List<TaiWuXiShuaiBattlePropertyModify>() : new List<TaiWuXiShuaiBattlePropertyModify>(p1.PropertyModifies))
		};
	}

	private TaiWuXiShuaiBattleCricketSnapshot _0024KKc(TaiWuXiShuaiBattleCricketRuntimeInfo p1)
	{
		return new TaiWuXiShuaiBattleCricketSnapshot
		{
			RuntimeId = p1.RuntimeId,
			CricketUid = p1.CricketUid,
			CricketType = p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			Grade = p1.Core.Grade,
			SkillType = p1.SkillType,
			IsTrash = p1.IsTrash,
			Core = p1.Core,
			Injury = p1.Injury,
			MaxHp = p1.Core.Hp,
			MaxSp = p1.Core.Sp,
			InitialHp = p1.Hp,
			InitialSp = p1.Sp,
			InitialDurability = p1.Durability,
			MaxDurability = p1.MaxDurability,
			DurabilityInjury = p1.DurabilityInjury,
			Name = string.Empty,
			Icon = string.Empty
		};
	}

	private TaiWuXiShuaiBattleReplayMatchResult _0024lKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleCricketRuntimeInfo p2, TaiWuXiShuaiBattleCricketRuntimeInfo p3)
	{
		int count = p1.Result.ReplayResult.Logs.Count;
		p1.Self = new TaiWuXiShuaiBattleFighter
		{
			Runtime = p2
		};
		p1.Enemy = new TaiWuXiShuaiBattleFighter
		{
			Runtime = p3
		};
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.CombatStart, 0, null, null, null);
		TaiWuXiShuaiBattleWithoutFightType withoutFightType = _0024MKc(p1, p1.Self, p1.Enemy);
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.CheckWithoutFight, 0, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.WithoutFightType = withoutFightType;
		});
		if (withoutFightType != TaiWuXiShuaiBattleWithoutFightType.None)
		{
			bool p4 = withoutFightType == TaiWuXiShuaiBattleWithoutFightType.SelfWin;
			_0024mKc(p1, p4);
			return _0024alc(p1, p4, TaiWuXiShuaiBattleEndReason.WithoutFight, count);
		}
		_0024Glc(p1, TaiWuXiShuaiBattleSkillEvent.CombatStart, null);
		while (!_0024xKc(p1) && p1.ForceEndReason == TaiWuXiShuaiBattleEndReason.None)
		{
			if (p1.ConstCfg.MaxRound > 0 && p1.Round > p1.ConstCfg.MaxRound)
			{
				p1.ForceEndReason = TaiWuXiShuaiBattleEndReason.MaxRound;
				break;
			}
			_0024LKc(p1);
		}
		TaiWuXiShuaiBattleEndReason p5;
		bool p6;
		if (p1.ForceEndReason != TaiWuXiShuaiBattleEndReason.None)
		{
			p5 = p1.ForceEndReason;
			p6 = _0024clc(p1.Self, p1.Enemy);
		}
		else
		{
			p6 = _0024XKc(p1.Enemy);
			p5 = _0024Blc(p1.Self, p1.Enemy);
		}
		_0024mKc(p1, p6);
		return _0024alc(p1, p6, p5, count);
	}

	private void _0024LKc(TaiWuXiShuaiBattleMatchContext p1)
	{
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.RoundStart, p1.Round, null, null, null);
		_0024Glc(p1, TaiWuXiShuaiBattleSkillEvent.RoundStart, null);
		if (_0024xKc(p1) || _0024Clc(p1))
		{
			return;
		}
		_0024NKc(p1);
		if (_0024xKc(p1) || _0024Clc(p1))
		{
			return;
		}
		bool selfFirst = _0024nKc(p1);
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = (selfFirst ? p1.Self : p1.Enemy);
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter2 = (selfFirst ? p1.Enemy : p1.Self);
		_0024oKc(p1, taiWuXiShuaiBattleFighter, taiWuXiShuaiBattleFighter2);
		if (_0024xKc(p1) || _0024Clc(p1))
		{
			return;
		}
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.Interlude, p1.Round, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.SelfFirst = selfFirst;
		});
		_0024oKc(p1, taiWuXiShuaiBattleFighter2, taiWuXiShuaiBattleFighter);
		if (!_0024xKc(p1) && !_0024Clc(p1))
		{
			_0024Glc(p1, TaiWuXiShuaiBattleSkillEvent.RoundEnd, null);
			_0024vlc(p1.Self);
			_0024vlc(p1.Enemy);
			_0024Alc(p1, TaiWuXiShuaiBattleLogType.RoundEnd, p1.Round, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
			{
				taiWuXiShuaiBattleLogInfo.SelfFirst = selfFirst;
			});
			p1.Round++;
		}
	}

	private void _0024mKc(TaiWuXiShuaiBattleMatchContext p1, bool p2)
	{
		TaiWuXiShuaiBattleSkillEventContext p3 = new TaiWuXiShuaiBattleSkillEventContext
		{
			Winner = (p2 ? p1.Self : p1.Enemy)
		};
		_0024Glc(p1, TaiWuXiShuaiBattleSkillEvent.CombatEnd, p3);
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.CombatEnd, 0, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.IsSelfWin = p2;
		});
	}

	private TaiWuXiShuaiBattleWithoutFightType _0024MKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleFighter p3)
	{
		if (p2.Runtime.IsTrash && p3.Runtime.IsTrash)
		{
			if (!_0024Dlc(p1, p1.ConstCfg.BothTrashWinPercent))
			{
				return TaiWuXiShuaiBattleWithoutFightType.EnemyWin;
			}
			return TaiWuXiShuaiBattleWithoutFightType.SelfWin;
		}
		if (p2.Runtime.IsTrash != p3.Runtime.IsTrash)
		{
			if (!p2.Runtime.IsTrash)
			{
				return TaiWuXiShuaiBattleWithoutFightType.SelfWin;
			}
			return TaiWuXiShuaiBattleWithoutFightType.EnemyWin;
		}
		int num = Math.Abs(p2.Runtime.Core.Grade - p3.Runtime.Core.Grade);
		if (num >= p1.ConstCfg.GradeGapWithoutFightThreshold && _0024Dlc(p1, num * p1.ConstCfg.GradeGapWithoutFightPercentPerGrade))
		{
			if (p2.Runtime.Core.Grade <= p3.Runtime.Core.Grade)
			{
				return TaiWuXiShuaiBattleWithoutFightType.EnemyWin;
			}
			return TaiWuXiShuaiBattleWithoutFightType.SelfWin;
		}
		return TaiWuXiShuaiBattleWithoutFightType.None;
	}

	private bool _0024nKc(TaiWuXiShuaiBattleMatchContext p1)
	{
		int num = _0024VKc(p1.Self, TaiWuXiShuaiBattlePropertyType.Vigor);
		int num2 = _0024VKc(p1.Enemy, TaiWuXiShuaiBattlePropertyType.Vigor);
		if (num == num2)
		{
			return _0024Dlc(p1, p1.ConstCfg.EqualVigorFirstPercent);
		}
		int p2 = ((num > num2) ? p1.ConstCfg.HighVigorFirstPercent : (100 - p1.ConstCfg.HighVigorFirstPercent));
		return _0024Dlc(p1, p2);
	}

	private void _0024NKc(TaiWuXiShuaiBattleMatchContext p1)
	{
		int num = _0024VKc(p1.Self, TaiWuXiShuaiBattlePropertyType.Vigor);
		int num2 = _0024VKc(p1.Enemy, TaiWuXiShuaiBattlePropertyType.Vigor);
		if (num != num2)
		{
			TaiWuXiShuaiBattleFighter p2 = ((num > num2) ? p1.Self : p1.Enemy);
			TaiWuXiShuaiBattleFighter p3 = ((num > num2) ? p1.Enemy : p1.Self);
			_0024OKc(p1, p2, p3, TaiWuXiShuaiBattleDamageType.Vigor);
		}
	}

	private void _0024oKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleFighter p3)
	{
		int num = 0;
		while (!_0024xKc(p1) && !_0024Clc(p1))
		{
			TaiWuXiShuaiBattleDamageType p4 = ((num % 2 != 0) ? TaiWuXiShuaiBattleDamageType.Strength : TaiWuXiShuaiBattleDamageType.Bite);
			_0024OKc(p1, p2, p3, p4, num);
			if (_0024xKc(p1) || _0024Clc(p1))
			{
				break;
			}
			TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = p3;
			p3 = p2;
			p2 = taiWuXiShuaiBattleFighter;
			int p5 = _0024VKc(p2, TaiWuXiShuaiBattlePropertyType.Counter) - num * p1.ConstCfg.CounterPercentDecayPerTimes;
			if (!_0024Dlc(p1, p5))
			{
				break;
			}
			num++;
		}
	}

	private void _0024OKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleFighter p3, TaiWuXiShuaiBattleDamageType p4, int p5 = 0)
	{
		int p6 = _0024vKc(p2, p4);
		TaiWuXiShuaiBattleAttackStatus taiWuXiShuaiBattleAttackStatus = _0024pKc(p1, p2, p3, p4);
		p6 = _0024qKc(p2, p3, taiWuXiShuaiBattleAttackStatus, p6);
		if (p5 > 0)
		{
			taiWuXiShuaiBattleAttackStatus |= TaiWuXiShuaiBattleAttackStatus.Counter;
		}
		TaiWuXiShuaiBattleSkillEventContext taiWuXiShuaiBattleSkillEventContext = new TaiWuXiShuaiBattleSkillEventContext
		{
			Attacker = p2,
			Defender = p3,
			DamageType = p4,
			AttackStatus = taiWuXiShuaiBattleAttackStatus,
			CheckResult = (_0024dlc(taiWuXiShuaiBattleAttackStatus, TaiWuXiShuaiBattleAttackStatus.Critical) || p5 > 0)
		};
		_0024Glc(p1, TaiWuXiShuaiBattleSkillEvent.ExtraVigor, taiWuXiShuaiBattleSkillEventContext);
		TaiWuXiShuaiBattleDamage p7 = _0024QKc(p4, p6);
		if (taiWuXiShuaiBattleSkillEventContext.CheckResult)
		{
			p7.Sp += _0024VKc(p2, TaiWuXiShuaiBattlePropertyType.Vigor);
		}
		if (_0024dlc(taiWuXiShuaiBattleAttackStatus, TaiWuXiShuaiBattleAttackStatus.Critical) && !_0024dlc(taiWuXiShuaiBattleAttackStatus, TaiWuXiShuaiBattleAttackStatus.Parry))
		{
			p7.Durability++;
			p7.Injury = _0024TKc(p1, p2);
		}
		_0024rKc(p1, p2, p3, p4, p7, taiWuXiShuaiBattleAttackStatus);
	}

	private TaiWuXiShuaiBattleAttackStatus _0024pKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleFighter p3, TaiWuXiShuaiBattleDamageType p4)
	{
		if (p4 != TaiWuXiShuaiBattleDamageType.Strength && p4 != TaiWuXiShuaiBattleDamageType.Bite)
		{
			return TaiWuXiShuaiBattleAttackStatus.None;
		}
		TaiWuXiShuaiBattleAttackStatus taiWuXiShuaiBattleAttackStatus = TaiWuXiShuaiBattleAttackStatus.None;
		if (_0024PKc(p1, p2, p3, TaiWuXiShuaiBattleSkillEvent.CheckCritical))
		{
			taiWuXiShuaiBattleAttackStatus |= TaiWuXiShuaiBattleAttackStatus.Critical;
		}
		if (_0024PKc(p1, p2, p3, TaiWuXiShuaiBattleSkillEvent.CheckParry))
		{
			taiWuXiShuaiBattleAttackStatus |= TaiWuXiShuaiBattleAttackStatus.Parry;
		}
		return taiWuXiShuaiBattleAttackStatus;
	}

	private bool _0024PKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleFighter p3, TaiWuXiShuaiBattleSkillEvent p4)
	{
		int p5 = ((p4 == TaiWuXiShuaiBattleSkillEvent.CheckCritical) ? _0024VKc(p2, TaiWuXiShuaiBattlePropertyType.Deadliness) : _0024VKc(p3, TaiWuXiShuaiBattlePropertyType.Defense));
		TaiWuXiShuaiBattleSkillEventContext taiWuXiShuaiBattleSkillEventContext = new TaiWuXiShuaiBattleSkillEventContext
		{
			Attacker = p2,
			Defender = p3,
			CheckResult = _0024Dlc(p1, p5)
		};
		_0024Glc(p1, p4, taiWuXiShuaiBattleSkillEventContext);
		return taiWuXiShuaiBattleSkillEventContext.CheckResult;
	}

	private int _0024qKc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleAttackStatus p3, int p4)
	{
		if (_0024dlc(p3, TaiWuXiShuaiBattleAttackStatus.Critical))
		{
			p4 += _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Damage);
		}
		if (_0024dlc(p3, TaiWuXiShuaiBattleAttackStatus.Parry))
		{
			p4 -= _0024VKc(p2, TaiWuXiShuaiBattlePropertyType.DamageReduce);
		}
		return Math.Max(0, p4);
	}

	private TaiWuXiShuaiBattleDamage _0024QKc(TaiWuXiShuaiBattleDamageType p1, int p2 = 0)
	{
		TaiWuXiShuaiBattleDamage result = default;
		switch (p1)
		{
		case TaiWuXiShuaiBattleDamageType.Vigor:
			result.Sp = p2;
			break;
		case TaiWuXiShuaiBattleDamageType.Strength:
		case TaiWuXiShuaiBattleDamageType.Bite:
			result.Hp = p2;
			break;
		}
		return result;
	}

	private void _0024rKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleFighter p3, TaiWuXiShuaiBattleDamageType p4, TaiWuXiShuaiBattleDamage p5, TaiWuXiShuaiBattleAttackStatus p6 = TaiWuXiShuaiBattleAttackStatus.None)
	{
		if (_0024Clc(p1))
		{
			return;
		}
		if (p1.ConstCfg.MaxStepCount > 0 && p1.StepCount >= p1.ConstCfg.MaxStepCount)
		{
			p1.ForceEndReason = TaiWuXiShuaiBattleEndReason.MaxStepCount;
			return;
		}
		p1.StepCount++;
		p5 = _0024uKc(p5, p1.ConstCfg.DamageMultiplier);
		TaiWuXiShuaiBattleSkillEventContext taiWuXiShuaiBattleSkillEventContext = new TaiWuXiShuaiBattleSkillEventContext
		{
			Attacker = p2,
			Defender = p3,
			DamageType = p4,
			AttackStatus = p6,
			Damage = p5
		};
		_0024Glc(p1, TaiWuXiShuaiBattleSkillEvent.CheckDamage, taiWuXiShuaiBattleSkillEventContext);
		p5 = (taiWuXiShuaiBattleSkillEventContext.Damage.HasValue ? taiWuXiShuaiBattleSkillEventContext.Damage.Value : p5);
		_0024RKc(p3, p5);
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.Damage, p1.Round, p2, p3, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.DamageType = p4;
			taiWuXiShuaiBattleLogInfo.AttackStatus = p6;
			taiWuXiShuaiBattleLogInfo.Damage = p5;
		});
		if (!_0024xKc(p1) && !_0024Clc(p1))
		{
			_0024Glc(p1, TaiWuXiShuaiBattleSkillEvent.DoDamage, taiWuXiShuaiBattleSkillEventContext);
		}
	}

	private void _0024RKc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleDamage p2)
	{
		p1.Runtime.Injury = _0024UKc(p1.Runtime.Injury, p2.Injury);
		_0024sKc(p1, -p2.Hp);
		_0024SKc(p1, -p2.Sp);
		_0024tKc(p1, -p2.Durability);
	}

	private void _0024sKc(TaiWuXiShuaiBattleFighter p1, int p2)
	{
		p1.Runtime.Hp = _0024glc(p1.Runtime.Hp + p2, 0, _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Hp));
	}

	private void _0024SKc(TaiWuXiShuaiBattleFighter p1, int p2)
	{
		p1.Runtime.Sp = _0024glc(p1.Runtime.Sp + p2, 0, _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Sp));
	}

	private void _0024tKc(TaiWuXiShuaiBattleFighter p1, int p2)
	{
		p1.Runtime.Durability = _0024glc(p1.Runtime.Durability + p2, 0, p1.Runtime.MaxDurability);
	}

	private TaiWuXiShuaiBattleInjury _0024TKc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2)
	{
		TaiWuXiShuaiBattleInjury result = default;
		int p3 = _0024VKc(p2, TaiWuXiShuaiBattlePropertyType.Deadliness) + _0024VKc(p2, TaiWuXiShuaiBattlePropertyType.Cripple);
		if (!_0024Dlc(p1, p3))
		{
			return result;
		}
		if (_0024Dlc(p1, p1.ConstCfg.InjuryPropertyPercent))
		{
			int injuryPropertyValue = p1.ConstCfg.InjuryPropertyValue;
			switch (p1.Random.Next(0, 3))
			{
			case 0:
				result.Vigor += injuryPropertyValue;
				break;
			case 1:
				result.Strength += injuryPropertyValue;
				break;
			default:
				result.Bite += injuryPropertyValue;
				break;
			}
		}
		else if (p1.Random.Next(0, 2) == 0)
		{
			result.Hp += p1.ConstCfg.InjuryHpSpValue;
		}
		else
		{
			result.Sp += p1.ConstCfg.InjuryHpSpValue;
		}
		return result;
	}

	private TaiWuXiShuaiBattleDamage _0024uKc(TaiWuXiShuaiBattleDamage p1, int p2)
	{
		p1.Hp *= p2;
		p1.Sp *= p2;
		p1.Durability *= p2;
		p1.Injury.Hp *= p2;
		p1.Injury.Sp *= p2;
		p1.Injury.Vigor *= p2;
		p1.Injury.Strength *= p2;
		p1.Injury.Bite *= p2;
		return p1;
	}

	private TaiWuXiShuaiBattleInjury _0024UKc(TaiWuXiShuaiBattleInjury p1, TaiWuXiShuaiBattleInjury p2)
	{
		p1.Hp += p2.Hp;
		p1.Sp += p2.Sp;
		p1.Vigor += p2.Vigor;
		p1.Strength += p2.Strength;
		p1.Bite += p2.Bite;
		return p1;
	}

	private int _0024vKc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleDamageType p2)
	{
		return p2 switch
		{
			TaiWuXiShuaiBattleDamageType.Vigor => _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Vigor), 
			TaiWuXiShuaiBattleDamageType.Strength => _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Strength), 
			TaiWuXiShuaiBattleDamageType.Bite => _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Bite), 
			_ => 0, 
		};
	}

	private int _0024VKc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattlePropertyType p2)
	{
		long num = _0024wKc(p1.Runtime.Core, p2) - _0024WKc(p1.Runtime.Injury, p2);
		int num2 = 0;
		int num3 = 0;
		if (p1.Runtime.PropertyModifies != null)
		{
			foreach (TaiWuXiShuaiBattlePropertyModify propertyModify in p1.Runtime.PropertyModifies)
			{
				if (propertyModify.PropertyType == p2)
				{
					if (propertyModify.ModifyType == TaiWuXiShuaiBattlePropertyModifyType.Add)
					{
						num += propertyModify.ModifyValue;
					}
					else if (propertyModify.ModifyType == TaiWuXiShuaiBattlePropertyModifyType.AddPercent)
					{
						num2 += propertyModify.ModifyValue;
					}
					else if (propertyModify.ModifyType == TaiWuXiShuaiBattlePropertyModifyType.TotalPercent)
					{
						num3 += propertyModify.ModifyValue;
					}
				}
			}
		}
		num = num * (100L + (long)num2) / 100;
		num = num * (100L + (long)num3) / 100;
		if (num <= 0)
		{
			return 0;
		}
		if (num < int.MaxValue)
		{
			return (int)num;
		}
		return int.MaxValue;
	}

	private int _0024wKc(TaiWuXiShuaiBattleCore p1, TaiWuXiShuaiBattlePropertyType p2)
	{
		return p2 switch
		{
			TaiWuXiShuaiBattlePropertyType.Hp => p1.Hp, 
			TaiWuXiShuaiBattlePropertyType.Sp => p1.Sp, 
			TaiWuXiShuaiBattlePropertyType.Vigor => p1.Vigor, 
			TaiWuXiShuaiBattlePropertyType.Strength => p1.Strength, 
			TaiWuXiShuaiBattlePropertyType.Bite => p1.Bite, 
			TaiWuXiShuaiBattlePropertyType.Deadliness => p1.Deadliness, 
			TaiWuXiShuaiBattlePropertyType.Damage => p1.Damage, 
			TaiWuXiShuaiBattlePropertyType.Cripple => p1.Cripple, 
			TaiWuXiShuaiBattlePropertyType.Defense => p1.Defense, 
			TaiWuXiShuaiBattlePropertyType.DamageReduce => p1.DamageReduce, 
			TaiWuXiShuaiBattlePropertyType.Counter => p1.Counter, 
			_ => 0, 
		};
	}

	private int _0024WKc(TaiWuXiShuaiBattleInjury p1, TaiWuXiShuaiBattlePropertyType p2)
	{
		return p2 switch
		{
			TaiWuXiShuaiBattlePropertyType.Hp => p1.Hp, 
			TaiWuXiShuaiBattlePropertyType.Sp => p1.Sp, 
			TaiWuXiShuaiBattlePropertyType.Vigor => p1.Vigor, 
			TaiWuXiShuaiBattlePropertyType.Strength => p1.Strength, 
			TaiWuXiShuaiBattlePropertyType.Bite => p1.Bite, 
			_ => 0, 
		};
	}

	private bool _0024xKc(TaiWuXiShuaiBattleMatchContext p1)
	{
		if (!_0024XKc(p1.Self))
		{
			return _0024XKc(p1.Enemy);
		}
		return true;
	}

	private bool _0024XKc(TaiWuXiShuaiBattleFighter p1)
	{
		if (p1.Runtime.Hp > 0 && p1.Runtime.Sp > 0)
		{
			return p1.Runtime.Durability <= 0;
		}
		return true;
	}

	private bool _0024yKc(TaiWuXiShuaiBattleFighter p1)
	{
		if (!_0024YKc(p1) && !_0024zKc(p1))
		{
			return _0024ZKc(p1);
		}
		return true;
	}

	private bool _0024YKc(TaiWuXiShuaiBattleFighter p1)
	{
		return _0024elc(p1.Runtime.Hp, _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Hp)) <= 50;
	}

	private bool _0024zKc(TaiWuXiShuaiBattleFighter p1)
	{
		return _0024elc(p1.Runtime.Sp, _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Sp)) <= 50;
	}

	private bool _0024ZKc(TaiWuXiShuaiBattleFighter p1)
	{
		return _0024elc(p1.Runtime.Durability, p1.Runtime.MaxDurability) <= 50;
	}

	private TaiWuXiShuaiBattleReplayMatchResult _0024alc(TaiWuXiShuaiBattleMatchContext p1, bool p2, TaiWuXiShuaiBattleEndReason p3, int p4)
	{
		return new TaiWuXiShuaiBattleReplayMatchResult
		{
			MatchIndex = p1.MatchIndex,
			SelfRuntimeId = p1.Self.Runtime.RuntimeId,
			EnemyRuntimeId = p1.Enemy.Runtime.RuntimeId,
			SelfCricketUid = p1.Self.Runtime.CricketUid,
			EnemyCricketIndex = p1.EnemyCricketIndex,
			IsSelfWin = p2,
			EndReason = p3,
			SelfFinalState = _0024blc(p1.Self),
			EnemyFinalState = _0024blc(p1.Enemy),
			LogStartIndex = p4,
			LogCount = p1.Result.ReplayResult.Logs.Count - p4
		};
	}

	private void _0024Alc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleLogType p2, int p3, TaiWuXiShuaiBattleFighter p4, TaiWuXiShuaiBattleFighter p5, Action<TaiWuXiShuaiBattleLogInfo> p6)
	{
		TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo = new TaiWuXiShuaiBattleLogInfo
		{
			LogType = p2,
			MatchIndex = p1.MatchIndex,
			Round = p3,
			AttackerRuntimeId = (p4?.Runtime.RuntimeId ?? 0),
			DefenderRuntimeId = (p5?.Runtime.RuntimeId ?? 0)
		};
		p6?.Invoke(taiWuXiShuaiBattleLogInfo);
		p1.Result.ReplayResult.Logs.Add(taiWuXiShuaiBattleLogInfo);
	}

	private TaiWuXiShuaiBattleCricketState _0024blc(TaiWuXiShuaiBattleFighter p1)
	{
		return new TaiWuXiShuaiBattleCricketState
		{
			RuntimeId = p1.Runtime.RuntimeId,
			Hp = p1.Runtime.Hp,
			Sp = p1.Runtime.Sp,
			Durability = p1.Runtime.Durability,
			Injury = p1.Runtime.Injury
		};
	}

	private TaiWuXiShuaiBattleEndReason _0024Blc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleFighter p2)
	{
		if (p2.Runtime.Hp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.EnemyHpZero;
		}
		if (p2.Runtime.Sp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.EnemySpZero;
		}
		if (p2.Runtime.Durability <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.EnemyDurabilityZero;
		}
		if (p1.Runtime.Hp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.SelfHpZero;
		}
		if (p1.Runtime.Sp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.SelfSpZero;
		}
		if (p1.Runtime.Durability <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.SelfDurabilityZero;
		}
		return TaiWuXiShuaiBattleEndReason.None;
	}

	private bool _0024clc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleFighter p2)
	{
		if (_0024XKc(p2))
		{
			return true;
		}
		if (_0024XKc(p1))
		{
			return false;
		}
		long num = (long)p1.Runtime.Hp + (long)p1.Runtime.Sp + p1.Runtime.Durability;
		long num2 = (long)p2.Runtime.Hp + (long)p2.Runtime.Sp + p2.Runtime.Durability;
		if (num != num2)
		{
			return num > num2;
		}
		return p1.Runtime.Core.Grade >= p2.Runtime.Core.Grade;
	}

	private bool _0024Clc(TaiWuXiShuaiBattleMatchContext p1)
	{
		return p1.ForceEndReason != TaiWuXiShuaiBattleEndReason.None;
	}

	private bool _0024dlc(TaiWuXiShuaiBattleAttackStatus p1, TaiWuXiShuaiBattleAttackStatus p2)
	{
		return (p1 & p2) == p2;
	}

	private bool _0024Dlc(TaiWuXiShuaiBattleMatchContext p1, int p2)
	{
		p2 = _0024glc(p2, 0, 100);
		if (p2 > 0)
		{
			return p1.Random.Next(0, 100) < p2;
		}
		return false;
	}

	private int _0024elc(int p1, int p2)
	{
		if (p2 <= 0)
		{
			if (p1 <= 0)
			{
				return 0;
			}
			return 100;
		}
		long num = (long)p1 * 100L / p2;
		return _0024glc((int)num, 0, 100);
	}

	private int _0024Elc(int p1, int p2)
	{
		return (int)((long)p1 * (long)p2 / 100);
	}

	private int _0024flc(int p1, int p2)
	{
		return (int)(p1 * (100L + (long)p2) / 100);
	}

	private int _0024Flc(int p1, int p2, int p3)
	{
		if (p3 <= 0 || p1 <= 0 || p2 <= 0)
		{
			return 0;
		}
		return (int)(((long)p1 * (long)p2 + p3 - 1) / p3);
	}

	private int _0024glc(int p1, int p2, int p3)
	{
		if (p1 < p2)
		{
			return p2;
		}
		if (p1 > p3)
		{
			return p3;
		}
		return p1;
	}

	private void _0024Glc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		if (p3 == null)
		{
			p3 = new TaiWuXiShuaiBattleSkillEventContext();
		}
		p3.TopContext = p1;
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = (_0024hlc(p1.Self) ? p1.Self : null);
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter2 = (_0024hlc(p1.Enemy) ? p1.Enemy : null);
		TaiWuXiShuaiBattleSkillPriority num = ((taiWuXiShuaiBattleFighter == null) ? TaiWuXiShuaiBattleSkillPriority.Normal : _0024Hlc(taiWuXiShuaiBattleFighter.Runtime.SkillType, p2));
		TaiWuXiShuaiBattleSkillPriority taiWuXiShuaiBattleSkillPriority = ((taiWuXiShuaiBattleFighter2 == null) ? TaiWuXiShuaiBattleSkillPriority.Normal : _0024Hlc(taiWuXiShuaiBattleFighter2.Runtime.SkillType, p2));
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter3;
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter4;
		if (num > taiWuXiShuaiBattleSkillPriority)
		{
			taiWuXiShuaiBattleFighter3 = taiWuXiShuaiBattleFighter2;
			taiWuXiShuaiBattleFighter4 = taiWuXiShuaiBattleFighter;
		}
		else
		{
			taiWuXiShuaiBattleFighter3 = taiWuXiShuaiBattleFighter;
			taiWuXiShuaiBattleFighter4 = taiWuXiShuaiBattleFighter2;
		}
		p3.FirstSkillOwner = taiWuXiShuaiBattleFighter3;
		p3.SecondSkillPrechecked = taiWuXiShuaiBattleFighter4 != null && _0024ilc(taiWuXiShuaiBattleFighter4, p2, p3);
		if (taiWuXiShuaiBattleFighter3 != null && _0024ilc(taiWuXiShuaiBattleFighter3, p2, p3))
		{
			_0024Ilc(taiWuXiShuaiBattleFighter3, p2, p3);
		}
		if (p3.SecondSkillPrechecked && taiWuXiShuaiBattleFighter4 != null)
		{
			_0024Ilc(taiWuXiShuaiBattleFighter4, p2, p3);
		}
	}

	private bool _0024hlc(TaiWuXiShuaiBattleFighter p1)
	{
		if (p1 == null || p1.Runtime.SkillType == TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
		{
			return false;
		}
		return _0024Vlc(p1.Runtime.SkillType)?.Enabled ?? false;
	}

	private TaiWuXiShuaiBattleSkillPriority _0024Hlc(TaiWuXiShuaiBattleSkillType p1, TaiWuXiShuaiBattleSkillEvent p2)
	{
		switch (p1)
		{
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ExtraWager:
			return TaiWuXiShuaiBattleSkillPriority.ExtraWager;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenCritical:
			if (p2 == TaiWuXiShuaiBattleSkillEvent.CheckCritical)
			{
				return TaiWuXiShuaiBattleSkillPriority.HalfFallenCriticalCheckCritical;
			}
			break;
		}
		if (p1 == TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_LoopCriticalParry && (p2 == TaiWuXiShuaiBattleSkillEvent.CheckCritical || p2 == TaiWuXiShuaiBattleSkillEvent.CheckParry))
		{
			return TaiWuXiShuaiBattleSkillPriority.LoopCriticalParryCheckCriticalOrParry;
		}
		return p1 switch
		{
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_PreventSkill => TaiWuXiShuaiBattleSkillPriority.PreventSkill, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CriticalRecover => TaiWuXiShuaiBattleSkillPriority.CriticalRecover, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AcceptDamageRecover => TaiWuXiShuaiBattleSkillPriority.AcceptDamageRecover, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AvoidCriticalParry => TaiWuXiShuaiBattleSkillPriority.AvoidCriticalParry, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AddCriticalDamage => TaiWuXiShuaiBattleSkillPriority.AddCriticalDamage, 
			_ => TaiWuXiShuaiBattleSkillPriority.Normal, 
		};
	}

	private bool _0024ilc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		TaiWuXiShuaiBattleSkillType skillType = p1.Runtime.SkillType;
		bool flag;
		switch (skillType)
		{
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ExtraWager:
			if (p2 == TaiWuXiShuaiBattleSkillEvent.CombatEnd)
			{
				return p3.Winner != p1;
			}
			return false;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenCritical:
			return _0024jlc(p1, p2, p3);
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AdvanceParry:
			flag = _0024klc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_NormalAttackAlwaysVigor:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.ExtraVigor && p3.DamageType == TaiWuXiShuaiBattleDamageType.Bite && !p3.CheckResult && p3.Attacker == p1;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AvoidCriticalParry:
			flag = _0024llc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AddCriticalDamage:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.CheckCritical && !p3.CheckResult && p3.Attacker == p1 && _0024Dlc(p3.TopContext, _0024wlc(skillType, 1, 50));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartMakeDamage:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.RoundStart;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterDoubleDamage:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.CheckDamage && p3.DamageType == TaiWuXiShuaiBattleDamageType.Strength && p3.Attacker == p1 && p3.Damage.HasValue && _0024xlc(p3.Damage.Value) && _0024Dlc(p3.TopContext, _0024wlc(skillType, 1, 50));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CombatStartMakeDamage:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.CombatStart;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AcceptDamageRecover:
			flag = _0024Llc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterAddStrength:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.DoDamage && p3.DamageType == TaiWuXiShuaiBattleDamageType.Strength;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_MutualDamage:
			flag = _0024Mlc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AttackAddBite:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.DoDamage && p3.DamageType == TaiWuXiShuaiBattleDamageType.Bite;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ParryMakeDamage:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.DoDamage && p3.Defender == p1 && p3.AttackStatus.HasValue && _0024dlc(p3.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Parry) && _0024Dlc(p3.TopContext, _0024wlc(skillType, 1, 50));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenAddProperty:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.DoDamage && !p1.SkillState.HalfFallenAddPropertyInvoked && _0024yKc(p1);
			if (flag)
			{
				p1.SkillState.HalfFallenAddPropertyInvoked = true;
			}
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartAddProperty:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.RoundStart && _0024Dlc(p3.TopContext, _0024wlc(skillType, 1, 66));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CriticalRecover:
			flag = _0024Olc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_VigorAddVigor:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.DoDamage && p3.DamageType == TaiWuXiShuaiBattleDamageType.Vigor;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_PreventSkill:
			if (p3.FirstSkillOwner == p1 && p3.SecondSkillPrechecked)
			{
				return _0024Dlc(p3.TopContext, _0024wlc(skillType, 1, 50));
			}
			return false;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartReduceProperty:
			flag = _0024Plc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_LoopCriticalParry:
			return _0024qlc(p1, p2, p3);
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_BeHitAddProperty:
			flag = p2 == TaiWuXiShuaiBattleSkillEvent.DoDamage && p3.Defender == p1 && _0024Xlc(p3.DamageType) && _0024Dlc(p3.TopContext, _0024wlc(skillType, 1, 66));
			break;
		default:
			return false;
		}
		if (flag)
		{
			_0024Ulc(p3.TopContext, p1);
		}
		return flag;
	}

	private void _0024Ilc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		TaiWuXiShuaiBattleSkillType skillType = p1.Runtime.SkillType;
		switch (skillType)
		{
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ExtraWager:
			p1.SkillState.ExtraWagerInvoked = true;
			_0024Ulc(p3.TopContext, p1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenCritical:
			_0024Jlc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AdvanceParry:
			_0024Klc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_NormalAttackAlwaysVigor:
			p3.CheckResult = true;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AvoidCriticalParry:
			p3.CheckResult = false;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AddCriticalDamage:
			_0024ulc(p3.TopContext, p1, p1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Damage, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024wlc(skillType, 2, 10));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartMakeDamage:
			_0024Rlc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterDoubleDamage:
			if (p3.Damage.HasValue)
			{
				TaiWuXiShuaiBattleDamage value = p3.Damage.Value;
				value.Hp *= 2;
				value.Sp *= 2;
				value.Durability *= 2;
				p3.Damage = value;
			}
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CombatStartMakeDamage:
			_0024rlc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AcceptDamageRecover:
			_0024mlc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterAddStrength:
			_0024ulc(p3.TopContext, p1, p1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Strength, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024wlc(skillType, 1, 6));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_MutualDamage:
			_0024nlc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AttackAddBite:
			_0024ulc(p3.TopContext, p1, p1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Bite, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024wlc(skillType, 1, 6));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ParryMakeDamage:
			_0024slc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenAddProperty:
			_0024Slc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartAddProperty:
			_0024tlc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CriticalRecover:
			_0024plc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_VigorAddVigor:
			_0024ulc(p3.TopContext, p1, p1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Vigor, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024wlc(skillType, 1, 6));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_PreventSkill:
			p3.SecondSkillPrechecked = false;
			_0024Ulc(p3.TopContext, p1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartReduceProperty:
			_0024Tlc(p1, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_LoopCriticalParry:
			_0024Qlc(p1, p2, p3);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_BeHitAddProperty:
			_0024ulc(p3.TopContext, p1, p1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, _0024ylc(p3.DamageType), TaiWuXiShuaiBattlePropertyModifyType.Add, _0024wlc(skillType, 2, 1));
			break;
		}
	}

	private bool _0024jlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		switch (p2)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			if (p3.Attacker == p1)
			{
				return p1.SkillState.HalfFallenCriticalAttacking;
			}
			return false;
		default:
			return false;
		case TaiWuXiShuaiBattleSkillEvent.DoDamage:
		{
			bool flag = _0024YKc(p1);
			bool flag2 = _0024zKc(p1);
			bool flag3 = _0024ZKc(p1);
			bool num = (!p1.SkillState.HalfFallenHpInvoked & flag) || (!p1.SkillState.HalfFallenSpInvoked & flag2) || (!p1.SkillState.HalfFallenDurabilityInvoked & flag3);
			p1.SkillState.HalfFallenHpInvoked |= flag;
			p1.SkillState.HalfFallenSpInvoked |= flag2;
			p1.SkillState.HalfFallenDurabilityInvoked |= flag3;
			if (num)
			{
				_0024Ulc(p3.TopContext, p1);
			}
			return num;
		}
		}
	}

	private void _0024Jlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		switch (p2)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			p3.CheckResult = true;
			break;
		case TaiWuXiShuaiBattleSkillEvent.DoDamage:
			p1.SkillState.HalfFallenCriticalAttacking = true;
			try
			{
				_0024OKc(p3.TopContext, p1, _0024Wlc(p3.TopContext, p1), TaiWuXiShuaiBattleDamageType.Bite);
				break;
			}
			finally
			{
				p1.SkillState.HalfFallenCriticalAttacking = false;
			}
		}
	}

	private bool _0024klc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		if (p2 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || p3.Defender != p1 || !p3.Damage.HasValue)
		{
			return false;
		}
		TaiWuXiShuaiBattleDamage value = p3.Damage.Value;
		int p4 = _0024wlc(p1.Runtime.SkillType, 1, 33);
		if (value.Hp > 0)
		{
			p1.SkillState.AdvanceAffectHp = _0024Dlc(p3.TopContext, p4);
		}
		if (value.Sp > 0)
		{
			p1.SkillState.AdvanceAffectSp = _0024Dlc(p3.TopContext, p4);
		}
		if (!p1.SkillState.AdvanceAffectHp)
		{
			return p1.SkillState.AdvanceAffectSp;
		}
		return true;
	}

	private void _0024Klc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		if (p2.Damage.HasValue)
		{
			TaiWuXiShuaiBattleDamage value = p2.Damage.Value;
			if (p1.SkillState.AdvanceAffectHp)
			{
				value.Hp = 0;
			}
			if (p1.SkillState.AdvanceAffectSp)
			{
				value.Sp = 0;
			}
			p2.Damage = value;
		}
	}

	private bool _0024llc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		bool num;
		if (p2 != TaiWuXiShuaiBattleSkillEvent.CheckCritical)
		{
			if (p2 != TaiWuXiShuaiBattleSkillEvent.CheckParry)
			{
				goto IL_004a;
			}
			num = p3.Attacker == p1;
		}
		else
		{
			num = p3.Defender == p1;
		}
		if (num && p3.CheckResult)
		{
			return _0024Dlc(p3.TopContext, _0024wlc(p1.Runtime.SkillType, 1, 66));
		}
		goto IL_004a;
		IL_004a:
		return false;
	}

	private bool _0024Llc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		if (p2 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || p3.Defender != p1 || !p3.Damage.HasValue)
		{
			return false;
		}
		int p4 = _0024wlc(p1.Runtime.SkillType, 2, 50);
		TaiWuXiShuaiBattleDamage value = p3.Damage.Value;
		if (_0024Elc(value.Hp, p4) > 0 || _0024Elc(value.Sp, p4) > 0)
		{
			return _0024Dlc(p3.TopContext, _0024wlc(p1.Runtime.SkillType, 1, 66));
		}
		return false;
	}

	private void _0024mlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		if (p2.Damage.HasValue)
		{
			int p3 = _0024wlc(p1.Runtime.SkillType, 2, 50);
			TaiWuXiShuaiBattleDamage value = p2.Damage.Value;
			int num = ((value.Sp > 0) ? _0024Elc(value.Sp, p3) : 0);
			int num2 = ((value.Hp > 0) ? _0024Elc(value.Hp, p3) : 0);
			value.Hp -= num;
			value.Sp -= num2;
			p2.Damage = value;
		}
	}

	private bool _0024Mlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		if (p2 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || p3.Attacker != p1 || !p3.Damage.HasValue)
		{
			return false;
		}
		p1.SkillState.MutualHpInvoked = false;
		p1.SkillState.MutualSpInvoked = false;
		TaiWuXiShuaiBattleDamage value = p3.Damage.Value;
		int p4 = _0024olc(p1, TaiWuXiShuaiBattlePropertyType.Hp);
		int p5 = _0024olc(p1, TaiWuXiShuaiBattlePropertyType.Sp);
		if (value.Hp > 0 && _0024Dlc(p3.TopContext, p4))
		{
			p1.SkillState.MutualHpInvoked = true;
		}
		if (value.Sp > 0 && _0024Dlc(p3.TopContext, p5))
		{
			p1.SkillState.MutualSpInvoked = true;
		}
		if (!p1.SkillState.MutualHpInvoked)
		{
			return p1.SkillState.MutualSpInvoked;
		}
		return true;
	}

	private void _0024nlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		if (p2.Damage.HasValue)
		{
			TaiWuXiShuaiBattleSkillType skillType = p1.Runtime.SkillType;
			TaiWuXiShuaiBattleDamage value = p2.Damage.Value;
			int p3 = _0024olc(p1, TaiWuXiShuaiBattlePropertyType.Hp);
			int p4 = _0024olc(p1, TaiWuXiShuaiBattlePropertyType.Sp);
			if (p1.SkillState.MutualHpInvoked)
			{
				value.Hp = _0024flc(value.Hp, _0024Nlc(skillType, p3));
			}
			if (p1.SkillState.MutualSpInvoked)
			{
				value.Sp = _0024flc(value.Sp, _0024Nlc(skillType, p4));
			}
			p2.Damage = value;
			int p5 = _0024wlc(skillType, 1, 10);
			int num = (p1.SkillState.MutualHpInvoked ? _0024Elc(p1.Runtime.Hp, p5) : 0);
			int num2 = (p1.SkillState.MutualSpInvoked ? _0024Elc(p1.Runtime.Sp, p5) : 0);
			if (num != 0 || num2 != 0)
			{
				TaiWuXiShuaiBattleDamage p6 = _0024QKc(TaiWuXiShuaiBattleDamageType.Skill);
				p6.Hp = num;
				p6.Sp = num2;
				_0024rKc(p2.TopContext, p1, p1, TaiWuXiShuaiBattleDamageType.Skill, p6);
			}
		}
	}

	private int _0024Nlc(TaiWuXiShuaiBattleSkillType p1, int p2)
	{
		int num = _0024wlc(p1, 4, 2);
		if (num <= 0)
		{
			return _0024wlc(p1, 2, 20);
		}
		return _0024wlc(p1, 2, 20) + p2 * _0024wlc(p1, 3, 5) / num;
	}

	private int _0024olc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattlePropertyType p2)
	{
		int num = _0024VKc(p1, p2);
		int num2 = ((p2 == TaiWuXiShuaiBattlePropertyType.Hp) ? p1.Runtime.Hp : p1.Runtime.Sp);
		return _0024elc(num - num2, num);
	}

	private bool _0024Olc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		if (p2 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || p3.Attacker != p1 || !p3.Damage.HasValue || !p3.AttackStatus.HasValue)
		{
			return false;
		}
		TaiWuXiShuaiBattleDamage value = p3.Damage.Value;
		if (value.Hp > 0 || value.Sp > 0)
		{
			return _0024dlc(p3.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Critical);
		}
		return false;
	}

	private void _0024plc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		if (p2.Damage.HasValue)
		{
			TaiWuXiShuaiBattleDamage value = p2.Damage.Value;
			TaiWuXiShuaiBattleDamage p3 = _0024QKc(TaiWuXiShuaiBattleDamageType.Skill);
			if (value.Hp > 0)
			{
				p3.Hp = -value.Hp;
			}
			if (value.Sp > 0)
			{
				p3.Sp = -value.Sp;
			}
			_0024rKc(p2.TopContext, p1, p1, TaiWuXiShuaiBattleDamageType.Skill, p3);
		}
	}

	private bool _0024Plc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		if (p2 != TaiWuXiShuaiBattleSkillEvent.RoundStart)
		{
			return false;
		}
		TaiWuXiShuaiBattleFighter p4 = _0024Wlc(p3.TopContext, p1);
		int num = 0;
		int num2 = _0024wlc(p1.Runtime.SkillType, 1, 20);
		if (_0024VKc(p4, TaiWuXiShuaiBattlePropertyType.Vigor) < _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Vigor))
		{
			num += num2;
		}
		if (_0024VKc(p4, TaiWuXiShuaiBattlePropertyType.Strength) < _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Strength))
		{
			num += num2;
		}
		if (_0024VKc(p4, TaiWuXiShuaiBattlePropertyType.Bite) < _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Bite))
		{
			num += num2;
		}
		return _0024Dlc(p3.TopContext, num);
	}

	private bool _0024qlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		TaiWuXiShuaiBattleSkillState skillState = p1.SkillState;
		switch (p2)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			if (skillState.LoopNextCritical)
			{
				return p3.Attacker == p1;
			}
			return false;
		case TaiWuXiShuaiBattleSkillEvent.CheckParry:
			if (skillState.LoopNextParry)
			{
				return p3.Defender == p1;
			}
			return false;
		case TaiWuXiShuaiBattleSkillEvent.CheckDamage:
			if (p3.AttackStatus.HasValue)
			{
				bool flag = false;
				if (skillState.LoopIsNextCritical && p3.Attacker == p1)
				{
					skillState.LoopIsNextCritical = false;
				}
				else if (skillState.LoopIsNextParry && p3.Defender == p1)
				{
					skillState.LoopIsNextParry = false;
				}
				else if (_0024dlc(p3.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Critical) && p3.Attacker == p1)
				{
					flag = true;
				}
				else if (_0024dlc(p3.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Parry) && p3.Defender == p1)
				{
					flag = true;
				}
				if (flag)
				{
					_0024Ulc(p3.TopContext, p1);
				}
				return flag;
			}
			goto default;
		default:
			return false;
		}
	}

	private void _0024Qlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEvent p2, TaiWuXiShuaiBattleSkillEventContext p3)
	{
		TaiWuXiShuaiBattleSkillState skillState = p1.SkillState;
		switch (p2)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			p3.CheckResult = true;
			skillState.LoopNextCritical = false;
			skillState.LoopIsNextCritical = true;
			break;
		case TaiWuXiShuaiBattleSkillEvent.CheckParry:
			p3.CheckResult = true;
			skillState.LoopNextParry = false;
			skillState.LoopIsNextParry = true;
			break;
		case TaiWuXiShuaiBattleSkillEvent.CheckDamage:
			if (p3.AttackStatus.HasValue)
			{
				if (_0024dlc(p3.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Critical) && p3.Attacker == p1)
				{
					skillState.LoopNextParry = true;
				}
				else if (_0024dlc(p3.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Parry) && p3.Defender == p1)
				{
					skillState.LoopNextCritical = true;
				}
			}
			break;
		}
	}

	private void _0024rlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		TaiWuXiShuaiBattleSkillType skillType = p1.Runtime.SkillType;
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = _0024Wlc(p2.TopContext, p1);
		int p3 = _0024wlc(skillType, 1, 1);
		int p4 = _0024wlc(skillType, 2, 3);
		TaiWuXiShuaiBattleDamage p5 = _0024QKc(TaiWuXiShuaiBattleDamageType.Skill);
		p5.Hp = _0024Flc(_0024VKc(taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattlePropertyType.Hp), p3, p4);
		p5.Sp = _0024Flc(_0024VKc(taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattlePropertyType.Sp), p3, p4);
		_0024rKc(p2.TopContext, p1, taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattleDamageType.Skill, p5);
	}

	private void _0024Rlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		TaiWuXiShuaiBattleSkillType skillType = p1.Runtime.SkillType;
		int num = _0024Flc(p2.TopContext.Round, _0024wlc(skillType, 1, 150), _0024wlc(skillType, 2, 100));
		TaiWuXiShuaiBattleDamage p3 = _0024QKc(TaiWuXiShuaiBattleDamageType.Skill);
		p3.Hp = num;
		p3.Sp = num;
		TaiWuXiShuaiBattleFighter p4 = _0024Wlc(p2.TopContext, p1);
		_0024rKc(p2.TopContext, p1, p4, TaiWuXiShuaiBattleDamageType.Skill, p3);
	}

	private void _0024slc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		TaiWuXiShuaiBattleDamage p3 = _0024QKc(TaiWuXiShuaiBattleDamageType.Skill);
		p3.Hp = _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Bite);
		p3.Sp = _0024VKc(p1, TaiWuXiShuaiBattlePropertyType.Vigor);
		TaiWuXiShuaiBattleFighter p4 = _0024Wlc(p2.TopContext, p1);
		_0024rKc(p2.TopContext, p1, p4, TaiWuXiShuaiBattleDamageType.Skill, p3);
	}

	private void _0024Slc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		TaiWuXiShuaiBattlePropertyType[] array = new TaiWuXiShuaiBattlePropertyType[9]
		{
			TaiWuXiShuaiBattlePropertyType.Vigor,
			TaiWuXiShuaiBattlePropertyType.Strength,
			TaiWuXiShuaiBattlePropertyType.Bite,
			TaiWuXiShuaiBattlePropertyType.Deadliness,
			TaiWuXiShuaiBattlePropertyType.Damage,
			TaiWuXiShuaiBattlePropertyType.Cripple,
			TaiWuXiShuaiBattlePropertyType.Defense,
			TaiWuXiShuaiBattlePropertyType.DamageReduce,
			TaiWuXiShuaiBattlePropertyType.Counter
		};
		int p3 = _0024wlc(p1.Runtime.SkillType, 1, 50);
		TaiWuXiShuaiBattlePropertyType[] array2 = array;
		foreach (TaiWuXiShuaiBattlePropertyType p4 in array2)
		{
			_0024ulc(p2.TopContext, p1, p1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, p4, TaiWuXiShuaiBattlePropertyModifyType.AddPercent, p3);
		}
	}

	private void _0024tlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		TaiWuXiShuaiBattlePropertyType p3 = _0024Ylc(p2.TopContext);
		_0024ulc(p2.TopContext, p1, p1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Round, p3, TaiWuXiShuaiBattlePropertyModifyType.AddPercent, _0024wlc(p1.Runtime.SkillType, 2, 100));
	}

	private void _0024Tlc(TaiWuXiShuaiBattleFighter p1, TaiWuXiShuaiBattleSkillEventContext p2)
	{
		int num = p2.TopContext.Random.Next(0, 3);
		_0024ulc(p2.TopContext, p1, _0024Wlc(p2.TopContext, p1), TaiWuXiShuaiBattlePropertyModifyLifeCycle.Round, num switch
		{
			0 => TaiWuXiShuaiBattlePropertyType.Deadliness, 
			1 => TaiWuXiShuaiBattlePropertyType.Defense, 
			_ => TaiWuXiShuaiBattlePropertyType.Counter, 
		}, TaiWuXiShuaiBattlePropertyModifyType.TotalPercent, -100);
	}

	private void _0024ulc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2, TaiWuXiShuaiBattleFighter p3, TaiWuXiShuaiBattlePropertyModifyLifeCycle p4, TaiWuXiShuaiBattlePropertyType p5, TaiWuXiShuaiBattlePropertyModifyType p6, int p7)
	{
		TaiWuXiShuaiBattlePropertyModify item = new TaiWuXiShuaiBattlePropertyModify
		{
			LifeCycle = p4,
			PropertyType = p5,
			ModifyType = p6,
			ModifyValue = p7
		};
		p3.Runtime.PropertyModifies.Add(item);
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.SkillPropertyModify, p1.Round, p2, p3, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.SkillType = p2.Runtime.SkillType;
			taiWuXiShuaiBattleLogInfo.PropertyType = p5;
			taiWuXiShuaiBattleLogInfo.PropertyModifyType = p6;
			taiWuXiShuaiBattleLogInfo.PropertyModifyValue = p7;
			taiWuXiShuaiBattleLogInfo.PropertyModifyLifeCycle = p4;
		});
	}

	private void _0024Ulc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2)
	{
		_0024Alc(p1, TaiWuXiShuaiBattleLogType.Skill, p1.Round, p2, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.SkillType = p2.Runtime.SkillType;
		});
	}

	private void _0024vlc(TaiWuXiShuaiBattleFighter p1)
	{
		for (int num = p1.Runtime.PropertyModifies.Count - 1; num >= 0; num--)
		{
			if (p1.Runtime.PropertyModifies.get_Item(num).LifeCycle == TaiWuXiShuaiBattlePropertyModifyLifeCycle.Round)
			{
				p1.Runtime.PropertyModifies.RemoveAt(num);
			}
		}
	}

	private ConfigDataTaiWuXiShuaiBattleSkillInfo _0024Vlc(TaiWuXiShuaiBattleSkillType p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleSkillInfo((int)p1);
	}

	private int _0024wlc(TaiWuXiShuaiBattleSkillType p1, int p2, int p3)
	{
		ConfigDataTaiWuXiShuaiBattleSkillInfo configDataTaiWuXiShuaiBattleSkillInfo = _0024Vlc(p1);
		if (configDataTaiWuXiShuaiBattleSkillInfo == null)
		{
			return p3;
		}
		return p2 switch
		{
			1 => configDataTaiWuXiShuaiBattleSkillInfo.Param1, 
			2 => configDataTaiWuXiShuaiBattleSkillInfo.Param2, 
			3 => configDataTaiWuXiShuaiBattleSkillInfo.Param3, 
			4 => configDataTaiWuXiShuaiBattleSkillInfo.Param4, 
			_ => p3, 
		};
	}

	private TaiWuXiShuaiBattleFighter _0024Wlc(TaiWuXiShuaiBattleMatchContext p1, TaiWuXiShuaiBattleFighter p2)
	{
		if (p2 != p1.Self)
		{
			return p1.Self;
		}
		return p1.Enemy;
	}

	private bool _0024xlc(TaiWuXiShuaiBattleDamage p1)
	{
		if (p1.Hp == 0 && p1.Sp == 0)
		{
			return p1.Durability != 0;
		}
		return true;
	}

	private bool _0024Xlc(TaiWuXiShuaiBattleDamageType? p1)
	{
		if (p1 != TaiWuXiShuaiBattleDamageType.Vigor && p1 != TaiWuXiShuaiBattleDamageType.Strength)
		{
			return p1 == TaiWuXiShuaiBattleDamageType.Bite;
		}
		return true;
	}

	private TaiWuXiShuaiBattlePropertyType _0024ylc(TaiWuXiShuaiBattleDamageType? p1)
	{
		if (p1 == TaiWuXiShuaiBattleDamageType.Vigor)
		{
			return TaiWuXiShuaiBattlePropertyType.Vigor;
		}
		if (p1 == TaiWuXiShuaiBattleDamageType.Strength)
		{
			return TaiWuXiShuaiBattlePropertyType.Strength;
		}
		if (p1 == TaiWuXiShuaiBattleDamageType.Bite)
		{
			return TaiWuXiShuaiBattlePropertyType.Bite;
		}
		return TaiWuXiShuaiBattlePropertyType.Invalid;
	}

	private TaiWuXiShuaiBattlePropertyType _0024Ylc(TaiWuXiShuaiBattleMatchContext p1)
	{
		return p1.Random.Next(0, 3) switch
		{
			0 => TaiWuXiShuaiBattlePropertyType.Vigor, 
			1 => TaiWuXiShuaiBattlePropertyType.Strength, 
			_ => TaiWuXiShuaiBattlePropertyType.Bite, 
		};
	}
}
