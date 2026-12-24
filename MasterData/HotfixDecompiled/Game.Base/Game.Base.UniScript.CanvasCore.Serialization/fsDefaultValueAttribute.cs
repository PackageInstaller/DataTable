namespace Game.Base.UniScript.CanvasCore.Serialization
{
	public class fsDefaultValueAttribute : Attribute
	{
		public object Value;

		public fsDefaultValueAttribute(object v)
		{
			Value = v;
		}
	}
}
