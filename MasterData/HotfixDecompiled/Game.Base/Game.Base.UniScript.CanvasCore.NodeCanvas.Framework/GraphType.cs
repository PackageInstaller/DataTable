namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[AttributeUsage(AttributeTargets.Class)]
	public class GraphType : Attribute
	{
		private EGraphType type;

		public EGraphType value => type;

		public GraphType(EGraphType t)
		{
			type = t;
		}
	}
}
