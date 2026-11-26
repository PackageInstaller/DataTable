using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Protocal.Cs;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScenarioGoodsWanted : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string IMG_ICON = "img_icon";

	protected const string ACTIVE_SELECT = "active_select";

	protected const string ACTIVE_DONE = "active_done";

	protected const string ACTIVE_ACCEPTED = "active_accepted";

	protected const string ACTIVE_ITEM = "active_item";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string ICON_PAY = "icon_pay";

	protected const string TXT_PAY = "txt_pay";

	protected const string TXT_DIFF = "txt_diff";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected GameObjectBinderWrapBool m_activeDone;

	protected GameObjectBinderWrapBool m_activeAccepted;

	protected GameObjectBinderWrapBool m_activeItem;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected LImageBinderWrap<string> m_iconPay;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPay;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDiff;

	protected const string CTRL_DIFF = "ctrl_diff";

	protected LUIStateController m_ctrlDiff;

	private int m_goodId;

	private bool m_hasData;

	private EWantedState m_state;

	private Action<int> m_onSelectCallback;

	private static readonly string[] DiffStateNames = new string[3] { "简单", "困难", "极难" };

	private static readonly string[] DiffWordsKeys = new string[3] { "Cul104001_wanted_difficult_easy", "Cul104001_wanted_difficult_normal", "Cul104001_wanted_difficult_hard" };

	public int GoodId => m_goodId;

	public EWantedState State => m_state;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ctrlDiff = bind.GetComponent<LUIStateController>("ctrl_diff");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeDone = new GameObjectBinderWrapBool("active_done", bind);
		m_activeAccepted = new GameObjectBinderWrapBool("active_accepted", bind);
		m_activeItem = new GameObjectBinderWrapBool("active_item", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_iconPay = new LImageBinderWrap<string>("icon_pay", bind);
		m_txtPay = new LTextMeshProUGUIBinderWrap<string>("txt_pay", bind);
		m_txtDiff = new LTextMeshProUGUIBinderWrap<string>("txt_diff", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public void SetData(TDGameEventsCulEventWanted wantedCfg, GrowUpGoodInfo goodInfo, Action<int> onSelect, string currencyIcon)
	{
		m_goodId = wantedCfg.shopid;
		m_onSelectCallback = onSelect;
		m_hasData = goodInfo != null;
		m_activeItem.Value = m_hasData;
		m_activeEmpty.Value = !m_hasData;
		if (!m_hasData)
		{
			m_state = EWantedState.Locked;
			m_activeDone.Value = false;
			m_activeAccepted.Value = false;
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(wantedCfg.wantedicon);
		if (data != null && data.petIcon != null && data.petIcon.Length != 0)
		{
			m_imgIcon.Value = data.petIcon[0];
		}
		m_state = GetWantedState(goodInfo, wantedCfg);
		m_activeDone.Value = m_state == EWantedState.Done;
		m_activeAccepted.Value = m_state == EWantedState.Accepted;
		RefreshDifficulty(wantedCfg.difficulty);
	}

	private void RefreshDifficulty(int difficulty)
	{
		if (difficulty < 0 || difficulty >= DiffStateNames.Length)
		{
			m_txtDiff.Value = string.Empty;
			return;
		}
		m_txtDiff.Value = TDWordsTable.GetValue(DiffWordsKeys[difficulty]);
		m_ctrlDiff.SetToUIState(DiffStateNames[difficulty]);
	}

	private static EWantedState GetWantedState(GrowUpGoodInfo goodInfo, TDGameEventsCulEventWanted wantedCfg)
	{
		if (goodInfo.state == EGrowUpShopGoodState.Normal)
		{
			return EWantedState.CanPick;
		}
		List<GrowUpEventData> eventList = AzurWorld.scenarioManager.RuntimeData.eventList;
		foreach (int item in wantedCfg.eventid)
		{
			for (int i = 0; i < eventList.Count; i++)
			{
				if (eventList.get_Item(i).eventId == item)
				{
					return EWantedState.Accepted;
				}
			}
		}
		return EWantedState.Done;
	}

	public void SetSelection(bool selected)
	{
		m_activeSelect.Value = selected;
	}

	private void OnClick()
	{
		m_onSelectCallback?.Invoke(m_goodId);
	}
}
