namespace Slate.SubObjectClips
{
	[AddComponentMenu("")]
	internal sealed class SubObjectActiveStateClaims : MonoBehaviour
	{
		private static readonly List<SubObjectActiveStateClaims> s_findBuffer = new List<SubObjectActiveStateClaims>();

		private readonly List<KeyValuePair<object, bool>> _claims = new List<KeyValuePair<object, bool>>();

		private bool _baseline;

		private bool _released;

		public static void Acquire(GameObject target, object owner, bool active)
		{
			SubObjectActiveStateClaims subObjectActiveStateClaims = default;
						goto __obf_state_424_default;
			__obf_state_424_0:
				subObjectActiveStateClaims = ((GameObject)(target)).AddComponent<SubObjectActiveStateClaims>();
				((UnityEngine.Object)(subObjectActiveStateClaims)).hideFlags = (HideFlags)(61);
				subObjectActiveStateClaims._baseline = ((GameObject)(target)).activeSelf;
				goto IL_001a;
			__obf_state_424_default:
				subObjectActiveStateClaims = SubObjectActiveStateClaims.Find((GameObject)(target));
				if ((UnityEngine.Object)(subObjectActiveStateClaims) == (UnityEngine.Object)(null))
				{
					goto __obf_state_424_0;
				}
				goto IL_001a;
			__obf_state_424_1:
				{
					((SubObjectActiveStateClaims)(subObjectActiveStateClaims)).Remove((owner));
					subObjectActiveStateClaims._claims.Add(new KeyValuePair<object, bool>(owner, active));
					((SubObjectActiveStateClaims)(subObjectActiveStateClaims)).Apply(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_424_1;


		}

		public static void Release(GameObject target, object owner)
		{
			int num = 2;
			SubObjectActiveStateClaims subObjectActiveStateClaims = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					subObjectActiveStateClaims._released = (byte)(1) != 0;
					((SubObjectActiveStateClaims)(subObjectActiveStateClaims)).Apply(((subObjectActiveStateClaims._baseline ? ((byte)1) : ((byte)0))) != 0);
					num = ((!Application.isPlaying) ? 6 : 0);
					continue;
				case 5:
					((SubObjectActiveStateClaims)(subObjectActiveStateClaims)).Apply(((subObjectActiveStateClaims._claims[subObjectActiveStateClaims._claims.Count - (1)].Value ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 4:
					if (((SubObjectActiveStateClaims)(subObjectActiveStateClaims)).Remove((owner)))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(subObjectActiveStateClaims));
					return;
				case 1:
					num = ((subObjectActiveStateClaims._claims.Count <= 0) ? 3 : 5);
					continue;
				case 6:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(subObjectActiveStateClaims));
					return;
				}
				subObjectActiveStateClaims = SubObjectActiveStateClaims.Find((GameObject)(target));
				if ((UnityEngine.Object)(subObjectActiveStateClaims) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 4;
			}
		}

		private static SubObjectActiveStateClaims Find(GameObject target)
		{
			SubObjectActiveStateClaims subObjectActiveStateClaims = default;
			int num2 = default;
						goto __obf_state_425_default;
			__obf_state_425_0:
				if ((UnityEngine.Object)(subObjectActiveStateClaims) == (UnityEngine.Object)(null))
				{
					goto __obf_state_425_6;
				}
				goto IL_00cf;
			__obf_state_425_3:
				if (num2 < s_findBuffer.Count)
				{
					goto __obf_state_425_0;
				}
				goto IL_00cf;
			__obf_state_425_6:
				if (!s_findBuffer[num2]._released)
				{
					goto __obf_state_425_1;
				}
				goto IL_00ae;
			__obf_state_425_default:
				((GameObject)(target)).GetComponents((List<SubObjectActiveStateClaims>)(s_findBuffer));
				subObjectActiveStateClaims = null;
				num2 = 0;
				goto IL_00b9;
			__obf_state_425_4:
				num2 += 1;
				goto IL_00b9;
			__obf_state_425_1:
				subObjectActiveStateClaims = s_findBuffer[num2];
				goto IL_00ae;
			__obf_state_425_5:
				{
					s_findBuffer.Clear();
					return subObjectActiveStateClaims;
				}
			IL_00b9:
				goto __obf_state_425_3;
			IL_00ae:
				goto __obf_state_425_4;
			IL_00cf:
				goto __obf_state_425_5;


		}

		private bool Remove(object owner)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num2 >= _claims.Count) ? 4 : 0);
					break;
				default:
					num2 = 0;
					goto IL_0026;
				case 2:
					num2 += 1;
					goto IL_0026;
				case 3:
					_claims.RemoveAt(num2);
					return (byte)(1) != 0;
				case 0:
					num = ((_claims[num2].Key != owner) ? 2 : 3);
					break;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		private void Apply(bool active)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf != active)
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
