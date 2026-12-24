namespace VGame.ModelView
{
	[ComponentOf(typeof(UnitView))]
	public class VirtualSkeletonPointComponent : Entity, IAwake
	{
		public Dictionary<int, Transform> AtkVirtualPoints = new Dictionary<int, Transform>();

		public Dictionary<int, Transform> HurtVirtualPoints = new Dictionary<int, Transform>();

		public Dictionary<int, Transform> EffectVirtualPoints { get; } = new Dictionary<int, Transform>();

		public Dictionary<string, Transform> EffectVirtualPointsByName { get; } = new Dictionary<string, Transform>();
	}
}
