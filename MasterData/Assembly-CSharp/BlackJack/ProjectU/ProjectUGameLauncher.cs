using System;
using System.Collections;
using System.Globalization;
using System.Threading;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU;

public class ProjectUGameLauncher : MonoBehaviour
{
	private GameManager m_gameManager;

	private DateTime m_pauseTime;

	public static bool IsDebugUITaskEntry;

	private IEnumerator Start()
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("zh-Hans");
		m_gameManager = GameManager.CreateAndInitGameManager<ProjectUGameManager>();
		if (m_gameManager == null)
		{
			Debug.LogError("CreateAndInitGameManager start fail");
			yield break;
		}
		yield return null;
		UIManager.Instance.RegisterUITaskWithGroup(typeof(ProjectUGameEntryUITask).Name, new TypeDNName(typeof(ProjectUGameEntryUITask).FullName), 0);
		if (!(UIManager.Instance.StartUITask(new UIIntent(typeof(ProjectUGameEntryUITask).Name)) is ProjectUGameEntryUITask))
		{
			Debug.LogError("SampleGameEntryUITask start fail");
		}
		LoaderUtil.SetABDecryptKey();
		if (SDKHelper.IsUseSdk())
		{
			Singleton<SDKProxy>.Instance.Init();
		}
		BuglyAgent.EnableExceptionHandler();
		BuglyAgent.ConfigAutoReportLogLevel(LogSeverity.LogError);
	}

	private void Update()
	{
		if (m_gameManager != null)
		{
			m_gameManager.Tick();
		}
	}

	private void LateUpdate()
	{
		CommonUIController.StaticLateUpdate();
	}

	private void OnApplicationFocus(bool _1)
	{
		Debug.Log($"ProjectUGameLauncher.OnApplicationFocus {_1}");
		if (GameManager.Instance != null)
		{
			if (m_gameManager != null)
			{
				m_gameManager.OnApplicationFocus(_1);
			}
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			if (_1)
			{
				projectUPlayerContext?.OnApplicationFocusNtf();
				return;
			}
			BattleLogManager.Instance.FlushLogToStream();
			projectUPlayerContext?.OnApplicationNotFocusNtf();
		}
	}

	private void OnApplicationPause(bool _1)
	{
		Debug.Log($"ProjectUGameLauncher.OnApplicationPause {_1}");
		if (GameManager.Instance == null)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1)
		{
			m_pauseTime = DateTime.Now;
			if (projectUPlayerContext != null)
			{
				projectUPlayerContext.SendClientAppPauseNtf();
				projectUPlayerContext.OnApplicationPauseNtf();
			}
		}
		else if (m_pauseTime != DateTime.MinValue)
		{
			if (projectUPlayerContext != null)
			{
				projectUPlayerContext.SendClientAppResumeNtf();
				projectUPlayerContext.OnApplicationResumeNtf();
			}
			m_pauseTime = DateTime.MinValue;
		}
	}

	private void OnApplicationQuit()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.FlushPlayerContextPersistenceData();
		}
		m_gameManager.OnApplicationQuit();
	}
}
