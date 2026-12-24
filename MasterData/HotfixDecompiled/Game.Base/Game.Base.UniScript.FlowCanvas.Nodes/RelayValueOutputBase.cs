namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Description("Returns the selected and previously set Internal Variable's input value.", "")]
	[Color("866693", "eed9a7")]
	[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
	public abstract class RelayValueOutputBase : FlowNode
	{
		public abstract void SetSource(RelayValueInputBase source);
	}
}
