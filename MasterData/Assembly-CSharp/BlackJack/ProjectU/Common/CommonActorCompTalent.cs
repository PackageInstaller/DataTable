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

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024mk = new CharacterCompPassiveSkillPropertiesProvider(m_owner);
		_0024Mk = _0024nkC();
		_0024mk._0024Yy(new int[1] { _0024Mk });
		m_owner._0024Qcd()._0024AIC(() =>
		{
			_0024NkC();
		});
		m_owner._0024Qcd()._0024BIC(() =>
		{
			_0024NkC();
		});
		m_owner._0024Ocd()._0024zJC(this);
		m_owner._0024lAC()._0024zJC(this);
		return true;
	}

	protected void _0024IV()
	{
		_0024NkC();
	}

	public void _0024NkC()
	{
		int num = _0024nkC();
		if (_0024Mk != num)
		{
			_0024Mk = num;
			_0024mk._0024aY();
			_0024mk._0024zy(_0024Mk);
		}
	}

	public int _0024nkC()
	{
		return m_owner._0024Qcd()._0024YiC();
	}

	public bool _0024HIC(int _1)
	{
		return _0024mk._0024HIC(_1);
	}

	public bool _0024iIC(PropertiesId _1)
	{
		return _0024mk._0024iIC(_1);
	}

	public int _0024IIC()
	{
		return _0024mk._0024IIC();
	}

	public bool _0024jIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024jIC(_1, out _1);
	}

	public bool _0024JIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024JIC(_1, out _1);
	}

	public bool _0024kIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024kIC(_1, out _1);
	}

	public bool _0024KIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024KIC(_1, out _1);
	}

	public bool _0024lIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024mk._0024lIC(_1, out _1);
	}

	public void _0024LIC(Action<int> _1)
	{
		_0024mk._0024LIC(_1);
	}

	public void _0024mIC(Action<int> _1)
	{
		_0024mk._0024mIC(_1);
	}

	public override void _0024pIC()
	{
		base._0024pIC();
		_0024mk._0024pIC();
	}
}
