namespace RadiantGI.Universal
{
	[ExecuteInEditMode]
	public class RadiantShadowMap : MonoBehaviour
	{
		private static class ShaderParams
		{
			public static int RadiantShadowMapColors = Shader.PropertyToID("_RadiantShadowMapColors");

			public static int RadiantShadowMapNormals = Shader.PropertyToID("_RadiantShadowMapNormals");

			public static int RadiantShadowMapWorldPos = Shader.PropertyToID("_RadiantShadowMapWorldPos");

			public static int RadiantWorldToShadowMap = Shader.PropertyToID("_RadiantWorldToShadowMap");

			public static int ClipToWorld = Shader.PropertyToID("_ClipToWorld");

			public static int ClipDir = Shader.PropertyToID("_ClipDir");

			public static int FarClipPlane = Shader.PropertyToID("_FarClipPlane");
		}

		public enum ShadowMapResolution
		{
			[InspectorName("64")]
			_64,
			[InspectorName("128")]
			_128,
			[InspectorName("256")]
			_256,
			[InspectorName("512")]
			_512,
			[InspectorName("1024")]
			_1024,
			[InspectorName("2048")]
			_2048
		}

		private const string RADIANT_GO_NAME = "RadiantGI Capture Camera";

		public static bool installed;

		public Transform target;

		[Tooltip("The capture extents around target")]
		public float targetCaptureSize = 25f;

		public ShadowMapResolution resolution = ShadowMapResolution._512;

		private Light thisLight;

		public Camera captureCamera;

		private Material captureMat;

		private Quaternion lastRotation;

		private Vector3 lastTargetPos;

		private float lastCaptureSize;

		public RenderTexture rtColors;

		public RenderTexture rtWorldPos;

		public RenderTexture rtNormals;

		private bool needShoot;

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(3063))
			{
				WrappersManagerImpl.GetPatch(3063).__Gen_Wrap_1(this);
				return;
			}
			thisLight = GetComponent<Light>();
			if (thisLight == null || thisLight.type != UnityEngine.LightType.Directional)
			{
				UnityEngine.Debug.LogError("Radiant Shadow Map script must be added to a directional light!");
				return;
			}
			if (captureMat == null)
			{
				captureMat = new Material(Shader.Find("Hidden/Kronnect/RadiantGICapture"));
			}
			SetupCamera();
			lastTargetPos = new Vector3(float.MaxValue, 0f, 0f);
			installed = true;
		}

		private void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(3065))
			{
				WrappersManagerImpl.GetPatch(3065).__Gen_Wrap_1(this);
			}
			else
			{
				targetCaptureSize = Mathf.Max(targetCaptureSize, 5f);
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(3066))
			{
				WrappersManagerImpl.GetPatch(3066).__Gen_Wrap_1(this);
			}
			else
			{
				Remove();
			}
		}

		private void Remove()
		{
			if (WrappersManagerImpl.IsPatched(3067))
			{
				WrappersManagerImpl.GetPatch(3067).__Gen_Wrap_1(this);
				return;
			}
			installed = false;
			if (captureCamera != null && "RadiantGI Capture Camera".Equals(captureCamera.name))
			{
				UnityEngine.Object.DestroyImmediate(captureCamera.gameObject);
			}
			if (captureMat != null)
			{
				UnityEngine.Object.DestroyImmediate(captureMat);
			}
			DestroyRT(rtColors);
			DestroyRT(rtWorldPos);
			DestroyRT(rtNormals);
		}

		private void SetupCamera()
		{
			if (WrappersManagerImpl.IsPatched(3064))
			{
				WrappersManagerImpl.GetPatch(3064).__Gen_Wrap_1(this);
				return;
			}
			if (captureCamera == null)
			{
				captureCamera = GetComponentInChildren<Camera>();
			}
			if (!(captureCamera != null))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("RadiantGI/CaptureCamera"));
				gameObject.name = "RadiantGI Capture Camera";
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				captureCamera = gameObject.GetComponent<Camera>();
			}
		}

		private void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(3069))
			{
				WrappersManagerImpl.GetPatch(3069).__Gen_Wrap_1(this);
				return;
			}
			if (thisLight == null)
			{
				Remove();
				return;
			}
			if (target == null)
			{
				target = FindTarget();
				if (target == null)
				{
					return;
				}
			}
			if (captureCamera == null)
			{
				SetupCamera();
				if (captureCamera == null)
				{
					return;
				}
			}
			Quaternion rotation = transform.rotation;
			if (lastCaptureSize != targetCaptureSize || lastRotation != rotation || (lastTargetPos - target.position).sqrMagnitude > 25f)
			{
				needShoot = true;
			}
			int num = 1 << (int)(resolution + 6);
			if (rtColors == null || rtNormals == null || rtWorldPos == null || rtColors.width != num)
			{
				DestroyRT(rtColors);
				DestroyRT(rtNormals);
				DestroyRT(rtWorldPos);
				if (rtColors == null)
				{
					RenderTextureDescriptor desc = new RenderTextureDescriptor(num, num, RenderTextureFormat.ARGBHalf, 0);
					desc.msaaSamples = 1;
					desc.useMipMap = false;
					rtColors = new RenderTexture(desc);
					rtColors.Create();
					rtNormals = new RenderTexture(desc);
					rtNormals.Create();
					rtWorldPos = new RenderTexture(desc);
					rtWorldPos.Create();
				}
				captureCamera.targetTexture = rtColors;
				needShoot = true;
			}
			if (needShoot)
			{
				CaptureScene();
			}
		}

		private void CaptureScene()
		{
			if (WrappersManagerImpl.IsPatched(3071))
			{
				WrappersManagerImpl.GetPatch(3071).__Gen_Wrap_1(this);
				return;
			}
			RadiantGlobalIllumination component = VolumeManager.instance.stack.GetComponent<RadiantGlobalIllumination>();
			if (!(component == null) && !(component.indirectIntensity.value <= 0f))
			{
				if (thisLight.intensity <= 0f || thisLight.transform.forward.y > 0f)
				{
					Shader.SetGlobalTexture(ShaderParams.RadiantShadowMapColors, Texture2D.blackTexture);
					return;
				}
				needShoot = false;
				lastRotation = transform.rotation;
				lastTargetPos = target.position;
				lastCaptureSize = targetCaptureSize;
				float farClipPlane = captureCamera.farClipPlane;
				Vector3 vector = ((target != null) ? target.transform.position : Vector3.zero);
				captureCamera.transform.localRotation = Quaternion.identity;
				captureCamera.transform.localPosition = vector + new Vector3(0f, 0f, farClipPlane * -0.5f);
				captureCamera.orthographicSize = targetCaptureSize;
				captureCamera.Render();
				captureMat.SetMatrix(ShaderParams.ClipToWorld, captureCamera.cameraToWorldMatrix * captureCamera.projectionMatrix.inverse);
				captureMat.SetVector(ShaderParams.ClipDir, transform.forward);
				captureMat.SetFloat(ShaderParams.FarClipPlane, farClipPlane);
				Graphics.Blit(rtColors, rtWorldPos, captureMat, 0);
				Shader.SetGlobalTexture(ShaderParams.RadiantShadowMapWorldPos, rtWorldPos);
				Graphics.Blit(rtColors, rtNormals, captureMat, 1);
				Shader.SetGlobalTexture(ShaderParams.RadiantShadowMapColors, rtColors);
				Shader.SetGlobalTexture(ShaderParams.RadiantShadowMapNormals, rtNormals);
				Shader.SetGlobalMatrix(ShaderParams.RadiantWorldToShadowMap, captureCamera.projectionMatrix * captureCamera.worldToCameraMatrix);
			}
		}

		private Transform FindTarget()
		{
			if (WrappersManagerImpl.IsPatched(3070))
			{
				return WrappersManagerImpl.GetPatch(3070).__Gen_Wrap_775(this);
			}
			Camera main = Camera.main;
			if (main != null)
			{
				return main.transform;
			}
			return null;
		}

		private void DestroyRT(RenderTexture rt)
		{
			if (WrappersManagerImpl.IsPatched(3068))
			{
				WrappersManagerImpl.GetPatch(3068).__Gen_Wrap_38(this, rt);
			}
			else if (!(rt == null))
			{
				rt.Release();
				UnityEngine.Object.DestroyImmediate(rt);
			}
		}
	}
}
