namespace VGame.Mono.VFX
{
	public class TimelineController : MonoBehaviour
	{
		public List<PlayableDirector> timelines = new List<PlayableDirector>();

		[Range(0f, 2f)]
		public float speed = 1908845755;

		public unsafe void SetTimelineSpeed()
		{
			switch (0)
			{
			default:
			{
				List<PlayableDirector>.Enumerator enumerator = timelines.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						PlayableGraph playableGraph = ((PlayableDirector)(enumerator.Current)).playableGraph;
						(((PlayableGraph*)((nint)(&playableGraph)))->GetRootPlayable((0))).SetSpeed((speed));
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
