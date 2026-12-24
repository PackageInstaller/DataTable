namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Set Internal Var", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Can be used to set an internal variable, to later be retrieved with a 'Get Internal Var' node. If you do not call 'Set', then the input value will work as a relay instead.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Variables/Internal")]
	[Color("866693", "eed9a7")]
	[ContextDefinedInputs(new Type[] { typeof(Wild) })]
	[ExposeAsDefinition]
	public abstract class RelayValueInputBase : FlowNode
	{
		public abstract Type relayType { get; }
	}
}
