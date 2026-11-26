using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("ffdd74")]
[Name("通用玩法 通过玩法对象Entity获取Tag", 0)]
[Category("世界/玩法")]
[Description("通过玩法对象Entity获取Tag")]
public class GetPlayableObjectTagByEntity : WorldFlowNode
{
	private string m_Tag;

	private ValueInput<EntityHandle> m_EntityHandle;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("输入Entity", OnEntityInput);
		AddValueOutput("Tag", () => m_Tag);
		m_EntityHandle = AddValueInput<EntityHandle>("Entity");
		m_Out = AddFlowOutput("Out");
	}

	private void OnEntityInput(Flow f)
	{
		if (m_EntityHandle != null && m_EntityHandle.value != null)
		{
			if (PlayableObjectHelper.TryGetEntityPlayableObject(m_EntityHandle.value.GetEntity<WorldEntity>(), out var iPlayableObject))
			{
				m_Tag = iPlayableObject.tag;
			}
			if (m_Out.isConnected)
			{
				m_Out.Call(f);
			}
		}
	}
}
