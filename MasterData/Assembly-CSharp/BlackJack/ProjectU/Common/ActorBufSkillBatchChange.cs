using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufSkillBatchChange : ActorBufTriggerable
{
	private readonly int _0024Fj;

	public ActorBufSkillBatchChange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024Fj = _1.FuncParams.get_Item(0);
	}

	public override int _0024HgC()
	{
		return 1;
	}

	protected override void _0024LFC()
	{
		((IBattleActorCompOwner)_0024al())._0024XNC()._0024zLC(_0024Fj);
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (_0024El()._0024SYC().ActionInitiator != m_owner)
		{
			_0024WFC();
		}
	}
}
