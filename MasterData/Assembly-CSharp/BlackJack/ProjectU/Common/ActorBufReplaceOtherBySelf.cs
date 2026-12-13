using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReplaceOtherBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	private static readonly List<BufFuncType> _0024Dj = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_ReplaceOnDeath,
		BufFuncType.BufFuncType_ReplaceOnDeathWithBuf
	};

	protected ActorBufReplaceOtherBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024iR(), _0024IR(), _0024jR());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024hR();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected void _0024hR()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override void _0024LFC()
	{
		List<KeyValuePair<BattleActorBase, BattleActorBase>> list = new List<KeyValuePair<BattleActorBase, BattleActorBase>>();
		IBattleActorEnv battleActorEnv = _0024El();
		bool flag = false;
		try
		{
			battleActorEnv._0024uad(_1: false);
			flag = true;
			foreach (BattleActorBase item in m_bufEffectTargetsCollector._0024YGC())
			{
				if (item._0024QbC())
				{
					continue;
				}
				int num = _0024lR();
				if (num == 2)
				{
					num = (item._0024LbC() ? 1 : 0);
				}
				Grid2D grid2D = item._0024pbC();
				item._0024JaC();
				BattleActorBase  = null;
				if (!battleActorEnv._0024bAd(_0024JR(), m_owner._0024fbC(), 10000, _0024KR(item), 0, grid2D.m_x, grid2D.m_y, null, out , out var _2))
				{
					DebugUtility._0024Pdb("ActorBufReplaceOtherBySelf::OnTriggerAction SummonActor fail errCode:{0}", _2);
					continue;
				}
				list.Add(new KeyValuePair<BattleActorBase, BattleActorBase>(item, ));
				._0024IaC();
				if (num == 0)
				{
					._0024dbC(0);
					((BattleActorChar))._0024pEC(_1: true);
					._0024YZA();
				}
			}
			battleActorEnv._0024bab();
			foreach (KeyValuePair<BattleActorBase, BattleActorBase> item2 in list)
			{
				_0024HR(item2.Value, item2.Key);
			}
			foreach (KeyValuePair<BattleActorBase, BattleActorBase> item3 in list)
			{
				BattleActorBase value = item3.Value;
				battleActorEnv._0024Nab(item3.Key, value, _0024kR(), _1: true);
				BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(item3.Value as BattleActorChar);
				battleActorEnv._0024pAd(battleEventOnActorMove);
			}
			battleActorEnv._0024uad(_1: true);
			flag = false;
			battleActorEnv._0024vad();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024uad(_1: true);
			}
		}
		battleActorEnv._0024JAd();
		battleActorEnv._0024bab();
	}

	private void _0024HR(BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 != null)
		{
			List<ActorBufBase> list = _1._0024yBC(_0024Dj);
			if (list != null && list.Any() && list.First() is ActorBufReplaceOnDeath actorBufReplaceOnDeath)
			{
				actorBufReplaceOnDeath.StashedActor = _1 as BattleActorChar;
			}
		}
	}

	private int _0024iR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024IR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024jR()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024JR()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024kR()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024KR(BattleActorBase _1)
	{
		if (_0024LR())
		{
			return (int)_1._0024kbC();
		}
		return (int)m_owner._0024kbC();
	}

	protected int _0024lR()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 1;
	}

	protected bool _0024LR()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}
}
