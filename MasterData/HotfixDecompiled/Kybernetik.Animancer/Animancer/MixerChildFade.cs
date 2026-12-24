namespace Animancer
{
	public static class MixerChildFade
	{
		private static readonly List<float> ChildWeights = new List<float>();

		public static void FadeChildWeights<TParameter>(this MixerState<TParameter> mixer, TParameter parameter, float fadeDuration)
		{
			ChildWeights.Clear();
			int childCount = mixer.ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				ChildWeights.Add(mixer.GetChild(i).Weight);
			}
			mixer.Parameter = parameter;
			if (mixer.RecalculateWeights())
			{
				Playable playable = mixer.Playable;
				for (int j = 0; j < childCount; j++)
				{
					AnimancerState child = mixer.GetChild(j);
					playable.SetChildWeight(child, ChildWeights[j]);
					child.StartFade(Math.Max(child.TargetWeight, float.Epsilon), fadeDuration);
				}
			}
		}
	}
}
