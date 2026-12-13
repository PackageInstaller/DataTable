using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufAfterCastSkill : ActorBufAttachBuf
{
	private ContextState _0024bH;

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

	public ActorBufAttachBufAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024bH = ((m_confInfo.FuncParams.Count > 7 && m_confInfo.FuncParams.get_Item(7) > 0) ? _0024fk(_1._0024OBC()) : null);
	}

	protected override bool _0024MFC()
	{
		if (!_0024Ek())
		{
			return base._0024MFC();
		}
		return false;
	}

	protected override bool _0024uFC()
	{
		if (!_0024Ek())
		{
			return base._0024uFC();
		}
		return false;
	}

	protected override bool _0024sFC()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	private bool _0024Ek()
	{
		if (_0024bH != null)
		{
			return _0024bH == _0024fk(m_owner._0024OBC());
		}
		return false;
	}

	private static ContextState _0024fk(FightCtx _1)
	{
		foreach (ContextState item in _1.ContextStateStack)
		{
			if (item.TriggeredSkill != null && item.TriggeredSkill._0024gCA())
			{
				return item;
			}
		}
		return null;
	}
}
