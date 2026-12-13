using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueofSpecialActorSkillParamImm : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected int m_storedValue;

	public ActorBufStoreValueofSpecialActorSkillParamImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024nS(), 0);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024NS();
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected override void _0024ikC()
	{
		_0024qS();
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	protected int _0024nS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected void _0024NS()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected int _0024oS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024OS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024pS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public int _0024PS()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private void _0024qS()
	{
		List<int> list = new List<int>();
		foreach (BattleActorBase item in _0024JkC())
		{
			foreach (ActorSkillBase item2 in item._0024fhC())
			{
				if (!item2._0024PCA().ContainsForSkillGroup((SkillGroup)_0024oS()))
				{
					continue;
				}
				int num = _0024OS();
				if (num == 0)
				{
					if (item2._0024YsC() <= 0)
					{
						continue;
					}
				}
				else if (num == 1)
				{
					if (!item2._0024WsC())
					{
						continue;
					}
				}
				else if (num != 2 || item2._0024YsC() > 0)
				{
					continue;
				}
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item2._0024XsC());
				if (configDataSkillInfo == null)
				{
					continue;
				}
				foreach (CommonPropertyInfo properties in configDataSkillInfo.PropertiesList)
				{
					if (properties.Id == PropertiesId.PropertiesId_SkillDamagePropAddParam1 || properties.Id == PropertiesId.PropertiesId_SkillDamagePropAddParam2)
					{
						list.Add(properties.Value);
					}
				}
				if (item2._0024teA(PropertiesId.PropertiesId_SkillDamagePropAddParam1, out var ))
				{
					list.Add((int)(long));
				}
				if (item2._0024teA(PropertiesId.PropertiesId_SkillDamagePropAddParam2, out ))
				{
					list.Add((int)(long));
				}
			}
		}
		int count = list.Count;
		if (count == 0)
		{
			m_storedValue = 0;
		}
		else
		{
			switch (_0024pS())
			{
			case 0:
			{
				int index = ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(count);
				m_storedValue = list.get_Item(index);
				break;
			}
			case 1:
				m_storedValue = list.Max();
				break;
			case 2:
				m_storedValue = list.Min();
				break;
			}
		}
		m_owner._0024EGC(_0024PS(), 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		DebugUtility._0024qdb("StoreSkillParam:{0}", m_storedValue);
	}

	public int _0024QS()
	{
		return m_storedValue;
	}

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufStoreValueofSpecialActorSkillParamImm actorBufStoreValueofSpecialActorSkillParamImm)
		{
			m_storedValue = actorBufStoreValueofSpecialActorSkillParamImm.m_storedValue;
		}
	}
}
