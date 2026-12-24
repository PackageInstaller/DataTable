namespace VGame.Mono
{
	public static class GameObjectExtensions
	{
		private const float FakeHiddenZ = -10000f;

		[CompilerGenerated]
		private static Action<GameObject, bool> m_FakeActiveChanged;

		public static event Action<GameObject, bool> FakeActiveChanged
		{
			[CompilerGenerated]
			add
			{
				Action<GameObject, bool> action = GameObjectExtensions.m_FakeActiveChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<GameObject, bool> action2 = action;
					Action<GameObject, bool> value2 = (Action<GameObject, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref GameObjectExtensions.m_FakeActiveChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<GameObject, bool> action = GameObjectExtensions.m_FakeActiveChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<GameObject, bool> action2 = action;
					Action<GameObject, bool> value2 = (Action<GameObject, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref GameObjectExtensions.m_FakeActiveChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static void Active(this GameObject go, bool active)
		{
						goto __obf_state_95_default;
			__obf_state_95_1:
				if (((GameObject)(go)).activeSelf != active)
				{
					goto __obf_state_95_2;
				}
				return;
			__obf_state_95_default:
				if ((UnityEngine.Object)(go))
				{
					goto __obf_state_95_1;
				}
				return;
			__obf_state_95_2:
				((GameObject)(go)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public static void FakeActive(this GameObject go, bool active)
		{
			int num = 7;
			ref Vector3 reference3 = default;
			Vector3 vector = default;
			Action<GameObject, bool> action = default;
			ref Vector3 reference = default;
			float z = default;
			while (true)
			{
				ref Vector3 reference2;
				float num2;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(go))
					{
						num = 6;
						break;
					}
					return;
				case 0:
					reference2 = ref reference3;
					num2 = 1913848805;
					goto IL_0116;
				case 6:
					vector = ((Transform)(((GameObject)(go)).transform)).position;
					if ((Mathf.Approximately((vector.z), (520639460)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)) != active)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					action(go, active);
					return;
				case 3:
					if (!active)
					{
						reference3 = ref vector;
						num = 4;
					}
					else
					{
						reference3 = ref vector;
						num = 0;
					}
					break;
				case 4:
					reference2 = ref reference3;
					num2 = 520639460;
					goto IL_0116;
				case 2:
					return;
				case 1:
					{
						reference.z = z;
						((Transform)(((GameObject)(go)).transform)).position = (vector);
						Action<GameObject, bool> fakeActiveChanged = GameObjectExtensions.m_FakeActiveChanged;
						if (fakeActiveChanged == null)
						{
							action = fakeActiveChanged;
							num = 2;
						}
						else
						{
							action = fakeActiveChanged;
							num = 5;
						}
						break;
					}
					IL_0116:
					z = num2;
					reference = ref reference2;
					num = 1;
					break;
				}
			}
		}

		public static T TryAddComponent<T>(this GameObject go) where T : UnityEngine.Component
		{
			T val = go.GetComponent<T>();
			if (!(UnityEngine.Object)(val))
			{
				val = go.AddComponent<T>();
			}
			return val;
		}
	}
}
