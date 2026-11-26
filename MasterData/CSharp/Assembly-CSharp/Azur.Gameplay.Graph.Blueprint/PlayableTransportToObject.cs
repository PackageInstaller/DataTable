using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("007979")]
[Name("玩法内指定子物件位置传送", 0)]
[Category("世界/玩法")]
[Description("根据子物件objectId向服务端发送传送请求")]
public class PlayableTransportToObject : BasePlayableObjNode
{
	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("In", OnInput);
		m_Output = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		if (Playable == null)
		{
			MJLog.LogError("[PlayableTransportToObject] PlayableUnit not found", ELogModule.Playable);
			m_Output.Call(f);
			return;
		}
		IPlayableObject playableObject = GetPlayableObject();
		if (playableObject == null)
		{
			MJLog.LogError("[PlayableTransportToObject] Sub object not found", ELogModule.Playable);
			m_Output.Call(f);
		}
		else
		{
			StoreManager.GetStore<PlayableStore>().SendPlayableResetPosition(Playable.id, playableObject.id);
			m_Output.Call(f);
		}
	}
}
