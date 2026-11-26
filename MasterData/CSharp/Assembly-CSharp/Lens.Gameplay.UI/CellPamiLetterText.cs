using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Guide;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPamiLetterText : UIModule
{
	private const string TXT_RECIPIENT = "txt_recipient";

	private const string TXT_RECIPIENT2 = "txt_recipient2";

	private const string TXT_DATE = "txt_date";

	private const string TXT_DATE2 = "txt_date2";

	private const string TOGGLE_TITLE = "toggle_title";

	private const string TXT_MAIN = "txt_main";

	private const string TXT_SIGN = "txt_sign";

	private const string RECT_PIC = "rect_pic";

	private const string IMG_PIC = "img_pic";

	private const string RECT_VOICE = "rect_voice";

	private const string ON_CLICK_VOICE = "onClick_voice";

	private const string RECT_BTN = "rect_btn";

	private const string TXT_BTN = "txt_btn";

	private const string ON_CLICK_BTN = "onClick_btn";

	private const string RECT_REWARD = "rect_reward";

	private const string ACTIVE_CLICK_REWARD = "active_clickReward";

	private const string ON_CLICK_REWARD = "onClick_reward";

	private const string RECT_RED = "rect_red";

	private const string RECT_ON_CLICK_BTN = "rect_btn_gamepadBg";

	private const string RECT_ON_CLICK_REWARD = "rect_reward_gamepadBg";

	protected BinderWrap2<string> p_txtRecipient;

	protected BinderWrap2<string> p_txtDate;

	protected BinderWrap<string> p_txtMain;

	protected BinderWrap<string> p_txtSign;

	protected BinderWrap<bool> p_isNpcLetter;

	protected BinderWrap<bool> p_rectPic;

	protected BinderWrap<string> p_imgPic;

	protected BinderWrap<bool> p_rectVoice;

	protected ActionBinderWrap p_onClickVoice;

	protected BinderWrap<bool> p_rectButton;

	protected BinderWrap<string> p_txtButton;

	protected ActionBinderWrap p_onClickButton;

	protected BinderWrap<bool> p_rectReward;

	protected BinderWrap<bool> p_activeClickReward;

	protected ActionBinderWrap p_onClickReward;

	protected BinderWrap<bool> p_showRed;

	private const string RECT_TEXT_BOX = "rect_textBox";

	private const string REWARD_LIST = "reward_list";

	private const string ANIM = "anim";

	protected RectTransform p_rectTextBox;

	protected LList p_rewardList;

	protected Animation p_anim;

	private RectTransform m_rectOnClickBtn;

	private RectTransform m_rectOnClickReward;

	protected string p_voice;

	protected CellPamiVoice p_cellVoice;

	protected TableComponent<CellPamiItem> p_rewardItemCells;

	protected int p_jumpId;

	protected PamiLetterTextFlag p_textFlag;

	private const int KIBO_GROUP_ID = 201;

	protected AudioSourceWrap p_soundWrap;

	public PamiLetter letter { get; protected set; }

	public int guid { get; protected set; }

	public int replyId { get; protected set; }

	public uint displayTimestamp { get; protected set; }

	public PamiLetterTextFlag textFlag
	{
		get
		{
			return p_textFlag;
		}
		set
		{
			p_textFlag = value;
			p_showRed.value = value != PamiLetterTextFlag.None;
		}
	}

	public bool showRed => p_showRed.value;

	public bool IsVoiceVisible => p_rectVoice.value;

	public bool IsButtonVisible => p_rectButton.value;

	public bool IsRewardVisible => p_rectReward.value;

	public bool HasAnyInteractive
	{
		get
		{
			if (!p_rectVoice.value && !p_rectButton.value)
			{
				return p_rectReward.value;
			}
			return true;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		p_rewardList = bind.GetComponent<LList>("reward_list");
		p_rectTextBox = bind.GetComponent<RectTransform>("rect_textBox");
		p_anim = bind.GetComponent<Animation>("anim");
		p_txtRecipient = new BinderWrap<string>("txt_recipient", bind).AddBind("txt_recipient2", bind);
		p_txtDate = new BinderWrap<string>("txt_date", bind).AddBind("txt_date2", bind);
		p_txtMain = new BinderWrap<string>("txt_main", bind);
		p_txtSign = new BinderWrap<string>("txt_sign", bind);
		p_isNpcLetter = new BinderWrap<bool>("toggle_title", bind);
		p_rectPic = new BinderWrap<bool>("rect_pic", bind);
		p_imgPic = new BinderWrap<string>("img_pic", bind);
		p_rectVoice = new BinderWrap<bool>("rect_voice", bind);
		p_onClickVoice = new ActionBinderWrap("onClick_voice", bind);
		p_rectButton = new BinderWrap<bool>("rect_btn", bind);
		p_txtButton = new BinderWrap<string>("txt_btn", bind);
		p_onClickButton = new ActionBinderWrap("onClick_btn", bind);
		p_rectReward = new BinderWrap<bool>("rect_reward", bind);
		p_activeClickReward = new BinderWrap<bool>("active_clickReward", bind);
		p_onClickReward = new ActionBinderWrap("onClick_reward", bind);
		p_showRed = new BinderWrap<bool>("rect_red", bind);
		m_rectOnClickBtn = bind.GetComponent<RectTransform>("rect_btn_gamepadBg");
		m_rectOnClickReward = bind.GetComponent<RectTransform>("rect_reward_gamepadBg");
	}

	public override void Created()
	{
		p_cellVoice = AddModule<CellPamiVoice, GameObject>(this, bind.GetComponent<RectTransform>("rect_voice").gameObject);
		p_rewardItemCells = AddComponent<TableComponent<CellPamiItem>>();
		p_onClickVoice += new UnityAction(PlayOrStopVoice);
		p_onClickButton += new UnityAction(OnClickButton);
		p_onClickReward += new UnityAction(OnClickReward);
		string parentPageName = GetParentPageName();
		UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "Default", EInputKeyType.ESubmit, OnGamepadSubmit);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_rectOnClickBtn, GuideConst.InputKey2ActionMap.get_Item(EInputKeyType.EGamepadUI_Cross), 4, m_rectOnClickBtn, new Vector3(70f, 0f), 1.3f, LuaCallMode.Self);
		UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square, OnGamepadSquare);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_rectOnClickReward, GuideConst.InputKey2ActionMap.get_Item(EInputKeyType.EGamepadUI_Square), 4, m_rectOnClickReward, new Vector3(70f, 0f), 1.3f, LuaCallMode.Self);
	}

	public override void OnHide()
	{
		StopVoice();
	}

	public override void Destroy()
	{
		StopVoice();
		p_onClickVoice -= new UnityAction(PlayOrStopVoice);
		p_onClickButton -= new UnityAction(OnClickButton);
		p_onClickReward -= new UnityAction(OnClickReward);
		string parentPageName = GetParentPageName();
		UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "Default", EInputKeyType.ESubmit, OnGamepadSubmit);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)m_rectOnClickBtn, LuaCallMode.Self);
		UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, "Default", EInputKeyType.EGamepadUI_Square, OnGamepadSquare);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)m_rectOnClickReward, LuaCallMode.Self);
		base.Destroy();
	}

	public void Refresh(PamiLetter letter, ref PamiLetterText textData, TDPamiLetterText text)
	{
		this.letter = letter;
		guid = textData.guid;
		replyId = 0;
		p_isNpcLetter.value = true;
		textFlag = textData.flag;
		p_txtRecipient.value = text.recipient.value.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
		p_txtMain.value = text.text.value.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
		p_txtSign.value = text.sign.value.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
		displayTimestamp = StoreManager.GetStore<PamiStore>().GetTextDisplayTimestamp(letter, textData);
		DateTimeOffset dateTimeOffset = TimeUtility.TimestampToLocalDateTime(displayTimestamp);
		p_txtDate.value = dateTimeOffset.ToString("yy/MM/dd");
		if (!string.IsNullOrEmpty(text.voice))
		{
			p_rectVoice.value = true;
			p_voice = text.voice;
			p_cellVoice.Stop();
		}
		else
		{
			p_rectVoice.value = false;
			p_voice = null;
		}
		string[] pic = text.pic;
		if (pic != null && pic.Length != 0)
		{
			p_rectPic.value = true;
			p_imgPic.value = text.pic[0];
		}
		else
		{
			p_rectPic.value = false;
		}
		bool flag = text.jumpId > 0;
		p_rectButton.value = flag;
		p_jumpId = (flag ? text.jumpId : 0);
		if (flag)
		{
			p_txtButton.value = text.jumpText.value;
		}
		if (letter.groupId == 201)
		{
			if (flag)
			{
				string kiboAreaName = letter.GetKiboAreaName(0);
				string kiboPetName = letter.GetKiboPetName(3);
				string arg = ((DateTimeOffset)TimeUtility.TimestampToLocalDateTime(letter.GetKiboTimestamp(2))).ToString(" MM/dd HH:mm ");
				p_txtMain.value = string.Format(p_txtMain.value, kiboAreaName, kiboPetName, arg);
			}
			else
			{
				string kiboPetName2 = letter.GetKiboPetName(2);
				p_txtMain.value = string.Format(p_txtMain.value, kiboPetName2);
			}
		}
		List<List<int>> rewardList = text.GetRewardList();
		if (rewardList != null && rewardList.Count > 0)
		{
			p_rectReward.value = true;
			bool flag2 = !letter.rewardClaimed.Contains(guid);
			p_activeClickReward.value = flag2;
			RefreshReward(rewardList, !flag2);
		}
		else
		{
			p_rectReward.value = false;
			p_activeClickReward.value = false;
		}
		RebuildLayout();
	}

	public void Refresh(PamiLetter letter, ref PamiLetterText textData, TDPamiLetterReply reply)
	{
		this.letter = letter;
		replyId = reply.id;
		guid = 0;
		p_jumpId = 0;
		p_isNpcLetter.value = false;
		textFlag = PamiLetterTextFlag.None;
		p_txtRecipient.value = reply.recipient.value.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
		p_txtMain.value = reply.text.value.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
		p_txtSign.value = reply.sign.value.Replace("{playerName}", AzurWorld.StoryMgr.PlayerName);
		displayTimestamp = textData.replyDisplayTimestamp;
		DateTimeOffset dateTimeOffset = TimeUtility.TimestampToLocalDateTime(displayTimestamp);
		p_txtDate.value = dateTimeOffset.ToString("yy/MM/dd");
		string[] pic = reply.pic;
		if (pic != null && pic.Length != 0)
		{
			p_rectPic.value = true;
			p_imgPic.value = reply.pic[0];
		}
		else
		{
			p_rectPic.value = false;
		}
		TDPamiLetterList data = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(letter.letterId);
		if (reply.textId == 0)
		{
			_ = data.taskId;
		}
		p_rectButton.value = false;
		p_rectVoice.value = false;
		p_voice = null;
		p_rectReward.value = false;
		p_activeClickReward.value = false;
		RebuildLayout();
	}

	private void RefreshReward(List<List<int>> rewardList, bool isRewarded)
	{
		for (int i = rewardList.Count; i < p_rewardList.totalCount; i++)
		{
			p_rewardItemCells.Despawn(i);
		}
		p_rewardList.totalCount = rewardList.Count;
		p_rewardList.ReloadData();
		for (int j = 0; j < rewardList.Count; j++)
		{
			GameObject go = p_rewardList.transform.GetChild(j).gameObject;
			p_rewardItemCells.Spawn(go, j).Refresh(rewardList.get_Item(j), isRewarded);
		}
	}

	private void RebuildLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(p_rectTextBox);
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
	}

	public void PlayNewAnim()
	{
		p_anim.Play("anim_PamiMail_view_letter");
	}

	public void PlayOrStopVoice()
	{
		if (parent is ModulePamiLetterTextView modulePamiLetterTextView && !string.IsNullOrEmpty(p_voice))
		{
			if (p_soundWrap.IsValid() && !p_soundWrap.EventIsEnd)
			{
				modulePamiLetterTextView.SetPlayingVoiceCell(null);
				return;
			}
			modulePamiLetterTextView.SetPlayingVoiceCell(this);
			p_cellVoice.Play();
			p_soundWrap = GameAudioManager.PlaySound(p_voice, null, p_cellVoice.Stop);
		}
	}

	public void StopVoice()
	{
		p_soundWrap.Stop();
		p_cellVoice.Stop();
	}

	private void OnClickButton()
	{
		if (p_jumpId > 0)
		{
			TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(p_jumpId);
			if (data.id != 0 && data.type == 99)
			{
				AzurWorld.PamiMgr.PaMiKiBoJump(letter.guid, p_jumpId);
			}
			else
			{
				AzurWorld.JumpMgr.JumpToCs(p_jumpId);
			}
		}
	}

	private void OnClickReward()
	{
		if (p_activeClickReward.value && guid != 0)
		{
			p_activeClickReward.value = false;
			int requestGuid = guid;
			StoreManager.GetStore<PamiStore>().ReqPamiMailReward(requestGuid, (int errorCode, object msg) =>
			{
				OnGetPamiReward(requestGuid, errorCode, msg);
			});
		}
	}

	private void OnGetPamiReward(int requestGuid, int errorCode, object msg)
	{
		if (errorCode == 0 && msg is Rewards rewards)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaOptions.Set("itemList", luaTable);
			for (int i = 0; i < rewards.rewards.Count; i++)
			{
				Protocal.Cs.CommonItem commonItem = rewards.rewards.get_Item(i);
				LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
				luaTable2.Set("guid", commonItem.guid);
				luaTable2.Set("itemId", commonItem.itemid);
				luaTable2.Set("itemType", commonItem.itemtype);
				luaTable2.Set("txt_count", commonItem.itemnum.ToString());
				luaTable.Set(i + 1, luaTable2);
			}
			UIManager.Open("pageReward", luaOptions);
		}
	}

	private void OnGamepadSubmit(bool isPressed)
	{
		OnClickButton();
	}

	private void OnGamepadSquare(bool isPressed)
	{
		OnClickReward();
	}
}
