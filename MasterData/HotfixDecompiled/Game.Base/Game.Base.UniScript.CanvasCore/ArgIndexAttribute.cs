namespace Game.Base.UniScript.CanvasCore
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public class ArgIndexAttribute : Attribute
	{
		public int argIndex;

		public ArgIndexAttribute(int argIndex)
		{
			this.argIndex = argIndex;
		}
	}
}
