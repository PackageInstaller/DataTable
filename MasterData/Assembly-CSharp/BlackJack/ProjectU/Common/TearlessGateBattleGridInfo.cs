using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TearlessGateBattleGridInfo : TearlessGateGridInfo
{
	[CompilerGenerated]
	private int _0024DtA;

	[CompilerGenerated]
	private int _0024etA;

	[CompilerGenerated]
	private int _0024EtA;

	public List<int> BufIds = new List<int>();

	public int MonsterId
	{
		[CompilerGenerated]
		get
		{
			return _0024DtA;
		}
		[CompilerGenerated]
		set
		{
			_0024DtA = value;
		}
	}

	public int MaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024etA;
		}
		[CompilerGenerated]
		set
		{
			_0024etA = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024EtA;
		}
		[CompilerGenerated]
		set
		{
			_0024EtA = value;
		}
	}

	public override bool _0024ODd()
	{
		if (GridState == TearlessGateGridState.Reveal)
		{
			return !_0024ymb();
		}
		return false;
	}

	public bool _0024ymb()
	{
		return Hp <= 0;
	}

	public int _0024Ymb()
	{
		if (MaxHp == 0)
		{
			return 10000;
		}
		return (int)Math.Round((double)Hp * 10000.0 / (double)MaxHp);
	}

	public void _0024zmb(TearlessGateDamageInfo _1)
	{
		MaxHp = Math.Max(0, MaxHp - _1.ReduceMaxHp);
		Hp = Math.Max(0, Hp - _1.Damage);
		Hp = Math.Min(Hp, MaxHp);
	}

	public void _0024Zmb(TearlessGateHealInfo _1)
	{
		MaxHp = Math.Max(0, MaxHp + _1.HealMaxHp);
		Hp = Math.Max(0, Hp + _1.HealHp);
		Hp = Math.Min(Hp, MaxHp);
	}

	public ConfigDataTearlessGateBattleEventInfo _0024aMb()
	{
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(MonsterId);
	}
}
