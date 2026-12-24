namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	public class NodeGroupAttribute : Attribute
	{
		public readonly string group;

		public NodeGroupAttribute(string group)
		{
			this.group = group;
		}
	}
}
