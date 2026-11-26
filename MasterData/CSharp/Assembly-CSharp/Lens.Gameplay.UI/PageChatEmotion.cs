using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageChatEmotion")]
public class PageChatEmotion : Page, IUpdateSystem
{
	private const string IMG_EMOTION = "img_emotion";

	private const string FRAME_COUNT = "frameCount";

	private const string FRAME_COUNT_PER_ROW = "frameCountPerRow";

	private const string FRAME_COUNT_PER_COL = "frameCountPerCol";

	private const string FRAME_ANIM_PARAMS_COMPLETE = "frameAnimParamsComplete";

	private const string GO_NOT_OBTAINED = "go_notObtained";

	private const string GO_CHECK = "go_check";

	private const string GO_LOCK_LIST = "go_lockList";

	private const string BTN_CHECK = "btn_check";

	private const string TXT_EMOJI_NAME = "txt_emojiName";

	private const string TXT_EMOJI_GROUP_NAME = "txt_emojiGroupName";

	private LFrameAnimImageBinderWrap<string> m_imgEmotion;

	private LFrameAnimImageBinderWrapInt m_frameCount;

	private LFrameAnimImageBinderWrapInt m_frameCountPerRow;

	private LFrameAnimImageBinderWrapInt m_frameCountPerCol;

	private LFrameAnimImageBinderWrapBool m_frameAnimParamsComplete;

	private GameObjectBinderWrapBool m_goNotObtained;

	private GameObjectBinderWrapBool m_goCheck;

	private GameObjectBinderWrapBool m_goLockList;

	private LButtonBinderWrap<UnityAction> m_btnCheck;

	private LTextMeshProUGUIBinderWrap<string> m_txtEmojiName;

	private LTextMeshProUGUIBinderWrap<string> m_txtEmojiGroupName;

	private const string LOCK_LIST = "lock_list";

	private const string RECT_CHAT_TIP_EMOTION = "rect_chatTipEmotion";

	private LList m_lockList;

	private RectTransform m_rectChatTipEmotion;

	private bool m_isClickCur;

	private Action<int, int> m_emojiCallBack;

	private TDChatEmojiGroup chatEmojiGroup;

	private TDChatEmoji chatEmojiConfig;

	private TableComponent<CellChatItemAccess> m_tableEmotion_UnLockCondition;

	public override void BindComponent()
	{
		base.BindComponent();
		m_lockList = bind.GetComponent<LList>("lock_list");
		m_rectChatTipEmotion = bind.GetComponent<RectTransform>("rect_chatTipEmotion");
		m_imgEmotion = new LFrameAnimImageBinderWrap<string>("img_emotion", bind);
		m_frameCount = new LFrameAnimImageBinderWrapInt("frameCount", bind);
		m_frameCountPerRow = new LFrameAnimImageBinderWrapInt("frameCountPerRow", bind);
		m_frameCountPerCol = new LFrameAnimImageBinderWrapInt("frameCountPerCol", bind);
		m_frameAnimParamsComplete = new LFrameAnimImageBinderWrapBool("frameAnimParamsComplete", bind);
		m_goNotObtained = new GameObjectBinderWrapBool("go_notObtained", bind);
		m_goCheck = new GameObjectBinderWrapBool("go_check", bind);
		m_goLockList = new GameObjectBinderWrapBool("go_lockList", bind);
		m_btnCheck = new LButtonBinderWrap<UnityAction>("btn_check", bind);
		m_txtEmojiName = new LTextMeshProUGUIBinderWrap<string>("txt_emojiName", bind);
		m_txtEmojiGroupName = new LTextMeshProUGUIBinderWrap<string>("txt_emojiGroupName", bind);
	}

	public override void Created()
	{
		m_tableEmotion_UnLockCondition = AddComponent<TableComponent<CellChatItemAccess>>();
		m_btnCheck.Add = OnClickEmojiCheck;
		LList lockList = m_lockList;
		lockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lockList.onAddHandler, new Action<GameObject, int, bool>(OnGenerateLockLst));
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnCheck.Remove = OnClickEmojiCheck;
		LList lockList = m_lockList;
		lockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lockList.onAddHandler, new Action<GameObject, int, bool>(OnGenerateLockLst));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		LuaUIOptions luaUIOptions = options as LuaUIOptions;
		int key = luaUIOptions.Get<int>("emojiId");
		m_emojiCallBack = luaUIOptions.Get<Action<int, int>>("emojiCallBack");
		chatEmojiConfig = TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetData(key);
		if (!(chatEmojiConfig != null))
		{
			return;
		}
		chatEmojiGroup = TDBaseTable<TDChatEmojiGroupTable, TDChatEmojiGroup, int>.GetData(chatEmojiConfig.groupId);
		if (chatEmojiGroup != null)
		{
			m_txtEmojiGroupName.Value = chatEmojiGroup.name.value;
		}
		m_txtEmojiName.Value = chatEmojiConfig.name.value;
		m_imgEmotion.Value = chatEmojiConfig.resource[0];
		m_frameCount.Value = chatEmojiConfig.frame;
		m_frameCountPerCol.Value = chatEmojiConfig.resourceParam.get_Item(0);
		m_frameCountPerRow.Value = chatEmojiConfig.resourceParam.get_Item(1);
		m_frameAnimParamsComplete.Value = true;
		m_goCheck.Value = false;
		m_goLockList.Value = false;
		m_goNotObtained.Value = false;
		if (luaUIOptions.Get<bool>("hasOrNotEmoji"))
		{
			m_goCheck.Value = true;
			return;
		}
		List<int> wayList = chatEmojiConfig.GetWayList();
		chatEmojiConfig.GetWayDescList();
		if (wayList.Count == 0)
		{
			m_goNotObtained.Value = true;
			return;
		}
		m_goLockList.Value = true;
		m_lockList.totalCount = wayList.Count;
		m_lockList.ReloadData();
	}

	public void OnUpdate(float time)
	{
		if (isShowed && !m_isClickCur && Input.GetMouseButtonDown(0) && !RectTransformUtility.RectangleContainsScreenPoint(screenPoint: new Vector2(Input.mousePosition.x, Input.mousePosition.y), rect: m_rectChatTipEmotion, cam: CameraManager.uiCamera))
		{
			m_isClickCur = true;
			AudioManager.Play("Play_SFX_System_UI_General_Frame_Close");
			UIManager.Close(name);
		}
	}

	private void OnClickEmojiCheck()
	{
		UIPageAreaStateMachine.instance.PopArea(name, name);
		m_emojiCallBack?.Invoke(chatEmojiGroup.groupId, chatEmojiConfig.id);
	}

	private void OnGenerateLockLst(GameObject go, int index, bool isAnim)
	{
		CellChatItemAccess cellChatItemAccess = m_tableEmotion_UnLockCondition.Spawn(go, index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		List<int> wayList = chatEmojiConfig.GetWayList();
		List<LangString> wayDescList = chatEmojiConfig.GetWayDescList();
		luaTable.Set("systemId", wayList.get_Item(index));
		luaTable.Set("txt_access", wayDescList.get_Item(index).value);
		cellChatItemAccess.scriptObject.DoAction("setDataContent", luaTable);
	}
}
