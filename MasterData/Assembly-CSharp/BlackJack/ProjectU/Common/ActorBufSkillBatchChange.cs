using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufSkillBatchChange : ActorBufTriggerable
{
	private readonly int _0024gj;

	public ActorBufSkillBatchChange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024gj = p2.FuncParams.get_Item(0);
	}

	public override int _0024BLC()
	{
		return 1;
	}

	protected override void _0024FlC()
	{
		((IBattleActorCompOwner)_0024al())._0024ttC()._0024urC(_0024gj);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (_0024El()._0024Wed().ActionInitiator != m_owner)
		{
			_0024QlC();
		}
	}
}
