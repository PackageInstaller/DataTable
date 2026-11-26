using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放指定子节点动画", 0)]
[Category("世界/玩法")]
[Description("播放指定子节点动画")]
public class PlayablePlayAnimOnChild : WorldFlowNode
{
	private FlowOutput m_Out;

	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<string> m_ChildPath;

	private ValueInput<string> m_AnimName;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_Entity = AddEntityInput<EntityHandle>("目标Entity");
		m_ChildPath = AddValueInput<string>("子节点路径");
		m_AnimName = AddValueInput<string>("动画名");
	}

	private void OnInput(Flow f)
	{
		EntityHandle entityHandle = m_Entity?.value;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("PlayablePlayAnimOnChild: Entity无效", ELogModule.Playable);
			return;
		}
		AliveEntity aliveEntity = entityHandle.GetEntity<AliveEntity>();
		if (aliveEntity?.data?.transform == null)
		{
			MJLog.LogError("PlayablePlayAnimOnChild: 获取AliveEntity失败", ELogModule.Playable);
			return;
		}
		Transform rawTransform = aliveEntity.data.transform.GetRawTransform();
		if (rawTransform == null)
		{
			MJLog.LogError("PlayablePlayAnimOnChild: 获取RawTransform失败", ELogModule.Playable);
			return;
		}
		string text = m_ChildPath?.value;
		if (string.IsNullOrEmpty(text))
		{
			MJLog.LogError("PlayablePlayAnimOnChild: 子节点路径为空", ELogModule.Playable);
			return;
		}
		Transform transform = rawTransform.Find(text);
		if (transform == null)
		{
			MJLog.LogError("PlayablePlayAnimOnChild: 找不到子节点: {0}", text, ELogModule.Playable);
			return;
		}
		Animator component = transform.GetComponent<Animator>();
		if (component == null)
		{
			MJLog.LogError("PlayablePlayAnimOnChild: 子节点上没有Animator: {0}", text, ELogModule.Playable);
			return;
		}
		string text2 = m_AnimName?.value;
		if (string.IsNullOrEmpty(text2))
		{
			MJLog.LogError("PlayablePlayAnimOnChild: 动画名为空", ELogModule.Playable);
			return;
		}
		component.Play(text2);
		m_Out?.Call(f);
	}
}
