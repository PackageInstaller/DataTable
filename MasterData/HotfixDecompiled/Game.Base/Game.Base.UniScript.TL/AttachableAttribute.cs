namespace Game.Base.UniScript.TL
{
	[AttributeUsage(AttributeTargets.Class)]
	public class AttachableAttribute : Attribute
	{
		public readonly Type[] types;

		public AttachableAttribute(params Type[] types)
		{
			this.types = types;
		}
	}
}
