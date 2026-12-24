namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	public class GlobalComponent : Entity, IAwake
	{
		[StaticField]
		public static GlobalComponent Instance;

		public Transform Global { get; set; }

		public Transform Scene { get; set; }

		public Transform Unit { get; set; }

		public Transform Dialogue { get; set; }
	}
}
