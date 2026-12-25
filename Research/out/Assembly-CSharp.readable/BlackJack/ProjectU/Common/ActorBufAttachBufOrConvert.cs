using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBufOrConvert : ActorBufAttachBuf
{
	protected virtual bool OrigRemain
	{
		get
		{
			if (m_confInfo.FuncParams.Count <= 7)
			{
				return false;
			}
			return m_confInfo.FuncParams.get_Item(7) != 0;
		}
	}

	protected ActorBufAttachBufOrConvert(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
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
			int num = 0;
			if (actorBufBase != null)
			{
				num = actorBufBase._0024xK();
			}
			bool flag = false;
			bool flag2 = true;
			if (num != 0 && num + _0024LlC() >= _0024SlC())
			{
				flag = true;
				if (!OrigRemain)
				{
					if (actorBufBase != null)
					{
						battleActorChar.BattleActorBufContainer._0024bHC(actorBufBase);
					}
					flag2 = false;
				}
			}
			if (flag)
			{
				BuffExtraLifeTimeSetByThisInfoWhenAttach p = _0024Wk();
				ActorBufTriggerHelper._0024Zu(battleActorChar, _0024tlC(), _0024wk(), -1, BufSrcType.BuffApply, m_owner, null, this, p);
			}
			if (flag2)
			{
				ActorBufTriggerHelper._0024zu(battleActorChar, _0024llC(), _0024LlC(), -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
		m_owner._0024hAb();
	}

	protected virtual int _0024SlC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected virtual int _0024tlC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected int _0024wk()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 1;
	}

	protected BuffExtraLifeTimeSetByThisInfoWhenAttach _0024Wk()
	{
		if (m_confInfo.FuncParams.Count > 9 && m_confInfo.FuncParams.get_Item(9) > 0)
		{
			return new BuffExtraLifeTimeSetByThisInfoWhenAttach(_0024Il());
		}
		return null;
	}
}
