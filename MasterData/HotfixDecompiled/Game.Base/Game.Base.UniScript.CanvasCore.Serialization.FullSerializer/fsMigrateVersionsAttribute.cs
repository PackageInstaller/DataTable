namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	[AttributeUsage(AttributeTargets.Class)]
	public class fsMigrateVersionsAttribute : Attribute
	{
		public readonly Type[] previousTypes;

		public fsMigrateVersionsAttribute(params Type[] previousTypes)
		{
			this.previousTypes = previousTypes;
		}
	}
}
