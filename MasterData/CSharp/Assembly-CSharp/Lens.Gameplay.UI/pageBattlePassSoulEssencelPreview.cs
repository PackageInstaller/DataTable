using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BattlePass;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassSoulEssencelPreview")]
public class pageBattlePassSoulEssencelPreview : Page, ICheckable
{
	protected const string CUR_SELECTED_TAB_ITEM_ID = "curSelectedTabItemId";

	protected const string ON_SELECT_TAB_ID = "onSelectTabId";

	protected const string MODULE_SOUL_ESSENCE_CARD = "moduleSoulEssenceCard";

	protected const string MODULE_SOUL_ESSENCE_BASIC_INFO = "moduleSoulEssenceBasicInfo";

	protected const string IMG_BG = "imgBg";

	protected LTabGroupBinderWrapInt m_curSelectedTabItemId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectTabId;

	protected UIBindingBinderWrap<ModuleSoulEssenceCard> m_moduleSoulEssenceCard;

	protected UIBindingBinderWrap<ModuleSoulEssenceInfo> m_moduleSoulEssenceBasicInfo;

	protected LImageBinderWrap<string> m_imgBg;

	protected const string LIST_TAB_GROUP = "listTabGroup";

	protected LList m_listTabGroup;

	private TableComponent<CellBattlePassSoulEssencePreivewTab> m_tableTabGroup;

	private List<int> cacheSoulEssenceIdList;

	private int m_curSoulEssenceIndex = -1;

	private int m_previewRequestId;

	private int m_pendingSoulEssenceId = -1;

	private int m_basicInfoSoulEssenceId = -1;

	private bool m_previewShown;

	private const string PREVIEW_COMMIT_TIMEOUT_TIMER = "SoulEssencePreviewCommitTimeout";

	private const float PREVIEW_COMMIT_TIMEOUT = 0.5f;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTabGroup = bind.GetComponent<LList>("listTabGroup");
		m_curSelectedTabItemId = new LTabGroupBinderWrapInt("curSelectedTabItemId", bind);
		m_onSelectTabId = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTabId", bind);
		m_moduleSoulEssenceCard = new UIBindingBinderWrap<ModuleSoulEssenceCard>("moduleSoulEssenceCard", bind, this);
		m_moduleSoulEssenceBasicInfo = new UIBindingBinderWrap<ModuleSoulEssenceInfo>("moduleSoulEssenceBasicInfo", bind, this);
		m_imgBg = new LImageBinderWrap<string>("imgBg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleSoulEssenceCard.Dispose();
		m_moduleSoulEssenceBasicInfo.Dispose();
	}

	public override void Created()
	{
		m_tableTabGroup = AddComponent<TableComponent<CellBattlePassSoulEssencePreivewTab>>();
		LList listTabGroup = m_listTabGroup;
		listTabGroup.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTabGroup.onAddHandler, new Action<GameObject, int, bool>(OnList_AddTabGroup));
		m_onSelectTabId.Add = OnSelectSoulEssenceTab;
	}

	public bool Check(UIOptions options)
	{
		return BattlePassStore.CheckShowBattlePass();
	}

	public override void OnPreOpen()
	{
		m_previewRequestId++;
		m_pendingSoulEssenceId = -1;
		m_previewShown = false;
		StopTimer("SoulEssencePreviewCommitTimeout");
		cacheSoulEssenceIdList = store.GetSoulEssenceIdList();
		RefreshTabList(cacheSoulEssenceIdList.Count);
		BattlePassSoulEssencelPreviewOptions battlePassSoulEssencelPreviewOptions = options as BattlePassSoulEssencelPreviewOptions;
		int soulEssenceIndex = GetSoulEssenceIndex(battlePassSoulEssencelPreviewOptions.soulEssenceId);
		if (soulEssenceIndex != -1)
		{
			m_curSelectedTabItemId.Value = soulEssenceIndex;
		}
	}

	public override void OnOpen()
	{
		RefreshSoulEssencePreview();
		UIManager.pushPopUIRTStack(bcubism: false);
	}

	public override void OnClose()
	{
		m_previewRequestId++;
		m_pendingSoulEssenceId = -1;
		StopTimer("SoulEssencePreviewCommitTimeout");
		UIManager.popUIRTStack();
		OnCloseCallback();
	}

	private void RefreshTabList(int count)
	{
		m_listTabGroup.totalCount = count;
		m_listTabGroup.ReloadData();
	}

	private void OnList_AddTabGroup(GameObject go, int index, bool isAnim)
	{
		CellBattlePassSoulEssencePreivewTab cellBattlePassSoulEssencePreivewTab = m_tableTabGroup.Spawn(go, index);
		m_listTabGroup.SetTableComponent(bAdd: true, index, cellBattlePassSoulEssencePreivewTab);
		if (cacheSoulEssenceIdList != null)
		{
			int soulEssenceId = cacheSoulEssenceIdList.get_Item(index);
			cellBattlePassSoulEssencePreivewTab.InitData(index, soulEssenceId);
		}
	}

	private void OnSelectSoulEssenceTab(int index)
	{
		m_curSoulEssenceIndex = index;
		RefreshSoulEssencePreview();
	}

	private int GetSoulEssenceIndex(int soulEssenceId)
	{
		if (cacheSoulEssenceIdList == null || cacheSoulEssenceIdList.Count == 0)
		{
			return -1;
		}
		for (int i = 0; i < cacheSoulEssenceIdList.Count; i++)
		{
			if (cacheSoulEssenceIdList.get_Item(i) == soulEssenceId)
			{
				return i;
			}
		}
		return 0;
	}

	private void RefreshSoulEssencePreview()
	{
		if (m_curSoulEssenceIndex == -1 || cacheSoulEssenceIdList == null)
		{
			return;
		}
		int configId = cacheSoulEssenceIdList.get_Item(m_curSoulEssenceIndex);
		SoulEssenceManager.SoulessenceItem previewSoulEssenceItem = AzurWorld.SoulEssenceMgr.getPreviewSoulEssenceItem(configId);
		int soulEssenceGuid = previewSoulEssenceItem.soulEssenceId;
		if (soulEssenceGuid != m_pendingSoulEssenceId)
		{
			int requestId = ++m_previewRequestId;
			m_pendingSoulEssenceId = soulEssenceGuid;
			NewOrResetTimer("SoulEssencePreviewCommitTimeout", (float _) =>
			{
				CommitPreview(soulEssenceGuid, requestId);
			}, 0.5f);
			if (!m_previewShown)
			{
				m_previewShown = true;
				RefreshBasicInfo(soulEssenceGuid);
			}
			m_moduleSoulEssenceCard.Value.InitModule(soulEssenceGuid, isCanRotate: true, ModuleSoulEssenceCardType.SoulEssencePreview, () =>
			{
				CommitPreview(soulEssenceGuid, requestId);
			}, deferOffsetToReady: true);
		}
	}

	private void CommitPreview(int soulEssenceGuid, int requestId)
	{
		if (requestId == m_previewRequestId)
		{
			StopTimer("SoulEssencePreviewCommitTimeout");
			m_pendingSoulEssenceId = -1;
			RefreshBasicInfo(soulEssenceGuid);
		}
	}

	private void RefreshBasicInfo(int soulEssenceGuid)
	{
		if (soulEssenceGuid != m_basicInfoSoulEssenceId)
		{
			m_basicInfoSoulEssenceId = soulEssenceGuid;
			m_imgBg.Value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulEssenceGuid).textureBg[0];
			ModuleSoulEssenceBasicInfoOptions moduleSoulEssenceBasicInfoOptions = ClassManager.Get<ModuleSoulEssenceBasicInfoOptions>();
			moduleSoulEssenceBasicInfoOptions.soulEssenceConfigId = soulEssenceGuid;
			moduleSoulEssenceBasicInfoOptions.soulEssenceGuid = 0;
			moduleSoulEssenceBasicInfoOptions.isPreview = true;
			moduleSoulEssenceBasicInfoOptions.isMaxPreview = m_moduleSoulEssenceBasicInfo.Value.GetIsMaxPreview();
			m_moduleSoulEssenceBasicInfo.Value.InitModule(moduleSoulEssenceBasicInfoOptions);
		}
	}
}
