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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024HR(), _0024iR(), _0024IR());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024GR();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected void _0024GR()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override void _0024ikC()
	{
		List<KeyValuePair<BattleActorBase, BattleActorBase>> list = new List<KeyValuePair<BattleActorBase, BattleActorBase>>();
		IBattleActorEnv battleActorEnv = _0024El();
		bool flag = false;
		try
		{
			battleActorEnv._0024wEd(_1: false);
			flag = true;
			foreach (BattleActorBase item in m_bufEffectTargetsCollector._0024vlC())
			{
				if (item._0024MFC())
				{
					continue;
				}
				int num = _0024KR();
				if (num == 2)
				{
					num = (item._0024HFC() ? 1 : 0);
				}
				Grid2D grid2D = item._0024lFC();
				item._0024fEC();
				BattleActorBase  = null;
				if (!battleActorEnv._0024dfd(_0024jR(), m_owner._0024bFC(), 10000, _0024kR(item), 0, grid2D.m_x, grid2D.m_y, null, out , out var _2))
				{
					DebugUtility._0024rdb("ActorBufReplaceOtherBySelf::OnTriggerAction SummonActor fail errCode:{0}", _2);
					continue;
				}
				list.Add(new KeyValuePair<BattleActorBase, BattleActorBase>(item, ));
				._0024eEC();
				if (num == 0)
				{
					._0024zfC(0);
					((BattleActorChar))._0024ljC(_1: true);
					._0024aab();
				}
			}
			battleActorEnv._0024Cab();
			foreach (KeyValuePair<BattleActorBase, BattleActorBase> item2 in list)
			{
				_0024hR(item2.Value, item2.Key);
			}
			foreach (KeyValuePair<BattleActorBase, BattleActorBase> item3 in list)
			{
				BattleActorBase value = item3.Value;
				battleActorEnv._0024pab(item3.Key, value, _0024JR(), _1: true);
				BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(item3.Value as BattleActorChar);
				battleActorEnv._0024rfd(battleEventOnActorMove);
			}
			battleActorEnv._0024wEd(_1: true);
			flag = false;
			battleActorEnv._0024xEd();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024wEd(_1: true);
			}
		}
		battleActorEnv._0024Lfd();
		battleActorEnv._0024Cab();
	}

	private void _0024hR(BattleActorBase _1, BattleActorBase _1)
	{
		if (_1 != null)
		{
			List<ActorBufBase> list = _1._0024TgC(_0024Dj);
			if (list != null && list.Any() && list.First() is ActorBufReplaceOnDeath actorBufReplaceOnDeath)
			{
				actorBufReplaceOnDeath.StashedActor = _1 as BattleActorChar;
			}
		}
	}

	private int _0024HR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024iR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024IR()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024jR()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024JR()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024kR(BattleActorBase _1)
	{
		if (_0024lR())
		{
			return (int)_1._0024gFC();
		}
		return (int)m_owner._0024gFC();
	}

	protected int _0024KR()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 1;
	}

	protected bool _0024lR()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}
}
