namespace Slate.ActionClips
{
	[Category("Control")]
	[Name("Disable Game Objects")]
	[Description("All gameobjects in the list will be disabled if not already")]
	public class DirectorDisableGameObjects : DirectorActionClip
	{
		public List<GameObject> targetObjects = new List<GameObject>();

		private Dictionary<GameObject, bool> states;

		public override string info => $"Disable\n({targetObjects.Count}) GameObjects";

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
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						GameObject current = enumerator.Current;
						states[current] = ((GameObject)(current)).activeSelf;
						((GameObject)(current)).SetActive((((byte)(0))) != 0);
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
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								((GameObject)(current.Key)).SetActive(((current.Value ? ((byte)1) : ((byte)0))) != 0);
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
