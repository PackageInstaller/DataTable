using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class AdventureEventLstUIControl : UIControllerBase
{
	private EasyObjectPool m_itemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Margin/ListPanel/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollrect;

	[AutoBind("./Margin/ListPanel/ListScrollView/Viewport/Content/EventItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemTemplate;

	[AutoBind("./Margin/ListPanel/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_sweepButton;

	[AutoBind("./Margin/ListPanel/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_sweepButtonStateController;

	[AutoBind("./Margin/ListPanel/SweepButton/BGImage/SweepLevelGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sweepLevelValue;

	public void Show()
	{
		m_panelState.SetToUIStateExtra("Show");
		UpdateView();
	}

	public void Hide()
	{
		m_panelState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			gameObject.SetActiveSafely(_1: false);
		});
	}

	public void UpdateView()
	{
		ClearItem();
		List<RandomEvent> list = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ODD();
		list.Sort((RandomEvent randomEvent, RandomEvent randomEvent2) => (int)(randomEvent.ExpiredTime - randomEvent2.ExpiredTime));
		foreach (RandomEvent item in list)
		{
			RandomEvent curevt = item;
			GameObject objectFromPool = m_itemPool.GetObjectFromPool("AdventureEventLstUIControl_Item");
			AdventureEventItemUICtrl adventureEventItemUICtrl = GameObjectUtility.AddControllerToGameObject<AdventureEventItemUICtrl>(objectFromPool);
			ConfigDataWayPointEventInfo evenConf = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(curevt.EventId);
			if (evenConf == null)
			{
				Debug.LogError("in AdventureEventLstUIControl, event Conf is null !");
				continue;
			}
			adventureEventItemUICtrl.ShowItem(evenConf, curevt, () =>
			{
				Hide();
				HandleEventCtrlWithCheckBagFull(evenConf, curevt);
			});
			objectFromPool.gameObject.transform.SetParent(m_scrollrect.content.transform);
		}
		UpdateSweepButton();
	}

	private void HandleEventCtrlWithCheckBagFull(ConfigDataWayPointEventInfo _1, RandomEvent _1)
	{
		List<int> list = CommonLogicUtil.CheckAdventureWayPointEventBagFull(_1.RewardDropId);
		if (list.Count <= 0)
		{
			HandleEventCtrl(_1, _1);
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0));
		MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_WayPointEventItemFullTip), ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey), ConfigDataUtils._0024MGb(_1.NameStrKey), ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)), () =>
		{
			HandleEventCtrl(_1, _1);
		}, null, MessageBoxType.Normal, _1: true);
	}

	private void HandleEventCtrl(ConfigDataWayPointEventInfo _1, RandomEvent _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int _2 = 0;
		if (!obj.GamePlayer._0024JWD(_1.WayPointId, _1.ID, 0, out _2))
		{
			WorldMapUtil.HandlePlayerMoveError(_2);
			return;
		}
		int wayPointId = _1.WayPointId;
		if (WorldMapUtil.GetWorldMapIdByWayPointId(wayPointId) == WorldMapUtil.GetCurMapInfo().ID)
		{
			WorldMapEventActorController curevt = WorldMapTask.Instance().GetEventActorCtrlById(wayPointId);
			if (curevt == null || MonoSingleton<WorldMapCameraManager>.Instance == null)
			{
				return;
			}
			if (_1.ID != 0)
			{
				WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(_1.ID, null);
				if (wayPointEventInfo.m_battleSceneId != 0 && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, wayPointEventInfo.m_battleSceneId))
				{
					return;
				}
			}
			LockUITask.ShowLockUI(LockUIType.GameLock);
			MonoSingleton<WorldMapCameraManager>.Instance.SetCameraLookAtPos(curevt.transform.position, () =>
			{
				LockUITask.HideLockUI();
				WorldMapWayPointBaseController wayPoint = WorldMapTask.Instance().GetWayPoint(curevt.WayPointConfig.ID);
				Singleton<HappeningManager>.Instance.StartWaypointEvent(curevt.EventConfig.ID, wayPoint.WayPointInfo, null);
				if (WorldMapTask.Instance() != null)
				{
					WorldMapTask.Instance().MapStageController.OnGroundOut_OnEnterState(wayPoint.WayPointInfo.m_id);
				}
			});
		}
		else
		{
			int worldMapIdByWayPointId = WorldMapUtil.GetWorldMapIdByWayPointId(wayPointId);
			WorldMapTask.Instance().ChangeWorldMap(worldMapIdByWayPointId, WorldMapPipeType.MapChange, wayPointId);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_itemPool == null)
		{
			m_itemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 32,
						poolName = "AdventureEventLstUIControl_Item",
						prefab = m_itemTemplate
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
		}
		if (m_itemTemplate != null)
		{
			m_itemTemplate.SetActiveSafely(_1: false);
		}
		SetButtonClickListener("m_sweepButton", OnSweepButtonClicked);
	}

	private void ClearItem()
	{
		for (int num = m_scrollrect.content.transform.childCount - 1; num >= 0; num--)
		{
			m_itemPool.ReturnObjectToPool(m_scrollrect.content.transform.GetChild(num).gameObject);
		}
		for (int i = 0; i < m_scrollrect.content.transform.childCount; i++)
		{
			if (m_scrollrect.content.transform.GetChild(i).gameObject.activeSelf)
			{
				m_scrollrect.content.transform.GetChild(i).gameObject.SetActive(value: false);
			}
		}
	}

	private void UpdateSweepButton()
	{
		int  = 0;
		bool flag = GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_SweepFortuitousWayPoint, out );
		m_sweepButton.SetActiveSafely(flag);
		if (flag)
		{
			List<RandomEvent> sweepList = AdventureEventSweepUtils.GetSweepList();
			m_sweepButtonStateController.SetToUIStateExtra((sweepList.Count > 0) ? "Normal" : "Grey");
			ConfigDataRandomEventSweepRuleInfo configDataRandomEventSweepRuleInfo = ConfigDataLoader.Instance.GetConfigDataRandomEventSweepRuleInfo(GameStaticVar.gamePlayer._0024uiD());
			m_sweepLevelValue.text = ((configDataRandomEventSweepRuleInfo != null) ? configDataRandomEventSweepRuleInfo.SweepLevel.ToString() : "0");
		}
	}

	private void OnSweepButtonClicked(UIControllerBase _1)
	{
		if (m_sweepButtonStateController != null && !m_sweepButtonStateController.CheckCurrentUIState("Grey"))
		{
			Hide();
			AdventureEventSweepUITask.StartUITask(null);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NoAdventureEventCanSweep);
		}
	}
}
