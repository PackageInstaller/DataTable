namespace Slate
{
	[AddComponentMenu("SLATE/Shot Camera")]
	[RequireComponent(typeof(Camera))]
	public class ShotCamera : MonoBehaviour, IDirectableCamera
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass49_0
		{
			public string rootName;

			internal bool <Create>b__0(GameObject x)
			{
				return ((UnityEngine.Object)(x)).name == rootName;
			}
		}

		public const string DEFAULT_NAME = "Shot Camera";

		[SerializeField]
		private DynamicCameraController _dynamicController = new DynamicCameraController();

		[SerializeField]
		[FormerlySerializedAs("_focalPoint")]
		private float _focalDistance;

		[SerializeField]
		[FormerlySerializedAs("_focalRange")]
		private float _focalLength;

		[SerializeField]
		private float _focalAperture;

		private Camera _cam;

		public Camera cam
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _cam = ((UnityEngine.Component)(this)).GetComponent<Camera>();
					case 0:
						return _cam;
					}
					num = ((!(UnityEngine.Object)(_cam) != (UnityEngine.Object)(null)) ? 2 : 0);
				}
			}
		}

		public Vector3 position
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(this)).transform)).position;
			}
			set
			{
				((Transform)(((UnityEngine.Component)(this)).transform)).position = (value);
			}
		}

		public Quaternion rotation
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(this)).transform)).rotation;
			}
			set
			{
				((Transform)(((UnityEngine.Component)(this)).transform)).rotation = (value);
			}
		}

		public Vector3 localPosition
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(this)).transform)).localPosition;
			}
			set
			{
				((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = (value);
			}
		}

		public Vector3 localEulerAngles
		{
			get
			{
				return Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(((UnityEngine.Component)(this)).transform));
			}
			set
			{
				Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(((UnityEngine.Component)(this)).transform), (value));
			}
		}

		public float fieldOfView
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Camera)(((ShotCamera)(this)).cam)).fieldOfView;
					case 2:
						return ((Camera)(((ShotCamera)(this)).cam)).orthographicSize;
					}
					num = (((Camera)(((ShotCamera)(this)).cam)).orthographic ? 2 : 0);
				}
			}
			set
			{
				((Camera)(((ShotCamera)(this)).cam)).fieldOfView = (value);
				((Camera)(((ShotCamera)(this)).cam)).orthographicSize = (value);
			}
		}

		public float focalDistance
		{
			get
			{
				return _focalDistance;
			}
			set
			{
				_focalDistance = value;
			}
		}

		public float focalLength
		{
			get
			{
				return _focalLength;
			}
			set
			{
				_focalLength = value;
			}
		}

		public float focalAperture
		{
			get
			{
				return _focalAperture;
			}
			set
			{
				_focalAperture = value;
			}
		}

		public DynamicCameraController dynamicController => _dynamicController;

		public bool dynamicControlledPosition
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((DynamicCameraController)(((ShotCamera)(this)).dynamicController)).controlsPosition;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((((ShotCamera)(this)).dynamicController != null) ? 0 : 2);
				}
			}
		}

		public bool dynamicControlledRotation
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((DynamicCameraController)(((ShotCamera)(this)).dynamicController)).controlsRotation;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((((ShotCamera)(this)).dynamicController != null) ? 1 : 2);
				}
			}
		}

		public bool dynamicControlledFieldOfView
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((DynamicCameraController)(((ShotCamera)(this)).dynamicController)).controlsFieldOfView;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((((ShotCamera)(this)).dynamicController != null) ? 1 : 2);
				}
			}
		}

		private void Awake()
		{
			((Behaviour)(((ShotCamera)(this)).cam)).enabled = (((byte)(0))) != 0;
			((ShotCamera)(this)).ReleaseTargetTexture((((byte)(0))) != 0);
		}

		private void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ShotCamera)(this)).ReleaseTargetTexture((((byte)(1))) != 0);
					return;
				}
				if ((UnityEngine.Object)(_cam) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ReleaseTargetTexture(bool allowDestroyingAssets)
		{
			RenderTexture renderTexture = default;
						goto __obf_state_281_default;
			__obf_state_281_2:
				((RenderTexture)(renderTexture)).Release();
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(renderTexture), ((allowDestroyingAssets ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_281_0:
				((Camera)(((ShotCamera)(this)).cam)).targetTexture = (RenderTexture)(null);
				if ((UnityEngine.Object)(RenderTexture.active) == (UnityEngine.Object)(renderTexture))
				{
					goto __obf_state_281_3;
				}
				goto IL_0081;
			__obf_state_281_default:
				renderTexture = ((Camera)(((ShotCamera)(this)).cam)).targetTexture;
				if ((UnityEngine.Object)(renderTexture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_281_0;
				}
				return;
			__obf_state_281_3:
				{
					RenderTexture.active = (RenderTexture)(null);
					goto IL_0081;
				}
			IL_0081:
				goto __obf_state_281_2;


		}

		public void UpdateDynamicControllerHard(IDirectable directable)
		{
			((DynamicCameraController)(((ShotCamera)(this)).dynamicController)).UpdateControllerHard((IDirectableCamera)(this), (Slate.IDirectable)(directable));
		}

		public void UpdateDynamicControllerSoft(IDirectable directable)
		{
			((DynamicCameraController)(((ShotCamera)(this)).dynamicController)).UpdateControllerSoft((IDirectableCamera)(this), (Slate.IDirectable)(directable));
		}

		public void SetDynamicControllerTargets(Transform target)
		{
			((ShotCamera)(this)).SetDynamicControllerTargets((Transform)(target), (Transform)(target));
		}

		public void SetDynamicControllerTargets(Transform transposerTarget, Transform composerTarget)
		{
			((DynamicCameraController)(((ShotCamera)(this)).dynamicController)).transposer.target = transposerTarget;
			((DynamicCameraController)(((ShotCamera)(this)).dynamicController)).composer.target = composerTarget;
		}

		public RenderTexture GetRenderTexture(int width, int height)
		{
			return ((ShotCamera)(this)).GetRenderTexture((width), (height), (UnityEngine.CameraType)((int)((Camera)(((ShotCamera)(this)).cam)).cameraType));
		}

		public RenderTexture GetRenderTexture(int width, int height, UnityEngine.CameraType cameraType)
		{
			RenderTexture renderTexture = default;
						goto __obf_state_282_default;
			__obf_state_282_4:
				renderTexture = new RenderTexture(width, height, 16);
				((UnityEngine.Object)(renderTexture)).hideFlags = (HideFlags)(20);
				goto IL_00a3;
			__obf_state_282_default:
				((Camera)(((ShotCamera)(this)).cam)).cameraType = (UnityEngine.CameraType)((int)cameraType);
				renderTexture = ((Camera)(((ShotCamera)(this)).cam)).targetTexture;
				if ((UnityEngine.Object)(renderTexture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_282_1;
				}
				goto IL_00cf;
			__obf_state_282_3:
				if (((UnityEngine.Texture)(renderTexture)).height != height)
				{
					goto IL_00ae;
				}
				goto IL_00cf;
			__obf_state_282_1:
				if (((UnityEngine.Texture)(renderTexture)).width == width)
				{
					goto __obf_state_282_3;
				}
				goto IL_00ae;
			__obf_state_282_2:
				((ShotCamera)(this)).ReleaseTargetTexture((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				renderTexture = null;
				goto IL_00cf;
			__obf_state_282_0:
				if ((UnityEngine.Object)(renderTexture) == (UnityEngine.Object)(null))
				{
					goto __obf_state_282_4;
				}
				goto IL_00a3;
			__obf_state_282_6:
				{
					((Camera)(((ShotCamera)(this)).cam)).targetTexture = (RenderTexture)(renderTexture);
					((Camera)(((ShotCamera)(this)).cam)).Render();
					return renderTexture;
				}
			IL_00cf:
				goto __obf_state_282_0;
			IL_00ae:
				goto __obf_state_282_2;
			IL_00a3:
				goto __obf_state_282_6;


		}

		public unsafe static ShotCamera Create(Transform targetParent = null)
		{
			int num = 6;
			GameObject gameObject = default;
			<>c__DisplayClass49_0 obj = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					UnityEngine.SceneManagement.Scene scene = SceneManager.GetActiveScene();
					gameObject = ((IEnumerable<GameObject>)(((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->GetRootGameObjects())).FirstOrDefault((Func<GameObject, bool>)(new Func<GameObject, bool>(obj.<Create>b__0)));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0041;
				}
				case 2:
					gameObject = new GameObject(obj.rootName);
					goto IL_0041;
				case 3:
					transform = ((Transform)(targetParent)).Find((string)(obj.rootName));
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 2 : 4);
					break;
				default:
					obj = new <>c__DisplayClass49_0();
					obj.rootName = "[ CAMERA SHOTS ]";
					gameObject = null;
					num = ((UnityEngine.Object)(targetParent) == (UnityEngine.Object)(null) ? 5 : 3);
					break;
				case 0:
					gameObject = new GameObject(obj.rootName);
					goto IL_0041;
				case 4:
					gameObject = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0041;
				case 1:
					{
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(targetParent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						ShotCamera shotCamera = ((GameObject)(new GameObject("Shot Camera"))).AddComponent<ShotCamera>();
						((Transform)(((UnityEngine.Component)(shotCamera)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((Camera)(((ShotCamera)(shotCamera)).cam)).nearClipPlane = (755033775);
						((Camera)(((ShotCamera)(shotCamera)).cam)).farClipPlane = (474423589);
						return shotCamera;
					}
					IL_0041:
					num = 1;
					break;
				}
			}
		}

		public static ShotCamera Find(string shotName)
		{
			return ((IEnumerable<ShotCamera>)(UnityEngine.Object.FindObjectsOfType<ShotCamera>())).FirstOrDefault((Func<ShotCamera, bool>)((Func<ShotCamera, bool>)((ShotCamera s) => ((UnityEngine.Object)(s)).name == shotName)));
		}

		GameObject IDirectableCamera.get_gameObject()
		{
			return ((UnityEngine.Component)(this)).gameObject;
		}
	}
}
