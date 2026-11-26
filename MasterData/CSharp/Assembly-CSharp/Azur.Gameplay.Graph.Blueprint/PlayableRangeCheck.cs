using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 玩家范围检查", 0)]
[Category("世界/玩法")]
[Description("玩家进入或退出某个范围时触发")]
public class PlayableRangeCheck : WorldFlowNode
{
	private FlowOutput m_InRange;

	private FlowOutput m_OutRange;

	[Name("检查模块", 0)]
	[GatherPortsCallback]
	public PlayableTargetType m_TargetType;

	private ValueInput<float> m_Range;

	private ValueInput<bool> m_IsDestroyListen;

	private ValueInput<bool> m_TriggerOnInit;

	private ValueInput<bool> m_CheckTransfer;

	private ValueInput<int> m_ValuePlayableObjectIndex;

	private ValueInput<string> m_ValuePlayableObjectTag;

	private int m_RangeCheckId;

	private PlayableUnit m_PlayableUnit;

	public override string name => "通用玩法 玩家范围检查【" + m_TargetType.ToName() + "】";

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		if (m_TargetType == PlayableTargetType.PlayableObject)
		{
			m_ValuePlayableObjectIndex = AddValueInput<int>("Index");
			m_ValuePlayableObjectTag = AddValueInput<string>("Tag");
		}
		m_Range = AddValueInput<float>("Range");
		m_TriggerOnInit = AddValueInput<bool>("TriggerOnInit");
		m_IsDestroyListen = AddValueInput<bool>("是否销毁监听");
		m_CheckTransfer = AddValueInput<bool>("CheckTransfer").SetDefaultAndSerializedValue(v: true);
		m_InRange = AddFlowOutput("InRange");
		m_OutRange = AddFlowOutput("OutRange");
		AddValueOutput("检查Id", () => m_RangeCheckId);
	}

	private void OnFlowInput(Flow flow)
	{
		m_PlayableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		PlayableRangeCheckComponent playableRangeCheckComponent = m_PlayableUnit?.GetComponent<PlayableRangeCheckComponent>();
		if (playableRangeCheckComponent != null && TryGetTargetIndex(out var toIndex))
		{
			m_RangeCheckId = -1;
			playableRangeCheckComponent.RemoveRangeCheck(OnRangeChanged);
			if (!m_IsDestroyListen.value)
			{
				m_RangeCheckId = playableRangeCheckComponent.AddRangeCheck(toIndex, m_Range.value, m_TriggerOnInit.value, m_CheckTransfer.value, OnRangeChanged);
			}
		}
	}

	private bool TryGetTargetIndex(out int toIndex)
	{
		toIndex = -1;
		if (m_TargetType == PlayableTargetType.PlayableObject && !string.IsNullOrEmpty(m_ValuePlayableObjectTag?.value))
		{
			IPlayableObject playableObject = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.FindFirstIPlayableObjectByTag(m_ValuePlayableObjectTag.value);
			if (playableObject == null)
			{
				return false;
			}
			toIndex = playableObject.id;
			return true;
		}
		return PlayableGraphHelper.GetTargetIndex(m_TargetType, graphTarget, (m_ValuePlayableObjectIndex != null) ? m_ValuePlayableObjectIndex.value : (-1), out toIndex);
	}

	private void OnRangeChanged(bool isIn, int _)
	{
		if (isIn)
		{
			m_InRange.Call(Flow.New);
		}
		else
		{
			m_OutRange.Call(Flow.New);
		}
	}

	protected override void OnStop()
	{
		((m_PlayableUnit ?? PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _))?.GetComponent<PlayableRangeCheckComponent>())?.RemoveRangeCheck(OnRangeChanged);
		m_RangeCheckId = -1;
		m_PlayableUnit = null;
	}
}
