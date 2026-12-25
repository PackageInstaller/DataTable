using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024huA;

	[CompilerGenerated]
	private int _0024HuA;

	[CompilerGenerated]
	private int _0024iuA;

	public List<int> BufIds = new List<int>();

	public int MonsterId
	{
		[CompilerGenerated]
		get
		{
			return _0024huA;
		}
		[CompilerGenerated]
		set
		{
			_0024huA = value;
		}
	}

	public int MaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024HuA;
		}
		[CompilerGenerated]
		set
		{
			_0024HuA = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024iuA;
		}
		[CompilerGenerated]
		set
		{
			_0024iuA = value;
		}
	}

	public override bool _0024Sjd()
	{
		if (GridState == TearlessGateGridState.Reveal)
		{
			return !_0024Hnb();
		}
		return false;
	}

	public bool _0024Hnb()
	{
		return Hp <= 0;
	}

	public int _0024inb()
	{
		if (MaxHp == 0)
		{
			return 10000;
		}
		return (int)Math.Round((double)Hp * 10000.0 / (double)MaxHp);
	}

	public void _0024Inb(TearlessGateDamageInfo p1)
	{
		MaxHp = Math.Max(0, MaxHp - p1.ReduceMaxHp);
		Hp = Math.Max(0, Hp - p1.Damage);
		Hp = Math.Min(Hp, MaxHp);
	}

	public void _0024jnb(TearlessGateHealInfo p1)
	{
		MaxHp = Math.Max(0, MaxHp + p1.HealMaxHp);
		Hp = Math.Max(0, Hp + p1.HealHp);
		Hp = Math.Min(Hp, MaxHp);
	}

	public ConfigDataTearlessGateBattleEventInfo _0024Jnb()
	{
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(MonsterId);
	}
}
