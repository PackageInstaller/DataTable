using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompTalent : CommonActorCompBase, ICommonActorCompTalent, ICommonActorComp, ICommonActorTalent, IPropertiesProvider
{
	private CharacterCompPassiveSkillPropertiesProvider _0024Mk;

	private int _0024nk;

	public CommonActorCompTalent(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Mk = new CharacterCompPassiveSkillPropertiesProvider(m_owner);
		_0024nk = _0024iPC();
		_0024Mk._0024AY(new int[1] { _0024nk });
		m_owner._0024UHd()._0024VNC(() =>
		{
			_0024IPC();
		});
		m_owner._0024UHd()._0024WNC(() =>
		{
			_0024IPC();
		});
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024CgC()._0024upC(this);
		return true;
	}

	protected void _0024JV()
	{
		_0024IPC();
	}

	public void _0024IPC()
	{
		int num = _0024iPC();
		if (_0024nk != num)
		{
			_0024nk = num;
			_0024Mk._0024cY();
			_0024Mk._0024bY(_0024nk);
		}
	}

	public int _0024iPC()
	{
		return m_owner._0024UHd()._0024TNC();
	}

	public bool _0024CoC(int p1)
	{
		return _0024Mk._0024CoC(p1);
	}

	public bool _0024doC(PropertiesId p1)
	{
		return _0024Mk._0024doC(p1);
	}

	public int _0024DoC()
	{
		return _0024Mk._0024DoC();
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024Mk._0024eoC(p1, out p2);
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024Mk._0024EoC(p1, out p2);
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		return _0024Mk._0024foC(p1, out p2);
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024Mk._0024FoC(p1, out p2);
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		return _0024Mk._0024goC(p1, out p2);
	}

	public void _0024GoC(Action<int> p1)
	{
		_0024Mk._0024GoC(p1);
	}

	public void _0024hoC(Action<int> p1)
	{
		_0024Mk._0024hoC(p1);
	}

	public override void _0024koC()
	{
		base._0024koC();
		_0024Mk._0024koC();
	}
}
