using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelCardUIController : LTBFPanelBaseUIController
{
	public Action<int> ActionOnGoToBtnClick;

	[AutoBind("./ScrollView/Viewport/Content/ActivityRecommendItem/BGGroup/RulePanel/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ScrollView/Viewport/Content/ActivityRecommendItem/BGGroup/RulePanel/WishButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	public static void UpdateRedPoint(ConfigDataBackFlowActivity _1, bool _1 = false)
	{
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024axD(_1.OperationalActivityParms.get_Item(0).P1);
		if (cardPoolInfo._0024pKb() && !cardPoolInfo._0024QKb().Any())
		{
			Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 1, _1.ID);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 0, _1.ID);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gotoBtn.AddClickListener(OnGoToBtnClick);
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity _1, bool _1)
	{
		base.UpdatePanel(_1, _1);
		UpdateRedPoint(_1);
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(_1.BackFlowID);
		m_descText.SetTextSafely(configDataOperationalActivityDescription?.Desc1);
	}

	private void OnGoToBtnClick()
	{
		if (BackFlowInfo.OperationalActivityParms.Count != 0)
		{
			ActionOnGoToBtnClick?.Invoke(BackFlowInfo.OperationalActivityParms.get_Item(0).P1);
		}
	}
}
