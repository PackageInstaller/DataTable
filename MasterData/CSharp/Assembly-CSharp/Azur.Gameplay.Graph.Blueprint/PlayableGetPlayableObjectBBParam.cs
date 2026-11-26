using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 获取玩法子模块蓝图黑板参数配置值", 0)]
[Category("世界/玩法")]
[Description("仅能获取黑板初始配置值，且是未经Parse的string")]
public class PlayableGetPlayableObjectBBParam : WorldFlowNode
{
	private ValueInput<PlayableObject> m_PlayableObject;

	protected override void RegisterPorts()
	{
		m_PlayableObject = AddValueInput<PlayableObject>("PlayableObject");
		AddValueOutput("Object Index", () => m_PlayableObject?.value?.id ?? (-1));
		AddValueOutput("BlueprintStringParam", () => m_PlayableObject?.value?.GetBlueprintStringParam());
		AddValueOutput("BlueprintBoolParam", () => m_PlayableObject?.value?.GetBlueprintBoolParam());
		AddValueOutput("BlueprintFloatParam", () => m_PlayableObject?.value?.GetBlueprintFloatParam());
		AddValueOutput("BlueprintIntParam", () => m_PlayableObject?.value?.GetBlueprintIntParam());
	}
}
