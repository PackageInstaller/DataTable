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

	protected override void _0024ikC()
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024xs());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorGroundBuf>  = new List<BattleActorGroundBuf>();
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _0024El()._0024QUC())
			{
				_0024Ws(item, ref );
			}
		}
		else
		{
			BattleGrid battleGrid = m_owner._0024SFC();
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024by(_0024El(), battleGrid, configDataBufRangeToForm.FormType);
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null)
				{
					BattleActorGroundBuf battleActorGroundBuf = item2._0024OH();
					_0024Ws(battleActorGroundBuf, ref );
				}
			}
			listUsePool._0024if();
		}
		BattleTeamBase battleTeamBase = m_owner._0024GFC();
		foreach (BattleActorGroundBuf item3 in )
		{
			if (item3._0024GFC() != battleTeamBase)
			{
				item3._0024ii(battleTeamBase);
				item3._0024dcA(m_owner._0024AFC());
				item3._0024JAb(item3);
			}
		}
	}

	protected void _0024Ws(BattleActorBase _1, ref List<BattleActorGroundBuf> _1)
	{
		if (!(_1 is BattleActorGroundBuf battleActorGroundBuf))
		{
			return;
		}
		int num = _0024ys();
		if (battleActorGroundBuf.Config.Priority <= num)
		{
			int num2 = _0024Xs();
			if ((num2 < 0 || battleActorGroundBuf.Config.ID == num2) && !_1.Contains(battleActorGroundBuf))
			{
				_1.Add(battleActorGroundBuf);
			}
		}
	}

	protected int _0024xs()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Xs()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024ys()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return 0;
	}
}
