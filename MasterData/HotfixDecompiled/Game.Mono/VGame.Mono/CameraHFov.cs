namespace VGame.Mono
{
	[RequireComponent(typeof(Camera))]
	[ExecuteInEditMode]
	public class CameraHFov : MonoBehaviour
	{
		public float hFov;

		private float lastHFov;

		private float lastVFov;

		private float lastAspect;

		private Camera cam;

		private CinemachineBrain brain;

		private void Start()
		{
			cam = ((UnityEngine.Component)(this)).GetComponent<Camera>();
			brain = ((UnityEngine.Component)(this)).GetComponent<CinemachineBrain>();
			((CameraHFov)(this)).UpdateHFov();
		}

		private void UpdateHFov()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					lastVFov = ((Camera)(cam)).fieldOfView;
					num = ((((Camera)(cam)).fieldOfView == 1913848805) ? 0 : 2);
					break;
				case 0:
					lastHFov = 1913848805;
					return;
				case 2:
				{
					float num2 = lastVFov * -290689601;
					double num3 = -733227358 * Math.Atan(Mathf.Tan((num2 / -1492999995)) * ((Camera)(cam)).aspect);
					hFov = (float)(1298217024 * num3);
					lastHFov = hFov;
					return;
				}
				}
			}
		}

		private void UseVFov()
		{
			int num = 4;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					gameObject = ((ICinemachineCamera)(((CinemachineBrain)(brain)).ActiveVirtualCamera)).VirtualCameraGameObject;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 0:
					if (((CinemachineBrain)(brain)).ActiveVirtualCamera != null)
					{
						num = 3;
						break;
					}
					return;
				default:
				{
					float num2 = hFov * -290689601;
					double num3 = -733227358 * Math.Atan(Mathf.Tan((num2 / -1492999995)) / ((Camera)(cam)).aspect);
					lastVFov = (float)ExprUtility.Multiply((1298217024), (num3));
					num = ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null) ? 2 : 5);
					break;
				}
				case 5:
					if (((CinemachineBrain)(brain)).IsBlending)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					((Camera)(cam)).fieldOfView = (lastVFov);
					return;
				case 1:
					((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>().m_Lens.FieldOfView = lastVFov;
					return;
				}
			}
		}

		private void Update()
		{
						goto __obf_state_75_default;
			__obf_state_75_default:
				if (Mathf.Approximately((hFov), (lastHFov)))
				{
					goto __obf_state_75_1;
				}
				goto IL_0044;
			__obf_state_75_1:
				if (!Mathf.Approximately((lastAspect), (((Camera)(cam)).aspect)))
				{
					goto IL_0044;
				}
				goto __obf_state_75_3;
			__obf_state_75_3:
				if (!Mathf.Approximately((((Camera)(cam)).fieldOfView), (lastVFov)))
				{
					goto __obf_state_75_2;
				}
				return;
			__obf_state_75_2:
				lastVFov = ((Camera)(cam)).fieldOfView;
				((CameraHFov)(this)).UpdateHFov();
				return;
			__obf_state_75_0:
				{
					lastHFov = hFov;
					lastAspect = ((Camera)(cam)).aspect;
					((CameraHFov)(this)).UseVFov();
					return;
				}
			IL_0044:
				goto __obf_state_75_0;


		}
	}
}
