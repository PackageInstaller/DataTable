using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufAfterCastSkill : ActorBufAttachBuf
{
	private ContextState _0024BH;

	protected override bool IsParallelAttach
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 6)
			{
				return m_confInfo.FuncParams.get_Item(6) > 0;
			}
			return false;
		}
	}

	public ActorBufAttachBufAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024BH = ((m_confInfo.FuncParams.Count > 7 && m_confInfo.FuncParams.get_Item(7) > 0) ? _0024fk(p1._0024ghC()) : null);
	}

	protected override bool _0024GlC()
	{
		if (!_0024Ek())
		{
			return base._0024GlC();
		}
		return false;
	}

	protected override bool _0024olC()
	{
		if (!_0024Ek())
		{
			return base._0024olC();
		}
		return false;
	}

	protected override bool _0024mlC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	private bool _0024Ek()
	{
		if (_0024BH != null)
		{
			return _0024BH == _0024fk(m_owner._0024ghC());
		}
		return false;
	}

	private static ContextState _0024fk(FightCtx p1)
	{
		foreach (ContextState item in p1.ContextStateStack)
		{
			if (item.TriggeredSkill != null && item.TriggeredSkill._0024ICA())
			{
				return item;
			}
		}
		return null;
	}
}
