using UnityEngine;
using UnityEngine.Rendering;

public class MirrorCamera : MonoBehaviour
{
	public int textureSize = 512;

	public float clipPlaneOffset = 0.07f;

	public float farClipPlane = 1000f;

	public LayerMask reflectLayers = -1;

	public bool normalForward = true;

	public float aspectRatio;

	public GameObject[] mirrorObjects;

	public Shader replaced;

	public Camera mainCamera;

	private Renderer[] mirrorRenderers;

	private Material[] mirrorMaterials;

	private Camera _camera;

	private CommandBuffer _cb;

	private Plane[] _mirrorCamfrustum;

	private RenderTexture _reflectionTexture;

	private Matrix4x4 _reflectionMatrix;

	private int _oldReflectionTextureSize;

	private int _renderFrame;

	private Camera MainCamera => mainCamera ?? Camera.current ?? Camera.main;

	public void DrawRendererToCB(Renderer r)
	{
		Bounds bounds = r.bounds;
		if (GeometryUtility.TestPlanesAABB(_mirrorCamfrustum, bounds))
		{
			_cb.DrawRenderer(r, r.sharedMaterial);
		}
	}

	public void RenderMirror()
	{
		if (enabled && _renderFrame != Time.frameCount)
		{
			Camera camera = MainCamera;
			if (!(camera == null))
			{
				_renderFrame = Time.frameCount;
				CreateRenderTexture();
				UpdateCameraProperties(camera);
				Vector3 pos = transform.position;
				Vector3 normal = (normalForward ? transform.forward : transform.up);
				float w = 0f - Vector3.Dot(normal, pos) - clipPlaneOffset;
				Vector4 plane = new Vector4(normal.x, normal.y, normal.z, w);
				CalculateReflectionMatrix(ref plane);
				Vector3 position = _camera.transform.position;
				float num = _camera.farClipPlane;
				Vector3 position2 = _reflectionMatrix.MultiplyPoint(position);
				Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix * _reflectionMatrix;
				_camera.worldToCameraMatrix = worldToCameraMatrix;
				Vector4 clipPlane = CameraSpacePlane(ref worldToCameraMatrix, ref pos, ref normal, 1f);
				_camera.projectionMatrix = camera.CalculateObliqueMatrix(clipPlane);
				GL.invertCulling = true;
				_camera.transform.position = position2;
				_camera.farClipPlane = farClipPlane;
				_camera.cullingMask = -17 & reflectLayers.value;
				_cb.Clear();
				_mirrorCamfrustum = GeometryUtility.CalculateFrustumPlanes(_camera);
				SendMessage("OnBeforeRender", this, SendMessageOptions.DontRequireReceiver);
				_camera.Render();
				SendMessage("OnAfterRender", SendMessageOptions.DontRequireReceiver);
				_camera.transform.position = position;
				_camera.farClipPlane = num;
				GL.invertCulling = false;
			}
		}
	}

	private void Awake()
	{
		if (mainCamera == null)
		{
			mainCamera = null;
		}
		_camera = GetComponent<Camera>();
		if (replaced != null)
		{
			_camera.SetReplacementShader(replaced, "");
		}
		_cb = new CommandBuffer();
		_camera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, _cb);
		if (mirrorObjects.Length == 0)
		{
			return;
		}
		mirrorRenderers = new Renderer[mirrorObjects.Length];
		mirrorMaterials = new Material[mirrorObjects.Length];
		for (int i = 0; i < mirrorObjects.Length; i++)
		{
			if (mirrorObjects[i] != null)
			{
				mirrorRenderers[i] = mirrorObjects[i].GetComponent<Renderer>();
				if (Application.isPlaying)
				{
					mirrorRenderers[i].sharedMaterial = mirrorRenderers[i].material;
				}
				mirrorMaterials[i] = mirrorRenderers[i].sharedMaterial;
				MirrorReflection mirrorReflection = mirrorObjects[i].GetComponent<MirrorReflection>();
				if (mirrorReflection == null)
				{
					mirrorReflection = mirrorObjects[i].gameObject.AddComponent<MirrorReflection>();
				}
				mirrorReflection.mirrorCamera = this;
			}
			else
			{
				Debug.LogError("Mirror Camera Object Missing");
			}
		}
	}

	private void OnEnable()
	{
		if (mirrorMaterials != null)
		{
			for (int i = 0; i < mirrorMaterials.Length; i++)
			{
				mirrorMaterials[i].SetTexture("_MainTex", _reflectionTexture);
			}
		}
	}

	private void OnDisable()
	{
		if (mirrorMaterials != null)
		{
			for (int i = 0; i < mirrorMaterials.Length; i++)
			{
				mirrorMaterials[i].SetTexture("_MainTex", null);
			}
		}
	}

	private void OnDestroy()
	{
		if ((bool)_reflectionTexture)
		{
			_camera.targetTexture = null;
			Object.DestroyImmediate(_reflectionTexture);
		}
	}

	private void CreateRenderTexture()
	{
		if (_reflectionTexture == null || _oldReflectionTextureSize != textureSize)
		{
			if ((bool)_reflectionTexture)
			{
				Object.DestroyImmediate(_reflectionTexture);
			}
			_reflectionTexture = new RenderTexture(textureSize, textureSize, 16)
			{
				filterMode = FilterMode.Bilinear,
				antiAliasing = 1,
				name = "MirrorTexture_" + GetInstanceID(),
				hideFlags = HideFlags.HideAndDontSave,
				autoGenerateMips = false,
				wrapMode = TextureWrapMode.Clamp
			};
			if (mirrorMaterials != null)
			{
				for (int i = 0; i < mirrorMaterials.Length; i++)
				{
					mirrorMaterials[i].SetTexture("_MainTex", _reflectionTexture);
				}
			}
			_oldReflectionTextureSize = textureSize;
		}
		if (_camera.targetTexture != _reflectionTexture)
		{
			_camera.targetTexture = _reflectionTexture;
		}
	}

	private void UpdateCameraProperties(Camera cam)
	{
		_camera.clearFlags = cam.clearFlags;
		_camera.backgroundColor = cam.backgroundColor;
		if (cam.clearFlags == CameraClearFlags.Skybox)
		{
			Skybox component = cam.GetComponent<Skybox>();
			Skybox skybox = _camera.GetComponent<Skybox>();
			if (skybox == null)
			{
				skybox = _camera.gameObject.AddComponent<Skybox>();
			}
			if (component == null || component.material == null)
			{
				skybox.enabled = false;
			}
			else
			{
				skybox.enabled = true;
				skybox.material = component.material;
			}
		}
		_camera.orthographic = cam.orthographic;
		_camera.orthographicSize = cam.orthographicSize;
		_camera.aspect = ((aspectRatio > 0f) ? aspectRatio : cam.aspect);
		_camera.renderingPath = cam.renderingPath;
	}

	private Vector4 CameraSpacePlane(ref Matrix4x4 worldToCameraMatrix, ref Vector3 pos, ref Vector3 normal, float sideSign)
	{
		Vector3 point = pos + normal * clipPlaneOffset;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(point);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private void CalculateReflectionMatrix(ref Vector4 plane)
	{
		_reflectionMatrix.m00 = 1f - 2f * plane.get_Item(0) * plane.get_Item(0);
		_reflectionMatrix.m01 = -2f * plane.get_Item(0) * plane.get_Item(1);
		_reflectionMatrix.m02 = -2f * plane.get_Item(0) * plane.get_Item(2);
		_reflectionMatrix.m03 = -2f * plane.get_Item(3) * plane.get_Item(0);
		_reflectionMatrix.m10 = -2f * plane.get_Item(1) * plane.get_Item(0);
		_reflectionMatrix.m11 = 1f - 2f * plane.get_Item(1) * plane.get_Item(1);
		_reflectionMatrix.m12 = -2f * plane.get_Item(1) * plane.get_Item(2);
		_reflectionMatrix.m13 = -2f * plane.get_Item(3) * plane.get_Item(1);
		_reflectionMatrix.m20 = -2f * plane.get_Item(2) * plane.get_Item(0);
		_reflectionMatrix.m21 = -2f * plane.get_Item(2) * plane.get_Item(1);
		_reflectionMatrix.m22 = 1f - 2f * plane.get_Item(2) * plane.get_Item(2);
		_reflectionMatrix.m23 = -2f * plane.get_Item(3) * plane.get_Item(2);
		_reflectionMatrix.m30 = 0f;
		_reflectionMatrix.m31 = 0f;
		_reflectionMatrix.m32 = 0f;
		_reflectionMatrix.m33 = 1f;
	}
}
