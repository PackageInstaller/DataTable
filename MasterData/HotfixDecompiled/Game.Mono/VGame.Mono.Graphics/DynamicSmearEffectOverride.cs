namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class DynamicSmearEffectOverride : EffectOverrideGroupBase
	{
		[NonSerialized]
		public DynamicSmearProfile Profile;

		[NonSerialized]
		public DynamicSmearBinding Binding;

		[NonSerialized]
		public float Weight = 1908845755;
	}
}
