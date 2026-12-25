using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleTeam : TeamBase, IArenaBattleTeam, ITeam
{
	[CompilerGenerated]
	private DateTime _0024ITA;

	private const int _0024jTA = 2;

	private string _0024JTA;

	private int _0024kTA;

	[CompilerGenerated]
	private Action<string, string, ITeam> _0024KTA;

	private int _0024lTA;

	private int _0024LTA;

	public DateTime OverdueDateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ITA;
		}
		[CompilerGenerated]
		set
		{
			_0024ITA = value;
		}
	}

	public event Action<string, string, ITeam> EventOnSetTarget
	{
		[CompilerGenerated]
		add
		{
			Action<string, string, ITeam> action = _0024KTA;
			Action<string, string, ITeam> action2;
			do
			{
				action2 = action;
				Action<string, string, ITeam> value2 = (Action<string, string, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024KTA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string, ITeam> action = _0024KTA;
			Action<string, string, ITeam> action2;
			do
			{
				action2 = action;
				Action<string, string, ITeam> value2 = (Action<string, string, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024KTA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ArenaBattleTeam(int p1, int p2, int p3)
		: base(p1, 2)
	{
		_0024lTA = p2;
		_0024LTA = p3;
	}

	public override bool _0024bjd(ITeamMember p1)
	{
		if (_0024Fjd())
		{
			return false;
		}
		p1.Position = _0024ejd();
		bool flag = base._0024bjd(p1);
		if (flag && _0024JTA == p1.UserId)
		{
			_0024Rjd(string.Empty);
		}
		return flag;
	}

	public override bool _0024Gjd(JoinTeamInfo p1, bool p2)
	{
		return false;
	}

	public override BattleType _0024Hjd()
	{
		return (BattleType)_0024lTA;
	}

	public override int _0024ijd()
	{
		return _0024LTA;
	}

	public override int _0024Ijd()
	{
		return _0024kTA;
	}

	protected override void _0024Jjd(int p1, out BattleCamp p2, out ControllerId p3)
	{
		if (p1 % 2 == 0)
		{
			p2 = BattleCamp.Attack;
		}
		else
		{
			p2 = BattleCamp.Defend;
		}
		p3 = BattleTeamControllerHelper._0024hEb(p2, p1 / 2);
	}

	public void _0024Qjd()
	{
		List<string> list = new List<string>();
		foreach (ITeamMember item in _0024Djd())
		{
			list.Add(item.UserId);
		}
		foreach (string item2 in list)
		{
			_0024Bjd(item2);
		}
		if (!string.IsNullOrEmpty(_0024JTA))
		{
			_0024Rjd(string.Empty);
		}
	}

	public IArenaBattleTeamMember _0024rjd()
	{
		return _0024djd() as IArenaBattleTeamMember;
	}

	public void _0024Rjd(string p1)
	{
		string arg = _0024JTA;
		_0024JTA = p1;
		if (_0024KTA != null)
		{
			_0024KTA(arg, p1, this);
		}
	}

	public void _0024sjd(int p1)
	{
		_0024kTA = p1;
	}
}
