using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.KiboDuelArena;

public class ModuleKiboArenaSwapSummon : UIModule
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

	private LListBinderModuleWrap<CellKiboArenaSwapSummon> m_listPets;

	private LTextMeshProUGUIBinderWrap<string> m_txtBottom;

	private LTextMeshProUGUIBinderWrap<string> m_txtTop;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private const string CANVAS_GROUP = "canvasGroup";

	private const string ANI = "ani";

	private const string SHORTCUT_RICH_TEXT_TOP = "shortcutRichTextTop";

	private const string SHORTCUT_RICH_TEXT_BOTTOM = "shortcutRichTextBottom";

	private CanvasGroup m_canvasGroup;

	private Animation m_ani;

	private LShortcutRichText m_shortcutRichTextTop;

	private LShortcutRichText m_shortcutRichTextBottom;

	private TimerComponent m_timer;

	private List<SwapData> listData = new List<SwapData>();

	private bool m_isClosing;

	private TableComponent<CellShortcutKey> m_keyModuleTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvasGroup");
		m_ani = bind.GetComponent<Animation>("ani");
		m_shortcutRichTextTop = bind.GetComponent<LShortcutRichText>("shortcutRichTextTop");
		m_shortcutRichTextBottom = bind.GetComponent<LShortcutRichText>("shortcutRichTextBottom");
		m_active = new GameObjectBinderWrapBool("active", bind);
		m_listPets = new LListBinderModuleWrap<CellKiboArenaSwapSummon>("listPets", bind, this);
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
		m_timer = AddComponent<TimerComponent>();
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.StartSwapSummon, OnStartSwap);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.CancelSwapSummon, OnCancel);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.ConfirmSwapSummon, OnEndSwap);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.ClickConfirmSwapSummon, BlockInput);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.EnterNormal, OnEnterNormal);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_keyModuleTable = AddComponent<TableComponent<CellShortcutKey>>();
		m_shortcutRichTextTop.SetKeyModuleTable(m_keyModuleTable);
		m_shortcutRichTextBottom.SetKeyModuleTable(m_keyModuleTable);
		SetTipText();
		m_listPets.SetOnAddAction((GameObject obj, int index, bool ani, CellKiboArenaSwapSummon cell) =>
		{
			if (index >= 0 && index < listData.Count)
			{
				SwapData swapData = listData.get_Item(index);
				cell.SetData(swapData.guid, swapData.entityId, swapData.index, OnClickPet);
			}
		});
		m_onClickBg.Add = OnClickBg;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_active.Value = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_active.Value = false;
		m_isClosing = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.StartSwapSummon, OnStartSwap);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.CancelSwapSummon, OnCancel);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.ConfirmSwapSummon, OnEndSwap);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.ClickConfirmSwapSummon, BlockInput);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.EnterNormal, OnEnterNormal);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_shortcutRichTextTop.SetText(null);
		m_shortcutRichTextBottom.SetText(null);
		m_timer.RemoveTimer("close");
		m_timer.RemoveTimer("autoCancel");
	}

	private void OnStartSwap(EKiboArenaSystemEvent e, VarList v)
	{
		listData.Clear();
		m_isClosing = false;
		m_active.Value = true;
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
		if (!LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			m_timer.AddTimerOnce("autoCancel", AutoCancel, 5f);
		}
		if (navigationBinding != null)
		{
			navigationBinding.ResetCurrentArea();
		}
	}

	private void OnEndSwap(EKiboArenaSystemEvent e, VarList v)
	{
		m_timer.RemoveTimer("autoCancel");
		m_timer.RemoveTimer("close");
		BlockInput();
		if (m_isClosing)
		{
			return;
		}
		m_isClosing = true;
		m_timer.AddTimerOnce("close", (float f) =>
		{
			m_ani.Rewind();
			m_ani.Play("anim_DuelNestCoopInside_cardInfo_out");
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.EndSwapSummon);
			m_timer.RemoveTimer("close");
			m_timer.AddTimerOnce("close", (float num) =>
			{
				m_active.Value = false;
			}, 0.2f);
		}, 0.4f);
	}

	private void BlockInput(EKiboArenaSystemEvent e = EKiboArenaSystemEvent.ClickConfirmSwapSummon, VarList v = null)
	{
		if (m_canvasGroup != null)
		{
			m_canvasGroup.blocksRaycasts = false;
		}
	}

	private void OnCancel(EKiboArenaSystemEvent e, VarList v)
	{
		m_timer.RemoveTimer("autoCancel");
		m_timer.RemoveTimer("close");
		BlockInput();
		if (m_active.Value && !m_isClosing)
		{
			m_isClosing = true;
			m_ani.Rewind();
			m_ani.Play("anim_DuelNestCoopInside_cardInfo_out");
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.EndSwapSummon);
			m_timer.AddTimerOnce("close", (float f) =>
			{
				m_active.Value = false;
			}, 0.2f);
		}
	}

	private void OnEnterNormal(EKiboArenaSystemEvent e, VarList v)
	{
		if (m_active.Value && !m_isClosing)
		{
			MJLog.LogError("[奇波擂台] 替换界面残留，状态机已回到Normal，强制关闭", ELogModule.KiboArena);
			OnCancel(e, v);
		}
	}

	private void OnClickPet(ulong guid)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			m_timer.RemoveTimer("autoCancel");
			AzurWorld.KiboArenaSystemMgr.SwapSummonTryConfirm(guid);
		}
	}

	private void AutoCancel(float f)
	{
		AzurWorld.KiboArenaSystemMgr.SwapSummonTryCancel();
	}

	private void OnClickBg()
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle)
		{
			m_timer.RemoveTimer("autoCancel");
			AzurWorld.KiboArenaSystemMgr.SwapSummonTryCancel();
		}
	}

	private void SetTipText()
	{
		if (InputManager.IsEnableGamePad)
		{
			m_shortcutRichTextTop.SetText(TDWordsTable.GetValue("ui_kiboDuel_97"));
			m_shortcutRichTextBottom.SetText(TDWordsTable.GetValue("ui_kiboDuel_96"));
		}
		else if (AppConfigManager.IsPcPlatformForUI)
		{
			m_shortcutRichTextTop.SetText(TDWordsTable.GetValue("ui_kiboDuel_86"));
			m_shortcutRichTextBottom.SetText(TDWordsTable.GetValue("ui_kiboDuel_85"));
		}
		else
		{
			m_shortcutRichTextTop.SetText(TDWordsTable.GetValue("ui_kiboDuel_88"));
			m_shortcutRichTextBottom.SetText(TDWordsTable.GetValue("ui_kiboDuel_87"));
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		SetTipText();
	}
}
