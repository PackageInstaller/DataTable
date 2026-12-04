using System.Diagnostics;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay.Service;

public class CSnapBattleLogInstance : XSingleton<CSnapBattleLogInstance>
{
	public enum CSnapLogEnv
	{
		Normal,
		BattleAdditional
	}

	public enum CSnapLogEnvSubMode
	{
		None,
		BattleSkill,
		BattleDamage
	}

	public CSnapLogBattleInstanceImpl Impl;

	public static bool EnableCSnapAnimCallback = false;

	public static bool EnableCSnapLogCallback = false;

	public bool m_LogEnable = true;

	private static string PUBLISH_PREPARA = "[P]";

	private static string ADDITIONAL_PREPARA = "[P]";

	public string LogFileFolderPath
	{
		get
		{
			if (Impl != null)
			{
				return Impl.LogFileFolderPath;
			}
			return "";
		}
	}

	public string LogFilePath
	{
		get
		{
			if (Impl != null)
			{
				return Impl.LogFilePath;
			}
			return "";
		}
	}

	public static void SetAnimEnableCSnapLogCallback(bool enable)
	{
	}

	public static void SetLogEnableCSnapLogCallback(bool enable)
	{
	}

	protected override void OnDispose()
	{
		if (Impl != null)
		{
			Impl.OnDispose();
		}
		Impl = null;
	}

	protected override void Initialize()
	{
		Impl = new CSnapLogBattleInstanceImpl();
		Impl.Initialize();
		bool flag = false;
		if (!m_LogEnable)
		{
			UnityEngine.Debug.unityLogger.filterLogType = LogType.Error;
			return;
		}
		UnityEngine.Debug.unityLogger.filterLogType = LogType.Error;
		UnityEngine.Debug.unityLogger.filterLogType = LogType.Warning;
		flag = m_LogEnable;
		UnityEngine.Debug.Log($"[ClientLogService] SetLogEnable {flag}");
		SetLogEnable(flag);
	}

	public void SetCurCommandFrame(uint curFrame)
	{
		if (Impl != null)
		{
			XSingleton<CSnapBattleLogInstance>.Instance.Impl.SetCurCommandFrame(curFrame);
			XSingleton<CSnapLogInstance>.Instance.Update();
		}
	}

	public void SetLogEnable(bool enable)
	{
		m_LogEnable = enable;
		Impl.SetLogEnable(enable);
	}

	public void Update()
	{
		RefreshTimer();
	}

	private void RefreshTimer()
	{
		Impl.m_CurrentUnscaledTime = Time.unscaledTime;
	}

	public static void Trace(string msg, params string[] paras)
	{
	}

	[Conditional("LOG_NORMAL")]
	public static void Debug(string msg, params string[] paras)
	{
		XSingleton<CSnapBattleLogInstance>.Instance?.Impl.GenerateLog(LogType.Log, msg, ELogAdditionalType.None, paras);
	}

	[Conditional("LOG_ADDITIONAL")]
	public static void Additional(string msg, params string[] paras)
	{
		XSingleton<CSnapBattleLogInstance>.Instance?.Impl.GenerateLog(LogType.Log, msg, ELogAdditionalType.Additional, paras);
	}

	[Conditional("LOG_PUBLISH")]
	public static void Publish(string msg, params string[] paras)
	{
		XSingleton<CSnapBattleLogInstance>.Instance?.Impl.GenerateLog(LogType.Log, msg, ELogAdditionalType.None, paras);
	}

	[Conditional("LOG_WARNING")]
	public static void Warning(string msg, params string[] paras)
	{
		XSingleton<CSnapBattleLogInstance>.Instance?.Impl.GenerateLog(LogType.Warning, msg, ELogAdditionalType.None, paras);
	}

	[Conditional("LOG_WARNING")]
	public static void WarningAdditional(string msg, params string[] paras)
	{
	}

	[Conditional("LOG_PUBLISH")]
	public static void Error(string msg, params string[] paras)
	{
		XSingleton<CSnapBattleLogInstance>.Instance?.Impl.GenerateLog(LogType.Error, msg, ELogAdditionalType.None, paras);
	}

	[Conditional("LOG_PUBLISH")]
	public static void ErrorAdditional(string msg, params string[] paras)
	{
	}

	public void SetAdditionalParams(string[] additionals)
	{
		XSingleton<CSnapBattleLogInstance>.Instance?.Impl.SetAdditionalParams(additionals);
	}
}
