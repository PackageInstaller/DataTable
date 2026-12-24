namespace Slate.ActionClips
{
	[Category("Control")]
	[Name("Enable Game Objects")]
	[Description("All gameobjects in the list will be enabled if not already")]
	public class DirectorEnableGameObjects : DirectorActionClip
	{
		public List<GameObject> targetObjects = new List<GameObject>();

		private Dictionary<GameObject, bool> states;

		public override string info => $"Enable\n({targetObjects.Count}) GameObjects";

		protected override void OnEnter()
		{
			switch (0)
			{
			default:
			{
				states = new Dictionary<GameObject, bool>();
				List<GameObject>.Enumerator enumerator = targetObjects.GetEnumerator();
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
						GameObject current = enumerator.Current;
						states[current] = ((GameObject)(current)).activeSelf;
						((GameObject)(current)).SetActive((((byte)(1))) != 0);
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

		protected override void OnReverse()
		{
			switch (0)
			{
			default:
			{
				Dictionary<GameObject, bool>.Enumerator enumerator = states.GetEnumerator();
				try
				{
					KeyValuePair<GameObject, bool> current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								((GameObject)(current.Key)).SetActive(((current.Value ? ((byte)1) : ((byte)0))) != 0);
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
								{
									num = 2;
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
