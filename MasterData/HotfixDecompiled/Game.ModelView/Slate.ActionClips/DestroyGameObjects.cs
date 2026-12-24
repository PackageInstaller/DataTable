namespace Slate.ActionClips
{
	[Category("Control")]
	[Description("Destroy all gameobjects in the list (PlayMode only).\nYou should NOT use this clip to destroy actors.")]
	public class DestroyGameObjects : DirectorActionClip
	{
		public List<GameObject> targetObjects = new List<GameObject>();

		public override string info => $"Destroy\n({targetObjects.Count}) GameObjects";

		protected override void OnEnter()
		{
			int num = 0;
			GameObject current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
				{
					List<GameObject>.Enumerator enumerator = targetObjects.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								case 0:
									UnityEngine.Object.Destroy((UnityEngine.Object)(current));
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
				num = 1;
			}
		}
	}
}
