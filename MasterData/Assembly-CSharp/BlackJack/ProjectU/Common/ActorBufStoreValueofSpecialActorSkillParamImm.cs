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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024NS(), 0);
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024oS();
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024LFC()
	{
		_0024QS();
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected int _0024NS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected void _0024oS()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected int _0024OS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024pS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024PS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public int _0024qS()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private void _0024QS()
	{
		List<int> list = new List<int>();
		foreach (BattleActorBase item in _0024nFC())
		{
			foreach (ActorSkillBase item2 in item._0024JCC())
			{
				if (!item2._0024sCA().ContainsForSkillGroup((SkillGroup)_0024OS()))
				{
					continue;
				}
				int num = _0024pS();
				if (num == 0)
				{
					if (item2._0024BoC() <= 0)
					{
						continue;
					}
				}
				else if (num == 1)
				{
					if (!item2._0024ZNC())
					{
						continue;
					}
				}
				else if (num != 2 || item2._0024BoC() > 0)
				{
					continue;
				}
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item2._0024AoC());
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
				if (item2._0024veA(PropertiesId.PropertiesId_SkillDamagePropAddParam1, out var ))
				{
					list.Add((int)(long));
				}
				if (item2._0024veA(PropertiesId.PropertiesId_SkillDamagePropAddParam2, out ))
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
			switch (_0024PS())
			{
			case 0:
			{
				int index = ((IBattleActorCompOwner)m_owner)._0024tNC()._0024NAd(count);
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
		m_owner._0024jcC(_0024qS(), 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		DebugUtility._0024Odb("StoreSkillParam:{0}", m_storedValue);
	}

	public int _0024rS()
	{
		return m_storedValue;
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufStoreValueofSpecialActorSkillParamImm actorBufStoreValueofSpecialActorSkillParamImm)
		{
			m_storedValue = actorBufStoreValueofSpecialActorSkillParamImm.m_storedValue;
		}
	}
}
