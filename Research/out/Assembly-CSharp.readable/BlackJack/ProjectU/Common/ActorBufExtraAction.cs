using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraAction : ActorBufTriggerable
{
	public ActorBufExtraAction(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		_0024El()._0024Ngd();
		if (m_owner._0024Ibd())
		{
			_0024El()._0024oAb(m_owner, ProcessImmuneType.ExtraActionCountLimited);
			return;
		}
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanExtraAction))
		{
			_0024El()._0024oAb(m_owner, ProcessImmuneType.ExtraAction);
			return;
		}
		int p = m_confInfo.FuncParams.get_Item(0);
		foreach (ActorBufModifyP1OnExtraAction item in m_owner._0024ohC<ActorBufModifyP1OnExtraAction>(BufFuncType.BufFuncType_ModifyP1OnExtraAction))
		{
			if (item != null)
			{
				p = item._0024gP();
			}
		}
		m_owner._0024SI(p);
		foreach (ActorBufBase item2 in m_owner._0024NhC(BufFuncType.BufFuncType_AttachBuf4SelfOnExtraAction))
		{
			if (item2 is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024QlC();
			}
		}
	}
}
