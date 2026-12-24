namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	public class UIEventComponent : Entity, IAwake, ILoad
	{
		[StaticField]
		public static UIEventComponent Instance;

		public Dictionary<int, object> UIEvents { get; } = new Dictionary<int, object>();

		public Dictionary<int, Transform> UILayers { get; } = new Dictionary<int, Transform>();
	}
}
