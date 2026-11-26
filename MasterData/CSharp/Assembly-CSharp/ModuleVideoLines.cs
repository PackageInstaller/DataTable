using System;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

public class ModuleVideoLines : UIModule, IUpdateSystem
{
	private enum LinesState
	{
		None,
		WaitIn,
		Playing,
		Out
	}

	protected const string TXT_VIDEO_LINES1 = "txt_videoLines1";

	protected const string TXT_VIDEO_LINES = "txt_videoLines";

	protected const string LOGO = "logo";

	protected LTextMeshProUGUIBinderWrap<string> m_txtVideoLines1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtVideoLines;

	protected LImageBinderWrap<string> m_logo;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private const float DEFAULT_LINES_TIME = 2f;

	private const float LINES_OUT_DURATION = 0.7f;

	private const string ANIM_VIDEOLINES_IN = "anim_videolines_in";

	private const string ANIM_VIDEOLINES_OUT = "anim_videolines_out";

	private const float LINES_IN_DELAY = 0.53f;

	private Action m_onLinesFinished;

	private float m_linesTime;

	private float m_linesOutTime;

	private float m_countDown;

	private string m_soundPath;

	private LinesState m_state;

	private const float LOOP_AUDIO_DELAY = 1.54f;

	private AudioSourceWrap linesWrap;

	private AudioSourceWrap startWrap;

	private AudioSourceWrap loopWrap;

	private AudioSourceWrap endWrap;

	private int m_loopTimerId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_txtVideoLines1 = new LTextMeshProUGUIBinderWrap<string>("txt_videoLines1", bind);
		m_txtVideoLines = new LTextMeshProUGUIBinderWrap<string>("txt_videoLines", bind);
		m_logo = new LImageBinderWrap<string>("logo", bind);
	}

	public override void Created()
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_state == LinesState.WaitIn)
		{
			m_countDown += deltaTime;
			if (m_countDown >= 0.53f)
			{
				m_countDown = 0f;
				m_state = LinesState.Playing;
				if (!string.IsNullOrEmpty(m_soundPath))
				{
					linesWrap = AudioManager.Play(m_soundPath);
					m_linesTime = AudioManager.GetAudioLengthByPlayEventName(m_soundPath);
				}
			}
		}
		if (m_state == LinesState.Playing)
		{
			m_countDown += deltaTime;
			if (m_countDown >= m_linesTime)
			{
				m_countDown = 0f;
				m_state = LinesState.Out;
				if (m_anim != null)
				{
					m_anim.Play("anim_videolines_out");
				}
			}
		}
		if (m_state == LinesState.Out)
		{
			m_countDown += deltaTime;
			if (m_countDown >= 0.7f)
			{
				m_state = LinesState.None;
				Action onLinesFinished = m_onLinesFinished;
				m_onLinesFinished = null;
				onLinesFinished?.Invoke();
				endWrap = AudioManager.Play("Play_SFX_System_UI_Gacha_General_Interface_LinesIntro_End");
			}
		}
	}

	public void PlayLines(int itemId, int itemType, Action onFinished)
	{
		m_onLinesFinished = onFinished;
		m_countDown = 0f;
		m_linesTime = 2f;
		string soundPath = null;
		string value = null;
		int num = 0;
		int rarity = 0;
		switch (itemType)
		{
		case 1:
		{
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId);
			rarity = data.rarity;
			num = data.groups;
			TDHeroClothing heroClothingData = TDHeroClothingTable.GetHeroClothingData(data.id);
			if (heroClothingData.rowOffset != 0)
			{
				soundPath = heroClothingData.gachavoiceevent;
				value = heroClothingData.gachatext.value;
			}
			break;
		}
		case 9:
			rarity = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId).rarity;
			num = TDGameTable.GetData("SOULESSENCE_GACHA_GROUP").intVal;
			break;
		}
		m_soundPath = soundPath;
		m_txtVideoLines.Value = value;
		m_txtVideoLines1.Value = value;
		SetLogo(num, rarity);
		if (string.IsNullOrEmpty(value))
		{
			m_state = LinesState.None;
			onFinished?.Invoke();
			return;
		}
		gameObject.SetActive(value: true);
		if (m_anim != null)
		{
			m_anim.Play("anim_videolines_in");
		}
		m_state = LinesState.WaitIn;
		startWrap = AudioManager.Play("Play_SFX_System_UI_Gacha_General_Interface_LinesIntro_Start");
		m_loopTimerId = TimerMgr.instance.Once((float _) =>
		{
			loopWrap = AudioManager.Play("Play_SFX_System_UI_Gacha_General_Interface_LinesIntro_Loop");
		}, 1.54f);
	}

	private void SetLogo(int group, int rarity)
	{
		TDGroups data = TDBaseTable<TDGroupsTable, TDGroups, int>.GetData(group);
		if (!(data == null) && data.icon != null)
		{
			int num = rarity + 1;
			if (num >= 0 && data.icon.Length > num)
			{
				m_logo.Value = data.icon[num];
			}
		}
	}

	public void Hide()
	{
		m_state = LinesState.None;
		TimerMgr.instance.Stop(m_loopTimerId);
		m_onLinesFinished = null;
		gameObject.SetActive(value: false);
		linesWrap.Stop();
		linesWrap.ManualFree();
		startWrap.Stop();
		startWrap.ManualFree();
		loopWrap.Stop();
		loopWrap.ManualFree();
	}
}
