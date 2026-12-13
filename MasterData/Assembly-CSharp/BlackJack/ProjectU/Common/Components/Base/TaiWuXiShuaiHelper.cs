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

	public bool _0024PJc(TaiWuXiShuaiCricketInfo _1, out TaiWuXiShuaiBattleCricketRuntimeInfo _1, out int _1)
	{
		return _0024sJc(_1, 0, out _1, out _1);
	}

	public bool _0024qJc(TaiWuXSBattleCricketInfo _1, out TaiWuXiShuaiBattleCricketRuntimeInfo _1, out int _1)
	{
		return _0024SJc(_1, 0, out _1, out _1);
	}

	public bool _0024QJc(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, ConfigDataTaiWuXiShuaiMasterNodeInfo _1, int _1, out TaiWuXiShuaiBattleCalcResult _1, out int _1)
	{
		_1 = null;
		if (_1 == null)
		{
			_1 = 16173;
			return false;
		}
		ConfigDataTaiWuXiShuaiBattleConstInfo configDataTaiWuXiShuaiBattleConstInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleConstInfo(_1.ConstId);
		if (configDataTaiWuXiShuaiBattleConstInfo == null)
		{
			_1 = 16185;
			return false;
		}
		int num = Math.Max(1, configDataTaiWuXiShuaiBattleConstInfo.MatchCount);
		int num2 = Math.Max(1, configDataTaiWuXiShuaiBattleConstInfo.WinCountToFinish);
		if (!_0024rJc(_1, num, out var _2, out _1))
		{
			return false;
		}
		if (!_0024RJc(_1.BattleCrickets, num, out var _3, out _1))
		{
			return false;
		}
		_1 = new TaiWuXiShuaiBattleCalcResult();
		_1.ReplayResult.RandomSeed = _1;
		foreach (TaiWuXiShuaiBattleCricketRuntimeInfo item in _2)
		{
			_1.ReplayResult.SelfCrickets.Add(_0024WJc(item));
		}
		foreach (TaiWuXiShuaiBattleCricketRuntimeInfo item2 in _3)
		{
			_1.ReplayResult.EnemyCrickets.Add(_0024WJc(item2));
		}
		Random random = new Random(_1);
		for (int i = 0; i < num; i++)
		{
			TaiWuXiShuaiBattleMatchContext taiWuXiShuaiBattleMatchContext = new TaiWuXiShuaiBattleMatchContext
			{
				ConstCfg = configDataTaiWuXiShuaiBattleConstInfo,
				Random = random,
				Result = _1,
				MatchIndex = i + 1,
				EnemyCricketIndex = i + 1
			};
			TaiWuXiShuaiBattleReplayMatchResult taiWuXiShuaiBattleReplayMatchResult = _0024xJc(taiWuXiShuaiBattleMatchContext, _0024wJc(_2.get_Item(i)), _0024wJc(_3.get_Item(i)));
			_1.ReplayResult.MatchResults.Add(taiWuXiShuaiBattleReplayMatchResult);
			_1.SettlementResult.MatchInfos.Add(new TaiWuXiShuaiBattleSettlementMatchInfo
			{
				MatchIndex = taiWuXiShuaiBattleReplayMatchResult.MatchIndex,
				SelfCricketUid = taiWuXiShuaiBattleReplayMatchResult.SelfCricketUid,
				EnemyCricketIndex = taiWuXiShuaiBattleReplayMatchResult.EnemyCricketIndex,
				IsSelfWin = taiWuXiShuaiBattleReplayMatchResult.IsSelfWin,
				EndReason = taiWuXiShuaiBattleReplayMatchResult.EndReason
			});
			_1.SettlementResult.CompletedMatchCount++;
			if (taiWuXiShuaiBattleReplayMatchResult.IsSelfWin)
			{
				_1.SettlementResult.SelfWinCount++;
			}
			else
			{
				_1.SettlementResult.EnemyWinCount++;
			}
			if (_1.SettlementResult.SelfWinCount >= num2 || _1.SettlementResult.EnemyWinCount >= num2)
			{
				break;
			}
		}
		_1.SettlementResult.IsWin = _1.SettlementResult.SelfWinCount >= num2;
		_1 = 0;
		return true;
	}

	private bool _0024rJc(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, int _1, out List<TaiWuXiShuaiBattleCricketRuntimeInfo> _1, out int _1)
	{
		_1 = null;
		if (_1 == null || _1.Count != _1)
		{
			_1 = 16183;
			return false;
		}
		HashSet<long> hashSet = new HashSet<long>();
		_1 = new List<TaiWuXiShuaiBattleCricketRuntimeInfo>();
		for (int i = 0; i < _1.Count; i++)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _1.get_Item(i);
			if (taiWuXiShuaiCricketInfo == null || taiWuXiShuaiCricketInfo.CricketUid <= 0 || !hashSet.Add(taiWuXiShuaiCricketInfo.CricketUid))
			{
				_1 = 16183;
				return false;
			}
			if (!_0024sJc(taiWuXiShuaiCricketInfo, i + 1, out var _2, out _1))
			{
				return false;
			}
			_1.Add(_2);
		}
		_1 = 0;
		return true;
	}

	private bool _0024RJc(IReadOnlyList<TaiWuXSBattleCricketInfo> _1, int _1, out List<TaiWuXiShuaiBattleCricketRuntimeInfo> _1, out int _1)
	{
		_1 = null;
		if (_1 == null || _1.Count != _1)
		{
			_1 = 16184;
			return false;
		}
		_1 = new List<TaiWuXiShuaiBattleCricketRuntimeInfo>();
		for (int i = 0; i < _1.Count; i++)
		{
			if (!_0024SJc(_1.get_Item(i), 1000 + i + 1, out var _2, out _1))
			{
				return false;
			}
			_1.Add(_2);
		}
		_1 = 0;
		return true;
	}

	private bool _0024sJc(TaiWuXiShuaiCricketInfo _1, int _1, out TaiWuXiShuaiBattleCricketRuntimeInfo _1, out int _1)
	{
		_1 = null;
		if (_1 == null)
		{
			_1 = 16183;
			return false;
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId);
			if (configDataTaiWuXiShuaiCricketNormalColorInfo == null || configDataTaiWuXiShuaiCricketPartInfo == null)
			{
				_1 = 16183;
				return false;
			}
			return _0024TJc(_1, _1.CricketUid, configDataTaiWuXiShuaiCricketNormalColorInfo, configDataTaiWuXiShuaiCricketPartInfo, out _1, out _1);
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId);
			return _0024uJc(_1, _1.CricketUid, _1.CricketType, _1.SpecialId, configDataTaiWuXiShuaiTrueColorCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.IsTrash ?? false, out _1, out _1);
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId);
		return _0024uJc(_1, _1.CricketUid, _1.CricketType, _1.SpecialId, configDataTaiWuXiShuaiRareCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.IsTrash ?? false, out _1, out _1);
	}

	private bool _0024SJc(TaiWuXSBattleCricketInfo _1, int _1, out TaiWuXiShuaiBattleCricketRuntimeInfo _1, out int _1)
	{
		_1 = null;
		if (_1 == null || _0024tJc(_1) != 1)
		{
			_1 = 16184;
			return false;
		}
		if (_1.RareCricketId > 0)
		{
			ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.RareCricketId);
			return _0024uJc(_1, 0L, TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare, _1.RareCricketId, configDataTaiWuXiShuaiRareCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiRareCricketInfo?.IsTrash ?? false, out _1, out _1);
		}
		if (_1.TrueColorId > 0)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.TrueColorId);
			return _0024uJc(_1, 0L, TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor, _1.TrueColorId, configDataTaiWuXiShuaiTrueColorCricketInfo?.Grade ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.BattleProp ?? 0, configDataTaiWuXiShuaiTrueColorCricketInfo?.IsTrash ?? false, out _1, out _1);
		}
		ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.NormalColorId);
		ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.NormalPartId);
		if (configDataTaiWuXiShuaiCricketNormalColorInfo == null || configDataTaiWuXiShuaiCricketPartInfo == null)
		{
			_1 = 16184;
			return false;
		}
		return _0024TJc(_1, 0L, configDataTaiWuXiShuaiCricketNormalColorInfo, configDataTaiWuXiShuaiCricketPartInfo, out _1, out _1);
	}

	private int _0024tJc(TaiWuXSBattleCricketInfo _1)
	{
		int num = 0;
		if (_1.RareCricketId > 0)
		{
			num++;
		}
		if (_1.TrueColorId > 0)
		{
			num++;
		}
		if (_1.NormalColorId > 0 || _1.NormalPartId > 0)
		{
			if (_1.NormalColorId <= 0 || _1.NormalPartId <= 0)
			{
				return 2;
			}
			num++;
		}
		return num;
	}

	private bool _0024TJc(int _1, long _1, ConfigDataTaiWuXiShuaiCricketNormalColorInfo _1, ConfigDataTaiWuXiShuaiCricketPartInfo _1, out TaiWuXiShuaiBattleCricketRuntimeInfo _1, out int _1)
	{
		_1 = null;
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(_1.BattleProp);
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo2 = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(_1.BattleProp);
		if (configDataTaiWuXiShuaiBattleInfo == null || configDataTaiWuXiShuaiBattleInfo2 == null)
		{
			_1 = 16186;
			return false;
		}
		TaiWuXiShuaiBattleCore taiWuXiShuaiBattleCore = _0024VJc(_0024vJc(configDataTaiWuXiShuaiBattleInfo), _0024vJc(configDataTaiWuXiShuaiBattleInfo2));
		taiWuXiShuaiBattleCore.Grade = Math.Max(_1.Grade, _1.Grade);
		int num = Math.Max(1, configDataTaiWuXiShuaiBattleInfo.Durability + configDataTaiWuXiShuaiBattleInfo2.Durability);
		int num2 = Math.Max(num, configDataTaiWuXiShuaiBattleInfo.MaxDurability + configDataTaiWuXiShuaiBattleInfo2.MaxDurability);
		_1 = _0024UJc(_1, _1, TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal, _1.ID, _1.ID, 0, _1.IsTrash, taiWuXiShuaiBattleCore, configDataTaiWuXiShuaiBattleInfo2.SkillType, num, num2);
		_1 = 0;
		return true;
	}

	private bool _0024uJc(int _1, long _1, TaiWuXiShuaiCricketType _1, int _1, int _1, int _1, bool _1, out TaiWuXiShuaiBattleCricketRuntimeInfo _1, out int _1)
	{
		_1 = null;
		if (_1 <= 0)
		{
			_1 = 16186;
			return false;
		}
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(_1);
		if (configDataTaiWuXiShuaiBattleInfo == null)
		{
			_1 = 16186;
			return false;
		}
		TaiWuXiShuaiBattleCore taiWuXiShuaiBattleCore = _0024vJc(configDataTaiWuXiShuaiBattleInfo);
		taiWuXiShuaiBattleCore.Grade = _1;
		_1 = _0024UJc(_1, _1, _1, 0, 0, _1, _1, taiWuXiShuaiBattleCore, configDataTaiWuXiShuaiBattleInfo.SkillType, Math.Max(1, configDataTaiWuXiShuaiBattleInfo.Durability), Math.Max(1, configDataTaiWuXiShuaiBattleInfo.MaxDurability));
		_1 = 0;
		return true;
	}

	private TaiWuXiShuaiBattleCricketRuntimeInfo _0024UJc(int _1, long _1, TaiWuXiShuaiCricketType _1, int _1, int _1, int _1, bool _1, TaiWuXiShuaiBattleCore _1, TaiWuXiShuaiBattleSkillType _1, int _1, int _1)
	{
		_1.Hp = Math.Max(1, _1.Hp);
		_1.Sp = Math.Max(1, _1.Sp);
		int num = Math.Max(1, _1);
		int num2 = Math.Max(num, _1);
		return new TaiWuXiShuaiBattleCricketRuntimeInfo
		{
			RuntimeId = _1,
			CricketUid = _1,
			CricketType = _1,
			ColorId = _1,
			PartId = _1,
			SpecialId = _1,
			IsTrash = _1,
			Core = _1,
			SkillType = _1,
			Hp = _1.Hp,
			Sp = _1.Sp,
			Durability = num,
			MaxDurability = num,
			DurabilityInjury = num2 - num
		};
	}

	private TaiWuXiShuaiBattleCore _0024vJc(ConfigDataTaiWuXiShuaiBattleInfo _1)
	{
		return new TaiWuXiShuaiBattleCore
		{
			Hp = _1.Hp,
			Sp = _1.Sp,
			Vigor = _1.Vigor,
			Strength = _1.Strength,
			Bite = _1.Bite,
			Deadliness = _1.Deadliness,
			Damage = _1.Damage,
			Cripple = _1.Cripple,
			Defense = _1.Defense,
			DamageReduce = _1.DamageReduce,
			Counter = _1.Counter
		};
	}

	private TaiWuXiShuaiBattleCore _0024VJc(TaiWuXiShuaiBattleCore _1, TaiWuXiShuaiBattleCore _1)
	{
		return new TaiWuXiShuaiBattleCore
		{
			Hp = _1.Hp + _1.Hp,
			Sp = _1.Sp + _1.Sp,
			Vigor = _1.Vigor + _1.Vigor,
			Strength = _1.Strength + _1.Strength,
			Bite = _1.Bite + _1.Bite,
			Deadliness = _1.Deadliness + _1.Deadliness,
			Damage = _1.Damage + _1.Damage,
			Cripple = _1.Cripple + _1.Cripple,
			Defense = _1.Defense + _1.Defense,
			DamageReduce = _1.DamageReduce + _1.DamageReduce,
			Counter = _1.Counter + _1.Counter
		};
	}

	private TaiWuXiShuaiBattleCricketRuntimeInfo _0024wJc(TaiWuXiShuaiBattleCricketRuntimeInfo _1)
	{
		return new TaiWuXiShuaiBattleCricketRuntimeInfo
		{
			RuntimeId = _1.RuntimeId,
			CricketUid = _1.CricketUid,
			CricketType = _1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			IsTrash = _1.IsTrash,
			Core = _1.Core,
			Injury = _1.Injury,
			SkillType = _1.SkillType,
			Hp = _1.Hp,
			Sp = _1.Sp,
			Durability = _1.Durability,
			MaxDurability = _1.MaxDurability,
			DurabilityInjury = _1.DurabilityInjury,
			PropertyModifies = ((_1.PropertyModifies == null) ? new List<TaiWuXiShuaiBattlePropertyModify>() : new List<TaiWuXiShuaiBattlePropertyModify>(_1.PropertyModifies))
		};
	}

	private TaiWuXiShuaiBattleCricketSnapshot _0024WJc(TaiWuXiShuaiBattleCricketRuntimeInfo _1)
	{
		return new TaiWuXiShuaiBattleCricketSnapshot
		{
			RuntimeId = _1.RuntimeId,
			CricketUid = _1.CricketUid,
			CricketType = _1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			Grade = _1.Core.Grade,
			SkillType = _1.SkillType,
			IsTrash = _1.IsTrash,
			Core = _1.Core,
			Injury = _1.Injury,
			MaxHp = _1.Core.Hp,
			MaxSp = _1.Core.Sp,
			InitialHp = _1.Hp,
			InitialSp = _1.Sp,
			InitialDurability = _1.Durability,
			MaxDurability = _1.MaxDurability,
			DurabilityInjury = _1.DurabilityInjury,
			Name = string.Empty,
			Icon = string.Empty
		};
	}

	private TaiWuXiShuaiBattleReplayMatchResult _0024xJc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleCricketRuntimeInfo _1, TaiWuXiShuaiBattleCricketRuntimeInfo _1)
	{
		int count = _1.Result.ReplayResult.Logs.Count;
		_1.Self = new TaiWuXiShuaiBattleFighter
		{
			Runtime = _1
		};
		_1.Enemy = new TaiWuXiShuaiBattleFighter
		{
			Runtime = _1
		};
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.CombatStart, 0, null, null, null);
		TaiWuXiShuaiBattleWithoutFightType withoutFightType = _0024YJc(_1, _1.Self, _1.Enemy);
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.CheckWithoutFight, 0, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.WithoutFightType = withoutFightType;
		});
		if (withoutFightType != TaiWuXiShuaiBattleWithoutFightType.None)
		{
			bool flag = withoutFightType == TaiWuXiShuaiBattleWithoutFightType.SelfWin;
			_0024yJc(_1, flag);
			return _0024mkc(_1, flag, TaiWuXiShuaiBattleEndReason.WithoutFight, count);
		}
		_0024Skc(_1, TaiWuXiShuaiBattleSkillEvent.CombatStart, null);
		while (!_0024jkc(_1) && _1.ForceEndReason == TaiWuXiShuaiBattleEndReason.None)
		{
			if (_1.ConstCfg.MaxRound > 0 && _1.Round > _1.ConstCfg.MaxRound)
			{
				_1.ForceEndReason = TaiWuXiShuaiBattleEndReason.MaxRound;
				break;
			}
			_0024XJc(_1);
		}
		TaiWuXiShuaiBattleEndReason taiWuXiShuaiBattleEndReason;
		bool flag2;
		if (_1.ForceEndReason != TaiWuXiShuaiBattleEndReason.None)
		{
			taiWuXiShuaiBattleEndReason = _1.ForceEndReason;
			flag2 = _0024okc(_1.Self, _1.Enemy);
		}
		else
		{
			flag2 = _0024Jkc(_1.Enemy);
			taiWuXiShuaiBattleEndReason = _0024Nkc(_1.Self, _1.Enemy);
		}
		_0024yJc(_1, flag2);
		return _0024mkc(_1, flag2, taiWuXiShuaiBattleEndReason, count);
	}

	private void _0024XJc(TaiWuXiShuaiBattleMatchContext _1)
	{
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.RoundStart, _1.Round, null, null, null);
		_0024Skc(_1, TaiWuXiShuaiBattleSkillEvent.RoundStart, null);
		if (_0024jkc(_1) || _0024Okc(_1))
		{
			return;
		}
		_0024ZJc(_1);
		if (_0024jkc(_1) || _0024Okc(_1))
		{
			return;
		}
		bool selfFirst = _0024zJc(_1);
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = (selfFirst ? _1.Self : _1.Enemy);
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter2 = (selfFirst ? _1.Enemy : _1.Self);
		_0024akc(_1, taiWuXiShuaiBattleFighter, taiWuXiShuaiBattleFighter2);
		if (_0024jkc(_1) || _0024Okc(_1))
		{
			return;
		}
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.Interlude, _1.Round, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.SelfFirst = selfFirst;
		});
		_0024akc(_1, taiWuXiShuaiBattleFighter2, taiWuXiShuaiBattleFighter);
		if (!_0024jkc(_1) && !_0024Okc(_1))
		{
			_0024Skc(_1, TaiWuXiShuaiBattleSkillEvent.RoundEnd, null);
			_0024hKc(_1.Self);
			_0024hKc(_1.Enemy);
			_0024Mkc(_1, TaiWuXiShuaiBattleLogType.RoundEnd, _1.Round, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
			{
				taiWuXiShuaiBattleLogInfo.SelfFirst = selfFirst;
			});
			_1.Round++;
		}
	}

	private void _0024yJc(TaiWuXiShuaiBattleMatchContext _1, bool _1)
	{
		TaiWuXiShuaiBattleSkillEventContext taiWuXiShuaiBattleSkillEventContext = new TaiWuXiShuaiBattleSkillEventContext
		{
			Winner = (_1 ? _1.Self : _1.Enemy)
		};
		_0024Skc(_1, TaiWuXiShuaiBattleSkillEvent.CombatEnd, taiWuXiShuaiBattleSkillEventContext);
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.CombatEnd, 0, null, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.IsSelfWin = _1;
		});
	}

	private TaiWuXiShuaiBattleWithoutFightType _0024YJc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1)
	{
		if (_1.Runtime.IsTrash && _1.Runtime.IsTrash)
		{
			if (!_0024Pkc(_1, _1.ConstCfg.BothTrashWinPercent))
			{
				return TaiWuXiShuaiBattleWithoutFightType.EnemyWin;
			}
			return TaiWuXiShuaiBattleWithoutFightType.SelfWin;
		}
		if (_1.Runtime.IsTrash != _1.Runtime.IsTrash)
		{
			if (!_1.Runtime.IsTrash)
			{
				return TaiWuXiShuaiBattleWithoutFightType.SelfWin;
			}
			return TaiWuXiShuaiBattleWithoutFightType.EnemyWin;
		}
		int num = Math.Abs(_1.Runtime.Core.Grade - _1.Runtime.Core.Grade);
		if (num >= _1.ConstCfg.GradeGapWithoutFightThreshold && _0024Pkc(_1, num * _1.ConstCfg.GradeGapWithoutFightPercentPerGrade))
		{
			if (_1.Runtime.Core.Grade <= _1.Runtime.Core.Grade)
			{
				return TaiWuXiShuaiBattleWithoutFightType.EnemyWin;
			}
			return TaiWuXiShuaiBattleWithoutFightType.SelfWin;
		}
		return TaiWuXiShuaiBattleWithoutFightType.None;
	}

	private bool _0024zJc(TaiWuXiShuaiBattleMatchContext _1)
	{
		int num = _0024Hkc(_1.Self, TaiWuXiShuaiBattlePropertyType.Vigor);
		int num2 = _0024Hkc(_1.Enemy, TaiWuXiShuaiBattlePropertyType.Vigor);
		if (num == num2)
		{
			return _0024Pkc(_1, _1.ConstCfg.EqualVigorFirstPercent);
		}
		int num3 = ((num > num2) ? _1.ConstCfg.HighVigorFirstPercent : (100 - _1.ConstCfg.HighVigorFirstPercent));
		return _0024Pkc(_1, num3);
	}

	private void _0024ZJc(TaiWuXiShuaiBattleMatchContext _1)
	{
		int num = _0024Hkc(_1.Self, TaiWuXiShuaiBattlePropertyType.Vigor);
		int num2 = _0024Hkc(_1.Enemy, TaiWuXiShuaiBattlePropertyType.Vigor);
		if (num != num2)
		{
			TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = ((num > num2) ? _1.Self : _1.Enemy);
			TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter2 = ((num > num2) ? _1.Enemy : _1.Self);
			_0024Akc(_1, taiWuXiShuaiBattleFighter, taiWuXiShuaiBattleFighter2, TaiWuXiShuaiBattleDamageType.Vigor);
		}
	}

	private void _0024akc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1)
	{
		int num = 0;
		while (!_0024jkc(_1) && !_0024Okc(_1))
		{
			TaiWuXiShuaiBattleDamageType taiWuXiShuaiBattleDamageType = ((num % 2 != 0) ? TaiWuXiShuaiBattleDamageType.Strength : TaiWuXiShuaiBattleDamageType.Bite);
			_0024Akc(_1, _1, _1, taiWuXiShuaiBattleDamageType, num);
			if (_0024jkc(_1) || _0024Okc(_1))
			{
				break;
			}
			TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = _1;
			_1 = _1;
			_1 = taiWuXiShuaiBattleFighter;
			int num2 = _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Counter) - num * _1.ConstCfg.CounterPercentDecayPerTimes;
			if (!_0024Pkc(_1, num2))
			{
				break;
			}
			num++;
		}
	}

	private void _0024Akc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleDamageType _1, int _1 = 0)
	{
		int num = _0024hkc(_1, _1);
		TaiWuXiShuaiBattleAttackStatus taiWuXiShuaiBattleAttackStatus = _0024bkc(_1, _1, _1, _1);
		num = _0024ckc(_1, _1, taiWuXiShuaiBattleAttackStatus, num);
		if (_1 > 0)
		{
			taiWuXiShuaiBattleAttackStatus |= TaiWuXiShuaiBattleAttackStatus.Counter;
		}
		TaiWuXiShuaiBattleSkillEventContext taiWuXiShuaiBattleSkillEventContext = new TaiWuXiShuaiBattleSkillEventContext
		{
			Attacker = _1,
			Defender = _1,
			DamageType = _1,
			AttackStatus = taiWuXiShuaiBattleAttackStatus,
			CheckResult = (_0024pkc(taiWuXiShuaiBattleAttackStatus, TaiWuXiShuaiBattleAttackStatus.Critical) || _1 > 0)
		};
		_0024Skc(_1, TaiWuXiShuaiBattleSkillEvent.ExtraVigor, taiWuXiShuaiBattleSkillEventContext);
		TaiWuXiShuaiBattleDamage taiWuXiShuaiBattleDamage = _0024Ckc(_1, num);
		if (taiWuXiShuaiBattleSkillEventContext.CheckResult)
		{
			taiWuXiShuaiBattleDamage.Sp += _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Vigor);
		}
		if (_0024pkc(taiWuXiShuaiBattleAttackStatus, TaiWuXiShuaiBattleAttackStatus.Critical) && !_0024pkc(taiWuXiShuaiBattleAttackStatus, TaiWuXiShuaiBattleAttackStatus.Parry))
		{
			taiWuXiShuaiBattleDamage.Durability++;
			taiWuXiShuaiBattleDamage.Injury = _0024Fkc(_1, _1);
		}
		_0024dkc(_1, _1, _1, _1, taiWuXiShuaiBattleDamage, taiWuXiShuaiBattleAttackStatus);
	}

	private TaiWuXiShuaiBattleAttackStatus _0024bkc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleDamageType _1)
	{
		if (_1 != TaiWuXiShuaiBattleDamageType.Strength && _1 != TaiWuXiShuaiBattleDamageType.Bite)
		{
			return TaiWuXiShuaiBattleAttackStatus.None;
		}
		TaiWuXiShuaiBattleAttackStatus taiWuXiShuaiBattleAttackStatus = TaiWuXiShuaiBattleAttackStatus.None;
		if (_0024Bkc(_1, _1, _1, TaiWuXiShuaiBattleSkillEvent.CheckCritical))
		{
			taiWuXiShuaiBattleAttackStatus |= TaiWuXiShuaiBattleAttackStatus.Critical;
		}
		if (_0024Bkc(_1, _1, _1, TaiWuXiShuaiBattleSkillEvent.CheckParry))
		{
			taiWuXiShuaiBattleAttackStatus |= TaiWuXiShuaiBattleAttackStatus.Parry;
		}
		return taiWuXiShuaiBattleAttackStatus;
	}

	private bool _0024Bkc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1)
	{
		int num = ((_1 == TaiWuXiShuaiBattleSkillEvent.CheckCritical) ? _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Deadliness) : _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Defense));
		TaiWuXiShuaiBattleSkillEventContext taiWuXiShuaiBattleSkillEventContext = new TaiWuXiShuaiBattleSkillEventContext
		{
			Attacker = _1,
			Defender = _1,
			CheckResult = _0024Pkc(_1, num)
		};
		_0024Skc(_1, _1, taiWuXiShuaiBattleSkillEventContext);
		return taiWuXiShuaiBattleSkillEventContext.CheckResult;
	}

	private int _0024ckc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleAttackStatus _1, int _1)
	{
		if (_0024pkc(_1, TaiWuXiShuaiBattleAttackStatus.Critical))
		{
			_1 += _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Damage);
		}
		if (_0024pkc(_1, TaiWuXiShuaiBattleAttackStatus.Parry))
		{
			_1 -= _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.DamageReduce);
		}
		return Math.Max(0, _1);
	}

	private TaiWuXiShuaiBattleDamage _0024Ckc(TaiWuXiShuaiBattleDamageType _1, int _1 = 0)
	{
		TaiWuXiShuaiBattleDamage result = default;
		switch (_1)
		{
		case TaiWuXiShuaiBattleDamageType.Vigor:
			result.Sp = _1;
			break;
		case TaiWuXiShuaiBattleDamageType.Strength:
		case TaiWuXiShuaiBattleDamageType.Bite:
			result.Hp = _1;
			break;
		}
		return result;
	}

	private void _0024dkc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleDamageType _1, TaiWuXiShuaiBattleDamage _1, TaiWuXiShuaiBattleAttackStatus _1 = TaiWuXiShuaiBattleAttackStatus.None)
	{
		if (_0024Okc(_1))
		{
			return;
		}
		if (_1.ConstCfg.MaxStepCount > 0 && _1.StepCount >= _1.ConstCfg.MaxStepCount)
		{
			_1.ForceEndReason = TaiWuXiShuaiBattleEndReason.MaxStepCount;
			return;
		}
		_1.StepCount++;
		_1 = _0024gkc(_1, _1.ConstCfg.DamageMultiplier);
		TaiWuXiShuaiBattleSkillEventContext taiWuXiShuaiBattleSkillEventContext = new TaiWuXiShuaiBattleSkillEventContext
		{
			Attacker = _1,
			Defender = _1,
			DamageType = _1,
			AttackStatus = _1,
			Damage = _1
		};
		_0024Skc(_1, TaiWuXiShuaiBattleSkillEvent.CheckDamage, taiWuXiShuaiBattleSkillEventContext);
		_1 = (taiWuXiShuaiBattleSkillEventContext.Damage.HasValue ? taiWuXiShuaiBattleSkillEventContext.Damage.Value : _1);
		_0024Dkc(_1, _1);
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.Damage, _1.Round, _1, _1, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.DamageType = _1;
			taiWuXiShuaiBattleLogInfo.AttackStatus = _1;
			taiWuXiShuaiBattleLogInfo.Damage = _1;
		});
		if (!_0024jkc(_1) && !_0024Okc(_1))
		{
			_0024Skc(_1, TaiWuXiShuaiBattleSkillEvent.DoDamage, taiWuXiShuaiBattleSkillEventContext);
		}
	}

	private void _0024Dkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleDamage _1)
	{
		_1.Runtime.Injury = _0024Gkc(_1.Runtime.Injury, _1.Injury);
		_0024ekc(_1, -_1.Hp);
		_0024Ekc(_1, -_1.Sp);
		_0024fkc(_1, -_1.Durability);
	}

	private void _0024ekc(TaiWuXiShuaiBattleFighter _1, int _1)
	{
		_1.Runtime.Hp = _0024skc(_1.Runtime.Hp + _1, 0, _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Hp));
	}

	private void _0024Ekc(TaiWuXiShuaiBattleFighter _1, int _1)
	{
		_1.Runtime.Sp = _0024skc(_1.Runtime.Sp + _1, 0, _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Sp));
	}

	private void _0024fkc(TaiWuXiShuaiBattleFighter _1, int _1)
	{
		_1.Runtime.Durability = _0024skc(_1.Runtime.Durability + _1, 0, _1.Runtime.MaxDurability);
	}

	private TaiWuXiShuaiBattleInjury _0024Fkc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1)
	{
		TaiWuXiShuaiBattleInjury result = default;
		int num = _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Deadliness) + _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Cripple);
		if (!_0024Pkc(_1, num))
		{
			return result;
		}
		if (_0024Pkc(_1, _1.ConstCfg.InjuryPropertyPercent))
		{
			int injuryPropertyValue = _1.ConstCfg.InjuryPropertyValue;
			switch (_1.Random.Next(0, 3))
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
		else if (_1.Random.Next(0, 2) == 0)
		{
			result.Hp += _1.ConstCfg.InjuryHpSpValue;
		}
		else
		{
			result.Sp += _1.ConstCfg.InjuryHpSpValue;
		}
		return result;
	}

	private TaiWuXiShuaiBattleDamage _0024gkc(TaiWuXiShuaiBattleDamage _1, int _1)
	{
		_1.Hp *= _1;
		_1.Sp *= _1;
		_1.Durability *= _1;
		_1.Injury.Hp *= _1;
		_1.Injury.Sp *= _1;
		_1.Injury.Vigor *= _1;
		_1.Injury.Strength *= _1;
		_1.Injury.Bite *= _1;
		return _1;
	}

	private TaiWuXiShuaiBattleInjury _0024Gkc(TaiWuXiShuaiBattleInjury _1, TaiWuXiShuaiBattleInjury _1)
	{
		_1.Hp += _1.Hp;
		_1.Sp += _1.Sp;
		_1.Vigor += _1.Vigor;
		_1.Strength += _1.Strength;
		_1.Bite += _1.Bite;
		return _1;
	}

	private int _0024hkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleDamageType _1)
	{
		return _1 switch
		{
			TaiWuXiShuaiBattleDamageType.Vigor => _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Vigor), 
			TaiWuXiShuaiBattleDamageType.Strength => _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Strength), 
			TaiWuXiShuaiBattleDamageType.Bite => _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Bite), 
			_ => 0, 
		};
	}

	private int _0024Hkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattlePropertyType _1)
	{
		long num = _0024ikc(_1.Runtime.Core, _1) - _0024Ikc(_1.Runtime.Injury, _1);
		int num2 = 0;
		int num3 = 0;
		if (_1.Runtime.PropertyModifies != null)
		{
			foreach (TaiWuXiShuaiBattlePropertyModify propertyModify in _1.Runtime.PropertyModifies)
			{
				if (propertyModify.PropertyType == _1)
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

	private int _0024ikc(TaiWuXiShuaiBattleCore _1, TaiWuXiShuaiBattlePropertyType _1)
	{
		return _1 switch
		{
			TaiWuXiShuaiBattlePropertyType.Hp => _1.Hp, 
			TaiWuXiShuaiBattlePropertyType.Sp => _1.Sp, 
			TaiWuXiShuaiBattlePropertyType.Vigor => _1.Vigor, 
			TaiWuXiShuaiBattlePropertyType.Strength => _1.Strength, 
			TaiWuXiShuaiBattlePropertyType.Bite => _1.Bite, 
			TaiWuXiShuaiBattlePropertyType.Deadliness => _1.Deadliness, 
			TaiWuXiShuaiBattlePropertyType.Damage => _1.Damage, 
			TaiWuXiShuaiBattlePropertyType.Cripple => _1.Cripple, 
			TaiWuXiShuaiBattlePropertyType.Defense => _1.Defense, 
			TaiWuXiShuaiBattlePropertyType.DamageReduce => _1.DamageReduce, 
			TaiWuXiShuaiBattlePropertyType.Counter => _1.Counter, 
			_ => 0, 
		};
	}

	private int _0024Ikc(TaiWuXiShuaiBattleInjury _1, TaiWuXiShuaiBattlePropertyType _1)
	{
		return _1 switch
		{
			TaiWuXiShuaiBattlePropertyType.Hp => _1.Hp, 
			TaiWuXiShuaiBattlePropertyType.Sp => _1.Sp, 
			TaiWuXiShuaiBattlePropertyType.Vigor => _1.Vigor, 
			TaiWuXiShuaiBattlePropertyType.Strength => _1.Strength, 
			TaiWuXiShuaiBattlePropertyType.Bite => _1.Bite, 
			_ => 0, 
		};
	}

	private bool _0024jkc(TaiWuXiShuaiBattleMatchContext _1)
	{
		if (!_0024Jkc(_1.Self))
		{
			return _0024Jkc(_1.Enemy);
		}
		return true;
	}

	private bool _0024Jkc(TaiWuXiShuaiBattleFighter _1)
	{
		if (_1.Runtime.Hp > 0 && _1.Runtime.Sp > 0)
		{
			return _1.Runtime.Durability <= 0;
		}
		return true;
	}

	private bool _0024kkc(TaiWuXiShuaiBattleFighter _1)
	{
		if (!_0024Kkc(_1) && !_0024lkc(_1))
		{
			return _0024Lkc(_1);
		}
		return true;
	}

	private bool _0024Kkc(TaiWuXiShuaiBattleFighter _1)
	{
		return _0024qkc(_1.Runtime.Hp, _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Hp)) <= 50;
	}

	private bool _0024lkc(TaiWuXiShuaiBattleFighter _1)
	{
		return _0024qkc(_1.Runtime.Sp, _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Sp)) <= 50;
	}

	private bool _0024Lkc(TaiWuXiShuaiBattleFighter _1)
	{
		return _0024qkc(_1.Runtime.Durability, _1.Runtime.MaxDurability) <= 50;
	}

	private TaiWuXiShuaiBattleReplayMatchResult _0024mkc(TaiWuXiShuaiBattleMatchContext _1, bool _1, TaiWuXiShuaiBattleEndReason _1, int _1)
	{
		return new TaiWuXiShuaiBattleReplayMatchResult
		{
			MatchIndex = _1.MatchIndex,
			SelfRuntimeId = _1.Self.Runtime.RuntimeId,
			EnemyRuntimeId = _1.Enemy.Runtime.RuntimeId,
			SelfCricketUid = _1.Self.Runtime.CricketUid,
			EnemyCricketIndex = _1.EnemyCricketIndex,
			IsSelfWin = _1,
			EndReason = _1,
			SelfFinalState = _0024nkc(_1.Self),
			EnemyFinalState = _0024nkc(_1.Enemy),
			LogStartIndex = _1,
			LogCount = _1.Result.ReplayResult.Logs.Count - _1
		};
	}

	private void _0024Mkc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleLogType _1, int _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1, Action<TaiWuXiShuaiBattleLogInfo> _1)
	{
		TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo = new TaiWuXiShuaiBattleLogInfo
		{
			LogType = _1,
			MatchIndex = _1.MatchIndex,
			Round = _1,
			AttackerRuntimeId = (_1?.Runtime.RuntimeId ?? 0),
			DefenderRuntimeId = (_1?.Runtime.RuntimeId ?? 0)
		};
		_1?.Invoke(taiWuXiShuaiBattleLogInfo);
		_1.Result.ReplayResult.Logs.Add(taiWuXiShuaiBattleLogInfo);
	}

	private TaiWuXiShuaiBattleCricketState _0024nkc(TaiWuXiShuaiBattleFighter _1)
	{
		return new TaiWuXiShuaiBattleCricketState
		{
			RuntimeId = _1.Runtime.RuntimeId,
			Hp = _1.Runtime.Hp,
			Sp = _1.Runtime.Sp,
			Durability = _1.Runtime.Durability,
			Injury = _1.Runtime.Injury
		};
	}

	private TaiWuXiShuaiBattleEndReason _0024Nkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1)
	{
		if (_1.Runtime.Hp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.EnemyHpZero;
		}
		if (_1.Runtime.Sp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.EnemySpZero;
		}
		if (_1.Runtime.Durability <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.EnemyDurabilityZero;
		}
		if (_1.Runtime.Hp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.SelfHpZero;
		}
		if (_1.Runtime.Sp <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.SelfSpZero;
		}
		if (_1.Runtime.Durability <= 0)
		{
			return TaiWuXiShuaiBattleEndReason.SelfDurabilityZero;
		}
		return TaiWuXiShuaiBattleEndReason.None;
	}

	private bool _0024okc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1)
	{
		if (_0024Jkc(_1))
		{
			return true;
		}
		if (_0024Jkc(_1))
		{
			return false;
		}
		long num = (long)_1.Runtime.Hp + (long)_1.Runtime.Sp + _1.Runtime.Durability;
		long num2 = (long)_1.Runtime.Hp + (long)_1.Runtime.Sp + _1.Runtime.Durability;
		if (num != num2)
		{
			return num > num2;
		}
		return _1.Runtime.Core.Grade >= _1.Runtime.Core.Grade;
	}

	private bool _0024Okc(TaiWuXiShuaiBattleMatchContext _1)
	{
		return _1.ForceEndReason != TaiWuXiShuaiBattleEndReason.None;
	}

	private bool _0024pkc(TaiWuXiShuaiBattleAttackStatus _1, TaiWuXiShuaiBattleAttackStatus _1)
	{
		return (_1 & _1) == _1;
	}

	private bool _0024Pkc(TaiWuXiShuaiBattleMatchContext _1, int _1)
	{
		_1 = _0024skc(_1, 0, 100);
		if (_1 > 0)
		{
			return _1.Random.Next(0, 100) < _1;
		}
		return false;
	}

	private int _0024qkc(int _1, int _1)
	{
		if (_1 <= 0)
		{
			if (_1 <= 0)
			{
				return 0;
			}
			return 100;
		}
		long num = (long)_1 * 100L / _1;
		return _0024skc((int)num, 0, 100);
	}

	private int _0024Qkc(int _1, int _1)
	{
		return (int)((long)_1 * (long)_1 / 100);
	}

	private int _0024rkc(int _1, int _1)
	{
		return (int)(_1 * (100L + (long)_1) / 100);
	}

	private int _0024Rkc(int _1, int _1, int _1)
	{
		if (_1 <= 0 || _1 <= 0 || _1 <= 0)
		{
			return 0;
		}
		return (int)(((long)_1 * (long)_1 + _1 - 1) / _1);
	}

	private int _0024skc(int _1, int _1, int _1)
	{
		if (_1 < _1)
		{
			return _1;
		}
		if (_1 > _1)
		{
			return _1;
		}
		return _1;
	}

	private void _0024Skc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1 == null)
		{
			_1 = new TaiWuXiShuaiBattleSkillEventContext();
		}
		_1.TopContext = _1;
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = (_0024tkc(_1.Self) ? _1.Self : null);
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter2 = (_0024tkc(_1.Enemy) ? _1.Enemy : null);
		TaiWuXiShuaiBattleSkillPriority num = ((taiWuXiShuaiBattleFighter == null) ? TaiWuXiShuaiBattleSkillPriority.Normal : _0024Tkc(taiWuXiShuaiBattleFighter.Runtime.SkillType, _1));
		TaiWuXiShuaiBattleSkillPriority taiWuXiShuaiBattleSkillPriority = ((taiWuXiShuaiBattleFighter2 == null) ? TaiWuXiShuaiBattleSkillPriority.Normal : _0024Tkc(taiWuXiShuaiBattleFighter2.Runtime.SkillType, _1));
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
		_1.FirstSkillOwner = taiWuXiShuaiBattleFighter3;
		_1.SecondSkillPrechecked = taiWuXiShuaiBattleFighter4 != null && _0024ukc(taiWuXiShuaiBattleFighter4, _1, _1);
		if (taiWuXiShuaiBattleFighter3 != null && _0024ukc(taiWuXiShuaiBattleFighter3, _1, _1))
		{
			_0024Ukc(taiWuXiShuaiBattleFighter3, _1, _1);
		}
		if (_1.SecondSkillPrechecked && taiWuXiShuaiBattleFighter4 != null)
		{
			_0024Ukc(taiWuXiShuaiBattleFighter4, _1, _1);
		}
	}

	private bool _0024tkc(TaiWuXiShuaiBattleFighter _1)
	{
		if (_1 == null || _1.Runtime.SkillType == TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_None)
		{
			return false;
		}
		return _0024HKc(_1.Runtime.SkillType)?.Enabled ?? false;
	}

	private TaiWuXiShuaiBattleSkillPriority _0024Tkc(TaiWuXiShuaiBattleSkillType _1, TaiWuXiShuaiBattleSkillEvent _1)
	{
		switch (_1)
		{
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ExtraWager:
			return TaiWuXiShuaiBattleSkillPriority.ExtraWager;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenCritical:
			if (_1 == TaiWuXiShuaiBattleSkillEvent.CheckCritical)
			{
				return TaiWuXiShuaiBattleSkillPriority.HalfFallenCriticalCheckCritical;
			}
			break;
		}
		if (_1 == TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_LoopCriticalParry && (_1 == TaiWuXiShuaiBattleSkillEvent.CheckCritical || _1 == TaiWuXiShuaiBattleSkillEvent.CheckParry))
		{
			return TaiWuXiShuaiBattleSkillPriority.LoopCriticalParryCheckCriticalOrParry;
		}
		return _1 switch
		{
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_PreventSkill => TaiWuXiShuaiBattleSkillPriority.PreventSkill, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CriticalRecover => TaiWuXiShuaiBattleSkillPriority.CriticalRecover, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AcceptDamageRecover => TaiWuXiShuaiBattleSkillPriority.AcceptDamageRecover, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AvoidCriticalParry => TaiWuXiShuaiBattleSkillPriority.AvoidCriticalParry, 
			TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AddCriticalDamage => TaiWuXiShuaiBattleSkillPriority.AddCriticalDamage, 
			_ => TaiWuXiShuaiBattleSkillPriority.Normal, 
		};
	}

	private bool _0024ukc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattleSkillType skillType = _1.Runtime.SkillType;
		bool flag;
		switch (skillType)
		{
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ExtraWager:
			if (_1 == TaiWuXiShuaiBattleSkillEvent.CombatEnd)
			{
				return _1.Winner != _1;
			}
			return false;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenCritical:
			return _0024vkc(_1, _1, _1);
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AdvanceParry:
			flag = _0024wkc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_NormalAttackAlwaysVigor:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.ExtraVigor && _1.DamageType == TaiWuXiShuaiBattleDamageType.Bite && !_1.CheckResult && _1.Attacker == _1;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AvoidCriticalParry:
			flag = _0024xkc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AddCriticalDamage:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.CheckCritical && !_1.CheckResult && _1.Attacker == _1 && _0024Pkc(_1.TopContext, _0024iKc(skillType, 1, 50));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartMakeDamage:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.RoundStart;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterDoubleDamage:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.CheckDamage && _1.DamageType == TaiWuXiShuaiBattleDamageType.Strength && _1.Attacker == _1 && _1.Damage.HasValue && _0024jKc(_1.Damage.Value) && _0024Pkc(_1.TopContext, _0024iKc(skillType, 1, 50));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CombatStartMakeDamage:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.CombatStart;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AcceptDamageRecover:
			flag = _0024Xkc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterAddStrength:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.DoDamage && _1.DamageType == TaiWuXiShuaiBattleDamageType.Strength;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_MutualDamage:
			flag = _0024Ykc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AttackAddBite:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.DoDamage && _1.DamageType == TaiWuXiShuaiBattleDamageType.Bite;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ParryMakeDamage:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.DoDamage && _1.Defender == _1 && _1.AttackStatus.HasValue && _0024pkc(_1.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Parry) && _0024Pkc(_1.TopContext, _0024iKc(skillType, 1, 50));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenAddProperty:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.DoDamage && !_1.SkillState.HalfFallenAddPropertyInvoked && _0024kkc(_1);
			if (flag)
			{
				_1.SkillState.HalfFallenAddPropertyInvoked = true;
			}
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartAddProperty:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.RoundStart && _0024Pkc(_1.TopContext, _0024iKc(skillType, 1, 66));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CriticalRecover:
			flag = _0024AKc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_VigorAddVigor:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.DoDamage && _1.DamageType == TaiWuXiShuaiBattleDamageType.Vigor;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_PreventSkill:
			if (_1.FirstSkillOwner == _1 && _1.SecondSkillPrechecked)
			{
				return _0024Pkc(_1.TopContext, _0024iKc(skillType, 1, 50));
			}
			return false;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartReduceProperty:
			flag = _0024BKc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_LoopCriticalParry:
			return _0024cKc(_1, _1, _1);
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_BeHitAddProperty:
			flag = _1 == TaiWuXiShuaiBattleSkillEvent.DoDamage && _1.Defender == _1 && _0024JKc(_1.DamageType) && _0024Pkc(_1.TopContext, _0024iKc(skillType, 1, 66));
			break;
		default:
			return false;
		}
		if (flag)
		{
			_0024GKc(_1.TopContext, _1);
		}
		return flag;
	}

	private void _0024Ukc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattleSkillType skillType = _1.Runtime.SkillType;
		switch (skillType)
		{
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ExtraWager:
			_1.SkillState.ExtraWagerInvoked = true;
			_0024GKc(_1.TopContext, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenCritical:
			_0024Vkc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AdvanceParry:
			_0024Wkc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_NormalAttackAlwaysVigor:
			_1.CheckResult = true;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AvoidCriticalParry:
			_1.CheckResult = false;
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AddCriticalDamage:
			_0024gKc(_1.TopContext, _1, _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Damage, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024iKc(skillType, 2, 10));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartMakeDamage:
			_0024DKc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterDoubleDamage:
			if (_1.Damage.HasValue)
			{
				TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
				value.Hp *= 2;
				value.Sp *= 2;
				value.Durability *= 2;
				_1.Damage = value;
			}
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CombatStartMakeDamage:
			_0024dKc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AcceptDamageRecover:
			_0024ykc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CounterAddStrength:
			_0024gKc(_1.TopContext, _1, _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Strength, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024iKc(skillType, 1, 6));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_MutualDamage:
			_0024zkc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_AttackAddBite:
			_0024gKc(_1.TopContext, _1, _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Bite, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024iKc(skillType, 1, 6));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_ParryMakeDamage:
			_0024eKc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_HalfFallenAddProperty:
			_0024EKc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartAddProperty:
			_0024fKc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_CriticalRecover:
			_0024bKc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_VigorAddVigor:
			_0024gKc(_1.TopContext, _1, _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, TaiWuXiShuaiBattlePropertyType.Vigor, TaiWuXiShuaiBattlePropertyModifyType.Add, _0024iKc(skillType, 1, 6));
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_PreventSkill:
			_1.SecondSkillPrechecked = false;
			_0024GKc(_1.TopContext, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_RoundStartReduceProperty:
			_0024FKc(_1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_LoopCriticalParry:
			_0024CKc(_1, _1, _1);
			break;
		case TaiWuXiShuaiBattleSkillType.TaiWuXiShuaiBattleSkillType_BeHitAddProperty:
			_0024gKc(_1.TopContext, _1, _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, _0024kKc(_1.DamageType), TaiWuXiShuaiBattlePropertyModifyType.Add, _0024iKc(skillType, 2, 1));
			break;
		}
	}

	private bool _0024vkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		switch (_1)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			if (_1.Attacker == _1)
			{
				return _1.SkillState.HalfFallenCriticalAttacking;
			}
			return false;
		default:
			return false;
		case TaiWuXiShuaiBattleSkillEvent.DoDamage:
		{
			bool flag = _0024Kkc(_1);
			bool flag2 = _0024lkc(_1);
			bool flag3 = _0024Lkc(_1);
			bool num = (!_1.SkillState.HalfFallenHpInvoked & flag) || (!_1.SkillState.HalfFallenSpInvoked & flag2) || (!_1.SkillState.HalfFallenDurabilityInvoked & flag3);
			_1.SkillState.HalfFallenHpInvoked |= flag;
			_1.SkillState.HalfFallenSpInvoked |= flag2;
			_1.SkillState.HalfFallenDurabilityInvoked |= flag3;
			if (num)
			{
				_0024GKc(_1.TopContext, _1);
			}
			return num;
		}
		}
	}

	private void _0024Vkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		switch (_1)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			_1.CheckResult = true;
			break;
		case TaiWuXiShuaiBattleSkillEvent.DoDamage:
			_1.SkillState.HalfFallenCriticalAttacking = true;
			try
			{
				_0024Akc(_1.TopContext, _1, _0024IKc(_1.TopContext, _1), TaiWuXiShuaiBattleDamageType.Bite);
				break;
			}
			finally
			{
				_1.SkillState.HalfFallenCriticalAttacking = false;
			}
		}
	}

	private bool _0024wkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || _1.Defender != _1 || !_1.Damage.HasValue)
		{
			return false;
		}
		TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
		int num = _0024iKc(_1.Runtime.SkillType, 1, 33);
		if (value.Hp > 0)
		{
			_1.SkillState.AdvanceAffectHp = _0024Pkc(_1.TopContext, num);
		}
		if (value.Sp > 0)
		{
			_1.SkillState.AdvanceAffectSp = _0024Pkc(_1.TopContext, num);
		}
		if (!_1.SkillState.AdvanceAffectHp)
		{
			return _1.SkillState.AdvanceAffectSp;
		}
		return true;
	}

	private void _0024Wkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1.Damage.HasValue)
		{
			TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
			if (_1.SkillState.AdvanceAffectHp)
			{
				value.Hp = 0;
			}
			if (_1.SkillState.AdvanceAffectSp)
			{
				value.Sp = 0;
			}
			_1.Damage = value;
		}
	}

	private bool _0024xkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		bool num;
		if (_1 != TaiWuXiShuaiBattleSkillEvent.CheckCritical)
		{
			if (_1 != TaiWuXiShuaiBattleSkillEvent.CheckParry)
			{
				goto IL_004a;
			}
			num = _1.Attacker == _1;
		}
		else
		{
			num = _1.Defender == _1;
		}
		if (num && _1.CheckResult)
		{
			return _0024Pkc(_1.TopContext, _0024iKc(_1.Runtime.SkillType, 1, 66));
		}
		goto IL_004a;
		IL_004a:
		return false;
	}

	private bool _0024Xkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || _1.Defender != _1 || !_1.Damage.HasValue)
		{
			return false;
		}
		int num = _0024iKc(_1.Runtime.SkillType, 2, 50);
		TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
		if (_0024Qkc(value.Hp, num) > 0 || _0024Qkc(value.Sp, num) > 0)
		{
			return _0024Pkc(_1.TopContext, _0024iKc(_1.Runtime.SkillType, 1, 66));
		}
		return false;
	}

	private void _0024ykc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1.Damage.HasValue)
		{
			int num = _0024iKc(_1.Runtime.SkillType, 2, 50);
			TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
			int num2 = ((value.Sp > 0) ? _0024Qkc(value.Sp, num) : 0);
			int num3 = ((value.Hp > 0) ? _0024Qkc(value.Hp, num) : 0);
			value.Hp -= num2;
			value.Sp -= num3;
			_1.Damage = value;
		}
	}

	private bool _0024Ykc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || _1.Attacker != _1 || !_1.Damage.HasValue)
		{
			return false;
		}
		_1.SkillState.MutualHpInvoked = false;
		_1.SkillState.MutualSpInvoked = false;
		TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
		int num = _0024aKc(_1, TaiWuXiShuaiBattlePropertyType.Hp);
		int num2 = _0024aKc(_1, TaiWuXiShuaiBattlePropertyType.Sp);
		if (value.Hp > 0 && _0024Pkc(_1.TopContext, num))
		{
			_1.SkillState.MutualHpInvoked = true;
		}
		if (value.Sp > 0 && _0024Pkc(_1.TopContext, num2))
		{
			_1.SkillState.MutualSpInvoked = true;
		}
		if (!_1.SkillState.MutualHpInvoked)
		{
			return _1.SkillState.MutualSpInvoked;
		}
		return true;
	}

	private void _0024zkc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1.Damage.HasValue)
		{
			TaiWuXiShuaiBattleSkillType skillType = _1.Runtime.SkillType;
			TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
			int num = _0024aKc(_1, TaiWuXiShuaiBattlePropertyType.Hp);
			int num2 = _0024aKc(_1, TaiWuXiShuaiBattlePropertyType.Sp);
			if (_1.SkillState.MutualHpInvoked)
			{
				value.Hp = _0024rkc(value.Hp, _0024Zkc(skillType, num));
			}
			if (_1.SkillState.MutualSpInvoked)
			{
				value.Sp = _0024rkc(value.Sp, _0024Zkc(skillType, num2));
			}
			_1.Damage = value;
			int num3 = _0024iKc(skillType, 1, 10);
			int num4 = (_1.SkillState.MutualHpInvoked ? _0024Qkc(_1.Runtime.Hp, num3) : 0);
			int num5 = (_1.SkillState.MutualSpInvoked ? _0024Qkc(_1.Runtime.Sp, num3) : 0);
			if (num4 != 0 || num5 != 0)
			{
				TaiWuXiShuaiBattleDamage taiWuXiShuaiBattleDamage = _0024Ckc(TaiWuXiShuaiBattleDamageType.Skill);
				taiWuXiShuaiBattleDamage.Hp = num4;
				taiWuXiShuaiBattleDamage.Sp = num5;
				_0024dkc(_1.TopContext, _1, _1, TaiWuXiShuaiBattleDamageType.Skill, taiWuXiShuaiBattleDamage);
			}
		}
	}

	private int _0024Zkc(TaiWuXiShuaiBattleSkillType _1, int _1)
	{
		int num = _0024iKc(_1, 4, 2);
		if (num <= 0)
		{
			return _0024iKc(_1, 2, 20);
		}
		return _0024iKc(_1, 2, 20) + _1 * _0024iKc(_1, 3, 5) / num;
	}

	private int _0024aKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattlePropertyType _1)
	{
		int num = _0024Hkc(_1, _1);
		int num2 = ((_1 == TaiWuXiShuaiBattlePropertyType.Hp) ? _1.Runtime.Hp : _1.Runtime.Sp);
		return _0024qkc(num - num2, num);
	}

	private bool _0024AKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1 != TaiWuXiShuaiBattleSkillEvent.CheckDamage || _1.Attacker != _1 || !_1.Damage.HasValue || !_1.AttackStatus.HasValue)
		{
			return false;
		}
		TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
		if (value.Hp > 0 || value.Sp > 0)
		{
			return _0024pkc(_1.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Critical);
		}
		return false;
	}

	private void _0024bKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1.Damage.HasValue)
		{
			TaiWuXiShuaiBattleDamage value = _1.Damage.Value;
			TaiWuXiShuaiBattleDamage taiWuXiShuaiBattleDamage = _0024Ckc(TaiWuXiShuaiBattleDamageType.Skill);
			if (value.Hp > 0)
			{
				taiWuXiShuaiBattleDamage.Hp = -value.Hp;
			}
			if (value.Sp > 0)
			{
				taiWuXiShuaiBattleDamage.Sp = -value.Sp;
			}
			_0024dkc(_1.TopContext, _1, _1, TaiWuXiShuaiBattleDamageType.Skill, taiWuXiShuaiBattleDamage);
		}
	}

	private bool _0024BKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		if (_1 != TaiWuXiShuaiBattleSkillEvent.RoundStart)
		{
			return false;
		}
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = _0024IKc(_1.TopContext, _1);
		int num = 0;
		int num2 = _0024iKc(_1.Runtime.SkillType, 1, 20);
		if (_0024Hkc(taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattlePropertyType.Vigor) < _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Vigor))
		{
			num += num2;
		}
		if (_0024Hkc(taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattlePropertyType.Strength) < _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Strength))
		{
			num += num2;
		}
		if (_0024Hkc(taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattlePropertyType.Bite) < _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Bite))
		{
			num += num2;
		}
		return _0024Pkc(_1.TopContext, num);
	}

	private bool _0024cKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattleSkillState skillState = _1.SkillState;
		switch (_1)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			if (skillState.LoopNextCritical)
			{
				return _1.Attacker == _1;
			}
			return false;
		case TaiWuXiShuaiBattleSkillEvent.CheckParry:
			if (skillState.LoopNextParry)
			{
				return _1.Defender == _1;
			}
			return false;
		case TaiWuXiShuaiBattleSkillEvent.CheckDamage:
			if (_1.AttackStatus.HasValue)
			{
				bool flag = false;
				if (skillState.LoopIsNextCritical && _1.Attacker == _1)
				{
					skillState.LoopIsNextCritical = false;
				}
				else if (skillState.LoopIsNextParry && _1.Defender == _1)
				{
					skillState.LoopIsNextParry = false;
				}
				else if (_0024pkc(_1.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Critical) && _1.Attacker == _1)
				{
					flag = true;
				}
				else if (_0024pkc(_1.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Parry) && _1.Defender == _1)
				{
					flag = true;
				}
				if (flag)
				{
					_0024GKc(_1.TopContext, _1);
				}
				return flag;
			}
			goto default;
		default:
			return false;
		}
	}

	private void _0024CKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEvent _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattleSkillState skillState = _1.SkillState;
		switch (_1)
		{
		case TaiWuXiShuaiBattleSkillEvent.CheckCritical:
			_1.CheckResult = true;
			skillState.LoopNextCritical = false;
			skillState.LoopIsNextCritical = true;
			break;
		case TaiWuXiShuaiBattleSkillEvent.CheckParry:
			_1.CheckResult = true;
			skillState.LoopNextParry = false;
			skillState.LoopIsNextParry = true;
			break;
		case TaiWuXiShuaiBattleSkillEvent.CheckDamage:
			if (_1.AttackStatus.HasValue)
			{
				if (_0024pkc(_1.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Critical) && _1.Attacker == _1)
				{
					skillState.LoopNextParry = true;
				}
				else if (_0024pkc(_1.AttackStatus.Value, TaiWuXiShuaiBattleAttackStatus.Parry) && _1.Defender == _1)
				{
					skillState.LoopNextCritical = true;
				}
			}
			break;
		}
	}

	private void _0024dKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattleSkillType skillType = _1.Runtime.SkillType;
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = _0024IKc(_1.TopContext, _1);
		int num = _0024iKc(skillType, 1, 1);
		int num2 = _0024iKc(skillType, 2, 3);
		TaiWuXiShuaiBattleDamage taiWuXiShuaiBattleDamage = _0024Ckc(TaiWuXiShuaiBattleDamageType.Skill);
		taiWuXiShuaiBattleDamage.Hp = _0024Rkc(_0024Hkc(taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattlePropertyType.Hp), num, num2);
		taiWuXiShuaiBattleDamage.Sp = _0024Rkc(_0024Hkc(taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattlePropertyType.Sp), num, num2);
		_0024dkc(_1.TopContext, _1, taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattleDamageType.Skill, taiWuXiShuaiBattleDamage);
	}

	private void _0024DKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattleSkillType skillType = _1.Runtime.SkillType;
		int num = _0024Rkc(_1.TopContext.Round, _0024iKc(skillType, 1, 150), _0024iKc(skillType, 2, 100));
		TaiWuXiShuaiBattleDamage taiWuXiShuaiBattleDamage = _0024Ckc(TaiWuXiShuaiBattleDamageType.Skill);
		taiWuXiShuaiBattleDamage.Hp = num;
		taiWuXiShuaiBattleDamage.Sp = num;
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = _0024IKc(_1.TopContext, _1);
		_0024dkc(_1.TopContext, _1, taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattleDamageType.Skill, taiWuXiShuaiBattleDamage);
	}

	private void _0024eKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattleDamage taiWuXiShuaiBattleDamage = _0024Ckc(TaiWuXiShuaiBattleDamageType.Skill);
		taiWuXiShuaiBattleDamage.Hp = _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Bite);
		taiWuXiShuaiBattleDamage.Sp = _0024Hkc(_1, TaiWuXiShuaiBattlePropertyType.Vigor);
		TaiWuXiShuaiBattleFighter taiWuXiShuaiBattleFighter = _0024IKc(_1.TopContext, _1);
		_0024dkc(_1.TopContext, _1, taiWuXiShuaiBattleFighter, TaiWuXiShuaiBattleDamageType.Skill, taiWuXiShuaiBattleDamage);
	}

	private void _0024EKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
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
		int num = _0024iKc(_1.Runtime.SkillType, 1, 50);
		TaiWuXiShuaiBattlePropertyType[] array2 = array;
		foreach (TaiWuXiShuaiBattlePropertyType taiWuXiShuaiBattlePropertyType in array2)
		{
			_0024gKc(_1.TopContext, _1, _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Combat, taiWuXiShuaiBattlePropertyType, TaiWuXiShuaiBattlePropertyModifyType.AddPercent, num);
		}
	}

	private void _0024fKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		TaiWuXiShuaiBattlePropertyType taiWuXiShuaiBattlePropertyType = _0024KKc(_1.TopContext);
		_0024gKc(_1.TopContext, _1, _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle.Round, taiWuXiShuaiBattlePropertyType, TaiWuXiShuaiBattlePropertyModifyType.AddPercent, _0024iKc(_1.Runtime.SkillType, 2, 100));
	}

	private void _0024FKc(TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleSkillEventContext _1)
	{
		int num = _1.TopContext.Random.Next(0, 3);
		_0024gKc(_1.TopContext, _1, _0024IKc(_1.TopContext, _1), TaiWuXiShuaiBattlePropertyModifyLifeCycle.Round, num switch
		{
			0 => TaiWuXiShuaiBattlePropertyType.Deadliness, 
			1 => TaiWuXiShuaiBattlePropertyType.Defense, 
			_ => TaiWuXiShuaiBattlePropertyType.Counter, 
		}, TaiWuXiShuaiBattlePropertyModifyType.TotalPercent, -100);
	}

	private void _0024gKc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattleFighter _1, TaiWuXiShuaiBattlePropertyModifyLifeCycle _1, TaiWuXiShuaiBattlePropertyType _1, TaiWuXiShuaiBattlePropertyModifyType _1, int _1)
	{
		TaiWuXiShuaiBattlePropertyModify item = new TaiWuXiShuaiBattlePropertyModify
		{
			LifeCycle = _1,
			PropertyType = _1,
			ModifyType = _1,
			ModifyValue = _1
		};
		_1.Runtime.PropertyModifies.Add(item);
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.SkillPropertyModify, _1.Round, _1, _1, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.SkillType = _1.Runtime.SkillType;
			taiWuXiShuaiBattleLogInfo.PropertyType = _1;
			taiWuXiShuaiBattleLogInfo.PropertyModifyType = _1;
			taiWuXiShuaiBattleLogInfo.PropertyModifyValue = _1;
			taiWuXiShuaiBattleLogInfo.PropertyModifyLifeCycle = _1;
		});
	}

	private void _0024GKc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1)
	{
		_0024Mkc(_1, TaiWuXiShuaiBattleLogType.Skill, _1.Round, _1, null, (TaiWuXiShuaiBattleLogInfo taiWuXiShuaiBattleLogInfo) =>
		{
			taiWuXiShuaiBattleLogInfo.SkillType = _1.Runtime.SkillType;
		});
	}

	private void _0024hKc(TaiWuXiShuaiBattleFighter _1)
	{
		for (int num = _1.Runtime.PropertyModifies.Count - 1; num >= 0; num--)
		{
			if (_1.Runtime.PropertyModifies.get_Item(num).LifeCycle == TaiWuXiShuaiBattlePropertyModifyLifeCycle.Round)
			{
				_1.Runtime.PropertyModifies.RemoveAt(num);
			}
		}
	}

	private ConfigDataTaiWuXiShuaiBattleSkillInfo _0024HKc(TaiWuXiShuaiBattleSkillType _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleSkillInfo((int)_1);
	}

	private int _0024iKc(TaiWuXiShuaiBattleSkillType _1, int _1, int _1)
	{
		ConfigDataTaiWuXiShuaiBattleSkillInfo configDataTaiWuXiShuaiBattleSkillInfo = _0024HKc(_1);
		if (configDataTaiWuXiShuaiBattleSkillInfo == null)
		{
			return _1;
		}
		return _1 switch
		{
			1 => configDataTaiWuXiShuaiBattleSkillInfo.Param1, 
			2 => configDataTaiWuXiShuaiBattleSkillInfo.Param2, 
			3 => configDataTaiWuXiShuaiBattleSkillInfo.Param3, 
			4 => configDataTaiWuXiShuaiBattleSkillInfo.Param4, 
			_ => _1, 
		};
	}

	private TaiWuXiShuaiBattleFighter _0024IKc(TaiWuXiShuaiBattleMatchContext _1, TaiWuXiShuaiBattleFighter _1)
	{
		if (_1 != _1.Self)
		{
			return _1.Self;
		}
		return _1.Enemy;
	}

	private bool _0024jKc(TaiWuXiShuaiBattleDamage _1)
	{
		if (_1.Hp == 0 && _1.Sp == 0)
		{
			return _1.Durability != 0;
		}
		return true;
	}

	private bool _0024JKc(TaiWuXiShuaiBattleDamageType? _1)
	{
		if (_1 != TaiWuXiShuaiBattleDamageType.Vigor && _1 != TaiWuXiShuaiBattleDamageType.Strength)
		{
			return _1 == TaiWuXiShuaiBattleDamageType.Bite;
		}
		return true;
	}

	private TaiWuXiShuaiBattlePropertyType _0024kKc(TaiWuXiShuaiBattleDamageType? _1)
	{
		if (_1 == TaiWuXiShuaiBattleDamageType.Vigor)
		{
			return TaiWuXiShuaiBattlePropertyType.Vigor;
		}
		if (_1 == TaiWuXiShuaiBattleDamageType.Strength)
		{
			return TaiWuXiShuaiBattlePropertyType.Strength;
		}
		if (_1 == TaiWuXiShuaiBattleDamageType.Bite)
		{
			return TaiWuXiShuaiBattlePropertyType.Bite;
		}
		return TaiWuXiShuaiBattlePropertyType.Invalid;
	}

	private TaiWuXiShuaiBattlePropertyType _0024KKc(TaiWuXiShuaiBattleMatchContext _1)
	{
		return _1.Random.Next(0, 3) switch
		{
			0 => TaiWuXiShuaiBattlePropertyType.Vigor, 
			1 => TaiWuXiShuaiBattlePropertyType.Strength, 
			_ => TaiWuXiShuaiBattlePropertyType.Bite, 
		};
	}
}
