using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4CurActiveSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4CurActiveSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (!this._0024fU())
		{
			return false;
		}
		return m_owner._0024OBC().ActiveSkill?._0024cCA() ?? false;
	}

	protected override void _0024LFC()
	{
		m_owner._0024OBC().ActiveSkill?._0024CoC(_0024OFC());
	}

	public int _0024OFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
