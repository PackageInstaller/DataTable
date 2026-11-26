using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("    播放语音    ", 0)]
[Category("世界/通用/表现")]
[Description("播放一段配置好的语音消息")]
public class PlayAliveVoiceData : WorldFlowNode
{
	private EntityInput<EntityHandle> m_inputEntity;

	public List<AliveVoiceManager.VoiceType> voiceType;

	protected override void RegisterPorts()
	{
		AddFlowInput("Play Voice", OnInputPlayResult);
		m_inputEntity = AddEntityInput<EntityHandle>("Play Entity");
	}

	private void OnInputPlayResult(Flow f)
	{
		for (int i = 0; i < voiceType.Count; i++)
		{
			AliveVoiceManager.VoiceType eventID = voiceType.get_Item(i);
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(eventID);
		}
	}
}
