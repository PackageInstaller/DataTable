using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraMove : ActorBufTriggerable
{
	public ActorBufExtraMove(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		_0024El()._0024Ngd();
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanExtraMove))
		{
			_0024El()._0024oAb(m_owner, ProcessImmuneType.ExtraMove);
			return;
		}
		BattleActorBase owner = m_owner;
		if (owner != null)
		{
			ActorBufExtraMove actorBufExtraMove = owner._0024aHC();
			if (actorBufExtraMove != null && actorBufExtraMove != this)
			{
				return;
			}
		}
		m_owner._0024rI(m_confInfo.FuncParams.get_Item(0));
		int num = m_owner._0024vJC();
		if (num > 1000)
		{
			m_owner._0024hAb();
			m_owner._0024CAb(m_owner, 0, 0);
			m_owner._0024hAb();
		}
		if (m_owner._0024cGC() is BattleTeamPlayer battleTeamPlayer && m_owner._0024akC(m_owner._0024IJC()))
		{
			string text = battleTeamPlayer._0024uIA();
			DebugUtility._0024VDb("PROU-266695 ActorBufExtraMove trigger, actorId:{0}, pos:{1}, curMovement:{2}, playerCtx:{3}, bufId:{4}", m_owner._0024wgC(), m_owner._0024oGC(), num, text, _0024wK());
		}
	}
}
