using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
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
		ShowUseItemTip(_1: false);
	}

	public void RefreshChapter(CaveRaidChapterInfo _1, int _1, int _1, int _1)
	{
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1 + 1);
		ConfigDataNumberInfo configDataNumberInfo2 = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1);
		m_progressText.text = $"{configDataNumberInfo.Complex}/{configDataNumberInfo2.Complex}";
		m_sliderCtrl.UpdateView(_1, _1);
		m_sweepBtn.SetActiveSafely(CaveRaidSweepTipUITask.CanSweepCurrent());
		m_sweepEnergyTxt.SetTextSafely(CaveRaidSweepTipUITask.GetSweepEnergy());
	}

	public void SetSpeedToggle(bool _1)
	{
		m_speedToggle.SetToggle(_1, _1: false);
	}

	public void RefreshItemList()
	{
		m_itemPool.ReleaseAll();
		UIUtility.AddBagItemList((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_MountainArtifact), m_bagItemList);
		m_bagItemList.Sort((BagItem bagItem2, BagItem bagItem3) => bagItem2.m_itemId.CompareTo(bagItem3.m_itemId));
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

	public void SetSliderFillAmmount(CaveRaidNodeInfo _1, float _1)
	{
		m_sliderCtrl.SetFillAmmount(_1, _1);
	}

	public void SetSliderItemState(int _1, CaveRaidSliderItemUIController.EState _1)
	{
		m_sliderCtrl.SetItemState(_1, _1);
		m_sweepEnergyTxt.SetTextSafely(CaveRaidSweepTipUITask.GetSweepEnergy());
	}

	public void SetPos(float _1)
	{
		m_sliderCtrl.SetPos(_1);
	}

	public void AddSliderNode(int _1, float _1, float _1, float _1, float _1)
	{
		m_sliderCtrl.AddSliderNode(_1, _1, _1, _1, _1);
	}

	public void ShowLevelInfo(bool _1)
	{
		m_isLevelPanelOpened = _1;
		RefreshItemList();
	}

	public void ClearSelectedItem()
	{
		m_usedItemInfo = null;
		RefreshItemList();
	}

	public void ShowEventBtn(Vector3 _1)
	{
		AudioPlayUtility.PlaySoundIndependently("EFT_ExclamationMark_1");
		m_bossBtn.SetActiveSafely(_1: false);
		m_battleBtn.SetActiveSafely(_1: false);
		m_eventBtn.SetActiveSafely(_1: true);
		m_pickBtn.SetActiveSafely(_1: false);
		SetLocalPosByWorldPos(m_btnGroups.transform as RectTransform, _1, m_sceneCamera);
	}

	public void ShowBattleBtn(CaveRaidBattleNodeInfo _1, Vector3 _1)
	{
		ShowBattleBtn(_1);
		SetLocalPosByWorldPos(m_btnGroups.transform as RectTransform, _1, m_charCamera);
	}

	public void ShowBattleBtn(CaveRaidBattleNodeInfo _1)
	{
		bool flag = _1.config.Type == MountainBattleNodeType.MountainBattleNodeType_Boss;
		m_bossBtn.SetActiveSafely(flag);
		m_battleBtn.SetActiveSafely(!flag);
		m_eventBtn.SetActiveSafely(_1: false);
		m_pickBtn.SetActiveSafely(_1: false);
	}

	public void ShowPickBtn()
	{
		m_bossBtn.SetActiveSafely(_1: false);
		m_battleBtn.SetActiveSafely(_1: false);
		m_eventBtn.SetActiveSafely(_1: false);
		m_pickBtn.SetActiveSafely(_1: true);
	}

	public void HideBtns()
	{
		m_bossBtn.SetActiveSafely(_1: false);
		m_battleBtn.SetActiveSafely(_1: false);
		m_eventBtn.SetActiveSafely(_1: false);
		m_pickBtn.SetActiveSafely(_1: false);
	}

	public void SetCamera(Camera _1, Camera _1)
	{
		m_charCamera = _1;
		m_sceneCamera = _1;
	}

	public void ShowUseItemTip(bool _1)
	{
		m_useHintObj.SetActiveSafely(_1 && CheckHaveAssistItem());
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CaveRaidItemUIController caveRaidItemUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidItemUIController>(_1.obj);
		caveRaidItemUIController.actionOnClick = OnItemClick;
		_1.AddComponent(caveRaidItemUIController);
	}

	private void OnItemClick(CaveRaidItemUIController _1)
	{
		int itemId = _1.itemInfo.m_itemId;
		ItemType itemType = _1.itemInfo.m_type;
		if (m_isLevelPanelOpened)
		{
			if (!UnchartedUIUtility.CheckItemAssist(itemId))
			{
				return;
			}
			CommonUITask.Instance.ShowItemDescView(itemType, itemId, _1.gameObject);
			CommonUITask.Instance.SetItemDescUseBtn(_1: true, ItemDescUIController.EUseBtnState.Use, () =>
			{
				if (actionOnItemClicked != null)
				{
					actionOnItemClicked(_1.itemInfo);
				}
				m_usedItemInfo = _1.itemInfo;
				RefreshItemList();
			});
			return;
		}
		CommonUITask.Instance.ShowItemDescView(itemType, itemId, _1.gameObject);
		if (!UnchartedUIUtility.CheckItemRevive(itemId))
		{
			return;
		}
		List<int> deadActorList = new List<int>();
		deadActorList.AddRange(GameStaticVar.gamePlayer._0024kYD());
		CommonUITask.Instance.SetItemDescUseBtn(_1: true, ItemDescUIController.EUseBtnState.Use, () =>
		{
			ItemUseNetTask task = new ItemUseNetTask(itemId, itemType, 1);
			task.EventOnStop += delegate
			{
				if (task.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(task.Result);
				}
				else
				{
					Singleton<EventManager>.Instance._0024wNb(EventID.Bag_ItemUseSuccess, itemId, itemType);
					CommonUITask.Instance.HideItemDescView();
					int num = -1;
					foreach (int item in deadActorList)
					{
						if (!GameStaticVar.gamePlayer._0024kYD().Contains(item))
						{
							num = item;
							break;
						}
					}
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
					if (configDataCharacterInfo != null)
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CaveRaidReviveActor), ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey)));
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

	private void OnSpeedToggleChanged(bool _1)
	{
		LocalUserConfig.Instance.Data.CaveRaidSppedUp = _1;
		LocalUserConfig.Instance.Save();
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScale(ETimeScaleId.CaveRaid, _1 ? 3f : 1f);
	}

	private void SetLocalPosByWorldPos(RectTransform _1, Vector3 _1, Camera _1)
	{
		Vector3 vector = _1.WorldToScreenPoint(_1);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1.parent as RectTransform, vector, uiSceneGroup1Camera, out var localPoint);
		_1.anchoredPosition = localPoint;
	}

	private bool CheckHaveAssistItem()
	{
		UIUtility.AddBagItemList((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_MountainArtifact), m_bagItemList);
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
