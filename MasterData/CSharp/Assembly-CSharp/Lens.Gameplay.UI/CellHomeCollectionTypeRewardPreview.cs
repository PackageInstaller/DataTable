using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeCollectionTypeRewardPreview : UIModule
{
	protected const string ACITVE_IS_SELECT = "acitveIsSelect";

	protected const string TXT_TYPE_TITLE = "txtTypeTitle";

	protected const string IMG_AREA_BG = "imgAreaBg";

	protected const string ON_CLICK_SELECT = "onClickSelect";

	protected const string ACTIVE_CUR_PLAN_MARK = "activeCurPlanMark";

	protected const string ON_CLICK_VIEW_PORT = "onClickViewPort";

	protected const string ACTIVE_LOCK = "activeLock";

	protected GameObjectBinderWrapBool m_acitveIsSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTypeTitle;

	protected LImageBinderWrap<string> m_imgAreaBg;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected GameObjectBinderWrapBool m_activeCurPlanMark;

	protected LButtonBinderWrap<UnityAction> m_onClickViewPort;

	protected GameObjectBinderWrapBool m_activeLock;

	protected const string ANIM_COMP = "animComp";

	protected const string GRID_PREVIEW = "grid_preview";

	protected Animation m_animComp;

	protected LGridView m_gridPreview;

	private uint m_homeBuildGuid;

	private int m_planId;

	private Action<int> m_selectCallback;

	private int curPlanUnlockNum;

	private TableComponent<CellCollectionPreview> m_previewCellComp;

	private List<CellCollectionPreviewParams> m_previewParamsList = new List<CellCollectionPreviewParams>();

	private Dictionary<int, CellCollectionPreview> m_previewCellDict = new Dictionary<int, CellCollectionPreview>();

	private bool bIsPreview;

	private bool hasDefaultUnlockShowInfo;

	private int unlockAnimTimerId;

	private int lockRefreshTimerId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animComp = bind.GetComponent<Animation>("animComp");
		m_gridPreview = bind.GetComponent<LGridView>("grid_preview");
		m_acitveIsSelect = new GameObjectBinderWrapBool("acitveIsSelect", bind);
		m_txtTypeTitle = new LTextMeshProUGUIBinderWrap<string>("txtTypeTitle", bind);
		m_imgAreaBg = new LImageBinderWrap<string>("imgAreaBg", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClickSelect", bind);
		m_activeCurPlanMark = new GameObjectBinderWrapBool("activeCurPlanMark", bind);
		m_onClickViewPort = new LButtonBinderWrap<UnityAction>("onClickViewPort", bind);
		m_activeLock = new GameObjectBinderWrapBool("activeLock", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClickSelect;
		m_onClickViewPort.Add = OnClickViewPort;
		m_previewCellComp = AddComponent<TableComponent<CellCollectionPreview>>();
		LGridView gridPreview = m_gridPreview;
		gridPreview.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridPreview.cellOnUseDelegate, new CellOnUseDelegate(OnPreviewCellUse));
		LGridView gridPreview2 = m_gridPreview;
		gridPreview2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridPreview2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnPreviewCellUnuse));
	}

	public override void OnClose()
	{
		ResetAnimTimer();
		base.OnClose();
	}

	public void SetSelectCallback(Action<int> callback)
	{
		m_selectCallback = callback;
	}

	public void SetData(uint homeBuildGuid, int planId, int currentSelectPlanId)
	{
		bIsPreview = false;
		m_homeBuildGuid = homeBuildGuid;
		m_planId = planId;
		HomeCollectBuildData dataByBuildGuid = StoreManager.GetStore<HomeStore>().HomeCollectModule.GetDataByBuildGuid(homeBuildGuid);
		SetPlanInfo();
		InitPreviewList(dataByBuildGuid);
		RefreshCurrentSelectPlan(currentSelectPlanId);
		m_activeCurPlanMark.Value = planId == dataByBuildGuid.PlanId;
		ResetAnimTimer();
		CheckPlayUnlockAnim(dataByBuildGuid);
	}

	public void RefreshCurrentSelectPlan(int currentSelectPlanId)
	{
		if (m_planId != 0)
		{
			m_acitveIsSelect.Value = m_planId == currentSelectPlanId;
		}
	}

	public void SetPreviewData(uint homeBuildGuid, int planId)
	{
		bIsPreview = true;
		m_homeBuildGuid = homeBuildGuid;
		m_planId = planId;
		HomeCollectBuildData dataByBuildGuid = StoreManager.GetStore<HomeStore>().HomeCollectModule.GetDataByBuildGuid(homeBuildGuid);
		SetPlanInfo();
		InitPreviewList(dataByBuildGuid);
		m_acitveIsSelect.Value = false;
		m_activeCurPlanMark.Value = false;
		ResetAnimTimer();
	}

	private void SetPlanInfo()
	{
		TDHomeBuildingCollectionplan data = TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetData(m_planId);
		if (data.id != 0)
		{
			m_txtTypeTitle.Value = data.name.value;
			m_imgAreaBg.Value = data.buildingbackground.GetValueOrDefault(0);
		}
	}

	private void InitPreviewList(HomeCollectBuildData serverData)
	{
		if (serverData == null)
		{
			return;
		}
		List<HomeCollectionDropShow> allShowProducts = TDHomeBuildingHomecollectionTable.GetAllShowProducts(serverData.BuildId, (uint)m_planId);
		int num = 1;
		m_previewParamsList.Clear();
		curPlanUnlockNum = 0;
		hasDefaultUnlockShowInfo = false;
		for (int i = 0; i < allShowProducts.Count; i++)
		{
			HomeCollectionDropShow homeCollectionDropShow = allShowProducts.get_Item(i);
			TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(homeCollectionDropShow.productCollectionId);
			int dropUnlockLevelShow = data.dropUnlockLevelShow;
			int dropType = data.dropType;
			string dropShow = data.dropShow;
			List<List<int>> retList = new List<List<int>>();
			dropShow.ToListList(ref retList);
			if (retList.Count <= 0)
			{
				continue;
			}
			List<int> list = retList.get_Item(0);
			int itemType = list.get_Item(0);
			int itemId = list.get_Item(1);
			bool flag = !homeCollectionDropShow.bIsUnlocked;
			string text;
			if (flag)
			{
				if (homeCollectionDropShow.bIsFromWildCollection)
				{
					string value = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(homeCollectionDropShow.homeCollectionWorldId).name.value;
					text = TDWordsTable.Get("ui_home_collection_12", value);
				}
				else
				{
					text = TDWordsTable.Get("ui_moduleCanteenFree_03", dropUnlockLevelShow);
				}
			}
			else
			{
				text = "";
				curPlanUnlockNum++;
			}
			TDProductsCollectionType data2 = TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetData(dropType);
			bool isShowInOutput = data2.isShowInOutput;
			string value2 = data2.typeName.value;
			string valueOrDefault = data2.icon.GetValueOrDefault(0, "");
			CellCollectionPreviewParams item = new CellCollectionPreviewParams
			{
				itemType = itemType,
				itemId = itemId,
				descStr = (flag ? text : value2),
				bLock = flag,
				unlockLevel = dropUnlockLevelShow,
				sortIndex = num,
				showRare = isShowInOutput,
				rareIcon = valueOrDefault
			};
			m_previewParamsList.Add(item);
			num++;
			if (homeCollectionDropShow.bIsUnlocked && !homeCollectionDropShow.bIsFromWildCollection)
			{
				hasDefaultUnlockShowInfo = true;
			}
		}
		m_previewParamsList.Sort((CellCollectionPreviewParams a, CellCollectionPreviewParams b) =>
		{
			int num2 = (a.bLock ? 1 : 0);
			int num3 = (b.bLock ? 1 : 0);
			return (num2 != num3) ? num2.CompareTo(num3) : a.sortIndex.CompareTo(b.sortIndex);
		});
		bool flag2 = curPlanUnlockNum > 0;
		m_activeLock.Value = !flag2;
		if (!(m_gridPreview == null))
		{
			m_gridPreview.totalCount = m_previewParamsList.Count;
			m_gridPreview.ReloadData();
		}
	}

	private void ResetAnimTimer()
	{
		if (unlockAnimTimerId != 0)
		{
			TimerMgr.instance.Stop(unlockAnimTimerId);
			unlockAnimTimerId = 0;
		}
		if (lockRefreshTimerId != 0)
		{
			TimerMgr.instance.Stop(lockRefreshTimerId);
			lockRefreshTimerId = 0;
		}
	}

	private void CheckPlayUnlockAnim(HomeCollectBuildData serverData)
	{
		if (bIsPreview || serverData == null)
		{
			return;
		}
		bool flag = curPlanUnlockNum > 0;
		bool flag2 = hasDefaultUnlockShowInfo;
		if (!flag || flag2)
		{
			return;
		}
		ulong num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		string planCacheReadKey = $"HomeCollectionPlanHasUnlock_Plan{m_planId}_{num}";
		if (PlayerPrefsUtility.GetInt(planCacheReadKey) != 0)
		{
			return;
		}
		m_activeLock.Value = true;
		unlockAnimTimerId = TimerMgr.instance.Once((float delta) =>
		{
			unlockAnimTimerId = 0;
			m_animComp.Play("anim_product_TypeReward_lock_in");
			PlayerPrefsUtility.SetInt(planCacheReadKey, 1);
			lockRefreshTimerId = TimerMgr.instance.Once((float num2) =>
			{
				lockRefreshTimerId = 0;
				bool flag3 = curPlanUnlockNum > 0;
				m_activeLock.Value = !flag3;
			}, 1f);
		}, 1f);
	}

	private void OnClickSelect()
	{
		if (!bIsPreview)
		{
			if (curPlanUnlockNum > 0)
			{
				m_selectCallback?.Invoke(m_planId);
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_home_collection_plan_switch_tip");
			}
		}
	}

	private void OnClickViewPort()
	{
		OnClickSelect();
	}

	private void OnClickItemCustomCB(int itemType, int itemId)
	{
		OnClickSelect();
	}

	private void OnPreviewCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellCollectionPreview cellCollectionPreview = m_previewCellComp.Spawn(cell.gameObject, id);
		if (id < m_previewParamsList.Count)
		{
			CellCollectionPreviewParams data = m_previewParamsList.get_Item(id);
			bool disableInfoTip = !bIsPreview;
			if (bIsPreview)
			{
				cellCollectionPreview.SetData(id, data, enableLine: true, disableInfoTip);
			}
			else
			{
				cellCollectionPreview.SetData(id, data, enableLine: true, disableInfoTip, OnClickItemCustomCB);
			}
		}
		m_previewCellDict.set_Item(id, cellCollectionPreview);
	}

	private void OnPreviewCellUnuse(LTableViewCell cell)
	{
		int id = cell.id;
		if (m_previewCellDict.TryGetValue(id, out var _))
		{
			m_previewCellComp.Despawn(id);
			m_previewCellDict.Remove(id);
		}
	}
}
