using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 获取玩法主模块蓝图黑板参数配置值", 0)]
[Category("世界/玩法")]
[Description("仅能获取黑板初始配置值，且是未经Parse的string。通过下拉选择参数类型，仅显示对应类型的输出端口。")]
public class PlayableGetPlayableUnitMainNodeBBParam : WorldFlowNode
{
	public enum EBBParamType
	{
		Int,
		Float,
		Bool,
		String
	}

	[Name("参数类型", 0)]
	[GatherPortsCallback]
	public EBBParamType paramType;

	private PlayableUnit m_PlayableUnit;

	private ValueInput<string> m_ParamName;

	private FlowOutput m_Out;

	private int m_ResultInt;

	private float m_ResultFloat;

	private bool m_ResultBool;

	private string m_ResultString;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowIn);
		m_Out = AddFlowOutput("Out");
		m_ParamName = AddValueInput<string>("Param name");
		switch (paramType)
		{
		case EBBParamType.Int:
			AddValueOutput("Int", () => m_ResultInt);
			break;
		case EBBParamType.Float:
			AddValueOutput("Float", () => m_ResultFloat);
			break;
		case EBBParamType.Bool:
			AddValueOutput("Bool", () => m_ResultBool);
			break;
		case EBBParamType.String:
			AddValueOutput("String", () => m_ResultString);
			break;
		}
	}

	protected override void OnStart()
	{
		TryGetParentUnit();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	private void OnFlowIn(Flow f)
	{
		if (m_PlayableUnit == null)
		{
			TryGetParentUnit();
		}
		if (m_PlayableUnit != null && m_PlayableUnit.node?.blueprint != null)
		{
			string value = m_ParamName.value;
			try
			{
				switch (paramType)
				{
				case EBBParamType.Int:
					m_ResultInt = m_PlayableUnit.node.blueprint.GetExposedParameterValue<int>(value);
					break;
				case EBBParamType.Float:
					m_ResultFloat = m_PlayableUnit.node.blueprint.GetExposedParameterValue<float>(value);
					break;
				case EBBParamType.Bool:
					m_ResultBool = m_PlayableUnit.node.blueprint.GetExposedParameterValue<bool>(value);
					break;
				case EBBParamType.String:
					m_ResultString = m_PlayableUnit.node.blueprint.GetExposedParameterValue<string>(value);
					break;
				}
			}
			catch (Exception)
			{
			}
		}
		m_Out.Call(f);
	}

	private bool TryGetParentUnit()
	{
		IPlayableObject playableObject;
		return PlayableGraphHelper.TryGetPlayableUnit(graphTarget, out m_PlayableUnit, out playableObject);
	}
}
