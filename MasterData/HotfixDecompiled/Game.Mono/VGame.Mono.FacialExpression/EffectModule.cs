namespace VGame.Mono.FacialExpression
{
	internal static class EffectModule
	{
		public static void Init(EffectSettings settings, ExpressionController ctrl, List<GameObject> outEffects)
		{
			switch (0)
			{
			default:
			{
				List<StringExp>.Enumerator enumerator = settings.effectPaths.GetEnumerator();
				try
				{
					GameObject gameObject = default;
					GameObject gameObject2 = default;
					StringExp current = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
							{
								GameObject gameObject3 = UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(((GameObject)(gameObject2)).transform));
								((Transform)(((GameObject)(gameObject3)).transform)).localPosition = (Vector3.zero);
								((Transform)(((GameObject)(gameObject3)).transform)).localRotation = (Quaternion.identity);
								((GameObject)(gameObject3)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								outEffects.Add(gameObject3);
								break;
							}
							case 5:
								Log.LogWarning((string)("Effect prefab not found: " + current.path));
								break;
							default:
								current = enumerator.Current;
								gameObject2 = ((ExpressionController)(ctrl)).GetEffect((string)(current.slot));
								if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (!string.IsNullOrEmpty(current.path))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								gameObject = ResManager.Load<GameObject>((string)(current.path));
								num = ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) ? 1 : 5);
								continue;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 4;
								continue;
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

		public static void Update(List<GameObject> effects, float weight)
		{
			switch (0)
			{
			default:
			{
				List<GameObject>.Enumerator enumerator = effects.GetEnumerator();
				try
				{
					GameObject current = default;
					while (true)
					{
						int num = 5;
						while (true)
						{
							switch (num)
							{
							case 1:
								((GameObject)(current)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								break;
							case 0:
								((GameObject)(current)).SetActive((((byte)(0))) != 0);
								break;
							case 4:
								if (!((GameObject)(current)).activeSelf)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								num = ((weight <= 755033775) ? 2 : 4);
								continue;
							case 5:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 6;
								continue;
							case 2:
								if (((GameObject)(current)).activeSelf)
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									num = 3;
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

		public static void CleanUp(List<GameObject> effects)
		{
			switch (0)
			{
			default:
			{
				List<GameObject>.Enumerator enumerator = effects.GetEnumerator();
				try
				{
					GameObject current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								UnityEngine.Object.Destroy((UnityEngine.Object)(current));
								break;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
								{
									num = 4;
									continue;
								}
								break;
							case 1:
								UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(current));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 4:
								num = ((!Application.isPlaying) ? 1 : 3);
								continue;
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
