using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByOtherCharacterProperties : ActorBufPropertiesModifyCombatSingle
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected Fix64 m_cachedValue;

	public ActorBufPropertiesModifyCombatByOtherCharacterProperties(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufPropertiesModifyCombatByOtherCharacterProperties actorBufPropertiesModifyCombatByOtherCharacterProperties)
		{
			m_cachedValue = actorBufPropertiesModifyCombatByOtherCharacterProperties.m_cachedValue;
		}
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024kQ(), _0024KQ(), _0024lQ());
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
		m_cachedValue = Fix64.Zero;
		foreach (BattleActorBase item in _0024hlC())
		{
			m_cachedValue += _0024hQ(item) * (Fix64)_0024HQ() / new Fix64(10000);
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override bool _0024GLC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024EQ(p1, out p2))
		{
			return false;
		}
		p2 = _0024fQ(p2);
		return true;
	}

	internal bool _0024EQ(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.Zero;
		if (!_0024mLC())
		{
			return false;
		}
		if (!_0024WlC())
		{
			return false;
		}
		if (p1 == _0024bMC())
		{
			p2 = m_cachedValue * _0024gLC(m_level - 1);
			return true;
		}
		return false;
	}

	internal Fix64 _0024fQ(Fix64 p1)
	{
		int num = _0024iQ();
		if (num > 0)
		{
			PropertiesId p2 = _0024jQ();
			Fix64 fix = _0024LQ(m_owner, p2) * ((Fix64)num / new Fix64(10000));
			if (p1 > fix)
			{
				p1 = fix;
			}
		}
		return p1;
	}

	internal bool _0024FQ()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) == 1;
		}
		return false;
	}

	protected override PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(4);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombatByOtherCharacterProperties bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return propertiesId;
	}

	protected PropertiesId _0024gQ()
	{
		int p = m_confInfo.FuncParams.get_Item(3);
		return _0024GQ(p);
	}

	protected PropertiesId _0024GQ(int p1)
	{
		return p1 switch
		{
			1 => PropertiesId.PropertiesId_PhysicDefend_F, 
			2 => PropertiesId.PropertiesId_MagicDefend_F, 
			3 => PropertiesId.PropertiesId_Attack_F, 
			4 => PropertiesId.PropertiesId_Spirit_F, 
			5 => PropertiesId.PropertiesId_CriticalRate_F, 
			_ => PropertiesId.PropertiesId_Level, 
		};
	}

	protected Fix64 _0024hQ(BattleActorBase p1)
	{
		Fix64 zero = Fix64.Zero;
		if (p1 == null)
		{
			return zero;
		}
		PropertiesId p2 = _0024gQ();
		zero = _0024LQ(p1, p2);
		DebugUtility._0024VDb("GerSrcPropertiesValue, src:{0}, result:{1}", p1._0024wgC(), zero);
		return zero;
	}

	protected int _0024HQ()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024iQ()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected bool _0024IQ()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected PropertiesId _0024jQ()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			int p = m_confInfo.FuncParams.get_Item(8);
			return _0024GQ(p);
		}
		return _0024gQ();
	}

	protected bool _0024JQ()
	{
		return false;
	}

	private int _0024kQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024KQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024lQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected Fix64 _0024LQ(BattleActorBase p1, PropertiesId p2)
	{
		if ((p1 == m_owner) ? _0024JQ() : _0024IQ())
		{
			return p1._0024LGC(p2);
		}
		return p1._0024yi(p2);
	}
}
