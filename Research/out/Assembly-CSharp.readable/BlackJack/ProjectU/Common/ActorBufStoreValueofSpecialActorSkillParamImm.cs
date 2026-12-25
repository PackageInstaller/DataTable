using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufStoreValueofSpecialActorSkillParamImm : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected int m_storedValue;

	public ActorBufStoreValueofSpecialActorSkillParamImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024oS(), 0);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024OS();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override void _0024FlC()
	{
		_0024rS();
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected int _0024oS()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected void _0024OS()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected int _0024pS()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024PS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024qS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	public int _0024QS()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private void _0024rS()
	{
		List<int> list = new List<int>();
		foreach (BattleActorBase item in _0024hlC())
		{
			foreach (ActorSkillBase item2 in item._0024biC())
			{
				if (!item2._0024UCA().ContainsForSkillGroup((SkillGroup)_0024pS()))
				{
					continue;
				}
				int num = _0024PS();
				if (num == 0)
				{
					if (item2._0024xtC() <= 0)
					{
						continue;
					}
				}
				else if (num == 1)
				{
					if (!item2._0024vtC())
					{
						continue;
					}
				}
				else if (num != 2 || item2._0024xtC() > 0)
				{
					continue;
				}
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item2._0024wtC());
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
				if (item2._0024XeA(PropertiesId.PropertiesId_SkillDamagePropAddParam1, out var p))
				{
					list.Add((int)(long)p);
				}
				if (item2._0024XeA(PropertiesId.PropertiesId_SkillDamagePropAddParam2, out p))
				{
					list.Add((int)(long)p);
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
			switch (_0024qS())
			{
			case 0:
			{
				int index = ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(count);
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
		m_owner._0024AHC(_0024QS(), 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		DebugUtility._0024VDb("StoreSkillParam:{0}", m_storedValue);
	}

	public int _0024RS()
	{
		return m_storedValue;
	}

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufStoreValueofSpecialActorSkillParamImm actorBufStoreValueofSpecialActorSkillParamImm)
		{
			m_storedValue = actorBufStoreValueofSpecialActorSkillParamImm.m_storedValue;
		}
	}
}
