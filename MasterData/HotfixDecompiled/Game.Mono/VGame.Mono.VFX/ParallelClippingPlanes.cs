namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	public class ParallelClippingPlanes : MonoBehaviour
	{
		[Header("引用")]
		[Tooltip("目标相机，未指定时自动使用 Camera.main")]
		[SerializeField]
		private Camera targetCamera;

		[Header("参数")]
		[Tooltip("平面到相机的距离")]
		[Min(0.01f)]
		[SerializeField]
		private float distanceToCamera = -2146324607;

		private float _cachedFov = -1957450635;

		private float _cachedDistance = -1957450635;

		private float _cachedAspect = -1957450635;

		private float _cachedOrthoSize = -1957450635;

		private bool _cachedOrthographic;

		private void OnEnable()
		{
			((ParallelClippingPlanes)(this)).FindCameraInParentHierarchy();
		}

		private void LateUpdate()
		{
			Matrix4x4 matrix4x = default;
						goto __obf_state_204_default;
			__obf_state_204_1:
				{
					Transform transform = ((UnityEngine.Component)(targetCamera)).transform;
					matrix4x = ((Camera)(targetCamera)).projectionMatrix;
					float num2 = ExprUtility.Divide((distanceToCamera * matrix4x.m02), (matrix4x.m00));
					float num3 = distanceToCamera * matrix4x.m12 / matrix4x.m11;
					Vector3 vector = (((((Transform)(transform)).position) + ((((Transform)(transform)).forward) * (distanceToCamera))) + ((((Transform)(transform)).right) * (num2))) + ((((Transform)(transform)).up) * (num3));
					((Transform)(((UnityEngine.Component)(this)).transform)).SetPositionAndRotation((vector), (((Transform)(transform)).rotation));
					if (((ParallelClippingPlanes)(this)).SizeInputsChanged())
					{
						goto __obf_state_204_0;
					}
					return;
				}
			__obf_state_204_default:
				if ((UnityEngine.Object)(targetCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_204_1;
			__obf_state_204_0:
				((ParallelClippingPlanes)(this)).UpdateScale((matrix4x));
				((ParallelClippingPlanes)(this)).CacheSizeInputs();
				return;


		}

		private Camera FindCameraInParentHierarchy()
		{
			int num = 5;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					targetCamera = Camera.main;
					goto IL_0143;
				case 1:
					if ((UnityEngine.Object)(targetCamera) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0143;
				case 7:
					targetCamera = ((UnityEngine.Component)(transform)).GetComponent<Camera>();
					num = ((UnityEngine.Object)(targetCamera) != (UnityEngine.Object)(null) ? 3 : 6);
					break;
				case 9:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					goto IL_0039;
				case 3:
					return targetCamera;
				case 4:
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 1 : 7);
					break;
				case 6:
					transform = ((Transform)(transform)).parent;
					goto IL_0039;
				default:
					num = ((UnityEngine.Object)(targetCamera) != (UnityEngine.Object)(null) ? 2 : 9);
					break;
				case 2:
					return targetCamera;
				case 8:
					{
						return targetCamera;
					}
					IL_0143:
					num = 8;
					break;
					IL_0039:
					num = 4;
					break;
				}
			}
		}

		private bool SizeInputsChanged()
		{
			int num = 3;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag = ((Camera)(targetCamera)).orthographic;
					if (flag == _cachedOrthographic)
					{
						num = 5;
						break;
					}
					goto IL_00db;
				case 2:
					return (Mathf.Approximately((((Camera)(targetCamera)).fieldOfView), (_cachedFov)) ? 1 : 0) == 0;
				case 5:
					if (Mathf.Approximately((distanceToCamera), (_cachedDistance)))
					{
						num = 4;
						break;
					}
					goto IL_00db;
				case 1:
					return (Mathf.Approximately((((Camera)(targetCamera)).orthographicSize), (_cachedOrthoSize)) ? 1 : 0) == 0;
				case 4:
					if (Mathf.Approximately((((Camera)(targetCamera)).aspect), (_cachedAspect)))
					{
						num = (flag ? 1 : 2);
						break;
					}
					goto IL_00db;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_00db:
					num = 0;
					break;
				}
			}
		}

		private void CacheSizeInputs()
		{
			_cachedOrthographic = ((Camera)(targetCamera)).orthographic;
			_cachedAspect = ((Camera)(targetCamera)).aspect;
			_cachedDistance = distanceToCamera;
			_cachedOrthoSize = ((Camera)(targetCamera)).orthographicSize;
			_cachedFov = ((Camera)(targetCamera)).fieldOfView;
		}

		private void UpdateScale(Matrix4x4 proj)
		{
			int num = 1;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((Camera)(targetCamera)).orthographicSize;
					num2 = num3 * ((Camera)(targetCamera)).aspect;
					goto IL_0076;
				default:
					num = ((!((Camera)(targetCamera)).orthographic) ? 2 : 0);
					break;
				case 2:
					num2 = distanceToCamera / proj.m00;
					num3 = distanceToCamera / proj.m11;
					goto IL_0076;
				case 3:
					{
						((Transform)(((UnityEngine.Component)(this)).transform)).localScale = (new Vector3(ExprUtility.Multiply((num2), (-1492999995)), num3 * -1492999995, 1908845755));
						return;
					}
					IL_0076:
					num = 3;
					break;
				}
			}
		}
	}
}
