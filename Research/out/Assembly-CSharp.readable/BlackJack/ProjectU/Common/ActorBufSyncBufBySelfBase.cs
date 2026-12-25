using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSyncBufBySelfBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufSyncBufBySelfBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024NT(), _0024oT(), _0024OT(), p5: false, _0024rT());
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		int p = _0024pT();
		int num = m_owner._0024ZhC(p, p2: true);
		Dictionary<BattleActorBase, int> dictionary = new Dictionary<BattleActorBase, int>();
		dictionary.Add(m_owner, num);
		int num2 = num;
		int num3 = num;
		foreach (BattleActorBase item in _0024hlC())
		{
			if (!dictionary.ContainsKey(item))
			{
				num = item._0024ZhC(p, p2: true);
				dictionary.Add(item, num);
				if (num > num3)
				{
					num3 = num;
				}
				if (num < num2)
				{
					num2 = num;
				}
			}
		}
		int num4 = ((_0024nT() == 0) ? num3 : num2);
		int num5 = _0024qT();
		int num6 = _0024QT();
		foreach (KeyValuePair<BattleActorBase, int> item2 in dictionary)
		{
			if (item2.Value == num4)
			{
				if (num5 > 0)
				{
					item2.Key._0024AHC(num5, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				continue;
			}
			if (num4 > item2.Value)
			{
				_0024MT(item2.Key, _0024PT(), num4 - item2.Value);
			}
			else
			{
				item2.Key._0024mHC(p, item2.Value - num4, p3: true);
			}
			if (num6 > 0)
			{
				item2.Key._0024AHC(num6, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
			}
		}
	}

	private void _0024MT(BattleActorBase p1, int p2, int p3)
	{
		if (p3 <= 0)
		{
			return;
		}
		ConfigDataBufRandomGroupInfo configDataBufRandomGroupInfo = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(p2);
		if (configDataBufRandomGroupInfo == null)
		{
			DebugUtility._0024WDb("AttachBufRandomGroup failed, randomGroupInfo is null bufRandomGroupId:{0}", p2);
			return;
		}
		List<BufRandomItem> bufRandomItemList = new List<BufRandomItem>();
		foreach (BufRandomItem bufRandomItem in configDataBufRandomGroupInfo.BufRandomItemList)
		{
			if (p1._0024ihC(bufRandomItem.Id) == null)
			{
				bufRandomItemList.Add(bufRandomItem);
			}
		}
		List<int> list = new List<int>();
		SelectByWeight._0024Uf((int num) => (bufRandomItemList.Count > num) ? bufRandomItemList.get_Item(num).Value : (-1), p3, (int p4) => ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Rgd(p4), list);
		foreach (int item in list)
		{
			p1._0024AHC(bufRandomItemList.get_Item(item).Id, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private int _0024nT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024NT()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024oT()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024OT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024pT()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024PT()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	private int _0024qT()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	private int _0024QT()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	private bool _0024rT()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
