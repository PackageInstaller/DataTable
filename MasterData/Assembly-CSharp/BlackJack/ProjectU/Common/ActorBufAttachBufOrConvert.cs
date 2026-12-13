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

	protected ActorBufAttachBufOrConvert(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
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
			int num = 0;
			if (actorBufBase != null)
			{
				num = actorBufBase._0024xK();
			}
			bool flag = false;
			bool flag2 = true;
			if (num != 0 && num + _0024RFC() >= _0024YFC())
			{
				flag = true;
				if (!OrigRemain)
				{
					if (actorBufBase != null)
					{
						battleActorChar.BattleActorBufContainer._0024JcC(actorBufBase);
					}
					flag2 = false;
				}
			}
			if (flag)
			{
				BuffExtraLifeTimeSetByThisInfoWhenAttach buffExtraLifeTimeSetByThisInfoWhenAttach = _0024Wk();
				ActorBufTriggerHelper._0024Yu(battleActorChar, _0024zFC(), _0024wk(), -1, BufSrcType.BuffApply, m_owner, null, this, buffExtraLifeTimeSetByThisInfoWhenAttach);
			}
			if (flag2)
			{
				ActorBufTriggerHelper._0024yu(battleActorChar, _0024rFC(), _0024RFC(), -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
		m_owner._0024bab();
	}

	protected virtual int _0024YFC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected virtual int _0024zFC()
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
