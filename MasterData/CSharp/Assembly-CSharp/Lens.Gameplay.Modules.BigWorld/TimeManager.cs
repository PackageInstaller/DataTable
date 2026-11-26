using Azur.Gameplay.WorldElapse;
using Cinemachine;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TimeManager : Singleton<TimeManager>
{
	private bool useCaptureTime;

	private static float _azurWorldTime;

	private double m_LastUnscaledTime;

	private int preloadFrame;

	private float revertPreloadFrameTime;

	private float m_fixedDeltaTime = 1f / 60f;

	public static bool pause { get; private set; }

	public static bool serverPause { get; private set; }

	public static float globalTime => (float)globalTimeAsDouble;

	public static double globalTimeAsDouble { get; private set; }

	public static float localTime => (float)localTimeAsDouble;

	public static double localTimeAsDouble { get; private set; }

	public static float cameraTimeScale { get; private set; }

	public static float cameraTimeFactor { get; private set; }

	public static float globalTimeScale { get; private set; }

	public static float localTimeScale { get; private set; }

	public static float timelineTimeScale { get; private set; }

	public static float globalDeltaTime { get; private set; }

	public static float localDeltaTime { get; private set; }

	public static float fixedDeltaTime => Singleton<TimeManager>.p_instance?.m_fixedDeltaTime ?? (1f / 60f);

	public static int maxFixedUpdateFrame => 3;

	public static int frameCount { get; private set; }

	public static bool ignoreCameraScale { get; private set; }

	public static bool ignoreJointStrikeSkillCameraScale { get; private set; }

	public static bool ignoreCommonCameraScale { get; private set; }

	public static float startBattleTime { get; private set; }

	public static float azurWorldTime => _azurWorldTime;

	public static float realTime { get; private set; }

	public static int GetPreloadFrame()
	{
		Singleton<TimeManager>.p_instance.revertPreloadFrameTime = 0f;
		Singleton<TimeManager>.p_instance.preloadFrame++;
		Singleton<TimeManager>.p_instance.preloadFrame = Singleton<TimeManager>.p_instance.preloadFrame % 60;
		return Singleton<TimeManager>.p_instance.preloadFrame;
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		ResetAllTime();
	}

	public override void EnterGame()
	{
		AzurWorld.WorldElapseMgr.SetTimeManager(this);
		base.EnterGame();
		ResetAllTime();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		ResetAllTime();
	}

	private void ResetAllTime()
	{
		_azurWorldTime = 0f;
		pause = false;
		serverPause = false;
		useCaptureTime = false;
		globalTimeScale = 1f;
		localTimeScale = 1f;
		cameraTimeScale = 1f;
		cameraTimeFactor = 1f;
		globalDeltaTime = 0f;
		localDeltaTime = 0f;
		globalTimeAsDouble = 0.0;
		frameCount = 0;
		m_LastUnscaledTime = 0.0;
	}

	public void OnApplicationPaused(bool pause)
	{
		m_LastUnscaledTime = 0.0;
	}

	public override void Update()
	{
		base.Update();
		if (pause || GameStartNew.IsAppPaused)
		{
			globalDeltaTime = 0f;
			localDeltaTime = 0f;
			CinemachineCore.UniformDeltaTimeOverride = cameraTimeFactor * Time.deltaTime;
			m_LastUnscaledTime = 0.0;
		}
		else
		{
			double unscaledTimeAsDouble = Time.unscaledTimeAsDouble;
			double num = ((m_LastUnscaledTime == 0.0) ? 0.0 : (unscaledTimeAsDouble - m_LastUnscaledTime));
			num *= (double)Time.timeScale;
			if (Macro.EntityUpdateCalculateMaximumDeltaTime)
			{
				num = math.min(num, Time.maximumDeltaTime);
			}
			m_LastUnscaledTime = unscaledTimeAsDouble;
			double num2 = num * (double)globalTimeScale;
			double num3 = num2 * (double)localTimeScale;
			globalDeltaTime = (float)num2;
			localDeltaTime = (float)num3;
			globalTimeAsDouble += num2;
			localTimeAsDouble += num3;
			frameCount = Time.frameCount;
			CinemachineCore.UniformDeltaTimeOverride = cameraTimeFactor * cameraTimeScale * Time.deltaTime;
		}
		if (AzurWorld.WorldElapseMgr != null && !AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			_azurWorldTime += localDeltaTime;
		}
		revertPreloadFrameTime += localDeltaTime;
		if (revertPreloadFrameTime > 1f)
		{
			revertPreloadFrameTime = 0f;
			Singleton<TimeManager>.p_instance.preloadFrame = 0;
		}
		realTime += Time.deltaTime;
	}

	public void OnWorldResetCriticalTime()
	{
		pause = false;
		serverPause = false;
		globalTimeScale = 1f;
		localTimeScale = 1f;
	}

	public void SetUseCaptureTime(bool use)
	{
		useCaptureTime = use;
	}

	public void SetGlobalDeltaTime(float value)
	{
		globalDeltaTime = value;
	}

	public void OnWorldElapseScale(float timeScale, ElapseSlotBase slotBase = null)
	{
		if (slotBase != null)
		{
			globalTimeScale = timeScale;
		}
	}

	public void OnWorldElapsePause(bool ispause, ElapseSlotBase slotBase = null)
	{
		if (slotBase != null)
		{
			pause = ispause;
		}
	}

	public void OnServerPause(bool ispause)
	{
		serverPause = ispause;
	}

	public void OnWorldCommonCameraScale(bool isCameraScale)
	{
		ignoreCommonCameraScale = isCameraScale;
	}

	public void OnWorldJointStrike(bool isJointStrike)
	{
		ignoreJointStrikeSkillCameraScale = isJointStrike;
	}

	public void OnWorldLocalTimeScale(float timeScale)
	{
		localTimeScale = timeScale;
	}

	public void OnWorldCameraTimeScale(float timeScale)
	{
		cameraTimeScale = timeScale;
	}

	public void OnWorldCameraTimeFactor(float timeFactor)
	{
		cameraTimeFactor = timeFactor;
	}

	public void OnWorldStartBattleTime(float battleTime)
	{
		startBattleTime = battleTime;
	}
}
