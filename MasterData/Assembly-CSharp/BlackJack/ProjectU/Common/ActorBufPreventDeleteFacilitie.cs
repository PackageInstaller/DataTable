using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufPreventDeleteFacilitie : ActorBufBase
{
	public ActorBufPreventDeleteFacilitie(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024wq(BattleActorFacilitie _1)
	{
		int num = _0024xq();
		if (num != 0 && num != _1.FacilitieId)
		{
			return false;
		}
		if (m_owner._0024sEC() || m_owner._0024Ci())
		{
			return false;
		}
		int num2 = _0024Wq();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num2);
		if (configDataBufRangeToForm == null)
		{
			return false;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			return true;
		}
		bool result = false;
		BattleGrid battleGrid = m_owner._0024WbC();
		BattleGrid battleGrid2 = _1._0024WbC();
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(_0024El(), battleGrid, configDataBufRangeToForm.FormType);
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null && item == battleGrid2)
			{
				result = true;
				break;
			}
		}
		listUsePool._0024Hf();
		return result;
	}

	protected int _0024Wq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024xq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
