using Azur.Gameplay.Core.Play;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 切换天气", 0)]
[Category("世界/玩法")]
[Description("切换天气主题，可配置天气过渡时间，并输出切换前的天气名称和时间用于后续恢复")]
public class PlayableSwitchWeather : WorldFlowNode
{
	private const float DefaultTransitionDuration = 2f;

	private const float MinTransitionDuration = 0.1f;

	private const float MaxTransitionDuration = 10f;

	private FlowOutput m_Out;

	private ValueInput<string> m_TargetWeatherName;

	private ValueInput<float> m_TransitionDuration;

	private string m_PreviousWeatherName;

	private float m_PreviousTimeOfDay;

	private static int s_WeatherBugNextRequestId;

	private bool m_WeatherBugEnabled;

	private int m_WeatherBugOwnerId;

	private int m_WeatherBugWorldMapId;

	private int m_WeatherBugRequestId;

	private int m_WeatherBugSampleTimer;

	private float m_WeatherBugStartTime;

	private float m_WeatherBugDuration;

	private string m_WeatherBugTarget;

	private RealWeatherController m_WeatherBugController;

	private OnTimer m_WeatherBugSampleCallback;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_TargetWeatherName = AddValueInput<string>("目标天气名称");
		m_TransitionDuration = AddValueInput<float>("天气过渡时间(秒)").SetDefaultAndSerializedValue(2f);
		AddValueOutput("切换前天气名称", () => m_PreviousWeatherName);
		AddValueOutput("切换前时间", () => m_PreviousTimeOfDay);
	}

	private void OnFlowInput(Flow f)
	{
		m_PreviousWeatherName = RealWeather.GetCurWeatherName();
		m_PreviousTimeOfDay = RealWeather.GetTimeOfDay();
		string value = m_TargetWeatherName.value;
		BeginWeatherBugTrace(value);
		if (string.IsNullOrEmpty(value))
		{
			TraceWeatherBug("SkipEmptyTarget");
			m_Out.Call(f);
			return;
		}
		if (!RealWeather.IsWeatherActive)
		{
			TraceWeatherBug("SkipInactive");
			m_Out.Call(f);
			return;
		}
		float num = Mathf.Clamp(m_TransitionDuration.value, 0.1f, 10f);
		float fadeSpd = 1f / (num * 10f);
		RealWeather.SetWeather(value, fadeSpd);
		TraceWeatherBug("AfterSetWeather");
		if (m_WeatherBugEnabled)
		{
			if (m_WeatherBugSampleCallback == null)
			{
				m_WeatherBugSampleCallback = OnWeatherBugSample;
			}
			m_WeatherBugSampleTimer = TimerMgr.instance.Once(m_WeatherBugSampleCallback, num + 0.1f, "天气Bug排查");
		}
		m_Out.Call(f);
	}

	private void BeginWeatherBugTrace(string targetName)
	{
		if (m_WeatherBugSampleTimer != 0)
		{
			TraceWeatherBug("SampleSuperseded");
		}
		CancelWeatherBugSample();
		m_WeatherBugEnabled = false;
		m_WeatherBugController = null;
		WorldEntity worldEntity = entity?.entity as WorldEntity;
		if (worldEntity?.worldData != null && worldEntity.worldData.spawnerId == 6041230)
		{
			m_WeatherBugEnabled = true;
			m_WeatherBugOwnerId = worldEntity.data.entityId;
			m_WeatherBugWorldMapId = worldEntity.worldData.worldMapId;
			m_WeatherBugRequestId = ++s_WeatherBugNextRequestId;
			m_WeatherBugStartTime = Time.realtimeSinceStartup;
			m_WeatherBugTarget = targetName;
			m_WeatherBugDuration = Mathf.Clamp(m_TransitionDuration.value, 0.1f, 10f);
			m_WeatherBugController = RealWeather.getCurrentWeatherController();
			TraceWeatherBug("BeforeSetWeather");
		}
	}

	private void TraceWeatherBug(string stage)
	{
		if (m_WeatherBugEnabled)
		{
			RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
			TraceWeatherBugController("RequestController", m_WeatherBugController);
			if (currentWeatherController != m_WeatherBugController)
			{
				TraceWeatherBugController("CurrentController", currentWeatherController);
			}
		}
	}

	private void TraceWeatherBugController(string role, RealWeatherController controller)
	{
		_ = controller == null;
	}

	private void OnWeatherBugSample(float deltaTime)
	{
		m_WeatherBugSampleTimer = 0;
		TraceWeatherBug("AfterDuration");
	}

	private void CancelWeatherBugSample()
	{
		if (m_WeatherBugSampleTimer != 0)
		{
			TimerMgr.instance.Stop(m_WeatherBugSampleTimer);
			m_WeatherBugSampleTimer = 0;
		}
	}

	protected override void OnStop()
	{
		TraceWeatherBug("OnStop");
		CancelWeatherBugSample();
		m_WeatherBugController = null;
		m_WeatherBugTarget = null;
		m_WeatherBugEnabled = false;
	}
}
