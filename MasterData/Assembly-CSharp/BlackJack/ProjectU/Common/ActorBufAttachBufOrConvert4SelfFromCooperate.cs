using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOrConvert4SelfFromCooperate : ActorBufAttachBuf4Self
{
	protected virtual bool OrigRemain => m_confInfo.FuncParams.get_Item(4) != 0;

	public ActorBufAttachBufOrConvert4SelfFromCooperate(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		m_owner._0024Cab();
		foreach (BattleActorBase item in _0024JkC())
		{
			BattleActorChar battleActorChar = item as BattleActorChar;
			ActorBufBase actorBufBase = battleActorChar._0024mgC(_0024NkC());
			bool flag = false;
			bool flag2 = true;
			if (actorBufBase != null && actorBufBase._0024xK() + _0024okC() >= _0024wkC())
			{
				flag = true;
				if (!OrigRemain)
				{
					battleActorChar.BattleActorBufContainer._0024fGC(actorBufBase);
					flag2 = false;
				}
			}
			if (flag)
			{
				ActorBufTriggerHelper._0024Xu(battleActorChar, _0024WkC(), 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
			if (flag2)
			{
				ActorBufTriggerHelper._0024Xu(battleActorChar, _0024NkC(), _0024okC(), -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
		m_owner._0024Cab();
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024okC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual int _0024wkC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected virtual int _0024WkC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
