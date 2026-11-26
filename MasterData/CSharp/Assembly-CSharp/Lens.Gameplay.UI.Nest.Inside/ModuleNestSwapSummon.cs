using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Nest.Inside;

public class ModuleNestSwapSummon : UIModule
{
	private struct SwapData
	{
		public ulong guid;

		public int index;

		public int entityId;
	}

	private const string ACTIVE = "active";

	private const string LIST_PETS = "listPets";

	private const string TXT_BOTTOM = "txt_bottom";

	private const string TXT_TOP = "txt_top";

	private const string ON_CLICK_BG = "onClickBg";

	private GameObjectBinderWrapBool m_active;

	private LListBinderModuleWrap<CellNestSwapSummon> m_listPets;

	private LTextMeshProUGUIBinderWrap<string> m_txtBottom;

	private LTextMeshProUGUIBinderWrap<string> m_txtTop;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private const string CANVAS_GROUP = "canvasGroup";

	private const string ANI = "ani";

	private CanvasGroup m_canvasGroup;

	private Animation m_ani;

	private TimerComponent m_timer;

	private List<SwapData> listData = new List<SwapData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvasGroup");
		m_ani = bind.GetComponent<Animation>("ani");
		m_active = new GameObjectBinderWrapBool("active", bind);
		m_listPets = new LListBinderModuleWrap<CellNestSwapSummon>("listPets", bind, this);
		m_txtBottom = new LTextMeshProUGUIBinderWrap<string>("txt_bottom", bind);
		m_txtTop = new LTextMeshProUGUIBinderWrap<string>("txt_top", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClickBg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPets.Dispose();
	}

	public override void Created()
	{
		gameObject.transform.parent.gameObject?.SetActive(value: false);
		m_timer = AddComponent<TimerComponent>();
		m_active.Value = false;
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.StartSwapSummon, OnStartSwap);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.CancelSwapSummon, OnCancel);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KiBoSummonCancel, OnCancel);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.ConfirmSwapSummon, OnEndSwap);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.ClickConfirmSwapSummon, BlockInput);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_txtTop.Value = TDWordsTable.GetValue("nestcoop_combat_changecard_PC_1");
			m_txtBottom.Value = TDWordsTable.GetValue("nestcoop_combat_changecard_PC_2");
		}
		else
		{
			m_txtTop.Value = TDWordsTable.GetValue("nestcoop_combat_changecard_MOBILE_1");
			m_txtBottom.Value = TDWordsTable.GetValue("nestcoop_combat_changecard_MOBILE_2");
		}
		m_listPets.SetOnAddAction((GameObject obj, int index, bool ani, CellNestSwapSummon cell) =>
		{
			if (index >= 0 && index < listData.Count)
			{
				SwapData swapData = listData.get_Item(index);
				cell.SetData(swapData.guid, swapData.entityId, swapData.index, OnClickPet);
			}
		});
		m_onClickBg.Add = OnClickBg;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_active.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.StartSwapSummon, OnStartSwap);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.CancelSwapSummon, OnCancel);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KiBoSummonCancel, OnCancel);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.ConfirmSwapSummon, OnEndSwap);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.ClickConfirmSwapSummon, BlockInput);
		m_timer.RemoveTimer("close");
		m_timer.RemoveTimer("autoCancel");
	}

	private void OnStartSwap(EKiboDuelEvent e, VarList v)
	{
		listData.Clear();
		m_active.Value = true;
		gameObject.transform.parent.gameObject?.SetActive(value: true);
		m_canvasGroup.blocksRaycasts = true;
		m_ani.Rewind();
		m_ani.Play("anim_DuelNestCoopInside_cardInfo_in");
		List<ulong> obj = v.GetObject(0) as List<ulong>;
		Dictionary<ulong, int> dictionary = v.GetObject(1) as Dictionary<ulong, int>;
		int num = 1;
		foreach (ulong item2 in obj)
		{
			SwapData item = new SwapData
			{
				guid = item2,
				index = num,
				entityId = dictionary.get_Item(item2)
			};
			listData.Add(item);
			num++;
		}
		m_listPets.Count = 0;
		m_listPets.Count = listData.Count;
		m_timer.RemoveTimer("close");
		m_timer.AddTimerOnce("autoCancel", AutoCancel, 5f);
	}

	private void OnEndSwap(EKiboDuelEvent e, VarList v)
	{
		m_timer.RemoveTimer("autoCancel");
		m_timer.RemoveTimer("close");
		BlockInput();
		m_timer.AddTimerOnce("close", (float f) =>
		{
			m_ani.Rewind();
			m_ani.Play("anim_DuelNestCoopInside_cardInfo_out");
			AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.EndSwapSummon);
			m_timer.RemoveTimer("close");
			m_timer.AddTimerOnce("close", (float num) =>
			{
				m_active.Value = false;
			}, 0.2f);
		}, 0.4f);
	}

	private void BlockInput(EKiboDuelEvent e = EKiboDuelEvent.ClickConfirmSwapSummon, VarList v = null)
	{
		m_canvasGroup.blocksRaycasts = false;
	}

	private void OnCancel(EKiboDuelEvent e, VarList v)
	{
		m_timer.RemoveTimer("autoCancel");
		m_timer.RemoveTimer("close");
		m_timer.RemoveTimer("close1");
		BlockInput();
		if (m_active.Value)
		{
			m_ani.Rewind();
			m_ani.Play("anim_DuelNestCoopInside_cardInfo_out");
			AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.EndSwapSummon);
			m_timer.AddTimerOnce("close", (float f) =>
			{
				m_active.Value = false;
			}, 0.2f);
		}
	}

	private void OnClickPet(ulong guid)
	{
		m_timer.RemoveTimer("autoCancel");
		AzurWorld.KiboDuelSystemMgr.HandleSwapSummonConfirm(guid);
	}

	private void AutoCancel(float f)
	{
		AzurWorld.KiboDuelSystemMgr.HandleSwapSummonCancel();
	}

	private void OnClickBg()
	{
		m_timer.RemoveTimer("autoCancel");
		AzurWorld.KiboDuelSystemMgr.HandleSwapSummonCancel();
	}
}
