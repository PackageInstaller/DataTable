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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024mT(), _0024MT(), _0024nT(), _1: false, _0024PT());
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		int num = _0024NT();
		int num2 = m_owner._0024DGC(num, _1: true);
		Dictionary<BattleActorBase, int> dictionary = new Dictionary<BattleActorBase, int>();
		dictionary.Add(m_owner, num2);
		int num3 = num2;
		int num4 = num2;
		foreach (BattleActorBase item in _0024JkC())
		{
			if (!dictionary.ContainsKey(item))
			{
				num2 = item._0024DGC(num, _1: true);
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
		int num5 = ((_0024LT() == 0) ? num4 : num3);
		int num6 = _0024OT();
		int num7 = _0024pT();
		foreach (KeyValuePair<BattleActorBase, int> item2 in dictionary)
		{
			if (item2.Value == num5)
			{
				if (num6 > 0)
				{
					item2.Key._0024EGC(num6, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				continue;
			}
			if (num5 > item2.Value)
			{
				_0024lT(item2.Key, _0024oT(), num5 - item2.Value);
			}
			else
			{
				item2.Key._0024qGC(num, item2.Value - num5, _1: true);
			}
			if (num7 > 0)
			{
				item2.Key._0024EGC(num7, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
		}
	}

	private void _0024lT(BattleActorBase _1, int _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		ConfigDataBufRandomGroupInfo configDataBufRandomGroupInfo = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(_1);
		if (configDataBufRandomGroupInfo == null)
		{
			DebugUtility._0024rdb("AttachBufRandomGroup failed, randomGroupInfo is null bufRandomGroupId:{0}", _1);
			return;
		}
		List<BufRandomItem> bufRandomItemList = new List<BufRandomItem>();
		foreach (BufRandomItem bufRandomItem in configDataBufRandomGroupInfo.BufRandomItemList)
		{
			if (_1._0024mgC(bufRandomItem.Id) == null)
			{
				bufRandomItemList.Add(bufRandomItem);
			}
		}
		List<int> list = new List<int>();
		SelectByWeight._0024Uf((int num) => (bufRandomItemList.Count > num) ? bufRandomItemList.get_Item(num).Value : (-1), _1, (int num) => ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Pfd(num), list);
		foreach (int item in list)
		{
			_1._0024EGC(bufRandomItemList.get_Item(item).Id, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private int _0024LT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024mT()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024MT()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024nT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024NT()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024oT()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	private int _0024OT()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	private int _0024pT()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	private bool _0024PT()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
