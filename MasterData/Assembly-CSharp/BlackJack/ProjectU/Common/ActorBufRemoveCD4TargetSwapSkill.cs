using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4TargetSwapSkill : ActorBufTriggerable, IActorBufRemoveCD
{
	public ActorBufRemoveCD4TargetSwapSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (this._0024gU())
		{
			m_owner._0024gIC(_0024Fr(), _0024IlC());
		}
	}

	public int _0024IlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Fr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
