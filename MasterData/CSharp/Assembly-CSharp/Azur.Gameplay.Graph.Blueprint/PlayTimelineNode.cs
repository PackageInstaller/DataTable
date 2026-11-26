using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("entity播放timeline", 0)]
[Category("世界/通用/表现")]
[Description("播放timeline，开始时间，结束时间")]
public class PlayTimelineNode : WorldFlowNode
{
	private ValueInput<ulong> m_CreateId;

	private EntityInput<EntityHandle> m_EntityInput;

	private List<string> m_EventNameList = new List<string>();

	private ValueInput<float> m_StartTime;

	private ValueInput<float> m_EndTime;

	private ValueInput<bool> m_IsReverse;

	private FlowOutput m_FinishOutput;

	private ValueInput<string> m_TimelineName;

	private FlowOutput m_Output;

	private List<FlowOutput> m_EventOutputs = new List<FlowOutput>();

	private Flow m_Flow;

	private WorldTimelineHandler m_CurrentTimelineHandler;

	protected override void RegisterPorts()
	{
		m_CreateId = AddValueInput<ulong>("创建ID").SetDefaultAndSerializedValue(0uL);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_StartTime = AddValueInput<float>("开始时间").SetDefaultAndSerializedValue(0f);
		m_EndTime = AddValueInput<float>("结束时间").SetDefaultAndSerializedValue(0f);
		m_IsReverse = AddValueInput<bool>("是否反向播放").SetDefaultAndSerializedValue(v: false);
		m_TimelineName = AddValueInput<string>("Timeline名称");
		m_Output = AddFlowOutput("Out");
		m_FinishOutput = AddFlowOutput("播放完成");
		for (int i = 0; i < m_EventNameList.Count; i++)
		{
			m_EventOutputs.Add(AddFlowOutput($"Event {m_EventNameList.get_Item(i)}"));
		}
		AddFlowInput("开始播放", OnPlayInput);
		AddFlowInput("设置Timeline", OnSetTimelineInput);
	}

	private void OnPlayInput(Flow f)
	{
		m_Flow = f;
		if (InitTimelineHandler())
		{
			m_CurrentTimelineHandler?.SetTimeBySecond(m_StartTime.value);
			m_CurrentTimelineHandler?.SetSpeed((!m_IsReverse.value) ? 1 : (-1));
			m_CurrentTimelineHandler?.SetTimeEndBySecond(m_EndTime.value);
			m_CurrentTimelineHandler?.Play();
			m_Output.Call(m_Flow);
		}
	}

	private void OnSetTimelineInput(Flow f)
	{
		m_Flow = f;
		if (InitTimelineHandler())
		{
			m_CurrentTimelineHandler?.SetTimeBySecond(m_StartTime.value);
			m_CurrentTimelineHandler?.SetSpeed(1f);
			m_CurrentTimelineHandler?.Stop();
			RecycleTimelineHandler();
			m_Output.Call(f);
		}
	}

	private bool InitTimelineHandler()
	{
		WorldEntity worldEntity = null;
		if (m_CreateId == null || m_CreateId.value == 0L)
		{
			if (m_EntityInput == null || m_EntityInput.value == null)
			{
				return false;
			}
			if (m_EntityInput.value.entity is WorldEntity worldEntity2)
			{
				worldEntity = worldEntity2;
			}
		}
		else
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_CreateId.value);
			if (worldUnit == null)
			{
				return false;
			}
			worldEntity = worldUnit.GetInstance<WorldEntity>();
		}
		if (worldEntity == null)
		{
			return false;
		}
		if (!worldEntity.worldData.TimelineBehavior)
		{
			worldEntity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
		}
		if (m_CurrentTimelineHandler != null)
		{
			if (m_CurrentTimelineHandler.Name == m_TimelineName.value)
			{
				return true;
			}
			RecycleTimelineHandler();
		}
		m_CurrentTimelineHandler = worldEntity.worldData.TimelineBehavior.GetTimelineHandler(m_TimelineName.value);
		if (m_CurrentTimelineHandler == null)
		{
			MJLog.LogError("{0}未找到{1}的timeline", worldEntity, m_TimelineName.value, ELogModule.Graph);
			return false;
		}
		m_CurrentTimelineHandler.OnTimelineEvent += OnTimelineEventCall;
		m_CurrentTimelineHandler.OnTimelineFinish += OnTimelineFinish;
		return true;
	}

	private void RecycleTimelineHandler()
	{
		if (m_CurrentTimelineHandler != null)
		{
			m_CurrentTimelineHandler.OnTimelineEvent -= OnTimelineEventCall;
			m_CurrentTimelineHandler.OnTimelineFinish -= OnTimelineFinish;
			m_CurrentTimelineHandler = null;
		}
	}

	private void OnTimelineEventCall(string eventName)
	{
		int num = m_EventNameList.IndexOf(eventName);
		if (num >= 0)
		{
			m_EventOutputs.get_Item(num).Call(m_Flow);
		}
	}

	private void OnTimelineFinish()
	{
		RecycleTimelineHandler();
		m_FinishOutput.Call(m_Flow);
	}
}
