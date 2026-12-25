using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOrConvert4SelfFromCooperate : ActorBufAttachBuf4Self
{
	protected virtual bool OrigRemain => m_confInfo.FuncParams.get_Item(4) != 0;

	public ActorBufAttachBufOrConvert4SelfFromCooperate(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		m_owner._0024hAb();
		foreach (BattleActorBase item in _0024hlC())
		{
			BattleActorChar battleActorChar = item as BattleActorChar;
			ActorBufBase actorBufBase = battleActorChar._0024ihC(_0024llC());
			bool flag = false;
			bool flag2 = true;
			if (actorBufBase != null && actorBufBase._0024xK() + _0024LlC() >= _0024TlC())
			{
				flag = true;
				if (!OrigRemain)
				{
					battleActorChar.BattleActorBufContainer._0024bHC(actorBufBase);
					flag2 = false;
				}
			}
			if (flag)
			{
				ActorBufTriggerHelper._0024zu(battleActorChar, _0024ulC(), 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
			if (flag2)
			{
				ActorBufTriggerHelper._0024zu(battleActorChar, _0024llC(), _0024LlC(), -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
		m_owner._0024hAb();
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual int _0024TlC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected virtual int _0024ulC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
