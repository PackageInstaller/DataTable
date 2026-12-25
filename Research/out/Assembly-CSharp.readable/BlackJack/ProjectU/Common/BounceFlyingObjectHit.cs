using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BounceFlyingObjectHit : IActorSkillProxy
{
	[CompilerGenerated]
	private int _0024DP;

	[CompilerGenerated]
	private int _0024eP;

	[CompilerGenerated]
	private int _0024EP;

	[CompilerGenerated]
	private int _0024fP;

	[CompilerGenerated]
	private int _0024FP;

	[CompilerGenerated]
	private int _0024gP;

	[CompilerGenerated]
	private int _0024GP;

	[CompilerGenerated]
	private int _0024hP;

	[CompilerGenerated]
	private int _0024HP;

	[CompilerGenerated]
	private int _0024iP;

	private readonly bool _0024IP;

	private readonly bool _0024jP;

	private readonly bool _0024JP;

	private readonly bool _0024kP;

	private BattleActorBase _0024KP;

	private BattleActorChar _0024lP;

	private ActorSkillNonNormalAttackBase _0024LP;

	private List<BattleActorBase> _0024mP = new List<BattleActorBase>();

	private bool _0024MP;

	private ISkillEnv _0024nP;

	private readonly SkillCastTargetFilterType _0024NP;

	private int _0024oP;

	private bool _0024OP;

	private bool _0024pP;

	private int _0024PP;

	private int _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024DP;
		}
		[CompilerGenerated]
		set
		{
			_0024DP = value;
		}
	}

	private int _0024A
	{
		[CompilerGenerated]
		get
		{
			return _0024eP;
		}
		[CompilerGenerated]
		set
		{
			_0024eP = value;
		}
	}

	private int _0024b
	{
		[CompilerGenerated]
		get
		{
			return _0024EP;
		}
		[CompilerGenerated]
		set
		{
			_0024EP = value;
		}
	}

	private int _0024B
	{
		[CompilerGenerated]
		get
		{
			return _0024fP;
		}
		[CompilerGenerated]
		set
		{
			_0024fP = value;
		}
	}

	private int _0024c
	{
		[CompilerGenerated]
		get
		{
			return _0024FP;
		}
		[CompilerGenerated]
		set
		{
			_0024FP = value;
		}
	}

	private int _0024C
	{
		[CompilerGenerated]
		get
		{
			return _0024gP;
		}
		[CompilerGenerated]
		set
		{
			_0024gP = value;
		}
	}

	private int _0024d
	{
		[CompilerGenerated]
		get
		{
			return _0024GP;
		}
		[CompilerGenerated]
		set
		{
			_0024GP = value;
		}
	}

	private int _0024D
	{
		[CompilerGenerated]
		get
		{
			return _0024hP;
		}
		[CompilerGenerated]
		set
		{
			_0024hP = value;
		}
	}

	private int _0024e
	{
		[CompilerGenerated]
		get
		{
			return _0024HP;
		}
		[CompilerGenerated]
		set
		{
			_0024HP = value;
		}
	}

	private int _0024E
	{
		[CompilerGenerated]
		get
		{
			return _0024iP;
		}
		[CompilerGenerated]
		set
		{
			_0024iP = value;
		}
	}

	public BounceFlyingObjectHit(List<int> p1, BattleActorBase p2, SkillCastTargetFilterType p3, BattleActorChar p4, bool p5 = false, bool p6 = true, bool p7 = true, bool p8 = false)
	{
		_0024a = p1.get_Item(0);
		_0024A = p1.get_Item(1);
		_0024b = p1.get_Item(2);
		_0024c = p1.get_Item(3);
		_0024d = p1.get_Item(4);
		_0024e = p1.get_Item(5);
		_0024D = p1.get_Item(6);
		_0024B = p1.get_Item(8);
		_0024C = p1.get_Item(9);
		_0024E = ((p1.Count > 10) ? p1.get_Item(10) : 0);
		_0024KP = p2;
		_0024lP = p4;
		IBattleActorCompOwner battleActorCompOwner = _0024KP;
		if (battleActorCompOwner != null)
		{
			_0024nP = battleActorCompOwner._0024StC();
		}
		_0024NP = p3;
		_0024IP = p5;
		_0024jP = p6;
		_0024JP = p7;
		_0024kP = p8;
	}

	private void _0024UUC(AttackInfo p1)
	{
		if (_0024e == 0)
		{
			if (_0024MP)
			{
				_0024yGA(p1);
			}
			else
			{
				_0024WGA(p1);
			}
		}
		else if (_0024e == 1)
		{
			_0024YGA(p1);
		}
	}

	void IActorSkillProxy._0024EvC(AttackInfo p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UUC
		this._0024UUC(p1);
	}

	private bool _0024vUC()
	{
		return true;
	}

	bool IActorSkillProxy._0024fvC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vUC
		return this._0024vUC();
	}

	private void _0024VUC(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, DamageInfo p6, HealInfo p7)
	{
		if (p6 != null && _0024D == 0 && p1._0024wgC() == _0024KP._0024wgC())
		{
			p6.m_damage = 0;
			p6.m_damageFlag &= -33;
		}
	}

	void IActorSkillProxy._0024FvC(BattleActorBase p1, bool p2, bool p3, bool p4, bool p5, DamageInfo p6, HealInfo p7)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VUC
		this._0024VUC(p1, p2, p3, p4, p5, p6, p7);
	}

	public int _0024SUC()
	{
		if (_0024oP == 0)
		{
			return _0024LP._0024wtC();
		}
		return _0024oP;
	}

	public void _0024tUC(int p1)
	{
		_0024oP = p1;
	}

	public void _0024TUC(bool p1)
	{
		_0024OP = p1;
	}

	public void _0024rGA(BattleActorBase p1)
	{
		_0024KP = p1;
		_0024lP = p1 as BattleActorChar;
		IBattleActorCompOwner battleActorCompOwner = _0024KP;
		if (battleActorCompOwner != null)
		{
			_0024nP = battleActorCompOwner._0024StC();
		}
	}

	public bool _0024uUC()
	{
		return _0024OP;
	}

	public void _0024RGA(ActorSkillNonNormalAttackBase p1, List<BattleActorBase> p2, bool p3, bool p4, int p5 = 0)
	{
		_0024LP = p1;
		_0024mP = p2;
		_0024MP = p3;
		_0024pP = p4;
		_0024PP = p5;
		_0024sGA();
	}

	private void _0024sGA()
	{
		if (_0024e == 1)
		{
			_0024SGA();
		}
	}

	private void _0024SGA()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		int num = _0024A + 1;
		BattleActorBase p = _0024KP;
		while (true)
		{
			BattleActorBase battleActorBase = _0024tGA(p, list);
			if (num <= 0 || battleActorBase == null)
			{
				break;
			}
			num--;
			list.Add(battleActorBase);
			p = battleActorBase;
		}
		_0024mP.Clear();
		_0024mP.AddRange(list);
	}

	private BattleActorBase _0024tGA(BattleActorBase p1, List<BattleActorBase> p2)
	{
		if (_0024pP && p2.Count == 0 && _0024mP.Count > 0)
		{
			return _0024mP.get_Item(0);
		}
		int num = 2;
		if (_0024PP > 0 && p2.Count == 0)
		{
			num = _0024PP;
		}
		for (int i = 1; i <= num; i++)
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			foreach (BattleActorChar item in _0024nP._0024ERC()._0024QVC())
			{
				if (!item._0024gJC() && !item._0024iGC() && ActorSkillHelper._0024GFA(item._0024oGC(), _0024NP, _0024KP, _0024nP, 0, out var _, _0024LP) && !p2.Contains(item) && p1._0024oGC()._0024Cf(item._0024oGC()) == i)
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				ShuffleTools._0024Wf(((IBattleActorCompOwner)_0024KP)._0024OtC(), list, out var p4);
				return p4.get_Item(0);
			}
		}
		return null;
	}

	private int _0024TGA(List<BattleActorBase> p1)
	{
		int num = 0;
		foreach (BattleActorBase item in p1)
		{
			if (!item._0024iGC())
			{
				num++;
			}
		}
		return num;
	}

	private int _0024uGA(List<BattleGrid> p1)
	{
		int num = 0;
		foreach (BattleGrid item in p1)
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item._0024JH();
				if (battleActorChar != null && !battleActorChar._0024iGC())
				{
					num++;
				}
			}
		}
		return num;
	}

	private BattleActorBase _0024UGA(List<BattleActorBase> p1)
	{
		foreach (BattleActorBase item in p1)
		{
			if (!item._0024iGC())
			{
				return item;
			}
		}
		return null;
	}

	private BattleActorBase _0024vGA(List<BattleGrid> p1)
	{
		foreach (BattleGrid item in p1)
		{
			if (item != null)
			{
				BattleActorChar battleActorChar = item._0024JH();
				if (battleActorChar != null && !battleActorChar._0024iGC())
				{
					return battleActorChar;
				}
			}
		}
		return null;
	}

	private void _0024VGA(BattleActorBase p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		ActionProcessCastSkill actionProcessCastSkill = ProcessFactory._0024vab<ActionProcessCastSkill>(ProcessType.ProcessType_CastSkill);
		actionProcessCastSkill.m_owner = p1;
		actionProcessCastSkill.m_skillId = _0024SUC();
		if (p3 != null)
		{
			actionProcessCastSkill.m_centerGridForSeveralAoeSkill = p3._0024DH();
		}
		actionProcessCastSkill._0024Qab(p2._0024wgC());
		_0024nP._0024CvC(actionProcessCastSkill);
	}

	private void _0024wGA(AttackInfo p1, BattleActorBase p2)
	{
		if (!_0024kP)
		{
			_0024LP._0024bUC(_0024KP, p2, out var p3, out var p4);
			p1._0024PYA(p2, p3, p4);
			_0024KP._0024ghC()._0024LYA(p3);
		}
	}

	private void _0024WGA(AttackInfo p1)
	{
		List<BattleActorBase> list = _0024mP.ToList();
		list.Remove(_0024KP);
		if (list.Count <= 0)
		{
			return;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		bool flag = false;
		if (_0024IP)
		{
			foreach (BattleActorBase item in list)
			{
				BattleGrid battleGrid = item._0024oGC();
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
			_0024XGA(p1, list2);
		}
		else
		{
			_0024xGA(p1, list);
		}
	}

	private void _0024xGA(AttackInfo p1, List<BattleActorBase> p2)
	{
		BattleActorBase item = p2.get_Item(0);
		p2.RemoveAt(0);
		ShuffleTools._0024wf(((IBattleActorCompOwner)_0024KP)._0024OtC(), p2, out var p3);
		List<BattleActorBase> list = new List<BattleActorBase>();
		list.Add(item);
		list.AddRange(p3);
		int num = _0024A + 1;
		bool flag = _0024mP.Contains(_0024KP);
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		int num2 = 0;
		int num3 = _0024A + 1;
		BattleActorBase p4 = _0024KP;
		int num4 = ((!_0024jP) ? 1 : 2);
		while (num2 <= num3)
		{
			num2++;
			if (num <= 0 || _0024TGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item2 in list)
			{
				if (num > 0 && _0024TGA(list) >= num4 && !item2._0024iGC())
				{
					num--;
					_0024KP._0024hAb();
					_0024VGA(p4, item2);
					p4 = item2;
					_0024wGA(p1, item2);
					_0024zGA(item2);
					_0024KP._0024hAb();
				}
			}
			if (!_0024jP || num <= 0 || _0024TGA(list) != 1)
			{
				continue;
			}
			BattleActorBase battleActorBase = _0024UGA(list);
			if (battleActorBase != null)
			{
				if (flag)
				{
					list2.Add(battleActorBase);
					list2.Add(_0024KP);
					break;
				}
				_0024KP._0024hAb();
				_0024VGA(p4, battleActorBase);
				p4 = battleActorBase;
				_0024wGA(p1, battleActorBase);
				_0024zGA(battleActorBase);
				_0024KP._0024hAb();
			}
			break;
		}
		num2 = 0;
		while (num2 <= num3)
		{
			num2++;
			if (!list2.Any() || num <= 0 || _0024TGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item3 in list2)
			{
				if (num > 0 && _0024TGA(list) >= 0 && !item3._0024iGC())
				{
					num--;
					_0024KP._0024hAb();
					_0024VGA(p4, item3);
					p4 = item3;
					_0024wGA(p1, item3);
					_0024zGA(item3);
					_0024KP._0024hAb();
				}
			}
		}
		num2 = 0;
	}

	private void _0024XGA(AttackInfo p1, List<BattleGrid> p2)
	{
		BattleGrid item = p2.get_Item(0);
		p2.RemoveAt(0);
		ShuffleTools._0024wf(((IBattleActorCompOwner)_0024KP)._0024OtC(), p2, out var p3);
		List<BattleGrid> list = new List<BattleGrid>();
		list.Add(item);
		list.AddRange(p3);
		int num = _0024A + 1;
		bool flag = _0024mP.Contains(_0024KP);
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		int num2 = 0;
		int num3 = _0024A + 1;
		BattleActorBase p4 = _0024KP;
		while (num2 <= num3)
		{
			num2++;
			if (num <= 0 || _0024uGA(list) <= 0)
			{
				break;
			}
			foreach (BattleGrid item2 in list)
			{
				BattleActorChar battleActorChar = item2._0024JH();
				if (battleActorChar != null && num > 0 && _0024uGA(list) >= 2 && !battleActorChar._0024iGC())
				{
					num--;
					_0024KP._0024hAb();
					_0024VGA(p4, battleActorChar, item2);
					p4 = battleActorChar;
					_0024wGA(p1, battleActorChar);
					_0024zGA(battleActorChar);
					_0024KP._0024hAb();
				}
			}
			if (!_0024jP || num <= 0 || _0024uGA(list) != 1)
			{
				continue;
			}
			BattleActorBase battleActorBase = _0024vGA(list);
			if (battleActorBase != null)
			{
				if (flag)
				{
					list2.Add(battleActorBase);
					list2.Add(_0024KP);
					break;
				}
				_0024KP._0024hAb();
				_0024VGA(p4, battleActorBase);
				p4 = battleActorBase;
				_0024wGA(p1, battleActorBase);
				_0024zGA(battleActorBase);
				_0024KP._0024hAb();
			}
			break;
		}
		num2 = 0;
		while (num2 <= num3)
		{
			num2++;
			if (!list2.Any() || num <= 0 || _0024uGA(list) <= 0)
			{
				break;
			}
			foreach (BattleActorBase item3 in list2)
			{
				if (num > 0 && _0024uGA(list) >= 0 && !item3._0024iGC())
				{
					num--;
					_0024KP._0024hAb();
					_0024VGA(p4, item3);
					p4 = item3;
					_0024wGA(p1, item3);
					_0024zGA(item3);
					_0024KP._0024hAb();
				}
			}
		}
		num2 = 0;
	}

	private void _0024yGA(AttackInfo p1)
	{
		List<BattleActorBase> list = _0024mP.ToList();
		if (list.Count <= 0)
		{
			return;
		}
		BattleActorBase p2 = _0024KP;
		BattleActorBase battleActorBase = list.get_Item(0);
		_0024VGA(p2, battleActorBase);
		p2 = battleActorBase;
		_0024wGA(p1, battleActorBase);
		_0024zGA(battleActorBase);
		_0024KP._0024hAb();
		int num = _0024A;
		int num2 = 0;
		int num3 = _0024A;
		IBattleActorEnv battleActorEnv = _0024nP._0024ERC();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		List<BattleActorBase> list3 = new List<BattleActorBase>();
		list3.Add(p2);
		while (!_0024KP._0024iGC() && num2 <= num3)
		{
			num2++;
			int num4 = _0024TGA(list);
			if (num <= 0 || num4 <= 0)
			{
				break;
			}
			list.Sort((BattleActorBase battleActorBase4, BattleActorBase battleActorBase5) =>
			{
				int num7 = battleActorBase4.GetHpPercent() - battleActorBase5.GetHpPercent();
				if (num7 != 0)
				{
					return num7;
				}
				int num8 = battleActorBase4.GetCurrHp() - battleActorBase5.GetCurrHp();
				return (num8 != 0) ? num8 : (battleActorBase4._0024wgC() - battleActorBase5._0024wgC());
			});
			battleActorBase = null;
			if (list.get_Item(0).GetHpPercent() == 10000)
			{
				if (num4 == 1)
				{
					battleActorBase = list.get_Item(0);
				}
				else
				{
					if (list3.Count == list.Count)
					{
						list3.Clear();
						list3.Add(p2);
					}
					list2.Clear();
					foreach (BattleActorBase item in list)
					{
						if (!list3.Contains(item))
						{
							list2.Add(item);
						}
					}
					int index = battleActorEnv._0024Rgd(list2.Count);
					battleActorBase = list2.get_Item(index);
					list3.Add(battleActorBase);
				}
			}
			else
			{
				for (int num5 = 0; num5 < list.Count; num5++)
				{
					BattleActorBase battleActorBase2 = list.get_Item(num5);
					if (battleActorBase2 == p2 || battleActorBase2._0024iGC())
					{
						continue;
					}
					battleActorBase = battleActorBase2;
					if (battleActorBase.GetHpPercent() != 10000)
					{
						break;
					}
					list2.Clear();
					for (int num6 = num5; num6 < list.Count; num6++)
					{
						BattleActorBase battleActorBase3 = list.get_Item(num6);
						if (battleActorBase3 != p2 && !battleActorBase3._0024iGC())
						{
							list2.Add(battleActorBase3);
						}
					}
					int index2 = battleActorEnv._0024Rgd(list2.Count);
					battleActorBase = list2.get_Item(index2);
					break;
				}
			}
			if (battleActorBase != null)
			{
				if (!battleActorBase._0024iGC())
				{
					num--;
					_0024KP._0024hAb();
					_0024VGA(p2, battleActorBase);
					p2 = battleActorBase;
					_0024wGA(p1, battleActorBase);
					_0024zGA(battleActorBase);
					_0024KP._0024hAb();
				}
				continue;
			}
			break;
		}
	}

	private void _0024YGA(AttackInfo p1)
	{
		BattleActorBase p2 = _0024KP;
		foreach (BattleActorBase item in _0024mP)
		{
			if (!item._0024iGC())
			{
				_0024KP._0024hAb();
				_0024VGA(p2, item);
				p2 = item;
				_0024wGA(p1, item);
				_0024zGA(item);
				_0024KP._0024hAb();
			}
		}
	}

	private void _0024zGA(BattleActorBase p1)
	{
		if (_0024d != 0)
		{
			_0024lP._0024AHC(_0024d, 1, -1, BufSrcType.SkillAttach, _0024lP, _0024LP, null, null);
		}
		if (p1 == _0024lP && !_0024MP)
		{
			return;
		}
		int num = ((IBattleActorCompOwner)_0024KP)._0024OtC()._0024Rgd(10000);
		if (p1._0024zhC(_0024a, 1, p3: false))
		{
			if (_0024b != 0 && num < _0024B)
			{
				p1._0024AHC(_0024b, 1, -1, BufSrcType.SkillAttach, _0024lP, _0024LP, null, null, p9: false, null, p11: true, _0024JP);
			}
		}
		else if (_0024c != 0 && num < _0024C)
		{
			p1._0024AHC(_0024c, 1, -1, BufSrcType.SkillAttach, _0024lP, _0024LP, null, null, p9: false, null, p11: true, _0024JP);
		}
		if (_0024E != 0)
		{
			p1._0024AHC(_0024E, 1, -1, BufSrcType.SkillAttach, _0024lP, _0024LP, null, null, p9: false, null, p11: true, _0024JP);
		}
	}
}
