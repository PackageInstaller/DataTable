namespace Slate.SubObjectClips
{
	[Attachable(new System.Type[]
	{
		typeof(ActorGroup),
		typeof(CharacterActorGroup)
	})]
	[Icon(typeof(GameObject))]
	public class SubObjectActionTrack : CutsceneTrack
	{
		public string childName;

		public GameObject TargetGameObject => ((SubObjectActionTrack)(this)).FindChildByName((string)(childName), (Transform)(null));

		protected override bool OnInitialize()
		{
			return (byte)(1) != 0;
		}

		public GameObject FindChildByName(string name, Transform parent = null)
		{
			int num = 2;
			Transform transform = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					parent = ((GameObject)(((CutsceneTrack)(this)).actor)).transform;
					goto IL_0035;
				default:
					if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0035;
				case 0:
					{
						IEnumerator enumerator = parent.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c2:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										return ((UnityEngine.Component)(transform)).gameObject;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0070;
									}
									transform = (Transform)enumerator.Current;
									if (((UnityEngine.Object)(transform)).name == name)
									{
										num = 2;
										continue;
									}
									goto IL_00c2;
									continue;
									end_IL_0070:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						switch (0)
						{
						default:
							enumerator = parent.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01a5:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_013f;
											}
											num = 1;
											continue;
										case 2:
											return gameObject;
										}
										Transform transform2 = (Transform)enumerator.Current;
										gameObject = ((SubObjectActionTrack)(this)).FindChildByName((string)(name), (Transform)(transform2));
										if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										goto IL_01a5;
										continue;
										end_IL_013f:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									if (enumerator is IDisposable disposable2)
									{
										disposable2.Dispose();
									}
									break;
								}
							}
							return null;
						}
					}
					IL_0035:
					num = 0;
					break;
				}
			}
		}
	}
}
