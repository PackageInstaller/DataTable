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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024lk = m_owner._0024Rcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024lk._0024ekC((int num) =>
		{
			_0024Lk._0024zy(num);
		});
		_0024lk._0024EkC((int num) =>
		{
			_0024Lk._0024Zy(num);
		});
		_0024Lk = new CharacterCompPassiveSkillPropertiesProvider(m_owner);
		IEnumerable<int> enumerable = _0024lk._0024sCC();
		_0024Lk._0024Yy(enumerable);
		m_owner._0024Ocd()._0024zJC(this);
		m_owner._0024lAC()._0024zJC(this);
		return true;
	}

	public void _0024MkC(int _1, int _1)
	{
		_0024Lk._0024Zy(_1);
		_0024Lk._0024zy(_1);
	}

	private void _0024GV(int _1)
	{
		_0024Lk._0024zy(_1);
	}

	private void _0024hV(int _1)
	{
		_0024Lk._0024Zy(_1);
	}

	public bool _0024HIC(int _1)
	{
		return _0024Lk._0024HIC(_1);
	}

	public bool _0024iIC(PropertiesId _1)
	{
		return _0024Lk._0024iIC(_1);
	}

	public int _0024IIC()
	{
		return _0024Lk._0024IIC();
	}

	public bool _0024jIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024jIC(_1, out _1);
	}

	public bool _0024JIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024JIC(_1, out _1);
	}

	public bool _0024kIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024kIC(_1, out _1);
	}

	public bool _0024KIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024KIC(_1, out _1);
	}

	public bool _0024lIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024Lk._0024lIC(_1, out _1);
	}

	public void _0024LIC(Action<int> _1)
	{
		_0024Lk._0024LIC(_1);
	}

	public void _0024mIC(Action<int> _1)
	{
		_0024Lk._0024mIC(_1);
	}

	public BufSrcType _0024HV()
	{
		return BufSrcType.PassiveSkill;
	}

	public IEnumerable<int> _0024iV()
	{
		List<int> list = new List<int>();
		foreach (int item in _0024lk._0024sCC())
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.BufIds.Count > 0)
			{
				list.AddRange(configDataPassiveSkillInfo.BufIds);
			}
		}
		return list;
	}

	public override void _0024pIC()
	{
		base._0024pIC();
		_0024Lk._0024pIC();
	}
}
