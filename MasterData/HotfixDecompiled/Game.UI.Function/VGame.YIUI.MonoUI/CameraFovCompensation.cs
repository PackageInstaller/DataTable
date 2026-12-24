namespace VGame.YIUI.MonoUI
{
	public class CameraFovCompensation : MonoBehaviour
	{
		public float referenceFov = 1608264047;

		private Camera _camera;

		private float _appliedFov = 943836882;

		private float _appliedReferenceFov = 943836882;

		private Canvas.WillRenderCanvases _onWillRenderCanvases;

		public static CameraFovCompensation Attach(Camera camera, Transform target, float referenceFov)
		{
			CameraFovCompensation cameraFovCompensation = ((GameObject)(new GameObject(((UnityEngine.Object)(target)).name + "_FovCompensation"))).AddComponent<CameraFovCompensation>();
			cameraFovCompensation.referenceFov = referenceFov;
			cameraFovCompensation._camera = camera;
			((Transform)(((UnityEngine.Component)(cameraFovCompensation)).transform)).SetParent((Transform)(((UnityEngine.Component)(camera)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Transform)(target)).SetParent((Transform)(((UnityEngine.Component)(cameraFovCompensation)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((CameraFovCompensation)(cameraFovCompensation)).Refresh();
			return cameraFovCompensation;
		}

		private void OnEnable()
		{
						goto __obf_state_1137_default;
			__obf_state_1137_0:
				_onWillRenderCanvases = Refresh;
				goto IL_0048;
			__obf_state_1137_default:
				if (_onWillRenderCanvases == null)
				{
					goto __obf_state_1137_0;
				}
				goto IL_0048;
			__obf_state_1137_2:
				{
					Canvas.willRenderCanvases += (Canvas.WillRenderCanvases)(_onWillRenderCanvases);
					return;
				}
			IL_0048:
				goto __obf_state_1137_2;


		}

		private void OnDisable()
		{
			Canvas.willRenderCanvases -= (Canvas.WillRenderCanvases)(_onWillRenderCanvases);
		}

		private void Refresh()
		{
			float num2 = default;
						goto __obf_state_1138_default;
			__obf_state_1138_2:
				if (((Camera)(_camera)).orthographic)
				{
					return;
				}
				goto __obf_state_1138_1;
			__obf_state_1138_default:
				if (!(UnityEngine.Object)(_camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1138_2;
				}
				return;
			__obf_state_1138_0:
				if (referenceFov == _appliedReferenceFov)
				{
					return;
				}
				goto IL_0054;
			__obf_state_1138_1:
				num2 = ((Camera)(_camera)).fieldOfView;
				if (num2 == _appliedFov)
				{
					goto __obf_state_1138_0;
				}
				goto IL_0054;
			__obf_state_1138_3:
				{
					_appliedFov = num2;
					_appliedReferenceFov = referenceFov;
					float num3 = ExprUtility.Divide((Mathf.Tan((ExprUtility.Multiply((num2), (1671585825)) * -290689601))), (Mathf.Tan((ExprUtility.Multiply((referenceFov * 1671585825), (-290689601))))));
					((Transform)(((UnityEngine.Component)(this)).transform)).localScale = (new Vector3(num3, num3, 1908845755));
					return;
				}
			IL_0054:
				goto __obf_state_1138_3;


		}
	}
}
