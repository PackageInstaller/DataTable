using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyTrophyUIController : UIControllerBase
{
	private BadgeType m_selectType;

	private List<int> m_typeMissionSetIds = new List<int>();

	private GameObjectPool<TianDiJourneyTrophyBigItemUIController> m_wholeItemPool;

	private GameObjectPool<TianDiJourneyTrophyItemUIController> m_detailItemPool;

	private TianDiJourneyTrophyTotalItemUIController m_totalCtrl;

	private TianDiJourneyTrophyBigItemUIController m_bigItemCtrl;

	private TianDiJourneyTrophyItemPartTipUIController m_tipCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./TravelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_travelBtn;

	[AutoBind("./LittleTip", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_trophyTip;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup/FriendToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_totalBtn;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup/GrowToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_growBtn;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup/GombatToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_combatBtn;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup/AthleticsToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_areaBtn;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup/CollectionToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_collectionBtn;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup/ActivityToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activityBtn;

	[AutoBind("./BadgeListPanel/Margin/DetailWhole/TitleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wholeItem;

	[AutoBind("./BadgeListPanel/Margin/DetailWhole/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_wholeScroll;

	[AutoBind("./BadgeListPanel/Margin/DetailGrow/ItemLittle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailItem;

	[AutoBind("./BadgeListPanel/Margin/DetailGrow/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_detailScroll;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_totalCtrl = GameObjectUtility.AddControllerToGameObject<TianDiJourneyTrophyTotalItemUIController>(m_wholeItem);
		m_bigItemCtrl = GameObjectUtility.AddControllerToGameObject<TianDiJourneyTrophyBigItemUIController>(m_detailItem);
		m_tipCtrl = GameObjectUtility.AddControllerToGameObject<TianDiJourneyTrophyItemPartTipUIController>(m_trophyTip.gameObject);
		PointDescComponent pointDescComponent = m_trophyTip.gameObject.AddComponent<PointDescComponent>();
		pointDescComponent.SetGameObject(m_trophyTip.gameObject, p2: false);
		pointDescComponent.EventOnClose += OnCloseTipBtnClick;
		Transform child = m_wholeScroll.content.GetChild(0);
		child.SetActiveSafely(p2: false);
		m_wholeItemPool = new GameObjectPool<TianDiJourneyTrophyBigItemUIController>();
		m_wholeItemPool.Setup(child.gameObject, m_wholeScroll.content.gameObject);
		Transform child2 = m_detailScroll.content.transform.GetChild(0);
		child2.SetActiveSafely(p2: false);
		m_detailItemPool = new GameObjectPool<TianDiJourneyTrophyItemUIController>();
		m_detailItemPool.Setup(child2.gameObject, m_detailScroll.content.gameObject);
		m_totalBtn.GetComponent<ButtonEx>().OnClick.AddListener(OnTotalBtnClick);
		m_growBtn.GetComponent<ButtonEx>().OnClick.AddListener(OnGrowBtnClick);
		m_combatBtn.GetComponent<ButtonEx>().OnClick.AddListener(OnCombatBtnClick);
		m_areaBtn.GetComponent<ButtonEx>().OnClick.AddListener(OnAreaBtnClick);
		m_collectionBtn.GetComponent<ButtonEx>().OnClick.AddListener(OnCollectionBtnClick);
		m_activityBtn.GetComponent<ButtonEx>().OnClick.AddListener(OnActivityBtnClick);
	}

	public UIProcess CreateEffect(string p1)
	{
		return new CommonUIStateEffectProcess(new UIPlayingEffectInfo(m_stateCtrl, p1), UIProcess.ProcessExecMode.Parallel);
	}

	public void UpdateView(bool p1)
	{
		if (p1)
		{
			OnTotalBtnClick();
		}
		UpdateViewImp();
	}

	private void OnTotalBtnClick()
	{
		OnTypeBtnClick(BadgeType.BadgeType_None);
	}

	private void OnGrowBtnClick()
	{
		OnTypeBtnClick(BadgeType.BadgeType_GrowUp);
	}

	private void OnCombatBtnClick()
	{
		OnTypeBtnClick(BadgeType.BadgeType_Campaign);
	}

	private void OnAreaBtnClick()
	{
		OnTypeBtnClick(BadgeType.BadgeType_Arena);
	}

	private void OnCollectionBtnClick()
	{
		OnTypeBtnClick(BadgeType.BadgeType_Collection);
	}

	private void OnActivityBtnClick()
	{
		OnTypeBtnClick(BadgeType.BadgeType_Activity);
	}

	private void OnTypeBtnClick(BadgeType p1)
	{
		Debug.Log("TianDiJourneyTrophy ChangeType selectType=" + p1);
		m_selectType = p1;
		m_detailScroll.verticalNormalizedPosition = 1f;
		UpdateViewImp();
	}

	private void OnCloseTipBtnClick()
	{
		m_tipCtrl.m_stateCtrl.SetToUIStateExtra("Close");
	}

	private void UpdateViewImp()
	{
		m_totalBtn.SetToUIStateExtra((m_selectType == BadgeType.BadgeType_None) ? "Selected" : "Normal");
		m_growBtn.SetToUIStateExtra((m_selectType == BadgeType.BadgeType_GrowUp) ? "Selected" : "Normal");
		m_combatBtn.SetToUIStateExtra((m_selectType == BadgeType.BadgeType_Campaign) ? "Selected" : "Normal");
		m_areaBtn.SetToUIStateExtra((m_selectType == BadgeType.BadgeType_Arena) ? "Selected" : "Normal");
		m_collectionBtn.SetToUIStateExtra((m_selectType == BadgeType.BadgeType_Collection) ? "Selected" : "Normal");
		m_activityBtn.SetToUIStateExtra((m_selectType == BadgeType.BadgeType_Activity) ? "Selected" : "Normal");
		m_switchCtrl.SetToUIStateExtra((m_selectType == BadgeType.BadgeType_None) ? "Whole" : "Other");
		if (m_selectType == BadgeType.BadgeType_None)
		{
			ConfigDataBadgeTypeInfo trophyConfigInfo = TianDiJourneyTrophyUITask.GetTrophyConfigInfo();
			m_wholeItemPool.Deactive();
			for (int i = 0; i < trophyConfigInfo.MissionSets.Count; i++)
			{
				TianDiJourneyTrophyBigItemUIController component = m_wholeItemPool.Allocate(out var p).GetComponent<TianDiJourneyTrophyBigItemUIController>();
				if (p)
				{
					component.SetButtonListener(OnTypeBtnClick);
				}
				component.UpdateView(trophyConfigInfo.SubTypes.get_Item(i), trophyConfigInfo.MissionSets.get_Item(i), OnItemPartBtnClick);
			}
			m_totalCtrl.UpdateView();
		}
		else
		{
			int trophyTypeMissionSetId = GetTrophyTypeMissionSetId(m_selectType);
			List<int> trophyTypeSubMissionSetIds = GetTrophyTypeSubMissionSetIds(m_selectType);
			m_detailItemPool.Deactive();
			for (int j = 0; j < trophyTypeSubMissionSetIds.Count; j++)
			{
				m_detailItemPool.Allocate(out var _).GetComponent<TianDiJourneyTrophyItemUIController>().UpdateView(m_selectType, trophyTypeSubMissionSetIds.get_Item(j), OnItemPartBtnClick);
			}
			m_bigItemCtrl.UpdateView(m_selectType, trophyTypeMissionSetId, OnItemPartBtnClick);
		}
	}

	private int GetTrophyTypeMissionSetId(BadgeType p1)
	{
		ConfigDataBadgeTypeInfo trophyConfigInfo = TianDiJourneyTrophyUITask.GetTrophyConfigInfo();
		for (int i = 0; i < trophyConfigInfo.SubTypes.Count; i++)
		{
			if (trophyConfigInfo.SubTypes.get_Item(i) == p1)
			{
				return trophyConfigInfo.MissionSets.get_Item(i);
			}
		}
		return 0;
	}

	private List<int> GetTrophyTypeSubMissionSetIds(BadgeType p1)
	{
		m_typeMissionSetIds.Clear();
		switch (p1)
		{
		case BadgeType.BadgeType_Activity:
		{
			Dictionary<int, ConfigDataActivityBadgeInfo> allConfigDataActivityBadgeInfo = ConfigDataLoader.Instance.GetAllConfigDataActivityBadgeInfo();
			m_typeMissionSetIds.AddRange(allConfigDataActivityBadgeInfo.Keys);
			break;
		}
		case BadgeType.BadgeType_Arena:
		{
			Dictionary<int, ConfigDataArenaBadgeInfo> allConfigDataArenaBadgeInfo = ConfigDataLoader.Instance.GetAllConfigDataArenaBadgeInfo();
			m_typeMissionSetIds.AddRange(allConfigDataArenaBadgeInfo.Keys);
			break;
		}
		case BadgeType.BadgeType_Campaign:
		{
			Dictionary<int, ConfigDataCampaignBadgeInfo> allConfigDataCampaignBadgeInfo = ConfigDataLoader.Instance.GetAllConfigDataCampaignBadgeInfo();
			m_typeMissionSetIds.AddRange(allConfigDataCampaignBadgeInfo.Keys);
			break;
		}
		case BadgeType.BadgeType_Collection:
		{
			Dictionary<int, ConfigDataCollectionBadgeInfo> allConfigDataCollectionBadgeInfo = ConfigDataLoader.Instance.GetAllConfigDataCollectionBadgeInfo();
			m_typeMissionSetIds.AddRange(allConfigDataCollectionBadgeInfo.Keys);
			break;
		}
		case BadgeType.BadgeType_GrowUp:
		{
			Dictionary<int, ConfigDataGrowUpBadgeInfo> allConfigDataGrowUpBadgeInfo = ConfigDataLoader.Instance.GetAllConfigDataGrowUpBadgeInfo();
			m_typeMissionSetIds.AddRange(allConfigDataGrowUpBadgeInfo.Keys);
			break;
		}
		}
		return m_typeMissionSetIds;
	}

	private void OnItemPartBtnClick(BadgeType p1, int p2, Vector3 p3)
	{
		RectTransform component = m_trophyTip.transform.parent.GetComponent<RectTransform>();
		Vector3 vector = component.worldToLocalMatrix.MultiplyPoint3x4(p3);
		Vector2 anchoredPosition = new Vector2(vector.x, 0f);
		if (vector.y > 50f)
		{
			anchoredPosition.y = vector.y - (1f - m_trophyTip.pivot.y) * m_trophyTip.rect.height - 20f;
		}
		else
		{
			anchoredPosition.y = vector.y + m_trophyTip.pivot.y * m_trophyTip.rect.height + 20f;
		}
		float num = vector.x - m_trophyTip.rect.width / 2f;
		float num2 = vector.x + m_trophyTip.rect.width / 2f;
		if (num <= component.rect.min.x)
		{
			anchoredPosition.x += component.rect.min.x - num;
		}
		if (num2 >= component.rect.max.x)
		{
			anchoredPosition.x -= num2 - component.rect.max.x;
		}
		m_trophyTip.anchoredPosition = anchoredPosition;
		m_tipCtrl.m_stateCtrl.SetToUIStateExtra("Show");
		m_tipCtrl.UpdateView(p1, p2);
	}
}
