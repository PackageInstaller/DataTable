using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactUIController : UIControllerBase
{
	public ConfigDataDivineWeaponEnhanceUnitInfo m_tmpUnitConf;

	public ArtifactItemBaseUIController m_tmpCtrl;

	private GameObject[] m_grayArr;

	private GameObject[] m_objArr;

	private GameObject[] m_effObjArr;

	private int m_charId;

	private List<ArtifactItemBaseUIController> m_listCtrl = new List<ArtifactItemBaseUIController>();

	private ArtifactMainItemUIController m_mainItemCtrl;

	public const string ParamSlotDummy = "SlotDummy";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ScrollView/BgScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bgScrollView;

	[AutoBind("./ScrollView/BgScrollView/Viewport/Content/BgContent", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bgContent;

	[AutoBind("./ScrollView/ScrollViewGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public ArtifactScrollRect m_scrollViewGroupNew;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contect;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charSwitchButton;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/SlotCenter", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotCenter;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefab;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotSmallBlue", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotSmall;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotBigBlue", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotBig;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotBigBlue", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotBigBlue;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotBigRed", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotBigRed;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotBigYellow", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotBigYellow;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotSmallBlue", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotSmallBlue;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotSmallRed", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotSmallRed;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/Prefab/SlotSmallYellow", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_slotSmallYellow;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/SlotDummyGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group1;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/SlotDummyGroup/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group2;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/SlotDummyGroup/Group3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group3;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGrayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGrayContent;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGrayGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGrayGroup1;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGrayGroup/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGrayGroup2;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGrayGroup/Group3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGrayGroup3;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineColorGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineColorGroup;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineColorGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup1;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineColorGroup/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup2;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineColorGroup/Group3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup3;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectLineContent;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectLineGroup1;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGroup/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectLineGroup2;

	[AutoBind("./ScrollView/ScrollViewGroupNew/Viewport/Contect/Detail/Detail/LineGroup/Group3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectLineGroup3;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_showEndButton;

	[AutoBind("./CurrencyGroup/YunDian", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qirenBtn;

	[AutoBind("./CurrencyGroup/YunDian/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_qirenTxt;

	[AutoBind("./CurrencyGroup/ZhuanShu", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qirenZhuanShuBtn;

	[AutoBind("./CurrencyGroup/ZhuanShu/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qirenZhuanShuImg;

	[AutoBind("./CurrencyGroup/ZhuanShu/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_qirenZhuanShuTxt;

	public StaticActor StaticActor { get; set; }

	public WeaponInfo WeaponInfo => StaticActor._0024JNd();

	public event Action<ArtifactItemBaseUIController> EventOnItemClick;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "ShowFirst", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(StaticActor p1, CharacterMode p2)
	{
		m_charId = p1._0024IJC();
		StaticActor = p1;
		UpdateItems();
		m_charSwitchButton.SetActiveSafely(p2 == CharacterMode.MyCharacter);
		m_qirenTxt.text = BagUtilty.GetItemNum(402022001, ItemType.ItemType_Material).ToString();
		SpecificMaterialUtility.HaveExclusiveDivineWeaponMaterial(m_charId, out var p3, out var p4);
		if (p4 != null && p4.Length != 0)
		{
			m_qirenZhuanShuBtn.SetActiveSafely(p2: true);
			if (p4.Length != 0)
			{
				m_qirenZhuanShuImg.SetSpriteSafely(UIUtility.GetItemIcon(p4[0], ItemType.ItemType_Item));
			}
			m_qirenZhuanShuTxt.SetTextSafely(p3);
		}
		else
		{
			m_qirenZhuanShuBtn.SetActiveSafely(p2: false);
		}
	}

	public void ShowOpeningState(ConfigDataDivineWeaponEnhanceUnitInfo p1, Action<ConfigDataDivineWeaponEnhanceUnitInfo> p2)
	{
		ArtifactItemBaseUIController artifactItemBaseUIController = null;
		foreach (ArtifactItemBaseUIController item in m_listCtrl)
		{
			if (item.UnitInfoConf.Equals(p1))
			{
				artifactItemBaseUIController = item;
				break;
			}
		}
		if (m_mainItemCtrl.UnitInfoConf.Equals(p1))
		{
			artifactItemBaseUIController = m_mainItemCtrl;
		}
		m_tmpUnitConf = p1;
		m_tmpCtrl = artifactItemBaseUIController;
		if (artifactItemBaseUIController != null)
		{
			artifactItemBaseUIController.ShowOpeningState(p2, p1);
		}
		else
		{
			p2?.Invoke(p1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainItemCtrl = GameObjectUtility.AddControllerToGameObject<ArtifactMainItemUIController>(m_slotCenter.gameObject);
		m_mainItemCtrl.EventOnItemClick = CtrlOnEventOnItemClick;
		m_slotSmall.SetActiveSafely(p2: false);
		m_slotBig.SetActiveSafely(p2: false);
		m_scrollViewGroupNew.Init(m_bgScrollView, m_bgContent, m_detail.transform);
		m_grayArr = new GameObject[3] { m_lineGrayGroup1, m_lineGrayGroup2, m_lineGrayGroup3 };
		m_objArr = new GameObject[3] { m_lineGroup1, m_lineGroup2, m_lineGroup3 };
		m_effObjArr = new GameObject[3] { m_effectLineGroup1, m_effectLineGroup2, m_effectLineGroup3 };
		m_showEndButton.SetActiveSafely(p2: false);
		m_qirenBtn.onClick.AddListener(OnQirenBtnClick);
		m_qirenZhuanShuBtn.onClick.AddListener(OnQirenBtnClick);
	}

	public void SetBgScrollNormationEnable(bool p1)
	{
		m_scrollViewGroupNew.EnableBgScrollRectNormal = p1;
	}

	private void UpdateItems()
	{
		Dictionary<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> enhanceGroupInfoDic = StaticActor._0024vOd()._0024wmd().EnhanceGroupInfoDic;
		if (enhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, out var value) && value.Count > 0)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo p = value.get_Item(0);
			m_mainItemCtrl.ShowItem(p, StaticActor);
		}
		m_listCtrl.Clear();
		int num = 0;
		GameObject[] array = new GameObject[3] { m_group1, m_group2, m_group3 };
		new List<ConfigDataDivineWeaponEnhanceUnitInfo>();
		if (enhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Defense, out value))
		{
			UpdateGroupInfo(value, array[num], num);
			num++;
		}
		if (enhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_HP, out value))
		{
			UpdateGroupInfo(value, array[num], num);
			num++;
		}
		if (enhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack, out value))
		{
			UpdateGroupInfo(value, array[num], num);
			num++;
		}
		else if (enhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Magic, out value))
		{
			UpdateGroupInfo(value, array[num], num);
			num++;
		}
	}

	private void UpdateGroupInfo(List<ConfigDataDivineWeaponEnhanceUnitInfo> p1, GameObject p2, int p3)
	{
		List<ConfigDataDivineWeaponEnhanceUnitInfo> list = new List<ConfigDataDivineWeaponEnhanceUnitInfo>();
		list.AddRange(p1);
		list.Sort(FrameListItemCompare);
		UpdateSingleGroup(p3, list, p2);
	}

	private int FrameListItemCompare(ConfigDataDivineWeaponEnhanceUnitInfo p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		int num = p1.Index - p2.Index;
		int result = p1.ID - p2.ID;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	private void UpdateSingleGroup(int p1, List<ConfigDataDivineWeaponEnhanceUnitInfo> p2, GameObject p3)
	{
		int childCount = p3.transform.childCount;
		for (int i = 0; i < p2.Count && i < childCount; i++)
		{
			Transform child = p3.transform.GetChild(i);
			bool p4 = false;
			ConfigDataDivineWeaponEnhanceUnitInfo p5 = p2.get_Item(i);
			ArtifactItemBaseUIController artifactItemBaseUIController = CreateOrGetItemCtrlByUnitId(p5, child.gameObject, p1, ref p4);
			artifactItemBaseUIController.ShowItem(p5, StaticActor);
			ShowLineOpen(p1, i, artifactItemBaseUIController.GetEnhanceUnitInfoLevel() > 0);
			if (p4)
			{
				artifactItemBaseUIController.EventOnItemClick = CtrlOnEventOnItemClick;
			}
			m_listCtrl.Add(artifactItemBaseUIController);
		}
	}

	private ArtifactItemBaseUIController CreateOrGetItemCtrlByUnitId(ConfigDataDivineWeaponEnhanceUnitInfo p1, GameObject p2, int p3, ref bool p4)
	{
		p4 = false;
		ArtifactItemBaseUIController artifactItemBaseUIController = null;
		artifactItemBaseUIController = p2.GetComponentInChildren<ArtifactItemBaseUIController>();
		if (artifactItemBaseUIController != null)
		{
			return artifactItemBaseUIController;
		}
		p4 = true;
		DivineWeaponEnhanceUnitType unitType = p1.UnitType;
		if (unitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			return CreateItem<ArtifactItemSmallUIController>(GetSlotObj(p3, unitType), p1, p2);
		}
		return CreateItem<ArtifactItemBigUIController>(GetSlotObj(p3, unitType), p1, p2);
	}

	private T CreateItem<T>(GameObject p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, GameObject p3) where T : ArtifactItemBaseUIController
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(p1);
		T result = GameObjectUtility.AddControllerToGameObject<T>(gameObject);
		gameObject.transform.SetParent(p3.transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		return result;
	}

	private GameObject GetSlotObj(int p1, DivineWeaponEnhanceUnitType p2)
	{
		if (p2 == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			return p1 switch
			{
				0 => m_slotSmallBlue.gameObject, 
				1 => m_slotSmallYellow.gameObject, 
				_ => m_slotSmallRed.gameObject, 
			};
		}
		return p1 switch
		{
			0 => m_slotBigBlue.gameObject, 
			1 => m_slotBigYellow.gameObject, 
			_ => m_slotBigRed.gameObject, 
		};
	}

	private void CtrlOnEventOnItemClick(ArtifactItemBaseUIController p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
	}

	private void ShowLineOpen(int p1, int p2, bool p3)
	{
		m_lineGrayContent.SetActiveSafely(p2: true);
		m_lineColorGroup.SetActiveSafely(p2: true);
		if (p2 < 2)
		{
			SetLineGroupIndexOpen(p1, p2, p3);
		}
		else if (p2 == 2)
		{
			SetLineGroupIndexOpen(p1, p2, p3);
			SetLineGroupIndexOpen(p1, p2 + 1, p3);
		}
		else
		{
			SetLineGroupIndexOpen(p1, p2 + 1, p3);
		}
	}

	private void SetLineGroupIndexOpen(int p1, int p2, bool p3)
	{
		if (p1 >= m_grayArr.Length)
		{
			Debug.LogError("In ShowLineGroup, error !!!");
			return;
		}
		GameObject gameObject = m_grayArr[p1];
		GameObject gameObject2 = m_objArr[p1];
		GameObject gameObject3 = m_effObjArr[p1];
		if (p2 >= gameObject.transform.childCount)
		{
			Debug.Log("In ShowLineGroup, ShowLineGroup  !!!");
			return;
		}
		Transform child = gameObject.transform.GetChild(p2);
		Transform child2 = gameObject2.transform.GetChild(p2);
		Transform child3 = gameObject3.transform.GetChild(p2);
		child.SetActiveSafely(!p3);
		child2.SetActiveSafely(p3);
		child3.SetActiveSafely(p3);
	}

	private void OnQirenBtnClick()
	{
		SpecificMaterialListUITask.StartUITask(m_charId, SpecificMaterialType.QiRenShi);
	}
}
