using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRankUpBuf2OtherBuf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufRankUpBuf2OtherBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024VQ();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024wQ());
		if (configDataBufCategorySetInfo == null)
		{
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		m_owner._0024hAb();
		BattleActorBase battleActorBase = _0024hlC().FirstOrDefault();
		if (!(battleActorBase is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = _0024WQ();
		if (num == 0)
		{
			return;
		}
		int num2 = ((num > 0) ? num : int.MaxValue);
		List<ActorBufBase> list = null;
		foreach (ActorBufBase item in battleActorBase._0024LhC())
		{
			if (ConfigDataLoader.Instance.GetActorBufRankInfo(item._0024wK()) != null && (_0024yQ() != 1 || (item._0024Zl() && item.TurnAfterSteal == 0)) && item._0024Dl(categories) && item.Config.LifeTime > 0)
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return;
		}
		int num3 = 0;
		ShuffleTools._0024Wf(_0024El(), list, out var p);
		foreach (ActorBufBase item2 in p)
		{
			if (num3 >= num2)
			{
				break;
			}
			Dictionary<int, int> actorBufRankInfo = ConfigDataLoader.Instance.GetActorBufRankInfo(item2._0024wK());
			int p2 = item2._0024Fl();
			int p3 = item2._0024xK();
			bool p4 = item2._0024Il();
			int num4 = actorBufRankInfo.Count - 1;
			int num5 = 0;
			int num6 = -1;
			foreach (KeyValuePair<int, int> item3 in actorBufRankInfo)
			{
				if (item3.Value == item2._0024wK())
				{
					num6 = item3.Key;
					break;
				}
			}
			if (num6 != -1)
			{
				int num7 = -1;
				num7 = ((_0024XQ() != 0) ? (num6 - _0024xQ()) : (num6 + _0024xQ()));
				num7 = ((num7 < num5) ? num5 : num7);
				num7 = ((num7 > num4) ? num4 : num7);
				if (num6 != num7)
				{
					int p5 = actorBufRankInfo.get_Item(num7);
					battleActorChar.BattleActorBufContainer._0024bHC(item2);
					BuffExtraLifeTimeSetByThisInfoWhenAttach p6 = new BuffExtraLifeTimeSetByThisInfoWhenAttach(p4);
					ActorBufTriggerHelper._0024Zu(battleActorChar, p5, p3, p2, BufSrcType.BuffApply, m_srcActorChar, null, this, p6);
					num3++;
				}
			}
		}
		m_owner._0024hAb();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected void _0024VQ()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected int _0024wQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024WQ()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return -1;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024xQ()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024XQ()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024yQ()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}
}
