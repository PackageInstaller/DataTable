namespace VGame.FunctionView
{
	public class SceneControlNodeHandler : ATriggerNodeHandler<SceneControlNode>
	{
		public override void RegisterPorts(SceneControlNode flowNode)
		{
			TraceRt.ViewEnter((390882971));
			ValueInput<GameObject> sceneObjIn = ((FlowNode)(flowNode)).AddValueInput<GameObject>((string)("Value"), (string)(""));
			TraceRt.ViewExit();
			flowNode.sceneObjIn = sceneObjIn;
		}
	}
}
