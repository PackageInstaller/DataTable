using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate.FriendManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageMultipleQuickRoulette")]
public class PageMultipleQuickRoulette : Page, IUpdateSystem, ICheckable, IModuleEventSystem<EMultipleRoulette>, IUISystem
{
	protected const string BTN_CLOSE = "btn_close";

	protected const string BTN_EDITOR = "btn_editor";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NAME_COLOR = "txt_name_color";

	protected const string TITLE_GAMEPAD = "title_gamepad";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LButtonBinderWrap<UnityAction> m_btnEditor;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrapColor m_txtNameColor;

	protected LTextMeshProUGUIBinderWrap<string> m_titleGamepad;

	protected const string MODULE_ROULETTE = "module_roulette";

	protected const string ANI_PAGE_ROULETTE = "ani_pageRoulette";

	protected const string ANI_MODULE_ROULETTE = "ani_moduleRoulette";

	protected LRoulette m_moduleRoulette;

	protected Animation m_aniPageRoulette;

	protected Animation m_aniModuleRoulette;

	private TableComponent<CellMultipleRoulette> m_TableActionAndAnim;

	private Dictionary<uint, CellMultipleRoulette> m_CacheTableActionAndAnim;

	private List<RouletteFuncData> funcList;

	private TimerComponent m_timerComponent;

	private ulong m_playerId;

	private LuaTable L_UI;

	private PageMultipleQuickRouletteOptions m_selfOptions;

	private bool m_isSelecting;

	private uint m_lastSelectIdx;

	private bool m_hasSelected;

	private Vector2 m_lastStickValue = new Vector2(0f, 0f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleRoulette = bind.GetComponent<LRoulette>("module_roulette");
		m_aniPageRoulette = bind.GetComponent<Animation>("ani_pageRoulette");
		m_aniModuleRoulette = bind.GetComponent<Animation>("ani_moduleRoulette");
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_btnEditor = new LButtonBinderWrap<UnityAction>("btn_editor", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameColor = new LTextMeshProUGUIBinderWrapColor("txt_name_color", bind);
		m_titleGamepad = new LTextMeshProUGUIBinderWrap<string>("title_gamepad", bind);
	}

	public override void Created()
	{
		m_btnClose.Add = OnClickClose;
		m_btnEditor.Add = OnClickEditor;
		m_TableActionAndAnim = AddComponent<TableComponent<CellMultipleRoulette>>();
		m_CacheTableActionAndAnim = new Dictionary<uint, CellMultipleRoulette>();
		m_timerComponent = AddComponent<TimerComponent>();
		L_UI = LuaShitManager.GetTable("L_UI");
		if (options is CommonUIOptions<int, bool, int, UIOptions> commonUIOptions)
		{
			m_selfOptions = commonUIOptions.value4 as PageMultipleQuickRouletteOptions;
		}
		else
		{
			m_selfOptions = options as PageMultipleQuickRouletteOptions;
		}
		m_playerId = m_selfOptions.playerId;
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (!InputManager.IsEnableGamePad)
		{
			float y = Screen.height / 2;
			float x = Screen.width / 2;
			Mouse.current.WarpCursorPosition(new Vector2(x, y));
		}
		InitData();
		if ((bool)inputActionBinding)
		{
			inputActionBinding.RefreshActiveControlObjects();
		}
		AzurWorld.Instance.PauseWorld();
		FriendStore store = StoreManager.GetStore<FriendStore>();
		store.GetIsFriend((int)m_playerId);
		float a = 0.8f;
		string friendMarkName = store.GetFriendMarkName((int)m_playerId);
		string value;
		Color value2;
		if (friendMarkName != string.Empty)
		{
			value = friendMarkName;
			value2 = new Color(63f / 255f, 196f / 255f, 246f / 255f, a);
		}
		else
		{
			PlayerInfoData playerBaseInfo = store.GetPlayerBaseInfo((int)m_playerId);
			value = ((playerBaseInfo == null) ? string.Empty : playerBaseInfo.playerName);
			AzurWorld.IntegrateMgr.FriendModule.ReqPlayerInfoByType((uint)m_playerId, EReqPlayerBaseInfoSource.MultipleTeamInvitePlayerInfo);
			value2 = new Color(1f, 1f, 1f, a);
		}
		m_txtName.Value = value;
		m_txtNameColor.Value = value2;
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRStickMove);
		UpdateTitleText("ui_controller_roulette_title_select");
	}

	private void OnRefreshPlayerInfo()
	{
		FriendStore store = StoreManager.GetStore<FriendStore>();
		string friendMarkName = store.GetFriendMarkName((int)m_playerId);
		float a = 0.8f;
		if (friendMarkName != string.Empty)
		{
			m_txtName.Value = friendMarkName;
			m_txtNameColor.Value = new Color(63f / 255f, 196f / 255f, 246f / 255f, a);
			return;
		}
		PlayerInfoData playerBaseInfo = store.GetPlayerBaseInfo((int)m_playerId);
		if (playerBaseInfo != null)
		{
			m_txtName.Value = playerBaseInfo.playerName;
		}
		m_txtNameColor.Value = new Color(1f, 1f, 1f, a);
	}

	public void InitData()
	{
		funcList = new List<RouletteFuncData>(4);
		funcList.Add(new RouletteFuncData
		{
			funcType = EMultipleRouletteFunc.PlayerCard,
			funcName = TDWordsTable.Get("ui_multimaincity_interact_idcard"),
			funcIcon = "tex_maincity_icon_view_07"
		});
		if (!StoreManager.GetStore<FriendStore>().GetIsFriend((int)m_playerId))
		{
			funcList.Add(new RouletteFuncData
			{
				funcType = EMultipleRouletteFunc.AddFriend,
				funcName = TDWordsTable.Get("ui_multimaincity_interact_addfriend"),
				funcIcon = "tex_maincity_icon_add_05"
			});
		}
		else
		{
			funcList.Add(new RouletteFuncData
			{
				funcType = EMultipleRouletteFunc.FriendDetails,
				funcName = TDWordsTable.Get("ui_multimaincity_interact_friendinfo"),
				funcIcon = "tex_maincity_icon_information_06"
			});
		}
		funcList.Add(new RouletteFuncData
		{
			funcType = EMultipleRouletteFunc.PetBattle,
			funcName = TDWordsTable.Get("ui_multimaincity_interact_kiboduel"),
			funcIcon = "tex_petduel_icon_duel"
		});
		m_moduleRoulette.InitMountList(ECommonRouletteType.QuickRoulette, AddRouletteActionAndAnim);
	}

	private void AddRouletteActionAndAnim(GameObject go, int index, bool isAnim)
	{
		CellMultipleRoulette cellMultipleRoulette = m_TableActionAndAnim.Spawn(go, index);
		if (index < funcList.Count)
		{
			RouletteFuncData rouletteFuncData = funcList.get_Item(index);
			cellMultipleRoulette.InitCell(rouletteFuncData.funcType, rouletteFuncData.funcName, $"UI/Atlas/MainUI/{rouletteFuncData.funcIcon}.png");
		}
		else
		{
			cellMultipleRoulette.InitCell(EMultipleRouletteFunc.None, null, null);
		}
		index++;
		m_CacheTableActionAndAnim.Add((uint)index, cellMultipleRoulette);
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_selfOptions.isSwitchIn)
		{
			m_aniModuleRoulette.Play("anim_mountwheel_switch_in2");
		}
		else
		{
			m_aniModuleRoulette.Play("anim_mountwheel_in2");
		}
	}

	public void OnUpdate(float time)
	{
		if (m_moduleRoulette != null)
		{
			m_moduleRoulette.CallUpdateRouletteEffect();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		AzurWorld.Instance.ResumeWorld();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClose.Remove = OnClickClose;
		m_btnEditor.Remove = OnClickEditor;
		m_moduleRoulette = null;
		m_aniPageRoulette = null;
		m_aniModuleRoulette = null;
		AzurWorld.Instance.ResumeWorld();
		if (m_timerComponent != null)
		{
			m_timerComponent.ClearTimer();
		}
		EventAdapter<EFriendStoreEvent>.instance.Cancel(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRStickMove);
		OnCloseCallback();
	}

	private void OnReqPlayerBaseInfos(EFriendStoreEvent id, VarList var)
	{
		OnRefreshPlayerInfo();
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public void OnModuleEvent(UIEntity sender, EMultipleRoulette eve, BaseModuleEventArgs args)
	{
		if (eve != EMultipleRoulette.ClickSelected)
		{
			return;
		}
		MultipleRouletteArgs obj = args as MultipleRouletteArgs;
		OnClickClose();
		AudioManager.Play("Play_SFX_System_UI_SocialRoulette_Tab_Use");
		switch (obj.eFunc)
		{
		case EMultipleRouletteFunc.PlayerCard:
			LuaShitManager.L_FriendManager.DoAction("viewPlayerCard", m_playerId);
			break;
		case EMultipleRouletteFunc.AddFriend:
			AzurWorld.FriendManager.AddFriend((int)m_playerId);
			break;
		case EMultipleRouletteFunc.FriendDetails:
		{
			Vector2 zero = Vector2.zero;
			AzurWorld.FriendManager.ViewPlayerInfoWithBgClose((uint)m_playerId, null, EFriendTeamType.Normal, zero, null);
			break;
		}
		case EMultipleRouletteFunc.PetBattle:
		{
			KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
			double reqInviteTime = store.GetReqInviteTime();
			double num = reqInviteTime + (double)TDGameExtend.intVal(TDGameTable.GetData("MULTIMAINCITY_INVITECD_KIBODUEL"));
			if (reqInviteTime > 0.0 && TimeUtility.NowServer < num)
			{
				string data = TDWordsTable.Get("ui_multimaincity_interact_kiboduelcd", Mathf.CeilToInt((float)(num - TimeUtility.NowServer)));
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", data);
			}
			else
			{
				store.Req_CSProtoDuelInvite(m_playerId);
			}
			break;
		}
		case EMultipleRouletteFunc.SocialQuickRoulette:
			break;
		}
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnClickEditor()
	{
		OnClickClose();
		SocialQuickRouletteOptions socialQuickRouletteOptions = ClassManager.Get<SocialQuickRouletteOptions>();
		socialQuickRouletteOptions.OnReset();
		socialQuickRouletteOptions.targetPlayerId = m_playerId;
		socialQuickRouletteOptions.changeAction = (ulong playerID) =>
		{
			PageMultipleQuickRouletteOptions pageMultipleQuickRouletteOptions = ClassManager.Get<PageMultipleQuickRouletteOptions>();
			pageMultipleQuickRouletteOptions.OnReset();
			pageMultipleQuickRouletteOptions.playerId = playerID;
			pageMultipleQuickRouletteOptions.isSwitchIn = true;
			UIManager.Open<PageMultipleQuickRoulette>(pageMultipleQuickRouletteOptions);
		};
		UIManager.Open<PageSocialQuickRoulette>(socialQuickRouletteOptions);
	}

	private void OnRStickMove(Vector2 data)
	{
		if (m_moduleRoulette == null || m_hasSelected)
		{
			return;
		}
		if (!m_isSelecting && !Mathf.Approximately(data.magnitude, 0f))
		{
			m_isSelecting = true;
			UpdateTitleText("ui_controller_roulette_title_confirm");
		}
		else if (m_isSelecting && !Mathf.Approximately(data.magnitude, 0f))
		{
			int selectIndex = m_moduleRoulette.GetSelectIndex();
			if (selectIndex > 0 && data.magnitude >= m_lastStickValue.magnitude)
			{
				m_lastSelectIdx = (uint)selectIndex;
				m_lastStickValue = data;
			}
		}
		else if (m_isSelecting && Mathf.Approximately(data.magnitude, 0f))
		{
			UpdateTitleText("ui_controller_roulette_title_select");
			m_hasSelected = true;
			DetermineRouletteTarget(m_lastSelectIdx);
		}
	}

	private void DetermineRouletteTarget(uint targetIdx)
	{
		if (m_moduleRoulette != null && m_CacheTableActionAndAnim.TryGetValue(targetIdx, out var value))
		{
			value.ControllerSelected();
		}
	}

	private void UpdateTitleText(string key)
	{
		m_titleGamepad.Value = ControllerRouletteCommon.GetText(key);
	}
}
