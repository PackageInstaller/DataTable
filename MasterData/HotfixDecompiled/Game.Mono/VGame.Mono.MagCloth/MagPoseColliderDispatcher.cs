namespace VGame.Mono.MagCloth
{
	[AddComponentMenu("")]
	[DefaultExecutionOrder(100100)]
	internal sealed class MagPoseColliderDispatcher : MonoBehaviour
	{
		private static MagPoseColliderDispatcher s_Instance;

		private static bool s_Quitting;

		private readonly List<MagPoseColliderDriver> _drivers = new List<MagPoseColliderDriver>(8);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticState()
		{
			s_Instance = null;
			s_Quitting = false;
		}

		internal static void Register(MagPoseColliderDriver driver)
		{
						goto __obf_state_460_default;
			__obf_state_460_1:
				s_Instance._drivers.Add(driver);
				goto IL_0041;
			__obf_state_460_2:
				if ((UnityEngine.Object)(s_Instance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_460_4;
				}
				goto IL_0049;
			__obf_state_460_5:
				if (!s_Instance._drivers.Contains(driver))
				{
					goto __obf_state_460_1;
				}
				goto IL_0041;
			__obf_state_460_default:
				if (!Application.isPlaying || s_Quitting)
				{
					return;
				}
				goto __obf_state_460_2;
			__obf_state_460_4:
				{
					GameObject gameObject = new GameObject("[MagPoseColliderDispatcher]");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(52);
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
					s_Instance = ((GameObject)(gameObject)).AddComponent<MagPoseColliderDispatcher>();
					goto IL_0049;
				}
			__obf_state_460_3:
				{
					((Behaviour)(s_Instance)).enabled = (((byte)(1))) != 0;
					return;
				}
			IL_0041:
				goto __obf_state_460_3;
			IL_0049:
				goto __obf_state_460_5;


		}

		internal static void Unregister(MagPoseColliderDriver driver)
		{
						goto __obf_state_461_default;
			__obf_state_461_0:
				((Behaviour)(s_Instance)).enabled = (((byte)(0))) != 0;
				return;
			__obf_state_461_default:
				if ((UnityEngine.Object)(s_Instance) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_461_2;
			__obf_state_461_2:
				s_Instance._drivers.Remove(driver);
				if (s_Instance._drivers.Count == 0)
				{
					goto __obf_state_461_0;
				}
				return;


		}

		private void LateUpdate()
		{
			MagPoseColliderDriver magPoseColliderDriver = default;
			int num2 = default;
						goto __obf_state_462_default;
			__obf_state_462_0:
				if (((Behaviour)(magPoseColliderDriver)).isActiveAndEnabled)
				{
					goto __obf_state_462_4;
				}
				goto IL_0095;
			__obf_state_462_5:
				num2 += 1;
				goto IL_00a0;
			__obf_state_462_4:
				((MagPoseColliderDriver)(magPoseColliderDriver)).EvaluateNow((((byte)(0))) != 0);
				goto IL_0095;
			__obf_state_462_1:
				magPoseColliderDriver = _drivers[num2];
				if ((UnityEngine.Object)(magPoseColliderDriver) != (UnityEngine.Object)(null))
				{
					goto __obf_state_462_0;
				}
				goto IL_0095;
			__obf_state_462_3:
				if (num2 < _drivers.Count)
				{
					goto __obf_state_462_1;
				}
				return;
			__obf_state_462_default:
				{
					num2 = 0;
					goto IL_00a0;
				}
			IL_0095:
				goto __obf_state_462_5;
			IL_00a0:
				goto __obf_state_462_3;


		}

		private void OnApplicationQuit()
		{
			s_Quitting = (byte)(1) != 0;
		}
	}
}
