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

	public static void UpdateRedPoint(ConfigDataBackFlowActivity p1, bool p2 = false)
	{
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024cyD(p1.OperationalActivityParms.get_Item(0).P1);
		if (cardPoolInfo._0024vlb() && !cardPoolInfo._0024Wlb().Any())
		{
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 1, p1.ID);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, 0, p1.ID);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gotoBtn.AddClickListener(OnGoToBtnClick);
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		base.UpdatePanel(p1, p2);
		UpdateRedPoint(p1);
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(p1.BackFlowID);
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
