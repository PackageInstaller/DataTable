using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4CurActiveSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4CurActiveSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (!this._0024gU())
		{
			return false;
		}
		return m_owner._0024ghC().ActiveSkill?._0024ECA() ?? false;
	}

	protected override void _0024FlC()
	{
		m_owner._0024ghC().ActiveSkill?._0024ytC(_0024IlC());
	}

	public int _0024IlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
