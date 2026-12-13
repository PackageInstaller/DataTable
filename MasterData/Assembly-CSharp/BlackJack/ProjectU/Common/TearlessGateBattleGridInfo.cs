using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024oTA;

	[CompilerGenerated]
	private int _0024OTA;

	[CompilerGenerated]
	private int _0024pTA;

	public List<int> BufIds = new List<int>();

	public int MonsterId
	{
		[CompilerGenerated]
		get
		{
			return _0024oTA;
		}
		[CompilerGenerated]
		set
		{
			_0024oTA = value;
		}
	}

	public int MaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024OTA;
		}
		[CompilerGenerated]
		set
		{
			_0024OTA = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024pTA;
		}
		[CompilerGenerated]
		set
		{
			_0024pTA = value;
		}
	}

	public override bool _0024Qid()
	{
		if (GridState == TearlessGateGridState.Reveal)
		{
			return !_0024BMb();
		}
		return false;
	}

	public bool _0024BMb()
	{
		return Hp <= 0;
	}

	public int _0024cMb()
	{
		if (MaxHp == 0)
		{
			return 10000;
		}
		return (int)Math.Round((double)Hp * 10000.0 / (double)MaxHp);
	}

	public void _0024CMb(TearlessGateDamageInfo _1)
	{
		MaxHp = Math.Max(0, MaxHp - _1.ReduceMaxHp);
		Hp = Math.Max(0, Hp - _1.Damage);
		Hp = Math.Min(Hp, MaxHp);
	}

	public void _0024dMb(TearlessGateHealInfo _1)
	{
		MaxHp = Math.Max(0, MaxHp + _1.HealMaxHp);
		Hp = Math.Max(0, Hp + _1.HealHp);
		Hp = Math.Min(Hp, MaxHp);
	}

	public ConfigDataTearlessGateBattleEventInfo _0024DMb()
	{
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(MonsterId);
	}
}
