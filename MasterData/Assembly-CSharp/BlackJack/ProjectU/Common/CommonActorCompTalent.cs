using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompTalent : CommonActorCompBase, ICommonActorCompTalent, ICommonActorComp, ICommonActorTalent, IPropertiesProvider
{
	private CharacterCompPassiveSkillPropertiesProvider _0024mk;

	private int _0024Mk;

	public CommonActorCompTalent(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024mk = new CharacterCompPassiveSkillPropertiesProvider(m_owner);
		_0024Mk = _0024JOC();
		_0024mk._0024xy(new int[1] { _0024Mk });
		m_owner._0024SGd()._0024xMC(() =>
		{
			_0024kOC();
		});
		m_owner._0024SGd()._0024yMC(() =>
		{
			_0024kOC();
		});
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024hfC()._0024VoC(this);
		return true;
	}

	protected void _0024iV()
	{
		_0024kOC();
	}

	public void _0024kOC()
	{
		int num = _0024JOC();
		if (_0024Mk != num)
		{
			_0024Mk = num;
			_0024mk._0024Yy();
			_0024mk._0024Xy(_0024Mk);
		}
	}

	public int _0024JOC()
	{
		return m_owner._0024SGd()._0024vMC();
	}

	public bool _0024enC(int _1)
	{
		return _0024mk._0024enC(_1);
	}

	public bool _0024EnC(PropertiesId _1)
	{
		return _0024mk._0024EnC(_1);
	}

	public int _0024fnC()
	{
		return _0024mk._0024fnC();
	}

	public bool _0024FnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024FnC(_1, out _1);
	}

	public bool _0024gnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024gnC(_1, out _1);
	}

	public bool _0024GnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024GnC(_1, out _1);
	}

	public bool _0024hnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024hnC(_1, out _1);
	}

	public bool _0024HnC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024HnC(_1, out _1);
	}

	public void _0024inC(Action<int> _1)
	{
		_0024mk._0024inC(_1);
	}

	public void _0024InC(Action<int> _1)
	{
		_0024mk._0024InC(_1);
	}

	public override void _0024LnC()
	{
		base._0024LnC();
		_0024mk._0024LnC();
	}
}
