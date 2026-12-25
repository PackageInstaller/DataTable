using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufPreventDeleteFacilitie : ActorBufBase
{
	public ActorBufPreventDeleteFacilitie(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024Wq(BattleActorFacilitie p1)
	{
		int num = _0024Xq();
		if (num != 0 && num != p1.FacilitieId)
		{
			return false;
		}
		if (m_owner._0024kkC() || m_owner._0024di())
		{
			return false;
		}
		int p2 = _0024xq();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p2);
		if (configDataBufRangeToForm == null)
		{
			return false;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			return true;
		}
		bool result = false;
		BattleGrid p3 = m_owner._0024oGC();
		BattleGrid battleGrid = p1._0024oGC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(_0024El(), p3, configDataBufRangeToForm.FormType);
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null && item == battleGrid)
			{
				result = true;
				break;
			}
		}
		listUsePool._0024if();
		return result;
	}

	protected int _0024xq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Xq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
