using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRankUpBuf2OtherBuf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufRankUpBuf2OtherBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024UQ();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024vQ());
		if (configDataBufCategorySetInfo == null)
		{
			return;
		}
		RepeatedField<BufCategory> categories = configDataBufCategorySetInfo.Categories;
		m_owner._0024Cab();
		BattleActorBase battleActorBase = _0024JkC().FirstOrDefault();
		if (!(battleActorBase is BattleActorChar battleActorChar))
		{
			return;
		}
		int num = _0024VQ();
		if (num == 0)
		{
			return;
		}
		int num2 = ((num > 0) ? num : int.MaxValue);
		List<ActorBufBase> list = null;
		foreach (ActorBufBase item in battleActorBase._0024PgC())
		{
			if (ConfigDataLoader.Instance.GetActorBufRankInfo(item._0024wK()) != null && (_0024xQ() != 1 || (item._0024Zl() && item.TurnAfterSteal == 0)) && item._0024Dl(categories) && item.Config.LifeTime > 0)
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
		ShuffleTools._0024Wf(_0024El(), list, out var );
		foreach (ActorBufBase item2 in )
		{
			if (num3 >= num2)
			{
				break;
			}
			Dictionary<int, int> actorBufRankInfo = ConfigDataLoader.Instance.GetActorBufRankInfo(item2._0024wK());
			int num4 = item2._0024Fl();
			int num5 = item2._0024xK();
			bool flag = item2._0024Il();
			int num6 = actorBufRankInfo.Count - 1;
			int num7 = 0;
			int num8 = -1;
			foreach (KeyValuePair<int, int> item3 in actorBufRankInfo)
			{
				if (item3.Value == item2._0024wK())
				{
					num8 = item3.Key;
					break;
				}
			}
			if (num8 != -1)
			{
				int num9 = -1;
				num9 = ((_0024WQ() != 0) ? (num8 - _0024wQ()) : (num8 + _0024wQ()));
				num9 = ((num9 < num7) ? num7 : num9);
				num9 = ((num9 > num6) ? num6 : num9);
				if (num8 != num9)
				{
					int num10 = actorBufRankInfo.get_Item(num9);
					battleActorChar.BattleActorBufContainer._0024fGC(item2);
					BuffExtraLifeTimeSetByThisInfoWhenAttach buffExtraLifeTimeSetByThisInfoWhenAttach = new BuffExtraLifeTimeSetByThisInfoWhenAttach(flag);
					ActorBufTriggerHelper._0024yu(battleActorChar, num10, num5, num4, BufSrcType.BuffApply, m_srcActorChar, null, this, buffExtraLifeTimeSetByThisInfoWhenAttach);
					num3++;
				}
			}
		}
		m_owner._0024Cab();
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected void _0024UQ()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected int _0024vQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024VQ()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return -1;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024wQ()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024WQ()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024xQ()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}
}
