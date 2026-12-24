namespace Game.Base.UniScript.CanvasCore
{
	[AttributeUsage(AttributeTargets.Field)]
	public class UniTypeCollectAttribute : Attribute
	{
		public UniCollectType type;

		public int order;

		public UniTypeCollectAttribute(UniCollectType type, int order = 0)
		{
			this.type = type;
			this.order = order;
		}
	}
}
