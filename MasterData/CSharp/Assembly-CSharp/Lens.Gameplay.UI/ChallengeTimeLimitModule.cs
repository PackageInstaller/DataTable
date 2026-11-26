using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ChallengeTimeLimitModule : UIModule
{
	private Transform m_Start;

	private Transform m_Running;

	private Animation m_StartAnimation;

	private Animation m_RunningAnimation;

	private TextMeshProUGUI m_StartTimeText;

	private TextMeshProUGUI m_RunnningTimeText;

	private TimerComponent _timer;

	private ulong m_ContextVersion;

	private uint m_TimerVersion;

	public new EUIStatus status { get; set; }

	public override void Destroy()
	{
		status = EUIStatus.None;
		m_Start = null;
		m_Running = null;
		m_StartAnimation = null;
		m_RunningAnimation = null;
		m_StartTimeText = null;
		m_RunnningTimeText = null;
		_timer.ClearTimer();
		Close();
		base.Destroy();
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_Start = bind.GetComponent<Transform>("start");
		m_Running = bind.GetComponent<Transform>("running");
		m_StartAnimation = bind.GetComponent<Animation>("startAnim");
		m_RunningAnimation = bind.GetComponent<Animation>("runningAnim");
		m_StartTimeText = bind.GetComponent<TextMeshProUGUI>("startTimeText");
		m_RunnningTimeText = bind.GetComponent<TextMeshProUGUI>("runningTimeText");
	}

	public void OnTimeLimitStart(long timeLimit = 0L)
	{
		_timer.ClearTimer();
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		ChallengeTimeViewData handler = AzurWorld.ChallengeMgr.GetCurrentTimeData();
		m_ContextVersion = handler.Handle.Version;
		m_TimerVersion = handler.TimerVersion;
		if (!handler.IsShow || !handler.NeedsStartPresentation)
		{
			m_Start.gameObject.SetActive(value: false);
			GameObject gameObject = m_Running.gameObject;
			SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
			gameObject.SetActive(curProxy == null || curProxy.proxyType != EWorldType.Rogue);
			OnTimeLimitRefresh();
			return;
		}
		TDWords value = default;
		if (!string.IsNullOrEmpty(handler.InitData.startTipKey))
		{
			value = TDWordsTable.GetData(handler.InitData.startTipKey);
		}
		if (value == null)
		{
			value = TDWordsTable.GetData(ChallengeConst.StartTips);
		}
		TextMeshProUGUI startTimeText = m_StartTimeText;
		SceneProxy curProxy2 = AzurWorld.proxyCenter.curProxy;
		startTimeText.text = ((curProxy2 != null && curProxy2.proxyType == EWorldType.Rogue) ? string.Format(value.words.value, timeLimit.ToString()) : string.Format(value.words.value, ((int)handler.InitData.TimeLimit).ToString()));
		if (!m_Start.gameObject.activeSelf)
		{
			m_Start.gameObject.SetActive(value: true);
		}
		if (m_Running.gameObject.activeSelf)
		{
			m_Running.gameObject.SetActive(value: false);
		}
		AudioManager.Play(ChallengeConst.ChallengeStartAudio_3);
		_timer.AddTimerOnce("timeLimitStart", (float d) =>
		{
			m_StartAnimation.Play(ChallengeConst.ClockStartAnimOut);
			_timer.AddTimerOnce("timeLimitStart", (float num) =>
			{
				InputManager.SetGamepadUIInputMap("PageChallengeMain", isEnable: true);
				SceneProxy curProxy3 = AzurWorld.proxyCenter.curProxy;
				if ((curProxy3 == null || curProxy3.proxyType != EWorldType.Rogue) && !m_Running.gameObject.activeSelf)
				{
					m_Running.gameObject.SetActive(value: true);
				}
				if (m_Start.gameObject.activeSelf)
				{
					m_Start.gameObject.SetActive(value: false);
				}
				handler.Handle.StartTickAfterStartAnim(handler.TimerVersion);
			}, 0.5f);
		}, 2.3f);
		OnTimeLimitRefresh();
	}

	public void OnTimeLimitStop()
	{
		if (_timer.FindTimer("timeLimitStart"))
		{
			_timer.RemoveTimer("timeLimitStart");
			if (m_Start.gameObject.activeSelf)
			{
				m_Start.gameObject.SetActive(value: false);
			}
			if (m_Running.gameObject.activeSelf)
			{
				m_Running.gameObject.SetActive(value: false);
			}
		}
		else if (!m_RunningAnimation.isPlaying || m_RunningAnimation.clip.name != ChallengeConst.ClockRunningAnimOut)
		{
			m_RunningAnimation.Play(ChallengeConst.ClockRunningAnimOut);
			_timer.AddTimerOnce("timeLimitEnd", (float d) =>
			{
				Close();
			}, 0.8f);
		}
		InputManager.SetGamepadUIInputMap("PageChallengeMain", isEnable: false);
	}

	public void DetachContext()
	{
		Close();
	}

	public override void OnClose()
	{
		DetachContext();
		base.OnClose();
	}

	private void Close()
	{
		m_ContextVersion = 0uL;
		m_TimerVersion = 0u;
		m_StartAnimation?.Stop();
		m_RunningAnimation?.Stop();
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
		_timer.ClearTimer();
	}

	public void OnTimeLimitRefresh()
	{
		ChallengeTimeViewData currentTimeData = AzurWorld.ChallengeMgr.GetCurrentTimeData();
		if (!currentTimeData.IsShow)
		{
			Close();
			return;
		}
		if (m_ContextVersion != currentTimeData.Handle.Version || m_TimerVersion != currentTimeData.TimerVersion)
		{
			OnTimeLimitStart(0L);
			return;
		}
		if (currentTimeData.NeedsStartPresentation && !_timer.FindTimer("timeLimitStart"))
		{
			OnTimeLimitStart(0L);
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
			m_Start.gameObject.SetActive(value: false);
			m_Running.gameObject.SetActive(value: true);
		}
		m_RunnningTimeText.text = ((int)currentTimeData.TimeLast).ToString();
		if (currentTimeData.TimeLast < currentTimeData.InitData.DeadLineTime)
		{
			m_RunnningTimeText.color = Color.red;
		}
		else
		{
			m_RunnningTimeText.color = Color.white;
		}
	}
}
