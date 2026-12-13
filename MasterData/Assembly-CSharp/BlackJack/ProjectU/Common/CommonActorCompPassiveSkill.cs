using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompPassiveSkill : CommonActorCompBase, ICommonActorCompPassiveSkill, ICommonActorComp, ICommonActorPassiveSkill, IPropertiesProvider
{
	private ICommonActorCompSkill _0024lk;

	private CharacterCompPassiveSkillPropertiesProvider _0024Lk;

	public CommonActorCompPassiveSkill(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024lk = m_owner._0024TGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024lk._0024AOC((int num) =>
		{
			_0024Lk._0024Xy(num);
		});
		_0024lk._0024bOC((int num) =>
		{
			_0024Lk._0024yy(num);
		});
		_0024Lk = new CharacterCompPassiveSkillPropertiesProvider(m_owner);
		IEnumerable<int> enumerable = _0024lk._0024NhC();
		_0024Lk._0024xy(enumerable);
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024hfC()._0024VoC(this);
		return true;
	}

	public void _0024jOC(int _1, int _1)
	{
		_0024Lk._0024yy(_1);
		_0024Lk._0024Xy(_1);
	}

	private void _0024gV(int _1)
	{
		_0024Lk._0024Xy(_1);
	}

	private void _0024GV(int _1)
	{
		_0024Lk._0024yy(_1);
	}

	public bool _0024enC(int _1)
	{
		return _0024Lk._0024enC(_1);
	}

	public bool _0024EnC(PropertiesId _1)
	{
		return _0024Lk._0024EnC(_1);
	}

	public int _0024fnC()
	{
		return _0024Lk._0024fnC();
	}

	public bool _0024FnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024FnC(_1, out _1);
	}

	public bool _0024gnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024gnC(_1, out _1);
	}

	public bool _0024GnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024GnC(_1, out _1);
	}

	public bool _0024hnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024hnC(_1, out _1);
	}

	public bool _0024HnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024HnC(_1, out _1);
	}

	public void _0024inC(Action<int> _1)
	{
		_0024Lk._0024inC(_1);
	}

	public void _0024InC(Action<int> _1)
	{
		_0024Lk._0024InC(_1);
	}

	public BufSrcType _0024hV()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024HV()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024lk._0024NhC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataPassiveSkillInfo.BufIds);
			}
		}
		return list;
	}

	public override void _0024LnC()
	{
		base._0024LnC();
		_0024Lk._0024LnC();
	}
}
