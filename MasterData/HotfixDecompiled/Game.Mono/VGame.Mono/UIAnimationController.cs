namespace VGame.Mono
{
	[RequireComponent(typeof(AnimancerComponent))]
	public class UIAnimationController : MonoBehaviour
	{
		[SerializeField]
		private List<AnimationClip> _animationClips = new List<AnimationClip>();

		public void Play(string animationName)
		{
			switch (0)
			{
			default:
			{
				List<AnimationClip>.Enumerator enumerator = _animationClips.GetEnumerator();
				try
				{
					AnimationClip current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								AnimancerComponent animancerComponent = ((UnityEngine.Component)(this)).GetComponent<AnimancerComponent>();
								((AnimancerComponent)(animancerComponent)).Stop();
								((AnimancerComponent)(animancerComponent)).Play((AnimationClip)(current));
								return;
							}
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							}
							current = enumerator.Current;
							if (!(((UnityEngine.Object)(current)).name == animationName))
							{
								break;
							}
							num = 0;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
