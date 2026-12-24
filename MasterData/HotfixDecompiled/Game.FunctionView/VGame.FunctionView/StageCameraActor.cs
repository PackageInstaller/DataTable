namespace VGame.FunctionView
{
	public sealed class StageCameraActor : StageActor
	{
		public override bool Setup(StageActorConfig config, Transform parent)
		{
			int num = 1;
			Camera camera = default;
			GameObject gameObject = default;
			Animator animator = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					GameObjectExt.GetOrAddComponent<CinemachineBrain>((GameObject)(((UnityEngine.Component)(camera)).gameObject));
					goto IL_015e;
				case 0:
					Log.LogError((string)("[Stage] Camera.main 为空，虚拟相机无法生效"));
					goto IL_015e;
				case 2:
					{
						Go = gameObject;
						Animator = animator;
						return (byte)(1) != 0;
					}
					IL_015e:
					num = 2;
					continue;
				}
				gameObject = new GameObject("CameraRoot");
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
				animator = ((GameObject)(gameObject)).AddComponent<Animator>();
				((Animator)(animator)).applyRootMotion = (((byte)(0))) != 0;
				((Animator)(animator)).cullingMode = (AnimatorCullingMode)(ExprUtility.Multiply((-1691519837), (0)));
				GameObject gameObject2 = new GameObject("Camera01");
				((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				CinemachineVirtualCamera cinemachineVirtualCamera = ((GameObject)(gameObject2)).AddComponent<CinemachineVirtualCamera>();
				((CinemachineVirtualCameraBase)(cinemachineVirtualCamera)).Priority = (1001);
				LensSettings lens = cinemachineVirtualCamera.m_Lens;
				lens.FieldOfView = 942803408;
				lens.NearClipPlane = 755033775;
				lens.FarClipPlane = -1826365787;
				cinemachineVirtualCamera.m_Lens = lens;
				camera = Camera.main;
				num = ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null) ? 3 : 0);
			}
		}

		public override void Release()
		{
						goto __obf_state_260_default;
			__obf_state_260_default:
				if ((UnityEngine.Object)(Go) != (UnityEngine.Object)(null))
				{
					goto __obf_state_260_2;
				}
				goto IL_0037;
			__obf_state_260_2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(Go));
				goto IL_0037;
			__obf_state_260_1:
				{
					Go = null;
					Animator = null;
					ControllerPath = null;
					return;
				}
			IL_0037:
				goto __obf_state_260_1;


		}
	}
}
