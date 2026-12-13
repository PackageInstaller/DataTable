using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BounceFlyingObjectHit : IActorSkillProxy
{
	[CompilerGenerated]
	private int _0024Tp;

	[CompilerGenerated]
	private int _0024up;

	[CompilerGenerated]
	private int _0024Up;

	[CompilerGenerated]
	private int _0024vp;

	[CompilerGenerated]
	private int _0024Vp;

	[CompilerGenerated]
	private int _0024wp;

	[CompilerGenerated]
	private int _0024Wp;

	[CompilerGenerated]
	private int _0024xp;

	[CompilerGenerated]
	private int _0024Xp;

	[CompilerGenerated]
	private int _0024yp;

	private readonly bool _0024Yp;

	private readonly bool _0024zp;

	private readonly bool _0024Zp;

	private readonly bool _0024aP;

	private BattleActorBase _0024AP;

	private BattleActorChar _0024bP;

	private ActorSkillNonNormalAttackBase _0024BP;

	private List<BattleActorBase> _0024cP = new List<BattleActorBase>();

	private bool _0024CP;

	private ISkillEnv _0024dP;

	private readonly SkillCastTargetFilterType _0024DP;

	private int _0024eP;

	private bool _0024EP;

	private bool _0024fP;

	private int _0024FP;

	private int _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024Tp;
		}
		[CompilerGenerated]
		set
		{
			_0024Tp = value;
		}
	}

	private int _0024A
	{
		[CompilerGenerated]
		get
		{
			return _0024up;
		}
		[CompilerGenerated]
		set
		{
			_0024up = value;
		}
	}

	private int _0024b
	{
		[CompilerGenerated]
		get
		{
			return _0024Up;
		}
		[CompilerGenerated]
		set
		{
			_0024Up = value;
		}
	}

	private int _0024B
	{
		[CompilerGenerated]
		get
		{
			return _0024vp;
		}
		[CompilerGenerated]
		set
		{
			_0024vp = value;
		}
	}

	private int _0024c
	{
		[CompilerGenerated]
		get
		{
			return _0024Vp;
		}
		[CompilerGenerated]
		set
		{
			_0024Vp = value;
		}
	}

	private int _0024C
	{
		[CompilerGenerated]
		get
		{
			return _0024wp;
		}
		[CompilerGenerated]
		set
		{
			_0024wp = value;
		}
	}

	private int _0024d
	{
		[CompilerGenerated]
		get
		{
			return _0024Wp;
		}
		[CompilerGenerated]
		set
		{
			_0024Wp = value;
		}
	}

	private int _0024D
	{
		[CompilerGenerated]
		get
		{
			return _0024xp;
		}
		[CompilerGenerated]
		set
		{
			_0024xp = value;
		}
	}

	private int _0024e
	{
		[CompilerGenerated]
		get
		{
			return _0024Xp;
		}
		[CompilerGenerated]
		set
		{
			_0024Xp = value;
		}
	}

	private int _0024E
	{
		[CompilerGenerated]
		get
		{
			return _0024yp;
		}
		[CompilerGenerated]
		set
		{
			_0024yp = value;
		}
	}

	public BounceFlyingObjectHit(List<int> _1, BattleActorBase _1, SkillCastTargetFilterType _1, BattleActorChar _1, bool _1 = false, bool _1 = true, bool _1 = true, bool _1 = false)
	{
		_0024a = _1.get_Item(0);
		_0024A = _1.get_Item(1);
		_0024b = _1.get_Item(2);
		_0024c = _1.get_Item(3);
		_0024d = _1.get_Item(4);
		_0024e = _1.get_Item(5);
		_0024D = _1.get_Item(6);
		_0024B = _1.get_Item(8);
		_0024C = _1.get_Item(9);
		_0024E = ((_1.Count > 10) ? _1.get_Item(10) : 0);
		_0024AP = _1;
		_0024bP = _1;
		IBattleActorCompOwner battleActorCompOwner = _0024AP;
		if (battleActorCompOwner != null)
		{
			_0024dP = battleActorCompOwner._0024usC();
		}
		_0024DP = _1;
		_0024Yp = _1;
		_0024zp = _1;
		_0024Zp = _1;
		_0024aP = _1;
	}

	private void _0024uTC(AttackInfo _1)
	{
		if (_0024e == 0)
		{
			if (_0024CP)
			{
				_0024JGA(_1);
			}
			else
			{
				_0024iGA(_1);
			}
		}
		else if (_0024e == 1)
		{
			_0024kGA(_1);
		}
	}

	void IActorSkillProxy._0024euC(AttackInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uTC
		this._0024uTC(_1);
	}

	private bool _0024UTC()
	{
		return true;
	}

	bool IActorSkillProxy._0024EuC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UTC
		return this._0024UTC();
	}

	private void _0024vTC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
		if (_1 != null && _0024D == 0 && _1._0024AFC() == _0024AP._0024AFC())
		{
			_1.m_damage = 0;
			_1.m_damageFlag &= -33;
		}
	}

	void IActorSkillProxy._0024fuC(BattleActorBase _1, bool _1, bool _1, bool _1, bool _1, DamageInfo _1, HealInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vTC
		this._0024vTC(_1, _1, _1, _1, _1, _1, _1);
	}

	public int _0024sTC()
	{
		if (_0024eP == 0)
		{
			return _0024BP._0024XsC();
		}
		return _0024eP;
	}

	public void _0024STC(int _1)
	{
		_0024eP = _1;
	}

	public void _0024tTC(bool _1)
	{
		_0024EP = _1;
	}

	public void _0024CGA(BattleActorBase _1)
	{
		_0024AP = _1;
		_0024bP = _1 as BattleActorChar;
		IBattleActorCompOwner battleActorCompOwner = _0024AP;
		if (battleActorCompOwner != null)
		{
			_0024dP = battleActorCompOwner._0024usC();
		}
	}

	public bool _0024TTC()
	{
		return _0024EP;
	}

	public void _0024dGA(ActorSkillNonNormalAttackBase _1, List<BattleActorBase> _1, bool _1, bool _1, int _1 = 0)
	{
		_0024BP = _1;
		_0024cP = _1;
		_0024CP = _1;
		_0024fP = _1;
		_0024FP = _1;
		_0024DGA();
	}

	private void _0024DGA()
	{
		if (_0024e == 1)
		{
			_0024eGA();
		}
	}

	private void _0024eGA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		int num = _0024A + 1;
		BattleActorBase battleActorBase = _0024AP;
		while (true)
		{
			BattleActorBase battleActorBase2 = _0024EGA(battleActorBase, list);
			if (num <= 0 || battleActorBase2 == null)
			{
				break;
			}
			num--;
			list.Add(battleActorBase2);
			battleActorBase = battleActorBase2;
		}
		_0024cP.Clear();
		_0024cP.AddRange(list);
	}

	private BattleActorBase _0024EGA(BattleActorBase _1, List<BattleActorBase> _1)
	{
		if (_0024fP && _1.Count == 0 && _0024cP.Count > 0)
		{
			return _0024cP.get_Item(0);
		}
		int num = 2;
		if (_0024FP > 0 && _1.Count == 0)
		{
			num = _0024FP;
		}
		for (int i = 1; i <= num; i++)
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			foreach (BattleActorChar item in _0024dP._0024gQC()._0024qUC())
			{
				if (!item._0024kIC() && !item._0024MFC() && ActorSkillHelper._0024bFA(item._0024SFC(), _0024DP, _0024AP, _0024dP, 0, out var _, _0024BP) && !_1.Contains(item) && _1._0024SFC()._0024Cf(item._0024SFC()) == i)
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				ShuffleTools._0024Wf(((IBattleActorCompOwner)_0024AP)._0024qsC(), list, out var _3);
				return _3.get_Item(0);
			}
		}
		return null;
	}

	private int _0024fGA(List<BattleActorBase> _1)
	{
		int num = 0;
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC())
			{
				num++;
			}
		}
		return num;
	}

	private int _0024FGA(List<BattleGrid> _1)
	{
		int num = 0;
		foreach (BattleGrid item in _1)
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item._0024JH();
				if (battleActorChar != null && !battleActorChar._0024MFC())
				{
					num++;
				}
			}
		}
		return num;
	}

	private BattleActorBase _0024gGA(List<BattleActorBase> _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024MFC())
			{
				return item;
			}
		}
		return null;
	}

	private BattleActorBase _0024GGA(List<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item._0024JH();
				if (battleActorChar != null && !battleActorChar._0024MFC())
				{
					return battleActorChar;
				}
			}
		}
		return null;
	}

	private void _0024hGA(BattleActorBase _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024QZA<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = _1;
		actionProcessCastSkill.m_skillId = _0024sTC();
		if (_1 != null)
		{
			actionProcessCastSkill.m_centerGridForSeveralAoeSkill = _1._0024DH();
		}
		actionProcessCastSkill._0024mZA(_1._0024AFC());
		_0024dP._0024cuC(actionProcessCastSkill);
	}

	private void _0024HGA(AttackInfo _1, BattleActorBase _1)
	{
		if (!_0024aP)
		{
			_0024BP._0024bTC(_0024AP, _1, out var _2, out var _3);
			_1._0024VyA(_1, _2, _3);
			_0024AP._0024kgC()._0024RyA(_2);
		}
	}

	private void _0024iGA(AttackInfo _1)
	{
		List<BattleActorBase> list = _0024cP.ToList();
		list.Remove(_0024AP);
		if (list.Count <= 0)
		{
			return;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		bool flag = false;
		if (_0024Yp)
		{
			foreach (BattleActorBase item in list)
			{
				BattleGrid battleGrid = item._0024SFC();
				list2.Add(battleGrid);
				if (item is BattleActorChar battleActorChar && battleActorChar._0024LI())
				{
					flag = true;
					list2.AddRange(battleGrid._0024LH());
				}
			}
		}
		if (flag)
		{
			_0024jGA(_1, list2);
		}
		else
		{
			_0024IGA(_1, list);
		}
	}

	private void _0024IGA(AttackInfo _1, List<BattleActorBase> _1)
	{
		BattleActorBase item = _1.get_Item(0);
		_1.RemoveAt(0);
		ShuffleTools._0024wf(((IBattleActorCompOwner)_0024AP)._0024qsC(), _1, out var _2);
		List<BattleActorBase> list = new List<BattleActorBase>();
		list.Add(item);
		list.AddRange(_2);
		int num = _0024A + 1;
		bool flag = _0024cP.Contains(_0024AP);
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		int num2 = 0;
		int num3 = _0024A + 1;
		BattleActorBase battleActorBase = _0024AP;
		int num4 = ((!_0024zp) ? 1 : 2);
		while (num2 <= num3)
		{
			num2++;
			if (num <= 0 || _0024fGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item2 in list)
			{
				if (num > 0 && _0024fGA(list) >= num4 && !item2._0024MFC())
				{
					num--;
					_0024AP._0024Cab();
					_0024hGA(battleActorBase, item2);
					battleActorBase = item2;
					_0024HGA(_1, item2);
					_0024KGA(item2);
					_0024AP._0024Cab();
				}
			}
			if (!_0024zp || num <= 0 || _0024fGA(list) != 1)
			{
				continue;
			}
			BattleActorBase battleActorBase2 = _0024gGA(list);
			if (battleActorBase2 != null)
			{
				if (flag)
				{
					list2.Add(battleActorBase2);
					list2.Add(_0024AP);
					break;
				}
				_0024AP._0024Cab();
				_0024hGA(battleActorBase, battleActorBase2);
				battleActorBase = battleActorBase2;
				_0024HGA(_1, battleActorBase2);
				_0024KGA(battleActorBase2);
				_0024AP._0024Cab();
			}
			break;
		}
		num2 = 0;
		while (num2 <= num3)
		{
			num2++;
			if (!list2.Any() || num <= 0 || _0024fGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item3 in list2)
			{
				if (num > 0 && _0024fGA(list) >= 0 && !item3._0024MFC())
				{
					num--;
					_0024AP._0024Cab();
					_0024hGA(battleActorBase, item3);
					battleActorBase = item3;
					_0024HGA(_1, item3);
					_0024KGA(item3);
					_0024AP._0024Cab();
				}
			}
		}
		num2 = 0;
	}

	private void _0024jGA(AttackInfo _1, List<BattleGrid> _1)
	{
		BattleGrid item = _1.get_Item(0);
		_1.RemoveAt(0);
		ShuffleTools._0024wf(((IBattleActorCompOwner)_0024AP)._0024qsC(), _1, out var _2);
		List<BattleGrid> list = new List<BattleGrid>();
		list.Add(item);
		list.AddRange(_2);
		int num = _0024A + 1;
		bool flag = _0024cP.Contains(_0024AP);
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		int num2 = 0;
		int num3 = _0024A + 1;
		BattleActorBase battleActorBase = _0024AP;
		while (num2 <= num3)
		{
			num2++;
			if (num <= 0 || _0024FGA(list) <= 0)
			{
				break;
			}
			foreach (BattleGrid item2 in list)
			{
				BattleActorChar battleActorChar = item2._0024JH();
				if (battleActorChar != null && num > 0 && _0024FGA(list) >= 2 && !battleActorChar._0024MFC())
				{
					num--;
					_0024AP._0024Cab();
					_0024hGA(battleActorBase, battleActorChar, item2);
					battleActorBase = battleActorChar;
					_0024HGA(_1, battleActorChar);
					_0024KGA(battleActorChar);
					_0024AP._0024Cab();
				}
			}
			if (!_0024zp || num <= 0 || _0024FGA(list) != 1)
			{
				continue;
			}
			BattleActorBase battleActorBase2 = _0024GGA(list);
			if (battleActorBase2 != null)
			{
				if (flag)
				{
					list2.Add(battleActorBase2);
					list2.Add(_0024AP);
					break;
				}
				_0024AP._0024Cab();
				_0024hGA(battleActorBase, battleActorBase2);
				battleActorBase = battleActorBase2;
				_0024HGA(_1, battleActorBase2);
				_0024KGA(battleActorBase2);
				_0024AP._0024Cab();
			}
			break;
		}
		num2 = 0;
		while (num2 <= num3)
		{
			num2++;
			if (!list2.Any() || num <= 0 || _0024FGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item3 in list2)
			{
				if (num > 0 && _0024FGA(list) >= 0 && !item3._0024MFC())
				{
					num--;
					_0024AP._0024Cab();
					_0024hGA(battleActorBase, item3);
					battleActorBase = item3;
					_0024HGA(_1, item3);
					_0024KGA(item3);
					_0024AP._0024Cab();
				}
			}
		}
		num2 = 0;
	}

	private void _0024JGA(AttackInfo _1)
	{
		List<BattleActorBase> list = _0024cP.ToList();
		if (list.Count <= 0)
		{
			return;
		}
		BattleActorBase battleActorBase = _0024AP;
		BattleActorBase battleActorBase2 = list.get_Item(0);
		_0024hGA(battleActorBase, battleActorBase2);
		battleActorBase = battleActorBase2;
		_0024HGA(_1, battleActorBase2);
		_0024KGA(battleActorBase2);
		_0024AP._0024Cab();
		int num = _0024A;
		int num2 = 0;
		int num3 = _0024A;
		IBattleActorEnv battleActorEnv = _0024dP._0024gQC();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		List<BattleActorBase> list3 = new List<BattleActorBase>();
		list3.Add(battleActorBase);
		while (!_0024AP._0024MFC() && num2 <= num3)
		{
			num2++;
			int num4 = _0024fGA(list);
			if (num <= 0 || num4 <= 0)
			{
				break;
			}
			list.Sort((BattleActorBase battleActorBase5, BattleActorBase battleActorBase6) =>
			{
				int num7 = battleActorBase5.GetHpPercent() - battleActorBase6.GetHpPercent();
				if (num7 != 0)
				{
					return num7;
				}
				int num8 = battleActorBase5.GetCurrHp() - battleActorBase6.GetCurrHp();
				return (num8 != 0) ? num8 : (battleActorBase5._0024AFC() - battleActorBase6._0024AFC());
			});
			battleActorBase2 = null;
			if (list.get_Item(0).GetHpPercent() == 10000)
			{
				if (num4 == 1)
				{
					battleActorBase2 = list.get_Item(0);
				}
				else
				{
					if (list3.Count == list.Count)
					{
						list3.Clear();
						list3.Add(battleActorBase);
					}
					list2.Clear();
					foreach (BattleActorBase item in list)
					{
						if (!list3.Contains(item))
						{
							list2.Add(item);
						}
					}
					int index = battleActorEnv._0024Pfd(list2.Count);
					battleActorBase2 = list2.get_Item(index);
					list3.Add(battleActorBase2);
				}
			}
			else
			{
				for (int num5 = 0; num5 < list.Count; num5++)
				{
					BattleActorBase battleActorBase3 = list.get_Item(num5);
					if (battleActorBase3 == battleActorBase || battleActorBase3._0024MFC())
					{
						continue;
					}
					battleActorBase2 = battleActorBase3;
					if (battleActorBase2.GetHpPercent() != 10000)
					{
						break;
					}
					list2.Clear();
					for (int num6 = num5; num6 < list.Count; num6++)
					{
						BattleActorBase battleActorBase4 = list.get_Item(num6);
						if (battleActorBase4 != battleActorBase && !battleActorBase4._0024MFC())
						{
							list2.Add(battleActorBase4);
						}
					}
					int index2 = battleActorEnv._0024Pfd(list2.Count);
					battleActorBase2 = list2.get_Item(index2);
					break;
				}
			}
			if (battleActorBase2 != null)
			{
				if (!battleActorBase2._0024MFC())
				{
					num--;
					_0024AP._0024Cab();
					_0024hGA(battleActorBase, battleActorBase2);
					battleActorBase = battleActorBase2;
					_0024HGA(_1, battleActorBase2);
					_0024KGA(battleActorBase2);
					_0024AP._0024Cab();
				}
				continue;
			}
			break;
		}
	}

	private void _0024kGA(AttackInfo _1)
	{
		BattleActorBase battleActorBase = _0024AP;
		foreach (BattleActorBase item in _0024cP)
		{
			if (!item._0024MFC())
			{
				_0024AP._0024Cab();
				_0024hGA(battleActorBase, item);
				battleActorBase = item;
				_0024HGA(_1, item);
				_0024KGA(item);
				_0024AP._0024Cab();
			}
		}
	}

	private void _0024KGA(BattleActorBase _1)
	{
		if (_0024d != 0)
		{
			_0024bP._0024EGC(_0024d, 1, -1, BufSrcType.SkillAttach, _0024bP, _0024BP, null, null);
		}
		if (_1 == _0024bP && !_0024CP)
		{
			return;
		}
		int num = ((IBattleActorCompOwner)_0024AP)._0024qsC()._0024Pfd(10000);
		if (_1._0024dGC(_0024a, 1, false, false))
		{
			if (_0024b != 0 && num < _0024B)
			{
				_1._0024EGC(_0024b, 1, -1, BufSrcType.SkillAttach, _0024bP, _0024BP, null, null, _1: false, null, _1: true, _0024Zp);
			}
		}
		else if (_0024c != 0 && num < _0024C)
		{
			_1._0024EGC(_0024c, 1, -1, BufSrcType.SkillAttach, _0024bP, _0024BP, null, null, _1: false, null, _1: true, _0024Zp);
		}
		if (_0024E != 0)
		{
			_1._0024EGC(_0024E, 1, -1, BufSrcType.SkillAttach, _0024bP, _0024BP, null, null, _1: false, null, _1: true, _0024Zp);
		}
	}
}
