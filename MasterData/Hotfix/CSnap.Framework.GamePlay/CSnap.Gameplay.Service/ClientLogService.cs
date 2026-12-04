#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay.Service;

public class ClientLogService : ILog, IService
{
	private string m_FormatStr = "frame {0}:{1}";

	private GameObject DebugLogGUI;

	public EServiceType ServiceType => EServiceType.Log;

	public void Initialize()
	{
		Log.Initialize(this);
		Debug.Log("[ClientLogService] Initialize");
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		Log.Shutdown();
	}

	public void Reset()
	{
	}

	public void Assert(bool expr, string err)
	{
	}

	public void Exception(string exception, string stackTrace)
	{
		Output(ELogLevel.Exception, exception);
		Output(ELogLevel.Exception, stackTrace);
	}

	public void OutputThreaded(ELogLevel level, string content)
	{
		Output(ELogLevel.Publish, content);
	}

	public void SetCurCommandFrame(uint curFrame)
	{
		XSingleton<CSnapBattleLogInstance>.Instance.SetCurCommandFrame(curFrame);
		XSingleton<CSnapBattleLogInstance>.Instance.Update();
	}

	public void SetAdditionalParams(params string[] additionals)
	{
		XSingleton<CSnapBattleLogInstance>.Instance.SetAdditionalParams(additionals);
	}

	public void SetProperty(string propertyKey, object propertyValue)
	{
	}

	public void Output(ELogLevel level, string content)
	{
		CSnapBattleLogInstance instance = XSingleton<CSnapBattleLogInstance>.Instance;
		if (instance == null || instance.m_LogEnable)
		{
			switch (level)
			{
			case ELogLevel.Trace:
				CSnapBattleLogInstance.Trace(content);
				break;
			case ELogLevel.Publish:
				CSnapBattleLogInstance.Publish(content);
				break;
			case ELogLevel.Warning:
				CSnapBattleLogInstance.Warning(content);
				break;
			case ELogLevel.Error:
			case ELogLevel.Exception:
				CSnapBattleLogInstance.Error(content);
				break;
			case ELogLevel.WarningAdditional:
				CSnapBattleLogInstance.WarningAdditional(content);
				break;
			case ELogLevel.ErrorAdditional:
				CSnapBattleLogInstance.ErrorAdditional(content);
				break;
			case ELogLevel.Debug:
			case ELogLevel.DebugAdditional:
				break;
			}
		}
	}
}
