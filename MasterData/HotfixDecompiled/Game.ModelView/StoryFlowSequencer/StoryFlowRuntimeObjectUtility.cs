namespace StoryFlowSequencer
{
	public static class StoryFlowRuntimeObjectUtility
	{
		public readonly struct HostDestructionScope : IDisposable
		{
			private readonly Transform _host;

			internal HostDestructionScope(Transform host)
			{
				_host = host;
			}

			public void Dispose()
			{
				int num = 3;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						_activeHostDestructions.RemoveAt(num2);
						return;
					case 2:
						num = (((object)_activeHostDestructions[num2] != _host) ? 5 : 1);
						break;
					case 0:
						num2 = _activeHostDestructions.Count - (1);
						goto IL_0060;
					case 5:
						num2 -= 1;
						goto IL_0060;
					default:
						if ((UnityEngine.Object)(_host) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 0;
						break;
					case 4:
						{
							if (num2 >= 0)
							{
								num = 2;
								break;
							}
							return;
						}
						IL_0060:
						num = 4;
						break;
					}
				}
			}
		}

		private static readonly List<Transform> _activeHostDestructions = new List<Transform>();

		public static void DestroyObject(UnityEngine.Object target)
		{
			int num = 8;
			int num2 = default;
			UnityEngine.Component component = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 4:
					num = ((num2 < _activeHostDestructions.Count) ? 9 : 1);
					break;
				case 5:
					num = (Application.isPlaying ? 2 : 6);
					break;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(target));
					return;
				case 6:
					component = target as UnityEngine.Component;
					if ((UnityEngine.Object)(component) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_012d;
				case 9:
					if (StoryFlowRuntimeObjectUtility.IsInsideHostSubtree((UnityEngine.Object)(target), (Transform)(_activeHostDestructions[num2])))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_004c;
				case 3:
					if ((UnityEngine.Object)(((UnityEngine.Component)(component)).gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto IL_012d;
				case 7:
					num2 = 0;
					goto IL_004c;
				case 1:
					{
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(target));
						return;
					}
					IL_004c:
					num = 4;
					break;
					IL_012d:
					num = 7;
					break;
				}
			}
		}

		public static HostDestructionScope BeginHostDestruction(Transform host)
		{
						goto __obf_state_254_default;
			__obf_state_254_0:
				_activeHostDestructions.Add(host);
				goto IL_0037;
			__obf_state_254_default:
				if ((UnityEngine.Object)(host) != (UnityEngine.Object)(null))
				{
					goto __obf_state_254_0;
				}
				goto IL_0037;
			__obf_state_254_2:
				{
					return new HostDestructionScope(host);
				}
			IL_0037:
				goto __obf_state_254_2;


		}

		private static bool IsInsideHostSubtree(UnityEngine.Object target, Transform host)
		{
			int num = 2;
			UnityEngine.Component component = default;
			Transform transform = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((UnityEngine.Component)(component)).transform;
					goto IL_0122;
				case 8:
					obj = ((GameObject)((GameObject)target)).transform;
					goto IL_0122;
				case 3:
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(host)) ? 7 : 5);
					break;
				case 7:
					return ((Transform)(transform)).IsChildOf((Transform)(host));
				case 1:
					transform = (Transform)obj2;
					num = ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) ? 3 : 4);
					break;
				case 5:
					return (byte)(1) != 0;
				case 6:
					if ((UnityEngine.Object)(target as GameObject) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					obj = null;
					goto IL_0122;
				default:
					component = target as UnityEngine.Component;
					num = ((!(UnityEngine.Object)(component) != (UnityEngine.Object)(null)) ? 6 : 0);
					break;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0122:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}
	}
}
