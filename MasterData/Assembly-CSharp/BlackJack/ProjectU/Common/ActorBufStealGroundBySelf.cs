using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealGroundBySelf : ActorBufTriggerable
{
	protected ActorBufStealGroundBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024Xs());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorGroundBuf>  = new List<BattleActorGroundBuf>();
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _0024El()._0024oqC())
			{
				_0024xs(item, ref );
			}
		}
		else
		{
			BattleGrid battleGrid = m_owner._0024WbC();
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(_0024El(), battleGrid, configDataBufRangeToForm.FormType);
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null)
				{
					BattleActorGroundBuf battleActorGroundBuf = item2._0024oH();
					_0024xs(battleActorGroundBuf, ref );
				}
			}
			listUsePool._0024Hf();
		}
		BattleTeamBase battleTeamBase = m_owner._0024KbC();
		foreach (BattleActorGroundBuf item3 in )
		{
			if (item3._0024KbC() != battleTeamBase)
			{
				item3._0024ii(battleTeamBase);
				item3._0024FcA(m_owner._0024EbC());
				item3._0024iAb(item3);
			}
		}
	}

	protected void _0024xs(BattleActorBase _1, ref List<BattleActorGroundBuf> _1)
	{
		if (!(_1 is BattleActorGroundBuf battleActorGroundBuf))
		{
			return;
		}
		int num = _0024Ys();
		if (battleActorGroundBuf.Config.Priority <= num)
		{
			int num2 = _0024ys();
			if ((num2 < 0 || battleActorGroundBuf.Config.ID == num2) && !_1.Contains(battleActorGroundBuf))
			{
				_1.Add(battleActorGroundBuf);
			}
		}
	}

	protected int _0024Xs()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024ys()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Ys()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return 0;
	}
}
