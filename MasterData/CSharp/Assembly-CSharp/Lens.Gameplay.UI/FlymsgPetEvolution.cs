using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgPetEvolution : FlymsgModule
{
	protected const string TXT_DESC = "txt_desc";

	protected const string TAG3_ACTIVE = "tag3Active";

	protected const string ON_CLICK_CONFIRM = "onClick_confirm";

	protected const string ON_CLICK_CANCEL = "onClick_cancel";

	protected const string BG_KEY_Y = "bgKeyY";

	protected const string BG_KEY_N = "bgKeyN";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_tag3Active;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected LButtonBinderWrap<UnityAction> m_onClickCancel;

	protected GameObjectBinderWrapBool m_bgKeyY;

	protected GameObjectBinderWrapBool m_bgKeyN;

	protected const string RECT_GAMEPAD_KEY_Y = "rect_gamepadKeyY";

	protected const string RECT_GAMEPAD_KEY_N = "rect_gamepadKeyN";

	protected const string PLAYER = "player";

	protected const string ANIMATION = "animation";

	protected const string ICON_HEAD = "icon_head";

	protected const string BAR = "bar";

	protected RectTransform m_rectGamepadKeyY;

	protected RectTransform m_rectGamepadKeyN;

	protected LAnimationChainPlayer m_player;

	protected Animation m_animation;

	protected LFrameAnimSpriteImage m_iconHead;

	protected RectTransform m_bar;

	private const string txt_desc = "txt_desc";

	private const string icon_head = "icon_head";

	private const string tag3Active = "tag3Active";

	private const string OnClick_Confirm = "onClick_confirm";

	private const string OnClick_Cancel = "onClick_cancel";

	public ulong petGuid;

	public int timer;

	private bool m_IsGM;

	private float m_curTime;

	private float m_maxTime;

	private static Vector2 m_BarSize = Vector2.zero;

	private bool isClosing;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectGamepadKeyY = bind.GetComponent<RectTransform>("rect_gamepadKeyY");
		m_rectGamepadKeyN = bind.GetComponent<RectTransform>("rect_gamepadKeyN");
		m_player = bind.GetComponent<LAnimationChainPlayer>("player");
		m_animation = bind.GetComponent<Animation>("animation");
		m_iconHead = bind.GetComponent<LFrameAnimSpriteImage>("icon_head");
		m_bar = bind.GetComponent<RectTransform>("bar");
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_tag3Active = new GameObjectBinderWrapBool("tag3Active", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClick_confirm", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("onClick_cancel", bind);
		m_bgKeyY = new GameObjectBinderWrapBool("bgKeyY", bind);
		m_bgKeyN = new GameObjectBinderWrapBool("bgKeyN", bind);
	}

	protected override void SetData(object data)
	{
		if (data is LuaTable luaTable)
		{
			petGuid = luaTable.Get<ulong>("petGuid");
			m_IsGM = luaTable.Get<bool>("isGM");
		}
		else
		{
			petGuid = (ulong)data;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		PetStore store = StoreManager.GetStore<PetStore>();
		bool flag = store.CanPetRankUp(petGuid);
		PetData petItem = AzurWorld.petMgr.GetPetItem(petGuid);
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			CloseFlymsg();
			return;
		}
		if (!flag && !m_IsGM)
		{
			store.ResetPetEvolution(petGuid);
			CloseFlymsg();
			return;
		}
		gameObject.SetActive(value: true);
		isClosing = false;
		bind.SetString("txt_desc", TDWordsTable.Get("ui_kibo_evolution_tips", petItem.petName));
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petItem.configId);
		LFrameAnimSpriteImage component = bind.GetComponent<LFrameAnimSpriteImage>("icon_head");
		string icon = AzurWorld.ItemMgr.getPetItem(petItem.configId, petItem.IsSpecialPet() != 0).icon;
		component.LoadSprite(icon);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(petItem.configId).nextPetId);
		bool val = IsSamePropertyList(data, data2);
		bind.SetBool("tag3Active", val);
		bind.SetAction("onClick_confirm", OnConfirm);
		bind.SetAction("onClick_cancel", OnCancel);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, OnYKeyPress);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, OnNKeyPress);
		m_animation.Play("anim_petEvolutionMsg_open");
		AudioManager.Play("Play_SFX_System_UI_QiboHouse_Evolution_Pop_In");
		if (timer == 0)
		{
			m_curTime = 0f;
			m_maxTime = TDGameTable.GetData("KIBO_EVOLUTION_TIPS_SHOWTIME").floatVal;
			if (m_BarSize.isZero())
			{
				m_BarSize = m_bar.sizeDelta;
			}
			timer = TimerMgr.instance.Repeat(OnTimer, 0f);
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RegisterGamepadKeyEvent();
	}

	public override void OnClose()
	{
		base.OnClose();
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyY, OnYKeyPress);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EleftMsgKeyN, OnNKeyPress);
		TimerMgr.instance.Stop(timer);
		timer = 0;
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		UnregisterGamepadKeyEvent();
	}

	private void OnTimer(float time)
	{
		m_curTime += time;
		float num = 1f - m_curTime / m_maxTime;
		m_bar.sizeDelta = new Vector2(m_BarSize.x * num, m_BarSize.y);
		if (m_curTime > m_maxTime)
		{
			TimerMgr.instance.Stop(timer);
			CloseSelf();
		}
	}

	private void OnYKeyPress(bool isPress)
	{
		OnConfirm();
	}

	private void OnNKeyPress(bool isPress)
	{
		OnCancel();
	}

	private void OnConfirm()
	{
		ulong t = petGuid;
		bool flag = HasBreakthroughItem();
		DismissFlymsgImmediate();
		if (flag)
		{
			LuaShitManager.L_PetStore.DoAction("openPagePetEvoTip", t);
		}
		else
		{
			LuaShitManager.L_PetStore.DoAction("confirmPlayEvolutionTimeline", t);
		}
	}

	private void DismissFlymsgImmediate()
	{
		if (timer != 0)
		{
			TimerMgr.instance.Stop(timer);
			timer = 0;
		}
		CloseFlymsg();
	}

	private void CloseSelf()
	{
		if (!isClosing)
		{
			AnimPlay root = new AnimPlay(m_animation, "anim_petEvolutionMsg_close", 0f, CloseFlymsg);
			m_player.PlayAnimChain(root);
			AudioManager.Play("Play_SFX_System_UI_QiboHouse_Evolution_Pop_Out");
			isClosing = true;
		}
	}

	private void OnCancel()
	{
		CloseSelf();
	}

	private bool IsSamePropertyList(TDPet config, TDPet nextConfig)
	{
		foreach (KeyValuePair<int, int> fPropertyskill in config.fPropertyskillList)
		{
			if (!nextConfig.fPropertyskillList.TryGetValue(fPropertyskill.Key, out var value))
			{
				return false;
			}
			if (value != fPropertyskill.Value)
			{
				return false;
			}
		}
		return true;
	}

	private bool HasBreakthroughItem()
	{
		foreach (List<int> item in TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(AzurWorld.petMgr.GetPetItem(petGuid).configId).rankBreakthroughItem)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (item.Count == 3)
			{
				num = item.get_Item(0);
				num2 = item.get_Item(1);
				num3 = item.get_Item(2);
			}
			else if (item.Count == 2)
			{
				num = 3;
				num2 = item.get_Item(0);
				num3 = item.get_Item(1);
			}
			if (num2 != 0 && num3 != 0 && num == 3)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnShow()
	{
		base.OnShow();
		OnControlSchemeChange(null);
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		if (InputManager.IsEnableGamePad)
		{
			m_bgKeyY.Value = false;
			m_bgKeyN.Value = false;
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "GamepadUI_Option", 4, m_rectGamepadKeyY, LuaCallMode.Self);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "GamepadUI_Select", 4, m_rectGamepadKeyN, LuaCallMode.Self);
			if ((bool)m_rectGamepadKeyY && (bool)m_rectGamepadKeyN)
			{
				m_rectGamepadKeyY.gameObject.SetActive(value: true);
				m_rectGamepadKeyN.gameObject.SetActive(value: true);
			}
			InputManager.GetAction("MainOpenMap").Disable();
		}
		else
		{
			bool value = !AppConfigManager.IsMobilePlatformForUI;
			m_bgKeyY.Value = value;
			m_bgKeyN.Value = value;
			if ((bool)m_rectGamepadKeyY && (bool)m_rectGamepadKeyN)
			{
				m_rectGamepadKeyY.gameObject.SetActive(value: false);
				m_rectGamepadKeyN.gameObject.SetActive(value: false);
			}
			InputManager.GetAction("MainOpenMap").Enable();
		}
	}

	private void RegisterGamepadKeyEvent()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Option, OnYKeyPress);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_TouchPad, OnNKeyPress);
	}

	private void UnregisterGamepadKeyEvent()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Option, OnYKeyPress);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_TouchPad, OnNKeyPress);
		InputManager.GetAction("MainOpenMap").Enable();
	}
}
