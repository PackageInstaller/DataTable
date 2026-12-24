namespace VGame.RenderCore
{
	[CreateAssetMenu(fileName = "RenderEnvironmentProfile", menuName = "VGame/Render Environment/Profile")]
	public class RenderEnvironmentProfile : ScriptableObject
	{
		[SerializeField]
		private List<RenderEnvironmentModule> modules = new List<RenderEnvironmentModule>();

		public IReadOnlyList<RenderEnvironmentModule> Modules => modules;

		public void GetEnabledModules(List<RenderEnvironmentModule> results)
		{
			if (results == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				results.Clear();
				List<RenderEnvironmentModule>.Enumerator enumerator = modules.GetEnumerator();
				try
				{
					RenderEnvironmentModule current = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								if (((RenderEnvironmentModule)(current)).Enabled)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								results.Add(current);
								break;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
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
