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

	protected ActorBufReplaceBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		if (_0024Pr() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024qr(), _0024Qr());
		}
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024Or();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024rr());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024rr()}");
			return;
		}
		ConfigDataBufRandomGroupInfo bufRandomGroup = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(_0024sr());
		if (bufRandomGroup == null)
		{
			DebugUtility._0024WDb($"UnValid BuffRandomSet:ID:{m_confInfo.ID} Cat:{_0024sr()}");
		}
		int num = _0024Rr();
		if (_0024ur())
		{
			num *= _0024xK();
		}
		foreach (BattleActorBase item in _0024hlC())
		{
			m_owner._0024hAb();
			int num2 = ActorBufTriggerHelper._0024AU(item, configDataBufCategorySetInfo.Categories, num, p4: false, null, p6: true);
			if (num2 > 0 && bufRandomGroup != null)
			{
				if (ReplaceCanDuplicate)
				{
					for (int i = 0; i < num2; i++)
					{
						int num3 = SelectByWeight._0024uf((int p1) => (bufRandomGroup.BufRandomItemList.Count > p1) ? bufRandomGroup.BufRandomItemList.get_Item(p1).Value : (-1), (int p1) => ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(p1));
						if (num3 < 0)
						{
							break;
						}
						item._0024AHC(bufRandomGroup.BufRandomItemList.get_Item(num3).Id, 1, -1, BufSrcType.BuffApply, _0024Sr(), null, null, null);
					}
				}
				else
				{
					List<int> list = new List<int>();
					SelectByWeight._0024Uf((int p1) => (bufRandomGroup.BufRandomItemList.Count > p1) ? bufRandomGroup.BufRandomItemList.get_Item(p1).Value : (-1), num2, (int p1) => ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(p1), list);
					for (int num4 = 0; num4 < list.Count; num4++)
					{
						item._0024AHC(bufRandomGroup.BufRandomItemList.get_Item(list.get_Item(num4)).Id, 1, -1, BufSrcType.BuffApply, _0024Sr(), null, null, null);
						m_owner._0024hAb();
					}
				}
				_0024pr(item, num2);
			}
			if (num2 > 0 && BuffIdToMe > 0)
			{
				for (int num5 = 0; num5 < num2; num5++)
				{
					m_owner._0024AHC(BuffIdToMe, 1, -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
			}
			m_owner._0024hAb();
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected void _0024Or()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected void _0024pr(BattleActorBase p1, int p2)
	{
		int num = _0024Rr();
		if (p2 >= num && _0024tr() != 0)
		{
			p1._0024AHC(_0024tr(), _0024Tr(), -1, BufSrcType.BuffApply, _0024al(), null, null, null);
		}
	}

	protected int _0024Pr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024qr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Qr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024rr()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024Rr()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024sr()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected BattleActorChar _0024Sr()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) != 0)
		{
			return _0024bl();
		}
		return m_owner;
	}

	protected int _0024tr()
	{
		if (m_confInfo.FuncParams.Count <= 9)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected int _0024Tr()
	{
		if (m_confInfo.FuncParams.Count <= 10)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected bool _0024ur()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11) > 0;
		}
		return false;
	}
}
