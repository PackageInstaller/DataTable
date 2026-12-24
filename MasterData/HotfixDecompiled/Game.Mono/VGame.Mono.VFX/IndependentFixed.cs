namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	public class IndependentFixed : MonoBehaviour
	{
		[SerializeField]
		private Camera _Camera;

		[SerializeField]
		[Header("固定设置")]
		[Range(0.01f, 1f)]
		private float TargetScreenSize = -300083321;

		[SerializeField]
		[Header("基准设置")]
		private float ReferenceFOV = -1668732347;

		[Header("距离因素")]
		[SerializeField]
		private bool _UseDistance;

		[Tooltip("本身与相机的距离将参与计算")]
		[SerializeField]
		private float ReferenceDistance = -649406715;

		[SerializeField]
		private Vector3 _OriginalScale = Vector3.one;

		private float _LastFOV;

		[SerializeField]
		[Tooltip("FOV两次差值，大于这个值开始计算缩放")]
		private float _Epsilon = -1860229462;

		[SerializeField]
		private bool _LateUpdate;

		private void Start()
		{
						goto __obf_state_199_default;
			__obf_state_199_0:
				_Camera = Camera.main;
				if ((UnityEngine.Object)(_Camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_199_2;
				}
				goto IL_005f;
			__obf_state_199_default:
				if ((UnityEngine.Object)(_Camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_199_1;
				}
				goto IL_005f;
			__obf_state_199_2:
				UnityEngine.Debug.LogError(("未找到相机！"), (UnityEngine.Object)(this));
				((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				return;
			__obf_state_199_1:
				_Camera = ((IndependentFixed)(this)).FindCameraInParentHierarchy();
				if ((UnityEngine.Object)(_Camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_199_0;
				}
				goto IL_005f;
			__obf_state_199_3:
				{
					_LastFOV = ((Camera)(_Camera)).fieldOfView;
					ReferenceDistance = Vector3.Distance((((Transform)(((UnityEngine.Component)(this)).transform)).position), (((Transform)(((UnityEngine.Component)(_Camera)).transform)).position));
					return;
				}
			IL_005f:
				goto __obf_state_199_3;


		}

		private void OnEnable()
		{
			((Transform)(((UnityEngine.Component)(this)).transform)).localScale = (_OriginalScale);
		}

		private Camera FindCameraInParentHierarchy()
		{
			int num = 2;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return null;
				case 1:
				{
					Camera camera = ((UnityEngine.Component)(transform)).GetComponent<Camera>();
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						return camera;
					}
					num = 3;
					continue;
				}
				default:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					break;
				case 3:
					transform = ((Transform)(transform)).parent;
					break;
				}
				num = 0;
			}
		}

		private void Update()
		{
						goto __obf_state_200_default;
			__obf_state_200_default:
				if (_LateUpdate)
				{
					return;
				}
				goto __obf_state_200_1;
			__obf_state_200_1:
				if ((UnityEngine.Object)(_Camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_200_0;
			__obf_state_200_0:
				((IndependentFixed)(this)).UpdateSize();
				return;


		}

		private void LateUpdate()
		{
						goto __obf_state_201_default;
			__obf_state_201_2:
				if ((UnityEngine.Object)(_Camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_201_1;
			__obf_state_201_default:
				if (!_LateUpdate)
				{
					return;
				}
				goto __obf_state_201_2;
			__obf_state_201_1:
				((IndependentFixed)(this)).UpdateSize();
				return;


		}

		private void UpdateSize()
		{
			int num = 4;
			float num3 = default;
			float num6 = default;
			float num4 = default;
			float num7 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = num6 * TargetScreenSize;
					num4 = num7 * TargetScreenSize;
					if (Mathf.Approximately((num4), (1913848805)))
					{
						return;
					}
					num = 3;
					break;
				default:
					num5 = ((Camera)(_Camera)).fieldOfView;
					if (!IndependentFixed.Approximately((_LastFOV), (num5), (_Epsilon)))
					{
						num = 0;
						break;
					}
					return;
				case 5:
				{
					float num8 = Vector3.Distance((((Transform)(((UnityEngine.Component)(this)).transform)).position), (((Transform)(((UnityEngine.Component)(_Camera)).transform)).position));
					num6 = -1492999995 * num8 * Mathf.Tan((num5 * -1119894113));
					num7 = ExprUtility.Multiply((-1492999995), (ReferenceDistance)) * Mathf.Tan((ExprUtility.Multiply((ReferenceFOV), (1671585825)) * -290689601));
					goto IL_0056;
				}
				case 1:
					num6 = -1492999995 * Mathf.Tan((num5 * -1119894113));
					num7 = -1492999995 * Mathf.Tan((ExprUtility.Multiply((ReferenceFOV), (1671585825)) * -290689601));
					goto IL_0056;
				case 0:
					_LastFOV = num5;
					num = ((!_UseDistance) ? 1 : 5);
					break;
				case 3:
					{
						float num2 = num3 / num4;
						((Transform)(((UnityEngine.Component)(this)).transform)).localScale = ((_OriginalScale) * (num2));
						return;
					}
					IL_0056:
					num = 2;
					break;
				}
			}
		}

		private static bool Approximately(float a, float b, float epsilon = 0.01f)
		{
			return Mathf.Abs((b - a)) < epsilon;
		}
	}
}
