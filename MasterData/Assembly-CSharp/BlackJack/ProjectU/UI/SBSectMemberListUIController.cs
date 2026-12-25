using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMemberListUIController : UIControllerBase
{
	private enum DisplayMode
	{
		Normal,
		EditShiFu,
		EditTuDi
	}

	private enum HeroSortType
	{
		Power,
		Rarity,
		Level
	}

	private DisplayMode m_curMode;

	private int m_orderIsAscend = 1;

	private HeroSortType m_currentSortType;

	private readonly List<StaticActor> m_actorList = new List<StaticActor>(128);

	private readonly List<SBSectActorListItemUIController> m_actorCtrlList = new List<SBSectActorListItemUIController>(64);

	private StaticActor m_draggedActor;

	private bool m_isChangedAfterDrag;

	private SBSectActorListItemUIController m_draggedActorItemCtrl;

	private SBSectMemberListItemUIController m_draggedMemberItemCtrl;

	private SBSectMemberListItemUIController m_lastDropMemberItemCtrl;

	private Dictionary<int, int> m_shiFuSlot2CharDic = new Dictionary<int, int>(8);

	private Dictionary<int, int> m_tuDiSlot2CharDic = new Dictionary<int, int>(32);

	private readonly HashSet<int> m_selectedCharIdSet = new HashSet<int>();

	private readonly GameObjectPool<SBSectMemberListItemUIController> m_memberItemPool = new GameObjectPool<SBSectMemberListItemUIController>();

	private Camera m_uiCamera;

	private SBSectActorListItemUIController m_followActorItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Root/LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftGroupStateCtrl;

	[AutoBind("./Root/Bottompanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomGroupStateCtrl;

	[AutoBind("./Root/LeftGroup/InformationGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_infoStateCtrl;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/StarGroup/ActivateStarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/WuNeiGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_innerLevel;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/DressGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equipLevel;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/WeaponForgeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/TotalStarLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalStarLevel;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/WeaponLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponGrade;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/GodWeaponPropertyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_godWeaponProperty;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/GodWeaponSkillGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_godWeaponSkill;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/InsidePowerGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_innerForce;

	[AutoBind("./Root/LeftGroup/InformationGroup/PropertyGroup/3CSkillGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_3cSkill;

	[AutoBind("./Root/LeftGroup/HeroItemGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_actorLoopScrollRect;

	[AutoBind("./Root/LeftGroup/HeroItemGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_actorObjectPool;

	[AutoBind("./Root/LeftGroup/HeroItemGroup/LevelButton/Filter", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sortButton;

	[AutoBind("./Root/LeftGroup/HeroItemGroup/LevelButton/Filter/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortTypeText;

	[AutoBind("./Root/LeftGroup/HeroItemGroup/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_orderButton;

	[AutoBind("./Root/LeftGroup/HeroItemGroup/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_orderStateCtrl;

	[AutoBind("./Root/DraggedActorGroup/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_draggedActorDummy;

	[AutoBind("./Root/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_senderFullStateCtrl;

	[AutoBind("./Root/RightGroup/Top5Group/HeroItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_memberItemTemplate;

	[AutoBind("./Root/RightGroup/Top5Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_senderGroup;

	[AutoBind("./Root/RightGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_receiverGroup;

	[AutoBind("./Root/RightGroup/Top5Group", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_senderGroupStateCtrl;

	[AutoBind("./Root/RightGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_receiverGroupStateCtrl;

	[AutoBind("./Root/RightGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_receiverScrollRect;

	[AutoBind("./Root/Bottompanel/PassSkillButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_senderConfirmButton;

	[AutoBind("./Root/Bottompanel/ReceieveSkillButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_receiverConfirmButton;

	[AutoBind("./Root/Bottompanel/AvailableApprenticeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_otherMemberButton;

	[AutoBind("./Root/RightGroup/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	public event Action EventOnClose;

	public event Action<int> EventOnShowCharacterDetail;

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sortButton.AddClickListener(OnClickSortButton);
		m_orderButton.AddClickListener(OnClickOrderButton);
		m_backButton.AddClickListener(OnClickBack);
		m_senderConfirmButton.AddClickListener(OnClickConfirm);
		m_receiverConfirmButton.AddClickListener(OnClickConfirm);
		m_explainButton.AddClickListener(OnClickExplain);
		PoolInfo poolInfoByName = m_actorObjectPool.GetPoolInfoByName(m_actorLoopScrollRect.prefabPoolName);
		GameObjectUtility.AddControllerToGameObject<SBSectActorListItemUIController>(poolInfoByName.prefab);
		m_followActorItemCtrl = GameObjectInstanteUtil.Instantiate(poolInfoByName.prefab, m_draggedActorDummy).GetComponent<SBSectActorListItemUIController>();
		m_followActorItemCtrl.SetActiveSafely(p2: false);
		poolInfoByName.prefab.SetActiveSafely(p2: false);
		m_actorObjectPool.EventOnPoolObjectCreated += OnCreateActorObject;
		m_actorObjectPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<SBSectMemberListItemUIController>(m_memberItemTemplate);
		m_memberItemPool.Setup(m_memberItemTemplate, m_memberItemTemplate.transform.parent.gameObject);
		m_memberItemTemplate.SetActiveSafely(p2: false);
	}

	public void UpdateView(bool p1)
	{
		if (m_curMode == DisplayMode.Normal)
		{
			UpdateProperties(p1);
			UpdateMemberList(p1);
		}
		else if (m_curMode == DisplayMode.EditShiFu || m_curMode == DisplayMode.EditTuDi)
		{
			UpdateMemberList(p1);
			UpdateActorList(p1);
		}
		UpdateUIState();
	}

	private void UpdateUIState()
	{
		switch (m_curMode)
		{
		case DisplayMode.Normal:
			m_leftGroupStateCtrl.SetToUIStateExtra("InformationGroup", p2: false, p3: false);
			m_bottomGroupStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
			m_senderGroupStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
			m_receiverGroupStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
			break;
		case DisplayMode.EditShiFu:
			m_leftGroupStateCtrl.SetToUIStateExtra("HeroItemGroup_ShiFu", p2: false, p3: false);
			m_bottomGroupStateCtrl.SetToUIStateExtra("EditShiFu", p2: false, p3: false);
			m_senderGroupStateCtrl.SetToUIStateExtra("Block", p2: false, p3: false);
			m_receiverGroupStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
			m_senderGroup.transform.SetAsLastSibling();
			break;
		case DisplayMode.EditTuDi:
			m_leftGroupStateCtrl.SetToUIStateExtra("HeroItemGroup_TuDi", p2: false, p3: false);
			m_bottomGroupStateCtrl.SetToUIStateExtra("EditTuDi", p2: false, p3: false);
			m_senderGroupStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
			m_receiverGroupStateCtrl.SetToUIStateExtra("Block", p2: false, p3: false);
			m_receiverScrollRect.transform.SetAsLastSibling();
			break;
		}
	}

	private void UpdateProperties(bool p1)
	{
		if (!GameStaticVar.gamePlayer._0024tEe())
		{
			m_infoStateCtrl.SetToUIStateExtra("None", p2: false, p3: false);
			return;
		}
		m_infoStateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = GameStaticVar.gamePlayer._0024TEe();
		UIUtility.SetGameObjectChildrenActive(m_starGroup, sBSectCustomizedActorInfo.Star);
		m_levelText.text = sBSectCustomizedActorInfo.Level.ToString();
		m_innerLevel.text = sBSectCustomizedActorInfo.InnerMainLevel.ToString();
		m_equipLevel.text = "+" + (sBSectCustomizedActorInfo.EquipSectionLevel - 1);
		m_weaponLevel.text = sBSectCustomizedActorInfo.WeaponLevel.ToString();
		m_weaponGrade.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_OldRegionTip2), UIUtility.GetChineseNumbers(sBSectCustomizedActorInfo.WeaponGradeLevel + 1));
		m_totalStarLevel.text = sBSectCustomizedActorInfo.StargazingLevel.ToString();
		m_godWeaponProperty.text = sBSectCustomizedActorInfo._0024NLb() + "%";
		int num = 0;
		int[] starCrystal = sBSectCustomizedActorInfo.StarCrystal;
		for (int i = 0; i < starCrystal.Length; i++)
		{
			if (starCrystal[i] > 0)
			{
				num++;
			}
		}
		m_godWeaponSkill.text = num.ToString();
		m_innerForce.text = sBSectCustomizedActorInfo._0024oLb() + "%";
		int num2 = sBSectCustomizedActorInfo._0024OLb();
		m_3cSkill.text = ConfigDataUtils._0024thb(num2 switch
		{
			1 => StringTableId.StringTableId_InnerForceSkill1, 
			0 => StringTableId.StringTableId_InnerForceSkill0, 
			_ => StringTableId.StringTableId_InnerForceSkill2, 
		});
	}

	private void UpdateActorList(bool p1)
	{
		m_actorList.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024hEe())
		{
			if (item is StaticActor staticActor && !m_selectedCharIdSet.Contains(staticActor._0024IJC()))
			{
				m_actorList.Add(staticActor);
			}
		}
		m_orderStateCtrl.SetToUIStateExtra((m_orderIsAscend > 0) ? "Down" : "Up", p2: false, p3: false);
		switch (m_currentSortType)
		{
		case HeroSortType.Power:
			m_actorList.Sort(SortByPower);
			m_sortTypeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HeroSortByPower);
			break;
		case HeroSortType.Rarity:
			m_actorList.Sort(SortByRarity);
			m_sortTypeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HeroSortByRarity);
			break;
		case HeroSortType.Level:
			m_actorList.Sort(SortByLevel);
			m_sortTypeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HeroSortByLevel);
			break;
		}
		m_actorLoopScrollRect.totalCount = m_actorList.Count;
		m_actorLoopScrollRect.RefillCells((!p1) ? m_actorLoopScrollRect.StartItemIndex : 0, p1);
	}

	private void UpdateMemberList(bool p1)
	{
		Action<SBSectMemberListItemUIController> action = (SBSectMemberListItemUIController sBSectMemberListItemUIController3) =>
		{
			sBSectMemberListItemUIController3.Init();
			sBSectMemberListItemUIController3.EventOnItemClick = (Action<SBSectMemberListItemUIController>)Delegate.Combine(sBSectMemberListItemUIController3.EventOnItemClick, new Action<SBSectMemberListItemUIController>(OnClickMemberItem));
			sBSectMemberListItemUIController3.EventOnHeroCheckClick = (Action<SBSectMemberListItemUIController>)Delegate.Combine(sBSectMemberListItemUIController3.EventOnHeroCheckClick, new Action<SBSectMemberListItemUIController>(OnShowCharacterDetail));
			sBSectMemberListItemUIController3.EventOnDrop += OnMemberItemDrop;
			sBSectMemberListItemUIController3.EventOnDragBegin += OnMemberItemDragBegin;
			sBSectMemberListItemUIController3.EventOnDrag += OnMemberItemDrag;
			sBSectMemberListItemUIController3.EventOnDragEnd += OnMemberItemDragEnd;
		};
		m_selectedCharIdSet.Clear();
		if (m_curMode != DisplayMode.EditShiFu)
		{
			GameStaticVar.gamePlayer._0024SEe(ref m_shiFuSlot2CharDic);
		}
		foreach (KeyValuePair<int, int> item in m_shiFuSlot2CharDic)
		{
			m_selectedCharIdSet.Add(item.Value);
		}
		bool flag = true;
		m_memberItemPool.Deactive();
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectShiFuInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectShiFuInfo())
		{
			ConfigDataSelfBuildSectShiFuInfo value = item2.Value;
			SBSectMemberListItemUIController sBSectMemberListItemUIController = m_memberItemPool.Allocate(out var p2, m_senderGroup);
			if (p2)
			{
				action(sBSectMemberListItemUIController);
			}
			int value2 = 0;
			if (!m_shiFuSlot2CharDic.TryGetValue(value.ID, out value2))
			{
				value2 = 0;
			}
			sBSectMemberListItemUIController.SetParentScrollRect(null);
			sBSectMemberListItemUIController.UpdateView(value, value2, p3: true);
			sBSectMemberListItemUIController.SetCheckBtnActive(m_curMode == DisplayMode.Normal);
			sBSectMemberListItemUIController.SetShinyActive(m_curMode == DisplayMode.EditShiFu);
			if (value2 == 0)
			{
				flag = false;
			}
		}
		m_senderFullStateCtrl.SetToUIStateExtra(flag ? "FullMaster" : "Normal");
		GameStaticVar.gamePlayer._0024REe(ref m_tuDiSlot2CharDic);
		foreach (KeyValuePair<int, int> item3 in m_tuDiSlot2CharDic)
		{
			m_selectedCharIdSet.Add(item3.Value);
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectTuDiInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectTuDiInfo())
		{
			ConfigDataSelfBuildSectTuDiInfo value3 = item4.Value;
			SBSectMemberListItemUIController sBSectMemberListItemUIController2 = m_memberItemPool.Allocate(out var p3, m_receiverGroup);
			if (p3)
			{
				action(sBSectMemberListItemUIController2);
			}
			int value4 = 0;
			if (!m_tuDiSlot2CharDic.TryGetValue(value3.ID, out value4))
			{
				value4 = 0;
			}
			sBSectMemberListItemUIController2.SetParentScrollRect(m_receiverScrollRect);
			sBSectMemberListItemUIController2.UpdateView(value3, value4, GameStaticVar.gamePlayer._0024sEe(value3.ID));
			sBSectMemberListItemUIController2.SetCheckBtnActive(m_curMode == DisplayMode.Normal);
			sBSectMemberListItemUIController2.SetShinyActive(m_curMode == DisplayMode.EditTuDi);
		}
		if (p1)
		{
			m_receiverScrollRect.ScrollToTop();
		}
	}

	private bool CheckActorIsCanSelect(StaticActor p1)
	{
		int p2;
		if (m_curMode == DisplayMode.EditShiFu)
		{
			return GameStaticVar.gamePlayer._0024uEe(p1, out p2);
		}
		return true;
	}

	private int SortByPower(StaticActor p1, StaticActor p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		bool flag = CheckActorIsCanSelect(p1);
		bool flag2 = CheckActorIsCanSelect(p2);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		int num = p2._0024AKC() - p1._0024AKC();
		if (num != 0)
		{
			return num * m_orderIsAscend;
		}
		return (p1._0024IJC() - p2._0024IJC()) * m_orderIsAscend;
	}

	private int SortByRarity(StaticActor p1, StaticActor p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		bool flag = CheckActorIsCanSelect(p1);
		bool flag2 = CheckActorIsCanSelect(p2);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		int num = p2._0024aGC() - p1._0024aGC();
		if (num != 0)
		{
			return num * m_orderIsAscend;
		}
		return (p1._0024IJC() - p2._0024IJC()) * m_orderIsAscend;
	}

	private int SortByLevel(StaticActor p1, StaticActor p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		bool flag = CheckActorIsCanSelect(p1);
		bool flag2 = CheckActorIsCanSelect(p2);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		int num = p2._0024WgC() - p1._0024WgC();
		if (num != 0)
		{
			return num * m_orderIsAscend;
		}
		return (p1._0024IJC() - p2._0024IJC()) * m_orderIsAscend;
	}

	private void OnCreateActorObject(string p1, GameObject p2)
	{
		SBSectActorListItemUIController component = p2.gameObject.GetComponent<SBSectActorListItemUIController>();
		component.Init(component);
		component.RegisterItemClickEvent(OnClickActorItem);
		component.RegisterItemNeedFillEvent(OnFillActorItem);
		component.EventOnDragBegin += OnActorItemDragBegin;
		component.EventOnDrag += OnActorItemDrag;
		component.EventOnDragEnd += OnActorItemDragEnd;
		component.SetParentScrollRect(m_actorLoopScrollRect);
		m_actorCtrlList.Add(component);
	}

	private void OnClickActorItem(UIControllerBase p1)
	{
		SBSectActorListItemUIController sBSectActorListItemUIController = p1 as SBSectActorListItemUIController;
		if (sBSectActorListItemUIController == null)
		{
			return;
		}
		if (sBSectActorListItemUIController.IsCanSelect)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectMemberDragTip);
		}
		else if (m_curMode == DisplayMode.EditShiFu)
		{
			if (!GameStaticVar.gamePlayer._0024uEe(sBSectActorListItemUIController.Actor, out var p2))
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectCantBeShiFu);
			}
		}
	}

	private void OnFillActorItem(UIControllerBase p1)
	{
		SBSectActorListItemUIController sBSectActorListItemUIController = p1 as SBSectActorListItemUIController;
		if (!(sBSectActorListItemUIController == null))
		{
			int itemIndex = sBSectActorListItemUIController.ItemIndex;
			if (itemIndex < m_actorList.Count)
			{
				StaticActor p2 = m_actorList.get_Item(itemIndex);
				sBSectActorListItemUIController.UpdateView(p2, CheckActorIsCanSelect(p2));
			}
		}
	}

	private void OnClickMemberItem(SBSectMemberListItemUIController p1)
	{
		if (!p1.IsUnlock && !p1.IsShiFu)
		{
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = SBSectHomeUIUtil.LevelToReputationCnf(p1.TuDiInfo.ReputationLevel);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMemberSlotLock), configDataSBSectReputationInfo.Name + "·" + configDataSBSectReputationInfo.LevelName));
		}
		else if (m_curMode == DisplayMode.Normal)
		{
			if (p1.IsUnlock)
			{
				SwitchToMode(p1.IsShiFu ? DisplayMode.EditShiFu : DisplayMode.EditTuDi);
			}
		}
		else if (p1.CharId > 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectMemberDragTip);
		}
	}

	private void OnShowCharacterDetail(SBSectMemberListItemUIController p1)
	{
		if (EventOnShowCharacterDetail != null && p1.CharId > 0)
		{
			EventOnShowCharacterDetail(p1.CharId);
		}
	}

	private void SwitchToMode(DisplayMode p1)
	{
		if (p1 == m_curMode)
		{
			UpdateView(p1: false);
			return;
		}
		m_curMode = p1;
		if (m_curMode == DisplayMode.Normal)
		{
			UpdateProperties(p1: false);
			UpdateMemberList(p1: false);
		}
		else if (m_curMode == DisplayMode.EditShiFu || m_curMode == DisplayMode.EditTuDi)
		{
			UpdateMemberList(p1: false);
			UpdateActorList(p1: true);
		}
		UpdateUIState();
	}

	private void OnActorItemDragBegin(SBSectActorListItemUIController p1)
	{
		if (m_curMode != DisplayMode.Normal && p1.Actor != null)
		{
			m_uiCamera = null;
			m_isChangedAfterDrag = false;
			m_draggedActor = p1.Actor;
			m_draggedActorItemCtrl = p1;
			m_draggedMemberItemCtrl = null;
			m_lastDropMemberItemCtrl = null;
			m_draggedActorItemCtrl.SetStateOnDrag(p1: true);
			m_followActorItemCtrl.SetActiveSafely(p2: true);
			m_followActorItemCtrl.UpdateView(m_draggedActor, p2: true);
		}
	}

	private void OnActorItemDrag(SBSectActorListItemUIController p1, Vector2 p2)
	{
		if (m_draggedActor != null && m_curMode != DisplayMode.Normal)
		{
			MoveFollowActorItem(p2);
		}
	}

	private void OnActorItemDragEnd(SBSectActorListItemUIController p1)
	{
		if (m_draggedActor != null && m_curMode != DisplayMode.Normal)
		{
			m_draggedActor = null;
			m_followActorItemCtrl.SetActiveSafely(p2: false);
			if (m_isChangedAfterDrag)
			{
				OnChangedAfterDrag();
			}
			else
			{
				m_draggedActorItemCtrl.SetStateOnDrag(p1: false);
			}
		}
	}

	private void OnChangedAfterDrag()
	{
		if (m_curMode == DisplayMode.EditShiFu)
		{
			UpdateView(p1: false);
		}
	}

	private void OnMemberItemDrop(SBSectMemberListItemUIController p1)
	{
		if (m_draggedActor == null)
		{
			return;
		}
		m_lastDropMemberItemCtrl = p1;
		if (m_draggedActor._0024IJC() != p1.CharId)
		{
			m_isChangedAfterDrag = true;
			ChangeSlotCharId(p1.SlotId, m_draggedActor._0024IJC());
			if (m_curMode == DisplayMode.EditShiFu && m_draggedMemberItemCtrl != null)
			{
				ChangeSlotCharId(m_draggedMemberItemCtrl.SlotId, p1.CharId);
			}
		}
	}

	private void OnMemberItemDragBegin(SBSectMemberListItemUIController p1)
	{
		if (m_curMode != DisplayMode.Normal && !((m_curMode == DisplayMode.EditShiFu) ^ p1.IsShiFu) && p1.Actor != null)
		{
			m_uiCamera = null;
			m_isChangedAfterDrag = false;
			m_draggedActor = p1.Actor;
			m_draggedActorItemCtrl = null;
			m_draggedMemberItemCtrl = p1;
			m_lastDropMemberItemCtrl = null;
			m_draggedMemberItemCtrl.SetStateOnDrag(p1: true);
			m_followActorItemCtrl.SetActiveSafely(p2: true);
			m_followActorItemCtrl.UpdateView(m_draggedActor, p2: true);
		}
	}

	private void OnMemberItemDrag(SBSectMemberListItemUIController p1, Vector2 p2)
	{
		if (m_draggedActor != null && m_curMode != DisplayMode.Normal && !((m_curMode == DisplayMode.EditShiFu) ^ p1.IsShiFu))
		{
			MoveFollowActorItem(p2);
		}
	}

	private void OnMemberItemDragEnd(SBSectMemberListItemUIController p1)
	{
		if (m_draggedActor != null && m_curMode != DisplayMode.Normal && !((m_curMode == DisplayMode.EditShiFu) ^ p1.IsShiFu))
		{
			m_draggedActor = null;
			m_followActorItemCtrl.SetActiveSafely(p2: false);
			if (m_isChangedAfterDrag)
			{
				OnChangedAfterDrag();
				return;
			}
			if (m_lastDropMemberItemCtrl != null)
			{
				m_draggedMemberItemCtrl.SetStateOnDrag(p1: false);
				return;
			}
			ChangeSlotCharId(m_draggedMemberItemCtrl.SlotId, 0);
			OnChangedAfterDrag();
		}
	}

	private void MoveFollowActorItem(Vector2 p1)
	{
		if (m_draggedActor != null)
		{
			Transform parent = m_draggedActorDummy.parent;
			if (m_uiCamera == null)
			{
				m_uiCamera = GetComponentInParent<Camera>();
			}
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parent.parent as RectTransform, p1, m_uiCamera, out var worldPoint))
			{
				parent.position = worldPoint;
			}
		}
	}

	private void ChangeSlotCharId(int p1, int p2)
	{
		if (m_curMode == DisplayMode.EditShiFu)
		{
			m_shiFuSlot2CharDic.set_Item(p1, p2);
		}
		else if (m_curMode == DisplayMode.EditTuDi)
		{
			new SBSectTuDiChangeReqNetTask(p1, p2).Send((SBSectTuDiChangeReqNetTask sBSectTuDiChangeReqNetTask) =>
			{
				UpdateView(p1: false);
			});
		}
	}

	private void OnClickSortButton()
	{
		m_currentSortType++;
		if (m_currentSortType > HeroSortType.Level)
		{
			m_currentSortType = HeroSortType.Power;
		}
		UpdateActorList(p1: false);
	}

	private void OnClickOrderButton()
	{
		m_orderIsAscend = -m_orderIsAscend;
		UpdateActorList(p1: false);
	}

	private void OnClickBack()
	{
		if (m_curMode == DisplayMode.Normal)
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		}
		else
		{
			SwitchToMode(DisplayMode.Normal);
		}
	}

	private void OnClickConfirm()
	{
		if (m_curMode == DisplayMode.Normal)
		{
			return;
		}
		if (m_curMode == DisplayMode.EditTuDi)
		{
			SwitchToMode(DisplayMode.Normal);
		}
		if (m_curMode != DisplayMode.EditShiFu)
		{
			return;
		}
		new SBSectShiTuRelationReadyReqNetTask(m_shiFuSlot2CharDic).Send((SBSectShiTuRelationReadyReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				SwitchToMode(DisplayMode.Normal);
			}
		});
	}

	private void OnClickExplain()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectMemberList);
	}
}
