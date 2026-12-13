using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReplaceBuf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected bool ReplaceCanDuplicate => m_confInfo.FuncParams.get_Item(6) != 0;

	protected int BuffIdToMe
	{
		get
		{
			if (m_confInfo.FuncParams.Count <= 7)
			{
				return 0;
			}
			return m_confInfo.FuncParams.get_Item(7);
		}
	}

	protected ActorBufReplaceBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		if (_0024Or() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024pr(), _0024Pr());
		}
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024Nr();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024qr());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024qr()}");
			return;
		}
		ConfigDataBufRandomGroupInfo bufRandomGroup = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(_0024rr());
		if (bufRandomGroup == null)
		{
			DebugUtility._0024rdb($"UnValid BuffRandomSet:ID:{m_confInfo.ID} Cat:{_0024rr()}");
		}
		int num = _0024Qr();
		if (_0024tr())
		{
			num *= _0024xK();
		}
		foreach (BattleActorBase item in _0024JkC())
		{
			m_owner._0024Cab();
			int num2 = ActorBufTriggerHelper._0024zu(item, configDataBufCategorySetInfo.Categories, num, _1: false, null, _1: true);
			if (num2 > 0 && bufRandomGroup != null)
			{
				if (ReplaceCanDuplicate)
				{
					for (int i = 0; i < num2; i++)
					{
						int num3 = SelectByWeight._0024uf((int num6) => (bufRandomGroup.BufRandomItemList.Count > num6) ? bufRandomGroup.BufRandomItemList.get_Item(num6).Value : (-1), (int num6) => ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(num6));
						if (num3 < 0)
						{
							break;
						}
						item._0024EGC(bufRandomGroup.BufRandomItemList.get_Item(num3).Id, 1, -1, BufSrcType.BuffApply, _0024Rr(), null, null, null);
					}
				}
				else
				{
					List<int> list = new List<int>();
					SelectByWeight._0024Uf((int num6) => (bufRandomGroup.BufRandomItemList.Count > num6) ? bufRandomGroup.BufRandomItemList.get_Item(num6).Value : (-1), num2, (int num6) => ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(num6), list);
					for (int num4 = 0; num4 < list.Count; num4++)
					{
						item._0024EGC(bufRandomGroup.BufRandomItemList.get_Item(list.get_Item(num4)).Id, 1, -1, BufSrcType.BuffApply, _0024Rr(), null, null, null);
						m_owner._0024Cab();
					}
				}
				_0024or(item, num2);
			}
			if (num2 > 0 && BuffIdToMe > 0)
			{
				for (int num5 = 0; num5 < num2; num5++)
				{
					m_owner._0024EGC(BuffIdToMe, 1, -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
			}
			m_owner._0024Cab();
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected void _0024Nr()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected void _0024or(BattleActorBase _1, int _1)
	{
		int num = _0024Qr();
		if (_1 >= num && _0024sr() != 0)
		{
			_1._0024EGC(_0024sr(), _0024Sr(), -1, BufSrcType.BuffApply, _0024al(), null, null, null);
		}
	}

	protected int _0024Or()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024pr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Pr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024qr()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024Qr()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024rr()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected BattleActorChar _0024Rr()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) != 0)
		{
			return _0024bl();
		}
		return m_owner;
	}

	protected int _0024sr()
	{
		if (m_confInfo.FuncParams.Count <= 9)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected int _0024Sr()
	{
		if (m_confInfo.FuncParams.Count <= 10)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected bool _0024tr()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11) > 0;
		}
		return false;
	}
}
