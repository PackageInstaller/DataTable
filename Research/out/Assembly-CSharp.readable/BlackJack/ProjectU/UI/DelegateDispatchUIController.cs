using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchUIController : UIControllerBase
{
	public enum EState
	{
		Show,
		List,
		Hero
	}

	public Action actionOnHandleReturn;

	public Action actionOnExplainBtnClicked;

	public Action<DelegateDistrictInfo> actionOnStoreBtnClicked;

	private EState m_state;

	private DelegateDistrictInfo m_districtInfo;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgImage;

	[AutoBind("./DelegationPanel/PrestigeGroup/RelationGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_repNameText;

	[AutoBind("./DelegationPanel/PrestigeGroup/ReputationGroup/ReputationDenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_maxRepValueText;

	[AutoBind("./DelegationPanel/PrestigeGroup/ReputationGroup/ReputationValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_curRepValueText;

	[AutoBind("./StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_storeBtn;

	[AutoBind("./MapNameGroup/MapNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mapNameText;

	[AutoBind("./DelegationPanel/PrestigeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_prestigeGroup;

	public EState state => m_state;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_explainButton.onClick.AddListener(OnExplainBtnClicked);
		m_storeBtn.onClick.AddListener(OnStoreBtnClicked);
	}

	private void OnReturnBtnClicked()
	{
		if (actionOnHandleReturn != null)
		{
			actionOnHandleReturn();
		}
	}

	private void OnExplainBtnClicked()
	{
		if (actionOnExplainBtnClicked != null)
		{
			actionOnExplainBtnClicked();
		}
	}

	private void OnStoreBtnClicked()
	{
		if (actionOnStoreBtnClicked != null)
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_JiaoYiWindow_Show");
			actionOnStoreBtnClicked(m_districtInfo);
		}
	}

	public void SetState(EState p1, bool p2 = false)
	{
		m_state = p1;
		string stateName = GetStateName(p1);
		if (!string.IsNullOrEmpty(stateName))
		{
			m_mainStateCtrl.SetToUIStateExtra(stateName, p2);
		}
	}

	public void UpdateView(DelegateDistrictInfo p1)
	{
		m_districtInfo = p1;
		m_bgImage.sprite = AssetUtility.GetSprite(p1.configInfo.BackgroundPath);
		m_mapNameText.text = p1.configInfo.Name;
		m_repNameText.text = p1.prestigeInfo.Name;
		int prestigeValue = p1.prestigeValue;
		int num = ((p1.prestigeInfo != null) ? p1.prestigeInfo.MaxValue : 0);
		m_curRepValueText.text = prestigeValue.ToString();
		m_maxRepValueText.text = num.ToString();
		m_storeBtn.SetActiveSafely(p1.hasPrestige);
		m_prestigeGroup.SetActiveSafely(p1.hasPrestige);
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Show => "Show", 
			EState.List => "HeroListToDelegation", 
			EState.Hero => "DelegationToHeroList", 
			_ => string.Empty, 
		};
	}
}
