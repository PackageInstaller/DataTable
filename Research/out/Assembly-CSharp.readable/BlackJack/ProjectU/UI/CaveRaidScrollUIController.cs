using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidScrollUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./RewardPreviewButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_rewardPreviewBtn;

	[AutoBind("./CollectRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_collectionBtn;

	[AutoBind("./TopGroup/ProgressBarGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_progressBarObj;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_btnGroups;

	[AutoBind("./ButtonGroup/TouchButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_pickBtn;

	[AutoBind("./ButtonGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_battleBtn;

	[AutoBind("./ButtonGroup/TaskFightButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_eventBtn;

	[AutoBind("./ButtonGroup/BossButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_bossBtn;

	[AutoBind("./TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_teamBtn;

	[AutoBind("./SpeedButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_speedBtn;

	[AutoBind("./TopGroup/ProgressValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_progressText;

	[AutoBind("./BottomGroup/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./BottomGroup/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_itemScroll;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./BottomGroup/UseArrow", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_useHintObj;

	[AutoBind("./SpeedButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_speedToggle;

	[AutoBind("./SweepButon", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_sweepBtn;

	[AutoBind("./SweepButon/EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sweepEnergyTxt;

	public Action actionOnCloseBtnClicked;

	public Action actionOnRewardPreviewBtnClicked;

	public Action actionOnCollectionBtnClicked;

	public Action actionOnPickBtnClicked;

	public Action actionOnEventBtnClicked;

	public Action actionOnBattleBtnClicked;

	public Action actionOnTeamBtnClicked;

	public Action actionOnSpeedBtnClicked;

	public Action actionOnExplainBtnClicked;

	public Action<BagItem> actionOnItemClicked;

	private List<BagItem> m_bagItemList = new List<BagItem>();

	private CaveRaidSliderUIController m_sliderCtrl;

	private bool m_isLevelPanelOpened;

	private BagItem m_usedItemInfo;

	private Camera m_sceneCamera;

	private Camera m_charCamera;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_rewardPreviewBtn.onClick.AddListener(OnRewardPreviewBtnClicked);
		m_collectionBtn.onClick.AddListener(OnCollectionBtnClicked);
		m_pickBtn.onClick.AddListener(OnPickBtnClicked);
		m_eventBtn.onClick.AddListener(OnEventBtnClicked);
		m_battleBtn.onClick.AddListener(OnBattleBtnClicked);
		m_bossBtn.onClick.AddListener(OnBattleBtnClicked);
		m_teamBtn.onClick.AddListener(OnTeamBtnClicked);
		m_speedBtn.onClick.AddListener(OnSpeedBtnClicked);
		m_explainBtn.onClick.AddListener(OnExplainBtnClicked);
		m_sweepBtn.OnClick.AddListener(OnSweepBtnClick);
		m_speedToggle.Initlize();
		m_speedToggle.actionOnToggleChanged = OnSpeedToggleChanged;
		m_sliderCtrl = GameObjectUtility.AddControllerToGameObject<CaveRaidSliderUIController>(m_progressBarObj);
		m_itemPool.Init(OnItemInit);
		HideBtns();
		ShowUseItemTip(p1: false);
	}

	public void RefreshChapter(CaveRaidChapterInfo p1, int p2, int p3, int p4)
	{
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(p2 + 1);
		ConfigDataNumberInfo configDataNumberInfo2 = ConfigDataLoader.Instance.GetConfigDataNumberInfo(p3);
		m_progressText.text = $"{configDataNumberInfo.Complex}/{configDataNumberInfo2.Complex}";
		m_sliderCtrl.UpdateView(p1, p4);
		m_sweepBtn.SetActiveSafely(CaveRaidSweepTipUITask.CanSweepCurrent());
		m_sweepEnergyTxt.SetTextSafely(CaveRaidSweepTipUITask.GetSweepEnergy());
	}

	public void SetSpeedToggle(bool p1)
	{
		m_speedToggle.SetToggle(p1, p2: false);
	}

	public void RefreshItemList()
	{
		m_itemPool.ReleaseAll();
		UIUtility.AddBagItemList((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Tud<BagItem>(ItemType.ItemType_MountainArtifact), m_bagItemList);
		m_bagItemList.Sort((BagItem p1, BagItem p2) => p1.m_itemId.CompareTo(p2.m_itemId));
		for (int num = 0; num < m_bagItemList.Count; num++)
		{
			BagItem bagItem = m_bagItemList.get_Item(num);
			int num2 = bagItem.m_count;
			if (bagItem == m_usedItemInfo)
			{
				num2--;
			}
			if (num2 > 0)
			{
				bool flag = !m_isLevelPanelOpened || UnchartedUIUtility.CheckItemAssist(bagItem.m_itemId);
				CaveRaidItemUIController caveRaidItemUIController = m_itemPool.FetchComponent<CaveRaidItemUIController>();
				caveRaidItemUIController.UpdateView(bagItem, num2);
				caveRaidItemUIController.SetEnabled(flag);
			}
		}
		m_bagItemList.Clear();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayHide()
	{
		m_mainStateCtrl.SetToUIStateExtra("Hide");
	}

	public void SetSliderFillAmmount(CaveRaidNodeInfo p1, float p2)
	{
		m_sliderCtrl.SetFillAmmount(p1, p2);
	}

	public void SetSliderItemState(int p1, CaveRaidSliderItemUIController.EState p2)
	{
		m_sliderCtrl.SetItemState(p1, p2);
		m_sweepEnergyTxt.SetTextSafely(CaveRaidSweepTipUITask.GetSweepEnergy());
	}

	public void SetPos(float p1)
	{
		m_sliderCtrl.SetPos(p1);
	}

	public void AddSliderNode(int p1, float p2, float p3, float p4, float p5)
	{
		m_sliderCtrl.AddSliderNode(p1, p2, p3, p4, p5);
	}

	public void ShowLevelInfo(bool p1)
	{
		m_isLevelPanelOpened = p1;
		RefreshItemList();
	}

	public void ClearSelectedItem()
	{
		m_usedItemInfo = null;
		RefreshItemList();
	}

	public void ShowEventBtn(Vector3 p1)
	{
		AudioPlayUtility.PlaySoundIndependently("EFT_ExclamationMark_1");
		m_bossBtn.SetActiveSafely(p2: false);
		m_battleBtn.SetActiveSafely(p2: false);
		m_eventBtn.SetActiveSafely(p2: true);
		m_pickBtn.SetActiveSafely(p2: false);
		SetLocalPosByWorldPos(m_btnGroups.transform as RectTransform, p1, m_sceneCamera);
	}

	public void ShowBattleBtn(CaveRaidBattleNodeInfo p1, Vector3 p2)
	{
		ShowBattleBtn(p1);
		SetLocalPosByWorldPos(m_btnGroups.transform as RectTransform, p2, m_charCamera);
	}

	public void ShowBattleBtn(CaveRaidBattleNodeInfo p1)
	{
		bool flag = p1.config.Type == MountainBattleNodeType.MountainBattleNodeType_Boss;
		m_bossBtn.SetActiveSafely(flag);
		m_battleBtn.SetActiveSafely(!flag);
		m_eventBtn.SetActiveSafely(p2: false);
		m_pickBtn.SetActiveSafely(p2: false);
	}

	public void ShowPickBtn()
	{
		m_bossBtn.SetActiveSafely(p2: false);
		m_battleBtn.SetActiveSafely(p2: false);
		m_eventBtn.SetActiveSafely(p2: false);
		m_pickBtn.SetActiveSafely(p2: true);
	}

	public void HideBtns()
	{
		m_bossBtn.SetActiveSafely(p2: false);
		m_battleBtn.SetActiveSafely(p2: false);
		m_eventBtn.SetActiveSafely(p2: false);
		m_pickBtn.SetActiveSafely(p2: false);
	}

	public void SetCamera(Camera p1, Camera p2)
	{
		m_charCamera = p2;
		m_sceneCamera = p1;
	}

	public void ShowUseItemTip(bool p1)
	{
		m_useHintObj.SetActiveSafely(p1 && CheckHaveAssistItem());
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		CaveRaidItemUIController caveRaidItemUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidItemUIController>(p1.obj);
		caveRaidItemUIController.actionOnClick = OnItemClick;
		p1.AddComponent(caveRaidItemUIController);
	}

	private void OnItemClick(CaveRaidItemUIController p1)
	{
		int itemId = p1.itemInfo.m_itemId;
		ItemType itemType = p1.itemInfo.m_type;
		if (m_isLevelPanelOpened)
		{
			if (!UnchartedUIUtility.CheckItemAssist(itemId))
			{
				return;
			}
			CommonUITask.Instance.ShowItemDescView(itemType, itemId, p1.gameObject);
			CommonUITask.Instance.SetItemDescUseBtn(p1: true, ItemDescUIController.EUseBtnState.Use, () =>
			{
				if (actionOnItemClicked != null)
				{
					actionOnItemClicked(p1.itemInfo);
				}
				m_usedItemInfo = p1.itemInfo;
				RefreshItemList();
			});
			return;
		}
		CommonUITask.Instance.ShowItemDescView(itemType, itemId, p1.gameObject);
		if (!UnchartedUIUtility.CheckItemRevive(itemId))
		{
			return;
		}
		List<int> deadActorList = new List<int>();
		deadActorList.AddRange(GameStaticVar.gamePlayer._0024mZD());
		CommonUITask.Instance.SetItemDescUseBtn(p1: true, ItemDescUIController.EUseBtnState.Use, () =>
		{
			ItemUseNetTask task = new ItemUseNetTask(itemId, itemType, 1);
			task.EventOnStop += (Task task2) =>
			{
				if (task.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(task.Result);
				}
				else
				{
					Singleton<EventManager>.Instance._0024cOb(EventID.Bag_ItemUseSuccess, itemId, itemType);
					CommonUITask.Instance.HideItemDescView();
					int p2 = -1;
					foreach (int item in deadActorList)
					{
						if (!GameStaticVar.gamePlayer._0024mZD().Contains(item))
						{
							p2 = item;
							break;
						}
					}
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
					if (configDataCharacterInfo != null)
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidReviveActor), ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)));
					}
				}
			};
			task.Start();
		});
	}

	private void OnRewardPreviewBtnClicked()
	{
		if (actionOnRewardPreviewBtnClicked != null)
		{
			actionOnRewardPreviewBtnClicked();
		}
	}

	private void OnCollectionBtnClicked()
	{
		if (actionOnCollectionBtnClicked != null)
		{
			actionOnCollectionBtnClicked();
		}
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void OnPickBtnClicked()
	{
		if (actionOnPickBtnClicked != null)
		{
			actionOnPickBtnClicked();
		}
	}

	private void OnEventBtnClicked()
	{
		if (actionOnEventBtnClicked != null)
		{
			actionOnEventBtnClicked();
		}
	}

	private void OnBattleBtnClicked()
	{
		if (actionOnBattleBtnClicked != null)
		{
			actionOnBattleBtnClicked();
		}
	}

	private void OnTeamBtnClicked()
	{
		if (actionOnTeamBtnClicked != null)
		{
			actionOnTeamBtnClicked();
		}
	}

	private void OnSpeedBtnClicked()
	{
		if (actionOnSpeedBtnClicked != null)
		{
			actionOnSpeedBtnClicked();
		}
	}

	private void OnExplainBtnClicked()
	{
		if (actionOnExplainBtnClicked != null)
		{
			actionOnExplainBtnClicked();
		}
	}

	private void OnSweepBtnClick()
	{
		if (!CaveRaidSweepTipUITask.IsEnchantmentScrollBagFull())
		{
			CaveRaidSweepTipUITask.SendMountainSweepReq();
		}
	}

	private void OnSpeedToggleChanged(bool p1)
	{
		LocalUserConfig.Instance.Data.CaveRaidSppedUp = p1;
		LocalUserConfig.Instance.Save();
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScale(ETimeScaleId.CaveRaid, p1 ? 3f : 1f);
	}

	private void SetLocalPosByWorldPos(RectTransform p1, Vector3 p2, Camera p3)
	{
		Vector3 vector = p3.WorldToScreenPoint(p2);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p1.parent as RectTransform, vector, uiSceneGroup1Camera, out var localPoint);
		p1.anchoredPosition = localPoint;
	}

	private bool CheckHaveAssistItem()
	{
		UIUtility.AddBagItemList((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Tud<BagItem>(ItemType.ItemType_MountainArtifact), m_bagItemList);
		bool result = false;
		for (int i = 0; i < m_bagItemList.Count; i++)
		{
			if (UnchartedUIUtility.CheckItemAssist(m_bagItemList.get_Item(i).m_itemId))
			{
				result = true;
				break;
			}
		}
		m_bagItemList.Clear();
		return result;
	}
}
