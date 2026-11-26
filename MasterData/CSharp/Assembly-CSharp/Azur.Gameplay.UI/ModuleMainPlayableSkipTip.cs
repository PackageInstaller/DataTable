using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.SkipTip;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using ProximaWebSocketSharp;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableSkipTip : UIModule
{
	protected const string TOP = "top";

	protected const string MAIN = "main";

	protected const string BTN_HELP = "btn_help";

	protected const string TEXT_ELF_TIP = "text_elf_tip";

	protected const string IMG_ELF = "img_elf";

	protected const string TEXT_MAIN_TIP = "text_main_tip";

	protected const string BTN_CONFIRM = "btn_confirm";

	protected const string BTN_REFUSE = "btn_refuse";

	protected const string BUBBLE_ACTIVE = "bubble_active";

	protected const string BTN_HELP_HEAD = "btn_help_head";

	protected GameObjectBinderWrapBool m_top;

	protected GameObjectBinderWrapBool m_main;

	protected LButtonBinderWrap<UnityAction> m_btnHelp;

	protected LTextMeshProUGUIBinderWrap<string> m_textElfTip;

	protected LImageBinderWrap<string> m_imgElf;

	protected LTextMeshProUGUIBinderWrap<string> m_textMainTip;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected LButtonBinderWrap<UnityAction> m_btnRefuse;

	protected GameObjectBinderWrapBool m_bubbleActive;

	protected LButtonBinderWrap<UnityAction> m_btnHelpHead;

	protected const string ANIM_MAIN = "animMain";

	protected const string MODULE_MAIN_PLAYABLE_SKIP_TIP = "moduleMainPlayableSkipTip";

	protected const string ANIM_ELF_ROOT = "animElfRoot";

	protected Animation m_animMain;

	protected LBlurBackground m_moduleMainPlayableSkipTip;

	protected Animation m_animElfRoot;

	private const string SUB_TIP_BTN_STR = "ui_worldgame_sandbox_help_title";

	private UnityAction m_onClickConfirm;

	private UnityAction m_onClickRefuse;

	private readonly List<int> m_playedTipIndices = new List<int>();

	private int m_currentTipIndex = -1;

	private bool m_isMainOpen;

	private bool m_isConfirming;

	private bool m_visible;

	private bool m_isClosed;

	private int m_tipDisplayTimer;

	private int m_tipIntervalTimer;

	private AudioSourceWrap m_voiceWrap;

	private float m_TipDisplayDuration = 5f;

	private float m_TipIntervalDuration = 5f;

	private List<string> m_TempTips = new List<string> { "ui_worldgame_sandbox_help_text1", "ui_worldgame_sandbox_help_text2", "ui_worldgame_sandbox_help_text3" };

	private string m_MainText = "ui_worldgame_sandbox_helpconfirm_desc";

	private const string ANIM_ELF_IN = "anim_Dialogue_in";

	private const string ANIM_ELF_TEXT_IN = "anim_Dialogue_text_in";

	private const string ANIM_ELF_TEXT_OUT = "anim_Dialogue_text_out";

	private const string ANIM_ELF_TIP_IN = "anim_Dialogue_tip_in";

	private PlayableSkipTipUIOptions counterUIOptions => options as PlayableSkipTipUIOptions;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animMain = bind.GetComponent<Animation>("animMain");
		m_moduleMainPlayableSkipTip = bind.GetComponent<LBlurBackground>("moduleMainPlayableSkipTip");
		m_animElfRoot = bind.GetComponent<Animation>("animElfRoot");
		m_top = new GameObjectBinderWrapBool("top", bind);
		m_main = new GameObjectBinderWrapBool("main", bind);
		m_btnHelp = new LButtonBinderWrap<UnityAction>("btn_help", bind);
		m_textElfTip = new LTextMeshProUGUIBinderWrap<string>("text_elf_tip", bind);
		m_imgElf = new LImageBinderWrap<string>("img_elf", bind);
		m_textMainTip = new LTextMeshProUGUIBinderWrap<string>("text_main_tip", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_btnRefuse = new LButtonBinderWrap<UnityAction>("btn_refuse", bind);
		m_bubbleActive = new GameObjectBinderWrapBool("bubble_active", bind);
		m_btnHelpHead = new LButtonBinderWrap<UnityAction>("btn_help_head", bind);
	}

	public override void Created()
	{
		m_TipDisplayDuration = TDGameTable.GetData("WORLDGAME_SANDBOX_STAY_DURATION").intVal;
		m_TipIntervalDuration = TDGameTable.GetData("WORLDGAME_SANDBOX_WAIT_DURATION").intVal;
		m_btnHelp.Add = OnclickOpenTip;
		m_btnHelpHead.Add = OnclickOpenTip;
		m_btnConfirm.Add = OnClickConfirm;
		m_btnRefuse.Add = OnClickRefuse;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_visible = true;
		RefreshVisible();
		DoPlayTip();
		LangString words = TDWordsTable.GetData(m_MainText).words;
		bind.SetLangString("text_main_tip", words);
	}

	public override void OnClose()
	{
		base.OnClose();
		StopVoice();
		StopAllTimers();
		ClearTipData();
	}

	public override void Destroy()
	{
		base.Destroy();
		StopVoice();
		StopAllTimers();
		ClearTipData();
		m_btnHelp.Remove = OnclickOpenTip;
		m_btnHelpHead.Remove = OnclickOpenTip;
		m_btnConfirm.Remove = OnClickConfirm;
		m_btnRefuse.Remove = OnClickRefuse;
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is PlayableSkipTipUIOptions playableSkipTipUIOptions)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			base.SetOptions(newOptions);
			m_visible = playableSkipTipUIOptions.visible;
			if (!m_visible)
			{
				StopVoice();
				StopAllTimers();
				RefreshVisible();
				return;
			}
			InitDataFromOption();
			StopVoice();
			StopAllTimers();
			ClearTipData();
			RefreshVisible();
			DoPlayTip(isFirst: true);
		}
	}

	private void InitDataFromOption()
	{
		PlayableSkipTipUIOptions playableSkipTipUIOptions = counterUIOptions;
		if (playableSkipTipUIOptions != null)
		{
			m_onClickConfirm = playableSkipTipUIOptions.OnConfirm;
			m_onClickRefuse = playableSkipTipUIOptions.OnCancel;
			if (playableSkipTipUIOptions.skipTipTextList != null)
			{
				m_TempTips = playableSkipTipUIOptions.skipTipTextList;
			}
			if (!playableSkipTipUIOptions.skipTipMainText.IsNullOrEmpty())
			{
				m_MainText = playableSkipTipUIOptions.skipTipMainText;
			}
		}
	}

	private void RefreshVisible()
	{
		if (counterUIOptions == null || !m_visible)
		{
			m_top.Value = false;
			m_main.Value = false;
		}
		else
		{
			m_top.Value = !m_isMainOpen;
			m_main.Value = m_isMainOpen;
		}
	}

	private void SwitchToMain(bool openMain)
	{
		m_isMainOpen = openMain;
		m_top.Value = !openMain;
		m_main.Value = openMain;
		m_moduleMainPlayableSkipTip.enabled = openMain;
		if (openMain)
		{
			StopVoice();
			StopAllTimers();
			m_animMain.Play("anim_Dialogue_tip_in");
			return;
		}
		StopVoice();
		StopAllTimers();
		m_textElfTip.Value = string.Empty;
		if (!m_isClosed)
		{
			m_animElfRoot.Play("anim_Dialogue_text_out");
			m_isClosed = true;
		}
		if (HasRemainingTip())
		{
			m_tipIntervalTimer = TimerMgr.instance.Once((float d) =>
			{
				m_tipIntervalTimer = 0;
				DoPlayTip();
			}, m_TipIntervalDuration);
		}
	}

	private bool HasRemainingTip()
	{
		return m_playedTipIndices.Count < m_TempTips.Count;
	}

	private void DoPlayTip(bool isFirst = false)
	{
		if (counterUIOptions == null || !m_visible || m_isMainOpen)
		{
			return;
		}
		if (!HasRemainingTip())
		{
			m_textElfTip.Value = string.Empty;
			m_animElfRoot.Play("anim_Dialogue_text_out");
			m_isClosed = true;
			return;
		}
		GetRandomTip();
		if (m_currentTipIndex < 0)
		{
			return;
		}
		LangString words = TDWordsTable.GetData(m_TempTips.get_Item(m_currentTipIndex)).words;
		bind.SetLangString("text_elf_tip", words);
		if (isFirst)
		{
			m_animElfRoot.Play("anim_Dialogue_in");
		}
		else
		{
			m_animElfRoot.Play("anim_Dialogue_text_in");
			m_isClosed = false;
		}
		StopVoice();
		string eventName = $"Play_Voice_SkipTip_{m_currentTipIndex}";
		m_voiceWrap = AudioManager.Play(eventName, gameObject);
		StopTimer(ref m_tipDisplayTimer);
		m_tipDisplayTimer = TimerMgr.instance.Once((float d) =>
		{
			m_tipDisplayTimer = 0;
			m_textElfTip.Value = string.Empty;
			m_animElfRoot.Play("anim_Dialogue_text_out");
			m_isClosed = true;
			StopVoice();
			if (HasRemainingTip())
			{
				StopTimer(ref m_tipIntervalTimer);
				m_tipIntervalTimer = TimerMgr.instance.Once((float num) =>
				{
					m_tipIntervalTimer = 0;
					DoPlayTip();
				}, m_TipIntervalDuration);
			}
		}, m_TipDisplayDuration);
	}

	private void GetRandomTip()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < m_TempTips.Count; i++)
		{
			if (!m_playedTipIndices.Contains(i))
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			m_currentTipIndex = -1;
			return;
		}
		int index = Random.Range(0, list.Count);
		m_currentTipIndex = list.get_Item(index);
		m_playedTipIndices.Add(m_currentTipIndex);
	}

	private void OnclickOpenTip()
	{
		SwitchToMain(openMain: true);
	}

	private void OnClickConfirm()
	{
		if (!m_isConfirming)
		{
			m_isConfirming = true;
			StopVoice();
			StopAllTimers();
			m_visible = false;
			m_moduleMainPlayableSkipTip.enabled = false;
			RefreshVisible();
			ClearTipData();
			m_onClickConfirm?.Invoke();
		}
	}

	private void OnClickRefuse()
	{
		SwitchToMain(openMain: false);
		m_onClickRefuse?.Invoke();
	}

	private void StopTimer(ref int timerId)
	{
		if (timerId != 0)
		{
			TimerMgr.instance.Stop(timerId);
			timerId = 0;
		}
	}

	private void StopVoice()
	{
		if (m_voiceWrap.IsValid())
		{
			m_voiceWrap.Stop();
		}
		m_voiceWrap = default;
	}

	private void StopAllTimers()
	{
		StopTimer(ref m_tipDisplayTimer);
		StopTimer(ref m_tipIntervalTimer);
	}

	private void ClearTipData()
	{
		m_playedTipIndices.Clear();
		m_currentTipIndex = -1;
		m_isMainOpen = false;
		m_isConfirming = false;
	}
}
