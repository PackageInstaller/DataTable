using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealGroundBySelf : ActorBufTriggerable
{
	protected ActorBufStealGroundBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024ys());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorGroundBuf> p = new List<BattleActorGroundBuf>();
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _0024El()._0024rVC())
			{
				_0024Xs(item, ref p);
			}
		}
		else
		{
			BattleGrid p2 = m_owner._0024oGC();
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(_0024El(), p2, configDataBufRangeToForm.FormType);
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null)
				{
					BattleActorGroundBuf p3 = item2._0024OH();
					_0024Xs(p3, ref p);
				}
			}
			listUsePool._0024if();
		}
		BattleTeamBase battleTeamBase = m_owner._0024cGC();
		foreach (BattleActorGroundBuf item3 in p)
		{
			if (item3._0024cGC() != battleTeamBase)
			{
				item3._0024ii(battleTeamBase);
				item3._0024icA(m_owner._0024wgC());
				item3._0024Obb(item3);
			}
		}
	}

	protected void _0024Xs(BattleActorBase p1, ref List<BattleActorGroundBuf> p2)
	{
		if (!(p1 is BattleActorGroundBuf battleActorGroundBuf))
		{
			return;
		}
		int num = _0024zs();
		if (battleActorGroundBuf.Config.Priority <= num)
		{
			int num2 = _0024Ys();
			if ((num2 < 0 || battleActorGroundBuf.Config.ID == num2) && !p2.Contains(battleActorGroundBuf))
			{
				p2.Add(battleActorGroundBuf);
			}
		}
	}

	protected int _0024ys()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Ys()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024zs()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return 0;
	}
}
