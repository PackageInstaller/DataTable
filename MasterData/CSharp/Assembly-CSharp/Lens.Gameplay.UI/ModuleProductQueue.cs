using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleProductQueue : UIModule
{
	protected const string LIST_QUEUE = "list_queue";

	protected const string ACTIVE_FOCUS_RECT = "active_focusRect";

	protected LListBinderModuleWrap<CellProductQueue> m_listQueue;

	protected GameObjectBinderWrapBool m_activeFocusRect;

	private const string RefreshQueueTimerKey = "ModuleProductQueueRefreshQueue";

	private const string ShowRewardTimerKey = "ModuleProductQueueShowReward";

	private const float RefreshQueueInterval = 0.5f;

	private const double RewardAnimationDuration = 0.55;

	private uint m_buildingGuid;

	private bool m_cachedRefreshQueue;

	private bool m_waitForCollectAnimation;

	private bool m_gamepadFocus;

	private bool m_isOpen;

	private Action m_cachedShowReward;

	private Action m_onQueueEmpty;

	private bool m_hasSentCollectProto;

	private uint m_lastCollectBuildingGuid;

	private int m_collectReqSeq;

	private List<CellProductQueue.ProductQueueCellData> m_queueDataList = new List<CellProductQueue.ProductQueueCellData>();

	private List<CellProductQueue> m_queueCellList = new List<CellProductQueue>();

	private const string NAV_AREA_PRODUCT_QUEUE = "AreaProductQueue";

	private const string BOTTOM_GROUP_ACCESSORY_COLLECT = "GroupAccessoryCollect";

	private const string BOTTOM_GROUP_ACCESSORY_CANCEL = "GroupAccessoryCancel";

	private const string BOTTOM_GROUP_EGG_COLLECT = "GroupEggCollect";

	private const string BOTTOM_GROUP_EGG_CANCEL = "GroupEggCancel";

	private const string BOTTOM_GROUP_COMMON_COLLECT = "GroupCommonCollect";

	private const string BOTTOM_GROUP_COMMON_CANCEL = "GroupCommonCancel";

	private HomeStoreModule_Product ProductModule => StoreManager.GetStore<HomeStore>().ProductModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listQueue = new LListBinderModuleWrap<CellProductQueue>("list_queue", bind, this);
		m_activeFocusRect = new GameObjectBinderWrapBool("active_focusRect", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listQueue.Dispose();
	}

	public override void Created()
	{
		m_listQueue.SetOnAddAction(OnQueueCellAdd);
		m_activeFocusRect.Value = false;
	}

	public override void OnClose()
	{
		m_isOpen = false;
		ClearTimer();
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		ShowCachedReward();
		m_hasSentCollectProto = false;
		m_lastCollectBuildingGuid = 0u;
		m_queueDataList.Clear();
		m_queueCellList.Clear();
		base.OnClose();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_isOpen = true;
		RefreshQueue();
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		NewOrResetTimer("ModuleProductQueueRefreshQueue", OnRefreshQueueTimer, 0.5f, -1);
	}

	private void OnPlayCollectAnimations(List<CellProductQueue> requestCells, bool onlyPart, uint[] sendGuidList)
	{
		if (!onlyPart)
		{
			for (int i = 0; i < requestCells.Count; i++)
			{
				requestCells.get_Item(i).PlayAnimProductQueueGetOfNormalProduct();
			}
			return;
		}
		HashSet<uint> hashSet = ((sendGuidList == null) ? new HashSet<uint>() : new HashSet<uint>(sendGuidList));
		for (int j = 0; j < requestCells.Count; j++)
		{
			HomeBuildProductData homeBuildProductData = requestCells.get_Item(j).GetHomeBuildProductData();
			if (homeBuildProductData != null && hashSet.Contains(homeBuildProductData.guid))
			{
				requestCells.get_Item(j).PlayAnimProductQueueGetOfNormalProduct();
			}
		}
	}

	private void OnCollectProductResponse(int errorCode, SCProductFinish response, double animationStartTime, int reqSeq)
	{
		if (reqSeq != m_collectReqSeq)
		{
			return;
		}
		m_hasSentCollectProto = false;
		if (errorCode != 0 || response == null)
		{
			m_waitForCollectAnimation = false;
			return;
		}
		m_cachedShowReward = () =>
		{
			ProductModule.ShowProductFinishReward(response.reward, response.specialReward, ignoreQueueCheck: true);
			m_waitForCollectAnimation = false;
		};
		if (!m_isOpen)
		{
			ShowCachedReward();
			return;
		}
		float delayTime = (float)Math.Max(0.0, 0.55 - (TimeUtility.NowServer - animationStartTime));
		NewOrResetTimer("ModuleProductQueueShowReward", (float _) =>
		{
			ShowCachedReward();
		}, delayTime);
	}

	public void SetQueueEmptyCallback(Action callback)
	{
		m_onQueueEmpty = callback;
	}

	public void InitModule(uint buildingGuid)
	{
		m_buildingGuid = buildingGuid;
		RefreshQueue();
		RefreshBottomShortCut();
	}

	public void RefreshQueue()
	{
		if (bind == null || m_buildingGuid == 0)
		{
			return;
		}
		if (m_waitForCollectAnimation)
		{
			m_cachedRefreshQueue = true;
			return;
		}
		m_queueDataList.Clear();
		List<ProductQueueData> produceQueueForBuilding = ProductModule.GetProduceQueueForBuilding(m_buildingGuid);
		for (int i = 0; i < produceQueueForBuilding.Count; i++)
		{
			ProductQueueData productQueueData = produceQueueForBuilding.get_Item(i);
			m_queueDataList.Add(new CellProductQueue.ProductQueueCellData
			{
				IsFastQueue = false,
				IsUnlock = productQueueData.IsUnlock,
				UnlockLevel = productQueueData.UnlockLevel,
				IsEmpty = productQueueData.IsEmpty,
				BuildingGuid = productQueueData.BuildingGuid,
				Index = productQueueData.Index,
				HomeBuildProductData = productQueueData.ProductData
			});
		}
		if (m_listQueue.Count != m_queueDataList.Count)
		{
			m_listQueue.Count = m_queueDataList.Count;
		}
		else
		{
			RefreshQueueCells();
		}
		if (!HasItemInQueue())
		{
			m_onQueueEmpty?.Invoke();
		}
	}

	public void OnClickPageProductReward()
	{
		if (m_hasSentCollectProto && m_lastCollectBuildingGuid == m_buildingGuid)
		{
			return;
		}
		List<ProductQueueData> produceQueueForBuilding = ProductModule.GetProduceQueueForBuilding(m_buildingGuid);
		bool flag = false;
		for (int i = 0; i < produceQueueForBuilding.Count; i++)
		{
			ProductQueueData productQueueData = produceQueueForBuilding.get_Item(i);
			if (!productQueueData.IsEmpty && productQueueData.ProductData != null && productQueueData.ProductData.finishCount != 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		List<CellProductQueue> requestCells = new List<CellProductQueue>();
		int num = m_listQueue.ModuleTable.Count();
		for (int j = 0; j < num; j++)
		{
			CellProductQueue cellByIndex = m_listQueue.ModuleTable.GetCellByIndex(j);
			HomeBuildProductData homeBuildProductData = cellByIndex?.GetHomeBuildProductData();
			if (homeBuildProductData != null && homeBuildProductData.finishCount != 0)
			{
				if (HomeUtil.GetBuildingType(m_buildingGuid) == 12)
				{
					LuaShitManager.L_PetStore.DoAction("onClickHatchOutPetEgg", (int)m_buildingGuid, (int)homeBuildProductData.specialGuid, t3: true);
				}
				else
				{
					requestCells.Add(cellByIndex);
				}
			}
		}
		if (requestCells.Count != 0)
		{
			m_collectReqSeq++;
			int reqSeq = m_collectReqSeq;
			m_lastCollectBuildingGuid = m_buildingGuid;
			m_hasSentCollectProto = true;
			m_waitForCollectAnimation = true;
			double animationStartTime = TimeUtility.NowServer;
			ProductModule.ReqCollectProduct(m_buildingGuid, ignoreShowReward: true, (bool onlyPart, uint[] sendGuidList) =>
			{
				OnPlayCollectAnimations(requestCells, onlyPart, sendGuidList);
			}, (int errorCode, SCProductFinish response) =>
			{
				OnCollectProductResponse(errorCode, response, animationStartTime, reqSeq);
			});
		}
	}

	private List<CellProductQueue> GetCellProductQueueList()
	{
		m_queueCellList.Clear();
		int num = m_listQueue.ModuleTable.Count();
		for (int i = 0; i < num; i++)
		{
			CellProductQueue cellByIndex = m_listQueue.ModuleTable.GetCellByIndex(i);
			if (cellByIndex != null)
			{
				m_queueCellList.Add(cellByIndex);
			}
		}
		return m_queueCellList;
	}

	private void OnQueueCellAdd(GameObject go, int index, bool isAnim, CellProductQueue cell)
	{
		ConfigureQueueCell(cell, index);
	}

	private void RefreshQueueCells()
	{
		int num = m_listQueue.ModuleTable.Count();
		for (int i = 0; i < num; i++)
		{
			m_listQueue.ModuleTable.TryGetCell(i, out var cell);
			ConfigureQueueCell(cell, i);
		}
	}

	private void ConfigureQueueCell(CellProductQueue cell, int index)
	{
		if (cell != null && index >= 0 && index < m_queueDataList.Count)
		{
			cell.OnReward = OnQueueCellReward;
			cell.OnEmpty = OnQueueCellEmpty;
			cell.OnFinish = OnQueueCellFinish;
			cell.OnNavigationSelect = OnQueueCellSelected;
			cell.GetCellProductQueueList = GetCellProductQueueList;
			cell.SetData(m_queueDataList.get_Item(index));
		}
	}

	private void OnQueueCellReward(CellProductQueue cell)
	{
		if (!m_waitForCollectAnimation && cell != null && !cell.CheckIsPlayingAnimProductQueueGetOrCompleteOfNormalProduct())
		{
			OnClickPageProductReward();
		}
	}

	private void OnQueueCellSelected(CellProductQueue cell)
	{
		RefreshBottomShortCut(cell);
	}

	private void OnQueueCellFinish(CellProductQueue cell)
	{
		if (cell != null && cell.IsNavigationSelected())
		{
			RefreshBottomShortCut(cell);
		}
	}

	private void OnQueueCellEmpty(CellProductQueue cell)
	{
		if (cell != null && cell.IsNavigationSelected() && HasItemInQueue())
		{
			RefreshGamepadNavigation();
		}
	}

	private void OnHomeBuildSync(EHomeStoreEvent id, VarList args)
	{
		RefreshQueue();
	}

	private void OnRefreshQueueTimer(float deltaTime)
	{
		if (m_cachedRefreshQueue && !m_waitForCollectAnimation)
		{
			RefreshQueue();
			m_cachedRefreshQueue = false;
		}
	}

	private void ShowCachedReward()
	{
		if (m_cachedShowReward != null)
		{
			Action cachedShowReward = m_cachedShowReward;
			m_cachedShowReward = null;
			cachedShowReward();
		}
	}

	public bool HasItemInQueue()
	{
		for (int i = 0; i < m_queueDataList.Count; i++)
		{
			if (!m_queueDataList.get_Item(i).IsEmpty)
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshGamepadNavigation()
	{
		if (!(navigationBinding == null) && UIPageAreaStateMachine.instance.IsCurrentAreaByModule(navigationBinding.m_ModuleName, "AreaProductQueue"))
		{
			navigationBinding.ResetCurrentArea();
		}
	}

	public void RefreshBottomShortCut(CellProductQueue cell = null)
	{
		if (inputActionBinding != null)
		{
			bool flag = cell?.IsFinish() ?? false;
			string text = "";
			if (HomeUtil.IsAccessoryProductBuild(m_buildingGuid))
			{
				text = (flag ? "GroupAccessoryCollect" : "GroupAccessoryCancel");
			}
			else if (HomeUtil.GetBuildingType(m_buildingGuid) != 12)
			{
				text = (flag ? "GroupCommonCollect" : "GroupCommonCancel");
			}
			else
			{
				text = (flag ? "GroupEggCollect" : "GroupEggCancel");
			}
			bool bDispatchEvent = UIPageAreaStateMachine.instance.IsCurrentAreaByModule(inputActionBinding.m_ModuleName, "AreaProductQueue");
			inputActionBinding.SetBottomCutsGroupInitName(text, "AreaProductQueue", bDispatchEvent);
		}
	}
}
