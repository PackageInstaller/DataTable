using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 存档记录_bool", 0)]
[Color("325ea6")]
[Category("世界/玩法")]
[Description("记录玩法中的布尔值存档数据")]
public class PlayableArchiveRecordBoolean : WorldFlowNode
{
	private FlowOutput m_OutSuc;

	private FlowOutput m_OutFail;

	private ValueInput<int> m_ArchiveId;

	private ValueInput<bool> m_InputFlag;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_ArchiveId = AddValueInput<int>("存档Id");
		m_InputFlag = AddValueInput<bool>("Flag");
		m_OutSuc = AddFlowOutput("Success");
		m_OutFail = AddFlowOutput("Fail");
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			m_OutFail.Call(flow);
			return;
		}
		PlayableArchiveController component = playableUnit.GetComponent<PlayableArchiveController>();
		if (component == null)
		{
			m_OutFail.Call(flow);
			return;
		}
		if (!(component.GetArchiveContributor(m_ArchiveId.value) is BooleanArchiveContributor booleanArchiveContributor))
		{
			m_OutFail.Call(flow);
			return;
		}
		bool tempValue = m_InputFlag.value;
		booleanArchiveContributor.GetBoolValueFunc = () => tempValue;
		if (component.TryRecordArchive(m_ArchiveId.value))
		{
			m_OutSuc.Call(flow);
		}
		else
		{
			m_OutFail.Call(flow);
		}
	}

	private bool TryGetContributor(out BooleanArchiveContributor contributor)
	{
		contributor = null;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return false;
		}
		PlayableArchiveController component = playableUnit.GetComponent<PlayableArchiveController>();
		if (component == null)
		{
			return false;
		}
		contributor = component.GetArchiveContributor(m_ArchiveId.value) as BooleanArchiveContributor;
		return contributor != null;
	}
}
