using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOrConvert4SelfFromCooperate : ActorBufAttachBuf4Self
{
	protected virtual bool OrigRemain => m_confInfo.FuncParams.get_Item(4) != 0;

	public ActorBufAttachBufOrConvert4SelfFromCooperate(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		m_owner._0024bab();
		foreach (BattleActorBase item in _0024nFC())
		{
			BattleActorChar battleActorChar = item as BattleActorChar;
			ActorBufBase actorBufBase = battleActorChar._0024QBC(_0024rFC());
			bool flag = false;
			bool flag2 = true;
			if (actorBufBase != null && actorBufBase._0024xK() + _0024RFC() >= _0024ZFC())
			{
				flag = true;
				if (!OrigRemain)
				{
					battleActorChar.BattleActorBufContainer._0024JcC(actorBufBase);
					flag2 = false;
				}
			}
			if (flag)
			{
				ActorBufTriggerHelper._0024yu(battleActorChar, _0024agC(), 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
			if (flag2)
			{
				ActorBufTriggerHelper._0024yu(battleActorChar, _0024rFC(), _0024RFC(), -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
		m_owner._0024bab();
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual int _0024ZFC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected virtual int _0024agC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
