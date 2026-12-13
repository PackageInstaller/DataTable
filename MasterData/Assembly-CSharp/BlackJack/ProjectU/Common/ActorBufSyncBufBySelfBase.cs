using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSyncBufBySelfBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufSyncBufBySelfBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024MT(), _0024nT(), _0024NT(), _1: false, _0024qT());
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		int num = _0024oT();
		int num2 = m_owner._0024icC(num, _1: true);
		Dictionary<BattleActorBase, int> dictionary = new Dictionary<BattleActorBase, int>();
		dictionary.Add(m_owner, num2);
		int num3 = num2;
		int num4 = num2;
		foreach (BattleActorBase item in _0024nFC())
		{
			if (!dictionary.ContainsKey(item))
			{
				num2 = item._0024icC(num, _1: true);
				dictionary.Add(item, num2);
				if (num2 > num4)
				{
					num4 = num2;
				}
				if (num2 < num3)
				{
					num3 = num2;
				}
			}
		}
		int num5 = ((_0024mT() == 0) ? num4 : num3);
		int num6 = _0024pT();
		int num7 = _0024PT();
		foreach (KeyValuePair<BattleActorBase, int> item2 in dictionary)
		{
			if (item2.Value == num5)
			{
				if (num6 > 0)
				{
					item2.Key._0024jcC(num6, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				continue;
			}
			if (num5 > item2.Value)
			{
				_0024LT(item2.Key, _0024OT(), num5 - item2.Value);
			}
			else
			{
				item2.Key._0024UcC(num, item2.Value - num5, _1: true);
			}
			if (num7 > 0)
			{
				item2.Key._0024jcC(num7, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
		}
	}

	private void _0024LT(BattleActorBase _1, int _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		ConfigDataBufRandomGroupInfo configDataBufRandomGroupInfo = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(_1);
		if (configDataBufRandomGroupInfo == null)
		{
			DebugUtility._0024Pdb("AttachBufRandomGroup failed, randomGroupInfo is null bufRandomGroupId:{0}", _1);
			return;
		}
		List<BufRandomItem> bufRandomItemList = new List<BufRandomItem>();
		foreach (BufRandomItem bufRandomItem in configDataBufRandomGroupInfo.BufRandomItemList)
		{
			if (_1._0024QBC(bufRandomItem.Id) == null)
			{
				bufRandomItemList.Add(bufRandomItem);
			}
		}
		List<int> list = new List<int>();
		SelectByWeight._0024uf((int num) => (bufRandomItemList.Count > num) ? bufRandomItemList.get_Item(num).Value : (-1), _1, (int num) => ((IBattleActorCompOwner)m_owner)._0024tNC()._0024NAd(num), list);
		foreach (int item in list)
		{
			_1._0024jcC(bufRandomItemList.get_Item(item).Id, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private int _0024mT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024MT()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024nT()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024NT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024oT()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024OT()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	private int _0024pT()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	private int _0024PT()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	private bool _0024qT()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
