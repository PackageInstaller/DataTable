using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassSoulEssenceSelect")]
public class PageBattlePassSoulEssenceSelect : Page, IUpdateSystem
{
	private const string TXT_TIPS = "txtTips";

	private const string TXT_LOG_PRESS_TIPS = "txtLogPressTips";

	private const string ON_CLICK_SELECT = "onClickSelect";

	private const string ACTIVE_BOTTOM_INFO = "activeBottomInfo";

	private const string TXT_TITLE = "txtTitle";

	private const string TXT_BUY = "txtBuy";

	private LTextMeshProUGUIBinderWrap<string> m_txtTips;

	private LTextMeshProUGUIBinderWrap<string> m_txtLogPressTips;

	private LButtonBinderWrap<UnityAction> m_onClickSelect;

	private GameObjectBinderWrapBool m_activeBottomInfo;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuy;

	private const string RECT_SOUL_ESSENCE = "rect_soulEssence";

	private const string LIST_SOUL_ESSENCE = "listSoulEssence";

	private const string TRANS_IMG_FG = "transImgFg";

	private const string TRANSFORM = "transform";

	private RectTransform m_rectSoulEssence;

	private LList m_listSoulEssence;

	private RectTransform m_transImgFg;

	private RectTransform m_transform;

	private LList listSoulEssence;

	private TableComponent<CellBattlePassSoulEssenceItem> m_TableSoulEssence;

	private List<int> m_cacheSoulEssenceIdList = new List<int>();

	private int m_selectedSoulEssenceId;

	private float scaleAnimTime;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectSoulEssence = bind.GetComponent<RectTransform>("rect_soulEssence");
		m_listSoulEssence = bind.GetComponent<LList>("listSoulEssence");
		m_transImgFg = bind.GetComponent<RectTransform>("transImgFg");
		m_transform = bind.GetComponent<RectTransform>("transform");
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txtTips", bind);
		m_txtLogPressTips = new LTextMeshProUGUIBinderWrap<string>("txtLogPressTips", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClickSelect", bind);
		m_activeBottomInfo = new GameObjectBinderWrapBool("activeBottomInfo", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_txtBuy = new LTextMeshProUGUIBinderWrap<string>("txtBuy", bind);
	}

	public override void Created()
	{
		listSoulEssence = m_listSoulEssence;
		m_TableSoulEssence = AddComponent<TableComponent<CellBattlePassSoulEssenceItem>>();
		LList lList = listSoulEssence;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddSoulEssence));
		m_onClickSelect.Add = OnClickSelect;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
		if (options is BattlePassSoulEssenceSelectOptions { itemId: >0 } battlePassSoulEssenceSelectOptions)
		{
			m_cacheSoulEssenceIdList = BattlePassStore.GetSoulEssenceIdListByItemId(battlePassSoulEssenceSelectOptions.itemId);
		}
		else
		{
			MJLog.LogError("打开通行证灵子选择界面未传入正确参数！默认用当期配置兜底", ELogModule.BattlePass);
			m_cacheSoulEssenceIdList = store.GetSoulEssenceIdList();
		}
		m_txtTitle.Value = TDWordsTable.GetValue("ui_battlepass_choose_soulessence_title");
		m_txtTips.Value = TDWordsTable.GetValue("ui_battlepass_choose_soulessence_desc");
		m_txtLogPressTips.Value = TDWordsTable.GetValue("ui_battlepass_choose_soulessence_view");
		m_txtBuy.Value = TDWordsTable.GetValue("ui_battlepass_choose_soulessence_claim");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_selectedSoulEssenceId = 0;
		RefreshSoulEssenceList();
		RefreshImgBg();
		ResetScaleAnimTime();
	}

	public void OnUpdate(float time)
	{
		if (!(scaleAnimTime <= 0f))
		{
			scaleAnimTime -= time;
			RebuildForScaleAnim();
		}
	}

	public override void OnClose()
	{
		ResetScaleAnimTime();
		UnRegisterEvents();
		LList lList = listSoulEssence;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddSoulEssence));
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	private void OnList_AddSoulEssence(GameObject go, int index, bool isAnim)
	{
		CellBattlePassSoulEssenceItem cellBattlePassSoulEssenceItem = m_TableSoulEssence.Spawn(go, index);
		listSoulEssence.SetTableComponent(bAdd: true, index, cellBattlePassSoulEssenceItem);
		int soulEssenceId = m_cacheSoulEssenceIdList.get_Item(index);
		cellBattlePassSoulEssenceItem.InitData(soulEssenceId, ClickSelectItem, SetScaleAnimTime);
	}

	private void RefreshImgBg()
	{
		if (!Mathf.Approximately(m_transform.rect.width / m_transImgFg.rect.width, 1f))
		{
			float x = m_transform.rect.width - m_transImgFg.rect.width;
			m_transImgFg.sizeDelta = new Vector2(x, m_transImgFg.sizeDelta.y);
		}
	}

	private void RefreshSoulEssenceList()
	{
		listSoulEssence.totalCount = m_cacheSoulEssenceIdList.Count;
		listSoulEssence.ReloadData();
		if (InputManager.IsEnableGamePad)
		{
			ClickSelectItem(m_cacheSoulEssenceIdList.get_Item(0));
		}
		else
		{
			ClickSelectItem(0);
		}
	}

	private void ClickSelectItem(int soulEssenceId)
	{
		m_selectedSoulEssenceId = soulEssenceId;
		foreach (KeyValuePair<GameObject, CellBattlePassSoulEssenceItem> cell in m_TableSoulEssence.GetCells())
		{
			cell.Value.SetSelected(soulEssenceId);
		}
		m_activeBottomInfo.Value = m_selectedSoulEssenceId != 0;
	}

	private void OnClickSelect()
	{
		if (m_selectedSoulEssenceId == 0)
		{
			return;
		}
		BattlePassSoulEssenceSelectOptions battlePassSoulEssenceSelectOptions = options as BattlePassSoulEssenceSelectOptions;
		int itemId = ((battlePassSoulEssenceSelectOptions != null && battlePassSoulEssenceSelectOptions.itemId > 0) ? battlePassSoulEssenceSelectOptions.itemId : store.GetSoulEssenceItemId());
		if (itemId <= 0)
		{
			MJLog.LogError("通行证灵子自选界面未获取到道具Id!", ELogModule.BattlePass);
			return;
		}
		int targetSoulEssenceId = m_selectedSoulEssenceId;
		string value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(targetSoulEssenceId).name.value;
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		if (AzurWorld.SoulEssenceMgr.getSoulEssenceListCount() >= TDGameTable.GetData("BAG_LIMIT_SOULESSENCE").intVal)
		{
			pageCommonTipParams.autoClose = true;
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_tips_soulessencebag_full");
			pageCommonTipParams.confirmCallback = () =>
			{
				if (UIManager.IsPageShowed("pageBag"))
				{
					UIManager.GetPage<PageBag>("pageBag")?.SwitchToBagType(1);
				}
				else
				{
					LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
					luaOptions.table.Set("bagType", 1);
					UIManager.Open("pageBag", luaOptions);
				}
				UIManager.Close(name);
			};
		}
		else
		{
			pageCommonTipParams.txtContent = TDWordsTable.Get("ui_battlepass_soulessence_confirm", value);
			pageCommonTipParams.confirmCallback = () =>
			{
				UIManager.Close(name);
				ulong[] args = new ulong[2]
				{
					9uL,
					(ulong)targetSoulEssenceId
				};
				AzurWorld.BagMgr.ReqUseItem(itemId, 1u, args, (Rewards rewards) =>
				{
					if (rewards != null)
					{
						AzurWorld.RewardManager.ShowReward(rewards, 0, fromShop: false, sort: false);
					}
				});
			};
		}
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public void SetScaleAnimTime(float animTime)
	{
		scaleAnimTime = animTime;
	}

	private void RebuildForScaleAnim()
	{
		LayoutRebuilder.MarkLayoutForRebuild(m_rectSoulEssence);
	}

	private void ResetScaleAnimTime()
	{
		scaleAnimTime = 0f;
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}
}
