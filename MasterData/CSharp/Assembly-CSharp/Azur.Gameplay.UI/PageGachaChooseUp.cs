using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageGachaChooseUp")]
public class PageGachaChooseUp : Page
{
	protected const string OBJ_TIPS = "obj_tips";

	protected const string OBJ_BTN = "obj_btn";

	protected const string ITEM_SOUL_SESSNCE = "item_soulSessnce";

	protected const string ON_CLICK_GAIN = "OnClick_Gain";

	protected const string TXT_TIPS = "txt_Tips";

	protected const string ON_CLICK_CLOSE = "OnClick_Close";

	protected const string TXT_TITLE = "txt_Title";

	protected const string BTN_CANCEL = "btn_cancel";

	protected const string GO_CANCEL = "go_cancel";

	protected const string TXT_CONFIRM = "txt_confirm";

	protected GameObjectBinderWrapBool m_objTips;

	protected GameObjectBinderWrapBool m_objBtn;

	protected LListBinderModuleWrap<CellJourneySoulEssenceItem> m_itemSoulSessnce;

	protected LButtonBinderWrap<UnityAction> m_onClickGain;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LButtonBinderWrap<UnityAction> m_btnCancel;

	protected GameObjectBinderWrapBool m_goCancel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtConfirm;

	protected const string CONTENT = "Content";

	protected LAdaptiveSelectionGroup m_content;

	private GachaPoolItem m_gachaPoolItem;

	private List<List<int>> m_soulessenceSSRList = new List<List<int>>();

	private List<RewardData> m_rewardDataList = new List<RewardData>();

	private int m_currentSelectedId;

	private int m_currentUpId;

	private List<CellJourneySoulEssenceItem> m_cellList = new List<CellJourneySoulEssenceItem>();

	private readonly List<LAdaptiveSelectionItem> selectionItems = new List<LAdaptiveSelectionItem>();

	private Action m_autoSelectCallback;

	private const float SelectionMaskWidth = 2100f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_content = bind.GetComponent<LAdaptiveSelectionGroup>("Content");
		m_objTips = new GameObjectBinderWrapBool("obj_tips", bind);
		m_objBtn = new GameObjectBinderWrapBool("obj_btn", bind);
		m_itemSoulSessnce = new LListBinderModuleWrap<CellJourneySoulEssenceItem>("item_soulSessnce", bind, this);
		m_onClickGain = new LButtonBinderWrap<UnityAction>("OnClick_Gain", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_Tips", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("OnClick_Close", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btn_cancel", bind);
		m_goCancel = new GameObjectBinderWrapBool("go_cancel", bind);
		m_txtConfirm = new LTextMeshProUGUIBinderWrap<string>("txt_confirm", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_itemSoulSessnce.Dispose();
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClickClose;
		m_onClickGain.Add = OnClickConfirm;
		m_itemSoulSessnce.SetOnAddAction(OnSoulSessnceGen);
		m_content.RegisterOnSelectedIndexChanged(OnSelectedIndexChanged);
		m_content.SetMaxVisibleItemCount(7);
		EventAdapter<EGachaEvent>.instance.RegisterEvent(EGachaEvent.RefreshCurrentGachaPool, OnGachaRefresh);
	}

	public override void Destroy()
	{
		m_onClickClose.Remove = OnClickClose;
		m_onClickGain.Remove = OnClickConfirm;
		m_content.UnregisterOnSelectedIndexChanged(OnSelectedIndexChanged);
		EventAdapter<EGachaEvent>.instance.UnregisterEvent(EGachaEvent.RefreshCurrentGachaPool, OnGachaRefresh);
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		selectionItems.Clear();
		m_content?.ResetExternalLayoutOffsetX(immediate: true);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (options != null && options is PageGachaChooseUpOptions)
		{
			PageGachaChooseUpOptions pageGachaChooseUpOptions = options as PageGachaChooseUpOptions;
			SetData(pageGachaChooseUpOptions.gachaPoolItem);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		ClearAutoSelectCallback();
		m_currentSelectedId = 0;
		m_currentUpId = 0;
		m_cellList.Clear();
		selectionItems.Clear();
		if (options is PageGachaChooseUpOptions { onCloseCallback: { } onCloseCallback })
		{
			onCloseCallback();
		}
	}

	private void SetData(GachaPoolItem gachaPoolItem)
	{
		m_txtConfirm.Value = TDWordsTable.Get("ui_gacha_aimchoose_buttom");
		m_gachaPoolItem = gachaPoolItem;
		if (gachaPoolItem == null || gachaPoolItem.tDGachaPool == null)
		{
			MJLog.LogError("PageGachaChooseUp.SetData: gachaPoolItem or tDGachaPool is null");
			return;
		}
		m_currentUpId = 0;
		if (gachaPoolItem.pooInfo != null && gachaPoolItem.pooInfo.gachaPool != null)
		{
			m_currentUpId = (int)((gachaPoolItem.pooInfo.gachaPool.aimedItemIds != null && gachaPoolItem.pooInfo.gachaPool.aimedItemIds.Length != 0) ? gachaPoolItem.pooInfo.gachaPool.aimedItemIds[0] : 0);
		}
		m_currentSelectedId = 0;
		m_soulessenceSSRList = gachaPoolItem.tDGacha.selfChooseuplist;
		if (m_soulessenceSSRList == null || m_soulessenceSSRList.Count == 0)
		{
			MJLog.LogError("PageGachaChooseUp.SetData: soulessence_SSR is null or empty");
			return;
		}
		m_rewardDataList.Clear();
		for (int i = 0; i < m_soulessenceSSRList.Count; i++)
		{
			List<int> list = m_soulessenceSSRList.get_Item(i);
			if (list != null && list.Count >= 2)
			{
				m_rewardDataList.Add(new RewardData
				{
					itemType = 9,
					itemId = list.get_Item(1),
					itemNum = 1
				});
			}
		}
		m_cellList.Clear();
		int num = -1;
		if (m_currentUpId != 0)
		{
			for (int j = 0; j < m_rewardDataList.Count; j++)
			{
				if (m_rewardDataList.get_Item(j).itemId == m_currentUpId)
				{
					num = j;
					break;
				}
			}
		}
		m_itemSoulSessnce.Count = m_rewardDataList.Count;
		ClearAutoSelectCallback();
		if (num >= 0)
		{
			int selectIdx = num;
			LList lList = m_itemSoulSessnce.bindData.obj as LList;
			if (lList != null && lList.isLoaded)
			{
				AutoSelectUpItem(selectIdx);
			}
			else if (lList != null)
			{
				m_autoSelectCallback = () =>
				{
					AutoSelectUpItem(selectIdx);
					ClearAutoSelectCallback();
				};
				lList.onLoadCompleteHandler = (Action)Delegate.Combine(lList.onLoadCompleteHandler, m_autoSelectCallback);
			}
		}
		else
		{
			LList lList2 = m_itemSoulSessnce.bindData.obj as LList;
			if (lList2 != null && lList2.isLoaded)
			{
				m_content?.ScrollItemToStart(0, immediate: true);
			}
			else if (lList2 != null)
			{
				m_autoSelectCallback = () =>
				{
					m_content?.ScrollItemToStart(0, immediate: true);
					ClearAutoSelectCallback();
				};
				lList2.onLoadCompleteHandler = (Action)Delegate.Combine(lList2.onLoadCompleteHandler, m_autoSelectCallback);
			}
		}
		UpdateButtonState();
	}

	private void ClearAutoSelectCallback()
	{
		if (m_autoSelectCallback != null)
		{
			LList lList = m_itemSoulSessnce.bindData.obj as LList;
			if (lList != null)
			{
				lList.onLoadCompleteHandler = (Action)Delegate.Remove(lList.onLoadCompleteHandler, m_autoSelectCallback);
			}
			m_autoSelectCallback = null;
		}
	}

	private void AutoSelectUpItem(int index)
	{
		if (m_content == null || index < 0 || index >= m_rewardDataList.Count)
		{
			return;
		}
		m_content.SelectIndex(index, immediate: true);
		if ((bool)navigationBinding && index > 0)
		{
			if (navigationBinding.IsInitialized)
			{
				navigationBinding.SetSelectedIndex(0, index);
			}
			else
			{
				Action handler = null;
				handler = () =>
				{
					navigationBinding.SetSelectedIndex(0, index);
					navigationBinding.OnInitCompleted -= handler;
				};
				navigationBinding.OnInitCompleted += handler;
			}
		}
		int count = m_rewardDataList.Count;
		if (index < count / 2)
		{
			m_content.ScrollItemToStart(index, immediate: true);
		}
		else
		{
			m_content.ScrollItemToEnd(index, immediate: true);
		}
	}

	private void OnSoulSessnceGen(GameObject go, int index, bool isReload, CellJourneySoulEssenceItem cell)
	{
		if (cell == null || index < 0 || index >= m_rewardDataList.Count)
		{
			return;
		}
		cell.InitData(m_rewardDataList.get_Item(index));
		bool show = m_rewardDataList.get_Item(index).itemId == m_currentUpId;
		cell.SetReceive(show, TDWordsTable.GetValue("residual_code_cellskillitem_02"));
		if (m_content != null && cell.SelectionItem != null)
		{
			m_content.RegisterItem(cell.SelectionItem);
			CacheSelectionItem(index, cell.SelectionItem);
		}
		if (index >= m_cellList.Count)
		{
			while (m_cellList.Count <= index)
			{
				m_cellList.Add(null);
			}
		}
		m_cellList.set_Item(index, cell);
	}

	private void OnSelectedIndexChanged(int index)
	{
		if (index < 0 || index >= m_rewardDataList.Count)
		{
			m_currentSelectedId = 0;
			UpdateButtonState();
			return;
		}
		m_currentSelectedId = m_rewardDataList.get_Item(index).itemId;
		if (index < selectionItems.Count)
		{
			UIUtil.RefreshSelectionGroupMaskOffset(m_content, selectionItems.get_Item(index), 2100f);
		}
		UpdateButtonState();
	}

	private void CacheSelectionItem(int index, LAdaptiveSelectionItem selectionItem)
	{
		while (selectionItems.Count <= index)
		{
			selectionItems.Add(null);
		}
		selectionItems.set_Item(index, selectionItem);
	}

	private void UpdateButtonState()
	{
		m_objBtn.Value = false;
		if (m_currentSelectedId != m_currentUpId)
		{
			m_objBtn.Value = true;
		}
	}

	private void OnClickConfirm()
	{
		if (m_gachaPoolItem == null || m_currentSelectedId == 0)
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		int num = 0;
		if (m_gachaPoolItem.pooInfo != null && m_gachaPoolItem.pooInfo.pities != null)
		{
			foreach (GachaPity pity in m_gachaPoolItem.pooInfo.pities)
			{
				if (m_gachaPoolItem.tDGacha.guaranteeId.Contains((int)pity.pityId))
				{
					TDGachaGuarantee data = TDBaseTable<TDGachaGuaranteeTable, TDGachaGuarantee, int>.GetData((int)pity.pityId);
					if (data.guaranteeType == 2)
					{
						num = data.guaranteeCount - (int)pity.pityCount;
						break;
					}
				}
			}
		}
		TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_currentSelectedId);
		string arg = ((data2.id != 0) ? data2.name.value : m_currentSelectedId.ToString());
		pageCommonTipParams.txtContent = string.Format(TDWordsTable.GetValue("ui_gacha_soulessence_chosen"), arg, num);
		pageCommonTipParams.confirmCallback = () =>
		{
			AzurWorld.GachaMgr.ReqGachaSoulessenceChooseUp(m_gachaPoolItem.tDGacha.gachaId, m_currentSelectedId);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnClickClose()
	{
		UIManager.Close("pageGachaChooseUp");
	}

	private void OnGachaRefresh(EGachaEvent events, VarList varList)
	{
		if (m_gachaPoolItem == null)
		{
			return;
		}
		SCGetGachaInfo gachaInfo = AzurWorld.GachaMgr.GetGachaInfo();
		if (gachaInfo != null && gachaInfo.gachaPools != null)
		{
			foreach (GachaPoolInfo gachaPool in gachaInfo.gachaPools)
			{
				if (gachaPool.gachaPool.poolId == m_gachaPoolItem.tDGacha.gachaId)
				{
					m_gachaPoolItem.pooInfo = gachaPool;
					m_currentUpId = (int)((gachaPool.gachaPool.aimedItemIds != null && gachaPool.gachaPool.aimedItemIds.Length != 0) ? gachaPool.gachaPool.aimedItemIds[0] : 0);
					m_currentSelectedId = 0;
					break;
				}
			}
		}
		UpdateButtonState();
	}
}
