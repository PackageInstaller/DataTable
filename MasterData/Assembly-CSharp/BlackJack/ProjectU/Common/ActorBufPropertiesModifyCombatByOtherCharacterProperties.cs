using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByOtherCharacterProperties : ActorBufPropertiesModifyCombatSingle
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected Fix64 m_cachedValue;

	public ActorBufPropertiesModifyCombatByOtherCharacterProperties(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024jQ(), _0024JQ(), _0024kQ());
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
		m_cachedValue = Fix64.Zero;
		foreach (BattleActorBase item in _0024JkC())
		{
			m_cachedValue += _0024gQ(item) * (Fix64)_0024GQ() / new Fix64(10000);
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected override bool _0024jKC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024DQ(_1, out _1))
		{
			return false;
		}
		_1 = _0024eQ(_1);
		return true;
	}

	internal bool _0024DQ(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (!_0024OKC())
		{
			return false;
		}
		if (!_0024zkC())
		{
			return false;
		}
		if (_1 == _0024DLC())
		{
			_1 = m_cachedValue;
			return true;
		}
		return false;
	}

	internal Fix64 _0024eQ(Fix64 _1)
	{
		int num = _0024hQ();
		if (num > 0)
		{
			PropertiesId propertiesId = _0024iQ();
			Fix64 fix = _0024KQ(m_owner, propertiesId) * ((Fix64)num / new Fix64(10000));
			if (_1 > fix)
			{
				_1 = fix;
			}
		}
		return _1;
	}

	internal bool _0024EQ()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) == 1;
		}
		return false;
	}

	protected override PropertiesId _0024DLC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(4);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024rdb("ActorBufPropertiesModifyCombatByOtherCharacterProperties bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return propertiesId;
	}

	protected PropertiesId _0024fQ()
	{
		int num = m_confInfo.FuncParams.get_Item(3);
		return _0024FQ(num);
	}

	protected PropertiesId _0024FQ(int _1)
	{
		return _1 switch
		{
			1 => PropertiesId.PropertiesId_PhysicDefend_F, 
			2 => PropertiesId.PropertiesId_MagicDefend_F, 
			3 => PropertiesId.PropertiesId_Attack_F, 
			4 => PropertiesId.PropertiesId_Spirit_F, 
			5 => PropertiesId.PropertiesId_CriticalRate_F, 
			_ => PropertiesId.PropertiesId_Level, 
		};
	}

	protected Fix64 _0024gQ(BattleActorBase _1)
	{
		Fix64 zero = Fix64.Zero;
		if (_1 == null)
		{
			return zero;
		}
		PropertiesId propertiesId = _0024fQ();
		zero = _0024KQ(_1, propertiesId);
		DebugUtility._0024qdb("GerSrcPropertiesValue, src:{0}, result:{1}", _1._0024AFC(), zero);
		return zero;
	}

	protected int _0024GQ()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024hQ()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected bool _0024HQ()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected PropertiesId _0024iQ()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			int num = m_confInfo.FuncParams.get_Item(8);
			return _0024FQ(num);
		}
		return _0024fQ();
	}

	protected bool _0024IQ()
	{
		return false;
	}

	private int _0024jQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024JQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024kQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected Fix64 _0024KQ(BattleActorBase _1, PropertiesId _1)
	{
		if ((_1 == m_owner) ? _0024IQ() : _0024HQ())
		{
			return _1._0024qFC(_1);
		}
		return _1._0024yi(_1);
	}
}
