using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinFunItemCtrl : UIControllerBase
{
	public Action<HomeBuilding> EventOnClick;

	private HomeBuildingType m_buildingType;

	public HomeBuilding m_homeBuilding;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./FullText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fullText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	public HomeBuildingState BuildState => m_homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime());

	public void ShowItem(HomeBuilding _1)
	{
		m_buildingType = _1.GetBuildingType();
		m_homeBuilding = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_homeBuilding);
		}
	}

	private void ShowInternal()
	{
		m_nameText.text = m_homeBuilding.GetConfig().BuildingName;
		m_numText.text = UIUtility.GetComplexChineseNumber(m_homeBuilding.GetLevel());
		m_numText.SetActiveSafely(m_homeBuilding.GetLevel() > 0);
		m_homeBuilding.GetConfig().GetLevelConfInfo(m_homeBuilding.GetLevel());
		if (BuildState == HomeBuildingState.LevelUpTimeEnd || GameStaticVar.gamePlayer._0024IVD(m_homeBuilding.GetId(), out var _))
		{
			m_ctrl.SetToUIStateExtra("Level0");
		}
		else if (BuildState == HomeBuildingState.Normal || BuildState == HomeBuildingState.InLevelUp)
		{
			m_ctrl.SetToUIStateExtra("Normal");
		}
		else if (BuildState == HomeBuildingState.Unlock)
		{
			m_ctrl.SetToUIStateExtra("Lock");
		}
		m_redMark.SetActiveSafely(HomeUtility.IsBuildHasRedPoint(m_homeBuilding.GetBuildingType()));
	}
}
