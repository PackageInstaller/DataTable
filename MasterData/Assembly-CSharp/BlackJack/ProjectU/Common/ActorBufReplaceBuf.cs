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

	protected override void _0024lFC()
	{
		if (_0024pr() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024Pr(), _0024qr());
		}
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024or();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Qr());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024Qr()}");
			return;
		}
		ConfigDataBufRandomGroupInfo bufRandomGroup = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(_0024Rr());
		if (bufRandomGroup == null)
		{
			DebugUtility._0024Pdb($"UnValid BuffRandomSet:ID:{m_confInfo.ID} Cat:{_0024Rr()}");
		}
		int num = _0024rr();
		if (_0024Tr())
		{
			num *= _0024xK();
		}
		foreach (BattleActorBase item in _0024nFC())
		{
			m_owner._0024bab();
			int num2 = ActorBufTriggerHelper._0024Zu(item, configDataBufCategorySetInfo.Categories, num, _1: false, null, _1: true);
			if (num2 > 0 && bufRandomGroup != null)
			{
				if (ReplaceCanDuplicate)
				{
					for (int i = 0; i < num2; i++)
					{
						int num3 = SelectByWeight._0024Tf((int num6) => (bufRandomGroup.BufRandomItemList.Count > num6) ? bufRandomGroup.BufRandomItemList.get_Item(num6).Value : (-1), (int num6) => ((IBattleActorCompOwner)m_owner)._0024tNC()._0024NAd(num6));
						if (num3 < 0)
						{
							break;
						}
						item._0024jcC(bufRandomGroup.BufRandomItemList.get_Item(num3).Id, 1, -1, BufSrcType.BuffApply, _0024sr(), null, null, null);
					}
				}
				else
				{
					List<int> list = new List<int>();
					SelectByWeight._0024uf((int num6) => (bufRandomGroup.BufRandomItemList.Count > num6) ? bufRandomGroup.BufRandomItemList.get_Item(num6).Value : (-1), num2, (int num6) => ((IBattleActorCompOwner)m_owner)._0024tNC()._0024NAd(num6), list);
					for (int num4 = 0; num4 < list.Count; num4++)
					{
						item._0024jcC(bufRandomGroup.BufRandomItemList.get_Item(list.get_Item(num4)).Id, 1, -1, BufSrcType.BuffApply, _0024sr(), null, null, null);
						m_owner._0024bab();
					}
				}
				_0024Or(item, num2);
			}
			if (num2 > 0 && BuffIdToMe > 0)
			{
				for (int num5 = 0; num5 < num2; num5++)
				{
					m_owner._0024jcC(BuffIdToMe, 1, -1, BufSrcType.BuffApply, m_owner, null, null, null);
				}
			}
			m_owner._0024bab();
		}
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected void _0024or()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected void _0024Or(BattleActorBase _1, int _1)
	{
		int num = _0024rr();
		if (_1 >= num && _0024Sr() != 0)
		{
			_1._0024jcC(_0024Sr(), _0024tr(), -1, BufSrcType.BuffApply, _0024al(), null, null, null);
		}
	}

	protected int _0024pr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Pr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024qr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Qr()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024rr()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Rr()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected BattleActorChar _0024sr()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) != 0)
		{
			return _0024bl();
		}
		return m_owner;
	}

	protected int _0024Sr()
	{
		if (m_confInfo.FuncParams.Count <= 9)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected int _0024tr()
	{
		if (m_confInfo.FuncParams.Count <= 10)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected bool _0024Tr()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11) > 0;
		}
		return false;
	}
}
