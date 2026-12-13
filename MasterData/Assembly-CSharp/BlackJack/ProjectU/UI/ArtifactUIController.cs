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

	public WeaponInfo WeaponInfo => StaticActor._0024HMd();

	public event Action<ArtifactItemBaseUIController> EventOnItemClick;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "ShowFirst", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(StaticActor _1, CharacterMode _1)
	{
		m_charId = _1._0024MIC();
		StaticActor = _1;
		UpdateItems();
		m_charSwitchButton.SetActiveSafely(_1 == CharacterMode.MyCharacter);
		m_qirenTxt.text = BagUtilty.GetItemNum(402022001, ItemType.ItemType_Material).ToString();
		SpecificMaterialUtility.HaveExclusiveDivineWeaponMaterial(m_charId, out var _2, out var _3);
		if (_3 != null && _3.Length != 0)
		{
			m_qirenZhuanShuBtn.SetActiveSafely(_1: true);
			if (_3.Length != 0)
			{
				m_qirenZhuanShuImg.SetSpriteSafely(UIUtility.GetItemIcon(_3[0], ItemType.ItemType_Item));
			}
			m_qirenZhuanShuTxt.SetTextSafely(_2);
		}
		else
		{
			m_qirenZhuanShuBtn.SetActiveSafely(_1: false);
		}
	}

	public void ShowOpeningState(ConfigDataDivineWeaponEnhanceUnitInfo _1, Action<ConfigDataDivineWeaponEnhanceUnitInfo> _1)
	{
		ArtifactItemBaseUIController artifactItemBaseUIController = null;
		foreach (ArtifactItemBaseUIController item in m_listCtrl)
		{
			if (item.UnitInfoConf.Equals(_1))
			{
				artifactItemBaseUIController = item;
				break;
			}
		}
		if (m_mainItemCtrl.UnitInfoConf.Equals(_1))
		{
			artifactItemBaseUIController = m_mainItemCtrl;
		}
		m_tmpUnitConf = _1;
		m_tmpCtrl = artifactItemBaseUIController;
		if (artifactItemBaseUIController != null)
		{
			artifactItemBaseUIController.ShowOpeningState(_1, _1);
		}
		else
		{
			_1?.Invoke(_1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainItemCtrl = GameObjectUtility.AddControllerToGameObject<ArtifactMainItemUIController>(m_slotCenter.gameObject);
		m_mainItemCtrl.EventOnItemClick = CtrlOnEventOnItemClick;
		m_slotSmall.SetActiveSafely(_1: false);
		m_slotBig.SetActiveSafely(_1: false);
		m_scrollViewGroupNew.Init(m_bgScrollView, m_bgContent, m_detail.transform);
		m_grayArr = new GameObject[3] { m_lineGrayGroup1, m_lineGrayGroup2, m_lineGrayGroup3 };
		m_objArr = new GameObject[3] { m_lineGroup1, m_lineGroup2, m_lineGroup3 };
		m_effObjArr = new GameObject[3] { m_effectLineGroup1, m_effectLineGroup2, m_effectLineGroup3 };
		m_showEndButton.SetActiveSafely(_1: false);
		m_qirenBtn.onClick.AddListener(OnQirenBtnClick);
		m_qirenZhuanShuBtn.onClick.AddListener(OnQirenBtnClick);
	}

	public void SetBgScrollNormationEnable(bool _1)
	{
		m_scrollViewGroupNew.EnableBgScrollRectNormal = _1;
	}

	private void UpdateItems()
	{
		Dictionary<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> enhanceGroupInfoDic = StaticActor._0024tNd()._0024uld().EnhanceGroupInfoDic;
		if (enhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, out var value) && value.Count > 0)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value.get_Item(0);
			m_mainItemCtrl.ShowItem(configDataDivineWeaponEnhanceUnitInfo, StaticActor);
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

	private void UpdateGroupInfo(List<ConfigDataDivineWeaponEnhanceUnitInfo> _1, GameObject _1, int _1)
	{
		List<ConfigDataDivineWeaponEnhanceUnitInfo> list = new List<ConfigDataDivineWeaponEnhanceUnitInfo>();
		list.AddRange(_1);
		list.Sort(FrameListItemCompare);
		UpdateSingleGroup(_1, list, _1);
	}

	private int FrameListItemCompare(ConfigDataDivineWeaponEnhanceUnitInfo _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		int num = _1.Index - _1.Index;
		int result = _1.ID - _1.ID;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	private void UpdateSingleGroup(int _1, List<ConfigDataDivineWeaponEnhanceUnitInfo> _1, GameObject _1)
	{
		int childCount = _1.transform.childCount;
		for (int i = 0; i < _1.Count && i < childCount; i++)
		{
			Transform child = _1.transform.GetChild(i);
			bool _2 = false;
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = _1.get_Item(i);
			ArtifactItemBaseUIController artifactItemBaseUIController = CreateOrGetItemCtrlByUnitId(configDataDivineWeaponEnhanceUnitInfo, child.gameObject, _1, ref _2);
			artifactItemBaseUIController.ShowItem(configDataDivineWeaponEnhanceUnitInfo, StaticActor);
			ShowLineOpen(_1, i, artifactItemBaseUIController.GetEnhanceUnitInfoLevel() > 0);
			if (_2)
			{
				artifactItemBaseUIController.EventOnItemClick = CtrlOnEventOnItemClick;
			}
			m_listCtrl.Add(artifactItemBaseUIController);
		}
	}

	private ArtifactItemBaseUIController CreateOrGetItemCtrlByUnitId(ConfigDataDivineWeaponEnhanceUnitInfo _1, GameObject _1, int _1, ref bool _1)
	{
		_1 = false;
		ArtifactItemBaseUIController artifactItemBaseUIController = null;
		artifactItemBaseUIController = _1.GetComponentInChildren<ArtifactItemBaseUIController>();
		if (artifactItemBaseUIController != null)
		{
			return artifactItemBaseUIController;
		}
		_1 = true;
		DivineWeaponEnhanceUnitType unitType = _1.UnitType;
		if (unitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			return CreateItem<ArtifactItemSmallUIController>(GetSlotObj(_1, unitType), _1, _1);
		}
		return CreateItem<ArtifactItemBigUIController>(GetSlotObj(_1, unitType), _1, _1);
	}

	private T CreateItem<T>(GameObject _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, GameObject _1) where T : ArtifactItemBaseUIController
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(_1);
		T result = GameObjectUtility.AddControllerToGameObject<T>(gameObject);
		gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		return result;
	}

	private GameObject GetSlotObj(int _1, DivineWeaponEnhanceUnitType _1)
	{
		if (_1 == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			return _1 switch
			{
				0 => m_slotSmallBlue.gameObject, 
				1 => m_slotSmallYellow.gameObject, 
				_ => m_slotSmallRed.gameObject, 
			};
		}
		return _1 switch
		{
			0 => m_slotBigBlue.gameObject, 
			1 => m_slotBigYellow.gameObject, 
			_ => m_slotBigRed.gameObject, 
		};
	}

	private void CtrlOnEventOnItemClick(ArtifactItemBaseUIController _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}

	private void ShowLineOpen(int _1, int _1, bool _1)
	{
		m_lineGrayContent.SetActiveSafely(_1: true);
		m_lineColorGroup.SetActiveSafely(_1: true);
		if (_1 < 2)
		{
			SetLineGroupIndexOpen(_1, _1, _1);
		}
		else if (_1 == 2)
		{
			SetLineGroupIndexOpen(_1, _1, _1);
			SetLineGroupIndexOpen(_1, _1 + 1, _1);
		}
		else
		{
			SetLineGroupIndexOpen(_1, _1 + 1, _1);
		}
	}

	private void SetLineGroupIndexOpen(int _1, int _1, bool _1)
	{
		if (_1 >= m_grayArr.Length)
		{
			Debug.LogError("In ShowLineGroup, error !!!");
			return;
		}
		GameObject gameObject = m_grayArr[_1];
		GameObject gameObject2 = m_objArr[_1];
		GameObject gameObject3 = m_effObjArr[_1];
		if (_1 >= gameObject.transform.childCount)
		{
			Debug.Log("In ShowLineGroup, ShowLineGroup  !!!");
			return;
		}
		Transform child = gameObject.transform.GetChild(_1);
		Transform child2 = gameObject2.transform.GetChild(_1);
		Transform child3 = gameObject3.transform.GetChild(_1);
		child.SetActiveSafely(!_1);
		child2.SetActiveSafely(_1);
		child3.SetActiveSafely(_1);
	}

	private void OnQirenBtnClick()
	{
		SpecificMaterialListUITask.StartUITask(m_charId, SpecificMaterialType.QiRenShi);
	}
}
