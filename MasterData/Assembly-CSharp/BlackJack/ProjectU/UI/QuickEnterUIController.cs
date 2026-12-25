using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class QuickEnterUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_signUIStateCtrl;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickArea;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./Detail/ButtonGroup/UnionButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_unionButton;

	[AutoBind("./Detail/ButtonGroup/WangDingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_wangDingButton;

	[AutoBind("./Detail/ButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeButton;

	[AutoBind("./Detail/ButtonGroup/BagButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bagButton;

	[AutoBind("./Detail/ButtonGroup/BagButton/LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bagBtnState;

	[AutoBind("./Detail/ButtonGroup/CampButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_campButton;

	[AutoBind("./Detail/ButtonGroup/CampButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_campRedMark;

	[AutoBind("./Detail/ButtonGroup/M&RButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_RButton;

	[AutoBind("./Detail/ButtonGroup/FettersButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fettersButton;

	[AutoBind("./Detail/ButtonGroup/FettersButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fetterStateCtrl;

	[AutoBind("./Detail/ButtonGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_summonButton;

	[AutoBind("./Detail/ButtonGroup/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroButton;

	[AutoBind("./Detail/ButtonGroup/ShizhiXiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_riftButton;

	[AutoBind("./Detail/ButtonGroup/ShizhiXiButton/DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_riftDoubleGroup;

	[AutoBind("./Detail/ButtonGroup/YiWenButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_unchartButton;

	[AutoBind("./Detail/ButtonGroup/YiWenButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unchartedBtnRedMark;

	[AutoBind("./Detail/ButtonGroup/YiWenButton/DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unchartDoubleGroup;

	[AutoBind("./Detail/ButtonGroup/JiuYuButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oldRegionButton;

	[AutoBind("./Detail/ButtonGroup/JiuYuButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jianghuRedMark;

	[AutoBind("./Detail/ButtonGroup/BoXunButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_arenaButton;

	[AutoBind("./Detail/ButtonGroup/ZhuLuButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_peakArenaButton;

	[AutoBind("./Detail/ButtonGroup/ZhuLuButton/LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countDownTag;

	[AutoBind("./Detail/ButtonGroup/UnionButton/DynamicRedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dynamicRedPoint;

	[AutoBind("./Detail/ButtonGroup/SouShenButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_souShenButton;

	[AutoBind("./Detail/ButtonGroup/SouShenButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_souShenButtonRedMark;

	[AutoBind("./Detail/ButtonGroup/DelegateButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_delegateButton;

	[AutoBind("./Detail/ButtonGroup/OldWorldButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oldWorldButton;

	[AutoBind("./Detail/ButtonGroup/OldWorldButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_oldWorldRedMark;

	[AutoBind("./Detail/ButtonGroup/ShiLunXingJiButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_shiLunXingJiButton;

	public MultiDropViewCtrl m_unchartMultiDropViewCtrl;

	public MultiDropViewCtrl m_riftMultiDropViewCtrl;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_signUIStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateMainBtnUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		m_campButton.SetActiveSafely(!CampMapTask.IsActive);
		UpdateRedPoint();
		UpdateAllMultiDropMarks();
		if (SpecificMaterialUtility.HaveTimeLimitItemInBag(out var p) && !string.IsNullOrEmpty(p) && p != SpecificMaterialUtility.TimeLimitStateGreen)
		{
			m_bagBtnState.SetActiveSafely(p2: true);
			m_bagBtnState.SetToUIStateExtra(p);
		}
		else
		{
			m_bagBtnState.SetActiveSafely(p2: false);
		}
		PeakArenaUtils.RefreshCountDownTagState(m_countDownTag);
	}

	public void UpdateRedPoint()
	{
		DestinyUIUtility.UpdateAllRedPoint();
		UpdateUnchartRedPoint();
		UpdateGuildRedPoint();
		AppointUtils.UpdateRedPoint();
		UpdateOldWorldRedMark();
		ActivityIntegrationEntryUtility.UpdateStorySummaryRedPoint();
		RedPointComponent[] componentsInChildren = m_buttonGroup.GetComponentsInChildren<RedPointComponent>(includeInactive: true);
		if (componentsInChildren != null)
		{
			RedPointComponent[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i]._0024nPb();
			}
		}
		PlayerRedPointSettingComponent.RefreashSettingRedPoint();
	}

	public void UpdateAllMultiDropMarks()
	{
		UpdateUnchartMultiDropMark();
		UpdateRiftMultiDropMark();
	}

	private void UpdateUnchartRedPoint()
	{
		m_unchartedBtnRedMark.SetActiveSafely(UnchartedUIUtility.NeedShowRootRedMark());
	}

	private void UpdateSouShenEntryRedPoint()
	{
		m_souShenButtonRedMark.SetActiveSafely(GameStaticVar.gamePlayer._0024DVD(GameFunctionType.GameFunctionType_SouShenEntry) && SouShenEntryUITask.HasRootRedPoint());
	}

	private void UpdateGuildRedPoint()
	{
		string p = Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW);
		m_dynamicRedPoint.SetActiveSafely(p2: true);
		if (Singleton<RedPointSystem>.Instance._0024xPb(p) > 0)
		{
			m_dynamicRedPoint.SetActiveSafely(p2: false);
		}
	}

	private void UpdateJiangHuRedPoint()
	{
	}

	private void UpdateUnchartMultiDropMark()
	{
		if (m_unchartMultiDropViewCtrl != null)
		{
			bool item = MultiDropUIHelper.HasAnyUnchartMultiDrop().Item1;
			m_unchartMultiDropViewCtrl.SetActive(item);
		}
	}

	private void UpdateOldWorldRedMark()
	{
		m_oldWorldRedMark.SetActiveSafely(Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC) > 0);
	}

	private void UpdateRiftMultiDropMark()
	{
		if (m_riftMultiDropViewCtrl != null)
		{
			bool item = MultiDropUIHelper.HasAnyRiftMultiDrop().Item1;
			m_riftMultiDropViewCtrl.SetActive(item);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_unchartMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_unchartDoubleGroup);
		m_riftMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_riftDoubleGroup);
	}
}
