using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraAction : ActorBufTriggerable
{
	public ActorBufExtraAction(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		_0024El()._0024Lfd();
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanExtraAction))
		{
			_0024El()._0024Jab(m_owner, ProcessImmuneType.ExtraAction);
			return;
		}
		int num = m_confInfo.FuncParams.get_Item(0);
		foreach (ActorBufModifyP1OnExtraAction item in m_owner._0024sgC<ActorBufModifyP1OnExtraAction>(BufFuncType.BufFuncType_ModifyP1OnExtraAction))
		{
			if (item != null)
			{
				num = item._0024gP();
			}
		}
		m_owner._0024SI(num);
		foreach (ActorBufBase item2 in m_owner._0024RgC(BufFuncType.BufFuncType_AttachBuf4SelfOnExtraAction))
		{
			if (item2 is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024tkC();
			}
		}
	}
}
