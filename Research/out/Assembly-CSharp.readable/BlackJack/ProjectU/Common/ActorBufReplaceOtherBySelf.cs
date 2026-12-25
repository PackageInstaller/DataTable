using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufReplaceOtherBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	private static readonly List<BufFuncType> _0024ej = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_ReplaceOnDeath,
		BufFuncType.BufFuncType_ReplaceOnDeathWithBuf
	};

	protected ActorBufReplaceOtherBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024IR(), _0024jR(), _0024JR());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024HR();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected void _0024HR()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override void _0024FlC()
	{
		List<KeyValuePair<BattleActorBase, BattleActorBase>> list = new List<KeyValuePair<BattleActorBase, BattleActorBase>>();
		IBattleActorEnv battleActorEnv = _0024El();
		bool flag = false;
		try
		{
			battleActorEnv._0024yFd(p1: false);
			flag = true;
			foreach (BattleActorBase item in m_bufEffectTargetsCollector._0024SmC())
			{
				if (item._0024iGC())
				{
					continue;
				}
				int num = _0024LR();
				if (num == 2)
				{
					num = (item._0024dGC() ? 1 : 0);
				}
				Grid2D grid2D = item._0024GGC();
				item._0024AFC();
				BattleActorBase p = null;
				if (!battleActorEnv._0024fgd(_0024kR(), m_owner._0024WgC(), 10000, _0024lR(item), 0, grid2D.m_x, grid2D.m_y, null, out p, out var p2))
				{
					DebugUtility._0024WDb("ActorBufReplaceOtherBySelf::OnTriggerAction SummonActor fail errCode:{0}", p2);
					continue;
				}
				list.Add(new KeyValuePair<BattleActorBase, BattleActorBase>(item, p));
				p._0024ZfC();
				if (num == 0)
				{
					p._0024UgC(0);
					((BattleActorChar)p)._0024hkC(p1: true);
					p._0024EAb(p);
				}
			}
			battleActorEnv._0024hAb();
			foreach (KeyValuePair<BattleActorBase, BattleActorBase> item2 in list)
			{
				_0024iR(item2.Value, item2.Key);
			}
			foreach (KeyValuePair<BattleActorBase, BattleActorBase> item3 in list)
			{
				BattleActorBase value = item3.Value;
				battleActorEnv._0024TAb(item3.Key, value, _0024KR(), p5: true);
				BattleEventOnActorMove p3 = new BattleEventOnActorMove(item3.Value as BattleActorChar);
				battleActorEnv._0024tgd(p3);
			}
			battleActorEnv._0024yFd(p1: true);
			flag = false;
			battleActorEnv._0024zFd();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024yFd(p1: true);
			}
		}
		battleActorEnv._0024Ngd();
		battleActorEnv._0024hAb();
	}

	private void _0024iR(BattleActorBase p1, BattleActorBase p2)
	{
		if (p1 != null)
		{
			List<ActorBufBase> list = p1._0024PhC(_0024ej);
			if (list != null && list.Any() && list.First() is ActorBufReplaceOnDeath actorBufReplaceOnDeath)
			{
				actorBufReplaceOnDeath.StashedActor = p2 as BattleActorChar;
			}
		}
	}

	private int _0024IR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024jR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024JR()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024kR()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024KR()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024lR(BattleActorBase p1)
	{
		if (_0024mR())
		{
			return (int)p1._0024BGC();
		}
		return (int)m_owner._0024BGC();
	}

	protected int _0024LR()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return 1;
	}

	protected bool _0024mR()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}
}
