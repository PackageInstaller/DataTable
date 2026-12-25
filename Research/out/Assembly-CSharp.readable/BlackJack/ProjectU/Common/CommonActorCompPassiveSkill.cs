using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompPassiveSkill : CommonActorCompBase, ICommonActorCompPassiveSkill, ICommonActorComp, ICommonActorPassiveSkill, IPropertiesProvider
{
	private ICommonActorCompSkill _0024Lk;

	private CharacterCompPassiveSkillPropertiesProvider _0024mk;

	public CommonActorCompPassiveSkill(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024Lk = m_owner._0024VHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Lk._0024zpC((int p2) =>
		{
			_0024mk._0024bY(p2);
		});
		_0024Lk._0024ZpC((int p2) =>
		{
			_0024mk._0024BY(p2);
		});
		_0024mk = new CharacterCompPassiveSkillPropertiesProvider(m_owner);
		IEnumerable<int> p = _0024Lk._0024JiC();
		_0024mk._0024AY(p);
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024CgC()._0024upC(this);
		return true;
	}

	public void _0024HPC(int p1, int p2)
	{
		_0024mk._0024BY(p1);
		_0024mk._0024bY(p2);
	}

	private void _0024HV(int p1)
	{
		_0024mk._0024bY(p1);
	}

	private void _0024iV(int p1)
	{
		_0024mk._0024BY(p1);
	}

	public bool _0024CoC(int p1)
	{
		return _0024mk._0024CoC(p1);
	}

	public bool _0024doC(PropertiesId p1)
	{
		return _0024mk._0024doC(p1);
	}

	public int _0024DoC()
	{
		return _0024mk._0024DoC();
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024mk._0024eoC(p1, out p2);
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024mk._0024EoC(p1, out p2);
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		return _0024mk._0024foC(p1, out p2);
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024mk._0024FoC(p1, out p2);
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		return _0024mk._0024goC(p1, out p2);
	}

	public void _0024GoC(Action<int> p1)
	{
		_0024mk._0024GoC(p1);
	}

	public void _0024hoC(Action<int> p1)
	{
		_0024mk._0024hoC(p1);
	}

	public BufSrcType _0024IV()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024jV()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024Lk._0024JiC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataPassiveSkillInfo.BufIds);
			}
		}
		return list;
	}

	public override void _0024koC()
	{
		base._0024koC();
		_0024mk._0024koC();
	}
}
