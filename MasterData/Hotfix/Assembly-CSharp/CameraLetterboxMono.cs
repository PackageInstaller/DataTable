using UnityEngine;
using UnityEngine.Rendering;

public class CameraLetterboxMono : MonoBehaviour
{
	[SerializeField]
	private Vector2 _optimalWidthHeight = new Vector2(1280f, 720f);

	private Camera IGDNDKGPKKB;

	private float FJEPECKLKJK;

	private bool ODIGGPHLHKL;

	private float PECGKOLGAAL;

	private int DFCJALHOENE = -1;

	private int DLLEBDHONMJ = -1;

	private void Awake()
	{
		IGDNDKGPKKB = GetComponent<Camera>();
	}

	private void OnDisable()
	{
		RenderPipelineManager.beginCameraRendering -= GIEFDPKGLHC;
		ALJGLCLMBDH();
	}

	private void LateUpdate()
	{
		if (Screen.width != DFCJALHOENE || Screen.height != DLLEBDHONMJ)
		{
			OMOLJDFIPNG();
		}
	}

	private void OMOLJDFIPNG()
	{
		DFCJALHOENE = Screen.width;
		DLLEBDHONMJ = Screen.height;
		if (!(IGDNDKGPKKB == null))
		{
			FJEPECKLKJK = _optimalWidthHeight.x / Mathf.Max(0.0001f, _optimalWidthHeight.y);
			float num = (float)Screen.width / (float)Mathf.Max(1, Screen.height);
			if (!(FJEPECKLKJK > 0.01f) || IGDNDKGPKKB.orthographic || !(IGDNDKGPKKB.targetTexture == null) || (!(num < FJEPECKLKJK - 0.0001f) && !(num > FJEPECKLKJK + 0.0001f)))
			{
				ALJGLCLMBDH();
				return;
			}
			PECGKOLGAAL = num / FJEPECKLKJK;
			ODIGGPHLHKL = true;
		}
	}

	private void GIEFDPKGLHC(ScriptableRenderContext LBAGFFMFJLC, Camera FIDKFDAAMKD)
	{
		if (ODIGGPHLHKL && !(IGDNDKGPKKB == null) && !(IGDNDKGPKKB != FIDKFDAAMKD))
		{
			FIDKFDAAMKD.projectionMatrix = GEHFPJMDGJN(IGDNDKGPKKB.fieldOfView, PECGKOLGAAL);
		}
	}

	private Matrix4x4 GEHFPJMDGJN(float LNCKHOIOCCK, float NLEPJEHDPIN)
	{
		Matrix4x4 result = Matrix4x4.Perspective(LNCKHOIOCCK, FJEPECKLKJK, IGDNDKGPKKB.nearClipPlane, IGDNDKGPKKB.farClipPlane);
		if (NLEPJEHDPIN < 1f)
		{
			result.get_Item(1, 1) *= NLEPJEHDPIN;
		}
		else if (NLEPJEHDPIN > 1f)
		{
			result.get_Item(0, 0) *= 1f / NLEPJEHDPIN;
		}
		return result;
	}

	private void ALJGLCLMBDH()
	{
		if (ODIGGPHLHKL)
		{
			ODIGGPHLHKL = false;
			if (IGDNDKGPKKB != null)
			{
				IGDNDKGPKKB.ResetProjectionMatrix();
			}
		}
	}

	private void OnEnable()
	{
		if (IGDNDKGPKKB == null)
		{
			IGDNDKGPKKB = GetComponent<Camera>();
		}
		DFCJALHOENE = -1;
		DLLEBDHONMJ = -1;
		OMOLJDFIPNG();
		RenderPipelineManager.beginCameraRendering += GIEFDPKGLHC;
	}
}
