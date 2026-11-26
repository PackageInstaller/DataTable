using System;
using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Category("Functions/模型")]
[Name("加载模型(异步)", 0)]
[Description("异步加载模型，并且挂载至单位身上的原点。Then会无视加载立刻调用，onCompleted在模型加载完毕后调用。路径为ResourcesAssets下。")]
[ContextDefinedOutputs(new Type[] { typeof(IModel) })]
public class LoadModel : FlowNode
{
	private FlowOutput then;

	private FlowOutput completed;

	private ValueInput<string> path;

	private ValueOutput<IModel> model;

	private IModel loadedModel;

	private int hashCode;

	private IEnumerator m_enumer;

	private bool m_isLoad;

	protected override void RegisterPorts()
	{
		then = AddFlowOutput("Then");
		completed = AddFlowOutput("Completed");
		path = AddValueInput<string>("Path").SetDefaultAndSerializedValue("[BLANK]");
		model = AddValueOutput("Model", GetModel);
		AddFlowInput("In", Begin);
	}

	private void Begin(Flow f)
	{
		f.Call(then);
		OnModelLoaded(f);
	}

	private IEnumerator ELoadModel(Flow f)
	{
		string value = path.value;
		hashCode = value.GetHashCode();
		while (!m_isLoad)
		{
			if (ModelManager.IsLoaded(hashCode) && ModelManager.IsStored(hashCode))
			{
				OnModelLoaded(f);
				break;
			}
			yield return null;
		}
	}

	private void OnModelLoaded(Flow f)
	{
		m_isLoad = true;
		f.Call(completed);
	}

	private IModel GetModel()
	{
		return graph.entity.GetEntity<AliveEntity>().model;
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
	}
}
