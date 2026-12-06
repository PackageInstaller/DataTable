using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Projector))]
public class ShadowCamera : MonoBehaviour
{
	public const float DEPTH = -100f;

	public RenderTexture shadowTexture;

	public Shader castShader;

	private Projector _projector;

	private Camera _camera;

	private CommandBuffer _cb;

	private Plane[] _frustum;

	private float _height;

	private Material _castMat;

	public void FollowPosition(Vector3 pos)
	{
		transform.position = pos - transform.forward * 10f;
		_height = pos.y - 0.5f;
	}

	public void DrawRendererToCB(Renderer r)
	{
		if (GeometryUtility.TestPlanesAABB(_frustum, r.bounds) && r.transform.position.y >= _height)
		{
			float a = r.material.color.a;
			Material material = _castMat;
			if (a < 1f)
			{
				material = new Material(castShader);
				material.SetFloat("_Intensive", a);
			}
			SkinnedMeshRenderer skinnedMeshRenderer = r as SkinnedMeshRenderer;
			if (skinnedMeshRenderer != null)
			{
				skinnedMeshRenderer.updateWhenOffscreen = true;
			}
			_cb.DrawRenderer(r, material);
		}
		else
		{
			SkinnedMeshRenderer skinnedMeshRenderer2 = r as SkinnedMeshRenderer;
			if (skinnedMeshRenderer2 != null)
			{
				skinnedMeshRenderer2.updateWhenOffscreen = false;
			}
		}
	}

	private void Awake()
	{
		_projector = GetComponent<Projector>();
		_projector.material.SetTexture("_ShadowTex", shadowTexture);
		_cb = new CommandBuffer();
		_castMat = new Material(castShader);
		_camera = gameObject.GetComponent<Camera>();
		if (_camera == null)
		{
			_camera = gameObject.AddComponent<Camera>();
		}
		_camera.enabled = true;
		_camera.allowHDR = false;
		_camera.allowMSAA = false;
		_camera.clearFlags = CameraClearFlags.Color;
		_camera.backgroundColor = Color.black;
		_camera.orthographic = true;
		_camera.orthographicSize = _projector.orthographicSize;
		_camera.depth = -100f;
		_camera.nearClipPlane = _projector.nearClipPlane;
		_camera.farClipPlane = _projector.farClipPlane;
		_camera.targetTexture = shadowTexture;
		_camera.cullingMask = 0;
		_camera.RemoveAllCommandBuffers();
		_camera.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, _cb);
	}

	private void OnPreRender()
	{
		_cb.Clear();
		_frustum = GeometryUtility.CalculateFrustumPlanes(_camera);
		SendMessage("OnBeforeRender", this, SendMessageOptions.DontRequireReceiver);
	}
}
