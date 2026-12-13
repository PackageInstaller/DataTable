using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleTeam : TeamBase, IArenaBattleTeam, ITeam
{
	[CompilerGenerated]
	private DateTime _0024fSA;

	private const int _0024FSA = 2;

	private string _0024gSA;

	private int _0024GSA;

	[CompilerGenerated]
	private Action<string, string, ITeam> _0024hSA;

	private int _0024HSA;

	private int _0024iSA;

	public DateTime OverdueDateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fSA;
		}
		[CompilerGenerated]
		set
		{
			_0024fSA = value;
		}
	}

	public event Action<string, string, ITeam> EventOnSetTarget
	{
		[CompilerGenerated]
		add
		{
			Action<string, string, ITeam> action = _0024hSA;
			Action<string, string, ITeam> action2;
			do
			{
				action2 = action;
				Action<string, string, ITeam> value2 = (Action<string, string, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hSA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string, ITeam> action = _0024hSA;
			Action<string, string, ITeam> action2;
			do
			{
				action2 = action;
				Action<string, string, ITeam> value2 = (Action<string, string, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hSA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ArenaBattleTeam(int _1, int _1, int _1)
		: base(_1, 2)
	{
		_0024HSA = _1;
		_0024iSA = _1;
	}

	public override bool _0024xdd(ITeamMember _1)
	{
		if (_0024BDd())
		{
			return false;
		}
		_1.Position = _0024aDd();
		bool flag = base._0024xdd(_1);
		if (flag && _0024gSA == _1.UserId)
		{
			_0024NDd(string.Empty);
		}
		return flag;
	}

	public override bool _0024CDd(JoinTeamInfo _1, bool _1)
	{
		return false;
	}

	public override BattleType _0024DDd()
	{
		return (BattleType)_0024HSA;
	}

	public override int _0024eDd()
	{
		return _0024iSA;
	}

	public override int _0024EDd()
	{
		return _0024GSA;
	}

	protected override void _0024FDd(int _1, out BattleCamp _1, out ControllerId _1)
	{
		if (_1 % 2 == 0)
		{
			_1 = BattleCamp.Attack;
		}
		else
		{
			_1 = BattleCamp.Defend;
		}
		_1 = BattleTeamControllerHelper._0024aeb(_1, _1 / 2);
	}

	public void _0024MDd()
	{
		List<string> list = new List<string>();
		foreach (ITeamMember item in _0024Zdd())
		{
			list.Add(item.UserId);
		}
		foreach (string item2 in list)
		{
			_0024Xdd(item2);
		}
		if (!string.IsNullOrEmpty(_0024gSA))
		{
			_0024NDd(string.Empty);
		}
	}

	public IArenaBattleTeamMember _0024nDd()
	{
		return _0024zdd() as IArenaBattleTeamMember;
	}

	public void _0024NDd(string _1)
	{
		string arg = _0024gSA;
		_0024gSA = _1;
		if (_0024hSA != null)
		{
			_0024hSA(arg, _1, this);
		}
	}

	public void _0024oDd(int _1)
	{
		_0024GSA = _1;
	}
}
