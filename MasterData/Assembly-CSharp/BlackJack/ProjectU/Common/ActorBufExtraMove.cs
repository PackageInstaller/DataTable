using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraMove : ActorBufTriggerable
{
	public ActorBufExtraMove(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		_0024El()._0024Lfd();
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanExtraMove))
		{
			_0024El()._0024Jab(m_owner, ProcessImmuneType.ExtraMove);
			return;
		}
		BattleActorBase owner = m_owner;
		if (owner != null)
		{
			ActorBufExtraMove actorBufExtraMove = owner._0024eGC();
			if (actorBufExtraMove != null && actorBufExtraMove != this)
			{
				return;
			}
		}
		m_owner._0024rI(m_confInfo.FuncParams.get_Item(0));
		int num = m_owner._0024zIC();
		if (num > 1000)
		{
			m_owner._0024Cab();
			m_owner._0024yZA(m_owner, 0, 0);
			m_owner._0024Cab();
		}
		if (m_owner._0024GFC() is BattleTeamPlayer battleTeamPlayer && m_owner._0024ejC(m_owner._0024MIC()))
		{
			string text = battleTeamPlayer._0024EIA();
			DebugUtility._0024qdb("PROU-266695 ActorBufExtraMove trigger, actorId:{0}, pos:{1}, curMovement:{2}, playerCtx:{3}, bufId:{4}", m_owner._0024AFC(), m_owner._0024SFC(), num, text, _0024wK());
		}
	}
}
