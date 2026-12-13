using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiDuelChooseUIController : UIControllerBase
{
	private sealed class SlotView
	{
		public Button Button;

		public CommonUIStateController State;

		public Text NameText;

		public CommonUIStateController QualityState;

		public GameObject SelectImage;

		public Transform SpineRoot;

		public TaiWuXiShuaiCricketSpine CricketSpine;
	}

	public Action ActionOnClose;

	public Action<int> ActionOnSlotClick;

	public Action<long> ActionOnPreview;

	public Action ActionOnMount;

	public Action<TaiWuXiShuaiCricketInfo, GameObject> ActionOnShowDetail;

	private const string StateNormal = "Normal";

	private const string StateEmpty = "Empty";

	private int m_activeSlot = -1;

	private long m_focusCricketUid;

	private ScrollRect m_scrollRect;

	private readonly List<SlotView> m_slots = new List<SlotView>();

	private readonly List<TaiWuXiShuaiDuelChooseItemUIController> m_itemCtrls = new List<TaiWuXiShuaiDuelChooseItemUIController>();

	private readonly List<TaiWuXiShuaiCricketInfo> m_availableCrickets = new List<TaiWuXiShuaiCricketInfo>();

	private readonly List<TaiWuXiShuaiCricketInfo> m_selectedCrickets = new List<TaiWuXiShuaiCricketInfo>();

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backgroundButton;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./Root/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mountButton;

	[AutoBind("./Root/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scrollView;

	[AutoBind("./Root/ScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_viewport;

	[AutoBind("./Root/ScrollView/Viewport/Contect", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_content;

	[AutoBind("./Root/ScrollView/Viewport/Contect/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemTemplate;

	[AutoBind("./Root/ScrollView/Viewport/Contect/Item/Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_spineParent;

	[AutoBind("./Root/LeftGroup/Top", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_topSlotButton;

	[AutoBind("./Root/LeftGroup/Top", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_topSlotState;

	[AutoBind("./Root/LeftGroup/Top/NameGroup/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_topSlotNameText;

	[AutoBind("./Root/LeftGroup/Top/NameGroup/Group/Quality", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_topSlotQualityState;

	[AutoBind("./Root/LeftGroup/Top/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_topSlotSelectImage;

	[AutoBind("./Root/LeftGroup/Top/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_topSlotSpineRoot;

	[AutoBind("./Root/LeftGroup/Middle", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_middleSlotButton;

	[AutoBind("./Root/LeftGroup/Middle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_middleSlotState;

	[AutoBind("./Root/LeftGroup/Middle/NameGroup/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_middleSlotNameText;

	[AutoBind("./Root/LeftGroup/Middle/NameGroup/Group/Quality", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_middleSlotQualityState;

	[AutoBind("./Root/LeftGroup/Middle/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_middleSlotSelectImage;

	[AutoBind("./Root/LeftGroup/Middle/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_middleSlotSpineRoot;

	[AutoBind("./Root/LeftGroup/Bottom", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_bottomSlotButton;

	[AutoBind("./Root/LeftGroup/Bottom", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bottomSlotState;

	[AutoBind("./Root/LeftGroup/Bottom/NameGroup/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bottomSlotNameText;

	[AutoBind("./Root/LeftGroup/Bottom/NameGroup/Group/Quality", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bottomSlotQualityState;

	[AutoBind("./Root/LeftGroup/Bottom/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bottomSlotSelectImage;

	[AutoBind("./Root/LeftGroup/Bottom/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_bottomSlotSpineRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnCloseButtonClick);
		m_topSlotButton.onClick.AddListener(OnTopSlotButtonClick);
		m_middleSlotButton.onClick.AddListener(OnMiddleSlotButtonClick);
		m_bottomSlotButton.onClick.AddListener(OnBottomSlotButtonClick);
		m_mountButton.onClick.AddListener(OnMountButtonClick);
		m_backgroundButton.onClick.AddListener(OnCloseButtonClick);
		m_slots.Add(CreateSlotView(m_topSlotButton, m_topSlotState, m_topSlotNameText, m_topSlotQualityState, m_topSlotSelectImage, m_topSlotSpineRoot));
		m_slots.Add(CreateSlotView(m_middleSlotButton, m_middleSlotState, m_middleSlotNameText, m_middleSlotQualityState, m_middleSlotSelectImage, m_middleSlotSpineRoot));
		m_slots.Add(CreateSlotView(m_bottomSlotButton, m_bottomSlotState, m_bottomSlotNameText, m_bottomSlotQualityState, m_bottomSlotSelectImage, m_bottomSlotSpineRoot));
		m_itemTemplate.SetActiveSafely(_1: false);
		gameObject.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		m_backButton.onClick.RemoveListener(OnCloseButtonClick);
		m_topSlotButton.onClick.RemoveListener(OnTopSlotButtonClick);
		m_middleSlotButton.onClick.RemoveListener(OnMiddleSlotButtonClick);
		m_bottomSlotButton.onClick.RemoveListener(OnBottomSlotButtonClick);
		m_mountButton.onClick.RemoveListener(OnMountButtonClick);
		m_backgroundButton.onClick.RemoveListener(OnCloseButtonClick);
		foreach (TaiWuXiShuaiDuelChooseItemUIController itemCtrl in m_itemCtrls)
		{
			itemCtrl.ActionOnClick = null;
			itemCtrl.Clear();
			UnityEngine.Object.Destroy(itemCtrl.gameObject);
		}
		m_itemCtrls.Clear();
		DeSpawnSpine();
		ActionOnClose = null;
		ActionOnSlotClick = null;
		ActionOnPreview = null;
		ActionOnMount = null;
		ActionOnShowDetail = null;
		base.Clear();
	}

	public void DeSpawnSpine()
	{
		foreach (TaiWuXiShuaiDuelChooseItemUIController itemCtrl in m_itemCtrls)
		{
			itemCtrl?.DeSpawnSpine();
		}
		foreach (SlotView slot in m_slots)
		{
			if (slot != null && !(slot.CricketSpine == null))
			{
				TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(null, slot.CricketSpine.transform);
				slot.CricketSpine = null;
			}
		}
	}

	public void Show(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, int _1)
	{
		EnsureSlotSpines();
		gameObject.SetActiveSafely(_1: true);
		m_availableCrickets.Clear();
		m_availableCrickets.AddRange(_1);
		m_selectedCrickets.Clear();
		m_selectedCrickets.AddRange(_1);
		bool flag = m_activeSlot != _1;
		m_activeSlot = Mathf.Clamp(_1, 0, m_slots.Count - 1);
		if (flag || FindAvailableCricket(m_focusCricketUid) == null)
		{
			m_focusCricketUid = 0L;
		}
		RefreshSlots();
		RefreshItems();
		RefreshMountButton();
	}

	public void ResetSelectionState()
	{
		m_activeSlot = -1;
		m_focusCricketUid = 0L;
	}

	private static SlotView CreateSlotView(Button _1, CommonUIStateController _1, Text _1, CommonUIStateController _1, GameObject _1, Transform _1)
	{
		return new SlotView
		{
			Button = _1,
			State = _1,
			NameText = _1,
			QualityState = _1,
			SelectImage = _1,
			SpineRoot = _1
		};
	}

	private void EnsureSlotSpines()
	{
		foreach (SlotView slot in m_slots)
		{
			if (!(slot.CricketSpine != null))
			{
				TaiWuXiShuaiCricketSpine taiWuXiShuaiCricketSpine = TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(slot.SpineRoot);
				taiWuXiShuaiCricketSpine.SetActiveSafely(_1: true);
				slot.CricketSpine = taiWuXiShuaiCricketSpine.GetComponent<TaiWuXiShuaiCricketSpine>();
			}
		}
	}

	private void RefreshSlots()
	{
		for (int i = 0; i < m_slots.Count; i++)
		{
			SlotView slotView = m_slots.get_Item(i);
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = ((i < m_selectedCrickets.Count) ? m_selectedCrickets.get_Item(i) : null);
			slotView.Button.interactable = true;
			slotView.State.SetToUIStateExtra((taiWuXiShuaiCricketInfo == null) ? "Empty" : "Normal");
			slotView.SelectImage.SetActiveSafely(i == m_activeSlot);
			slotView.CricketSpine.gameObject.SetActiveSafely(taiWuXiShuaiCricketInfo != null);
			if (taiWuXiShuaiCricketInfo != null)
			{
				slotView.NameText.text = TaiWuXiShuaiUIUtility.GetCricketName(taiWuXiShuaiCricketInfo);
				slotView.QualityState.SetToUIStateExtra(TaiWuXiShuaiUIUtility.GetCricketQualityStateName(taiWuXiShuaiCricketInfo.Grade));
				if (slotView.CricketSpine.SetData(taiWuXiShuaiCricketInfo))
				{
					slotView.CricketSpine.PlayIdle();
				}
			}
		}
	}

	private void RefreshItems()
	{
		EnsureItemCount(m_availableCrickets.Count);
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			bool flag = i < m_availableCrickets.Count;
			m_itemCtrls.get_Item(i).gameObject.SetActiveSafely(flag);
			if (flag)
			{
				TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = m_availableCrickets.get_Item(i);
				m_itemCtrls.get_Item(i).SetData(taiWuXiShuaiCricketInfo, FindSelectedIndex(taiWuXiShuaiCricketInfo.CricketUid), taiWuXiShuaiCricketInfo.CricketUid == m_focusCricketUid);
			}
		}
		Canvas.ForceUpdateCanvases();
	}

	private void EnsureItemCount(int _1)
	{
		while (m_itemCtrls.Count < _1)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_itemTemplate, m_content, worldPositionStays: false);
			gameObject.name = $"CricketItem{m_itemCtrls.Count}";
			gameObject.SetActiveSafely(_1: true);
			TaiWuXiShuaiDuelChooseItemUIController taiWuXiShuaiDuelChooseItemUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiDuelChooseItemUIController>(gameObject);
			taiWuXiShuaiDuelChooseItemUIController.ActionOnClick = OnCricketItemClick;
			m_itemCtrls.Add(taiWuXiShuaiDuelChooseItemUIController);
		}
	}

	private void RefreshMountButton()
	{
		m_mountButton.interactable = true;
	}

	private void OnCricketItemClick(long _1, GameObject _1)
	{
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = FindAvailableCricket(_1);
		if (taiWuXiShuaiCricketInfo != null)
		{
			if (m_focusCricketUid != _1)
			{
				m_focusCricketUid = _1;
				ActionOnPreview?.Invoke(_1);
			}
			else
			{
				ActionOnShowDetail?.Invoke(taiWuXiShuaiCricketInfo, _1);
			}
		}
	}

	private void OnMountButtonClick()
	{
		ActionOnMount?.Invoke();
	}

	private void OnCloseButtonClick()
	{
		ActionOnClose?.Invoke();
	}

	private void OnTopSlotButtonClick()
	{
		ActionOnSlotClick?.Invoke(0);
	}

	private void OnMiddleSlotButtonClick()
	{
		ActionOnSlotClick?.Invoke(1);
	}

	private void OnBottomSlotButtonClick()
	{
		ActionOnSlotClick?.Invoke(2);
	}

	private TaiWuXiShuaiCricketInfo FindAvailableCricket(long _1)
	{
		foreach (TaiWuXiShuaiCricketInfo availableCricket in m_availableCrickets)
		{
			if (availableCricket.CricketUid == _1)
			{
				return availableCricket;
			}
		}
		return null;
	}

	private int FindSelectedIndex(long _1)
	{
		for (int i = 0; i < m_selectedCrickets.Count; i++)
		{
			if (m_selectedCrickets.get_Item(i) != null && m_selectedCrickets.get_Item(i).CricketUid == _1)
			{
				return i;
			}
		}
		return -1;
	}
}
