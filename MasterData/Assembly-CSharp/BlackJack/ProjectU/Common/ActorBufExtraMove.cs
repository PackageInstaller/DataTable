using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraMove : ActorBufTriggerable
{
	public ActorBufExtraMove(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		_0024El()._0024JAd();
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanExtraMove))
		{
			_0024El()._0024iab(m_owner, ProcessImmuneType.ExtraMove);
			return;
		}
		BattleActorBase owner = m_owner;
		if (owner != null)
		{
			ActorBufExtraMove actorBufExtraMove = owner._0024IcC();
			if (actorBufExtraMove != null && actorBufExtraMove != this)
			{
				return;
			}
		}
		m_owner._0024rI(m_confInfo.FuncParams.get_Item(0));
		int num = m_owner._0024dEC();
		if (num > 1000)
		{
			m_owner._0024bab();
			m_owner._0024WZA(m_owner, 0, 0);
			m_owner._0024bab();
		}
		if (m_owner._0024KbC() is BattleTeamPlayer battleTeamPlayer && m_owner._0024iEC(m_owner._0024QeC()))
		{
			string text = battleTeamPlayer._0024IIA();
			DebugUtility._0024Odb("PROU-266695 ActorBufExtraMove trigger, actorId:{0}, pos:{1}, curMovement:{2}, playerCtx:{3}, bufId:{4}", m_owner._0024EbC(), m_owner._0024WbC(), num, text, _0024wK());
		}
	}
}
