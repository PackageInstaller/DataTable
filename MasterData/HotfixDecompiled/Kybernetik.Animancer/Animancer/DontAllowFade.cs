namespace Animancer
{
	public class DontAllowFade : Updatable
	{
		[Conditional("UNITY_ASSERTIONS")]
		public static void Assert(AnimancerGraph animancer)
		{
		}

		private static void Validate(AnimancerNode node)
		{
			if (node != null && node.FadeSpeed != 0f)
			{
				node.Weight = node.TargetWeight;
			}
		}

		public override void Update()
		{
			AnimancerLayerList layers = AnimancerGraph.Current.Layers;
			for (int num = layers.Count - 1; num >= 0; num--)
			{
				AnimancerLayer animancerLayer = layers[num];
				Validate(animancerLayer);
				Validate(animancerLayer.CurrentState);
			}
		}
	}
}
