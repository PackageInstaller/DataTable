using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleTeam : TeamBase, IArenaBattleTeam, ITeam
{
	[CompilerGenerated]
	private DateTime _0024PtA;

	private const int _0024qtA = 2;

	private string _0024QtA;

	private int _0024rtA;

	[CompilerGenerated]
	private Action<string, string, ITeam> _0024RtA;

	private int _0024stA;

	private int _0024StA;

	public DateTime OverdueDateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024PtA;
		}
		[CompilerGenerated]
		set
		{
			_0024PtA = value;
		}
	}

	public event Action<string, string, ITeam> EventOnSetTarget
	{
		[CompilerGenerated]
		add
		{
			Action<string, string, ITeam> action = _0024RtA;
			Action<string, string, ITeam> action2;
			do
			{
				action2 = action;
				Action<string, string, ITeam> value2 = (Action<string, string, ITeam>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024RtA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string, ITeam> action = _0024RtA;
			Action<string, string, ITeam> action2;
			do
			{
				action2 = action;
				Action<string, string, ITeam> value2 = (Action<string, string, ITeam>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024RtA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ArenaBattleTeam(int _1, int _1, int _1)
		: base(_1, 2)
	{
		_0024stA = _1;
		_0024StA = _1;
	}

	public override bool _0024zHd(ITeamMember _1)
	{
		if (_0024Did())
		{
			return false;
		}
		_1.Position = _0024cid();
		bool flag = base._0024zHd(_1);
		if (flag && _0024QtA == _1.UserId)
		{
			_0024Pid(string.Empty);
		}
		return flag;
	}

	public override bool _0024Eid(JoinTeamInfo _1, bool _1)
	{
		return false;
	}

	public override BattleType _0024Fid()
	{
		return (BattleType)_0024stA;
	}

	public override int _0024gid()
	{
		return _0024StA;
	}

	public override int _0024Gid()
	{
		return _0024rtA;
	}

	protected override void _0024Hid(int _1, out BattleCamp _1, out ControllerId _1)
	{
		if (_1 % 2 == 0)
		{
			_1 = BattleCamp.Attack;
		}
		else
		{
			_1 = BattleCamp.Defend;
		}
		_1 = BattleTeamControllerHelper._0024Beb(_1, _1 / 2);
	}

	public void _0024Oid()
	{
		List<string> list = new List<string>();
		foreach (ITeamMember item in _0024Bid())
		{
			list.Add(item.UserId);
		}
		foreach (string item2 in list)
		{
			_0024ZHd(item2);
		}
		if (!string.IsNullOrEmpty(_0024QtA))
		{
			_0024Pid(string.Empty);
		}
	}

	public IArenaBattleTeamMember _0024pid()
	{
		return _0024bid() as IArenaBattleTeamMember;
	}

	public void _0024Pid(string _1)
	{
		string arg = _0024QtA;
		_0024QtA = _1;
		if (_0024RtA != null)
		{
			_0024RtA(arg, _1, this);
		}
	}

	public void _0024qid(int _1)
	{
		_0024rtA = _1;
	}
}
