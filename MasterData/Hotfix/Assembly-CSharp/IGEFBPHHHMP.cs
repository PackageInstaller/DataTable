using System;
using UnityEngine;

public static class IGEFBPHHHMP
{
	[Serializable]
	public class OrthoDepthParams
	{
		[SerializeField]
		public int OtrhograpicSize;

		[SerializeField]
		public float PositionX;

		[SerializeField]
		public float PositionY;

		[SerializeField]
		public float PositionZ;

		public OrthoDepthParams()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void PKBKGFGNFBL(int NDPHJMJJDFA, Vector3 HIBJHKBGELE)
		{
			OtrhograpicSize = NDPHJMJJDFA;
			PositionX = HIBJHKBGELE.x;
			PositionY = HIBJHKBGELE.y;
			PositionZ = HIBJHKBGELE.z;
		}
	}

	private const int KADPELEIJMG = 16;

	public static void BKIJJMKJHGB(RenderTexture KOIDIPILIOK, string LJOKKHADJFE)
	{
		if (KOIDIPILIOK == null)
		{
			Debug.LogError("Can't save ortho depth");
			return;
		}
		RenderTexture renderTexture = new RenderTexture(KOIDIPILIOK.width, KOIDIPILIOK.height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
		Graphics.Blit(KOIDIPILIOK, renderTexture);
		renderTexture.PCIHEDKGFIN(LJOKKHADJFE, TextureFormat.RFloat);
		renderTexture.Release();
	}

	public static void GMACICJIBBG(OrthoDepthParams KAFIACNGMML, string LJOKKHADJFE)
	{
		FBLGOECNBDG.NNFGJBHFGOA(LJOKKHADJFE, KAFIACNGMML);
	}

	public static RenderTexture HOFEAEGMJNK(RenderTexture KOIDIPILIOK, int MICLJJNHJEA)
	{
		return FBLGOECNBDG.JLCBMPAIHCJ(KOIDIPILIOK, MICLJJNHJEA, MICLJJNHJEA, 32, RenderTextureFormat.Depth, null, JMBIMHFNJDD: false, EBBEOJMKNPD: false, TextureWrapMode.Clamp);
	}

	public static void ABFLILPLJMJ(Transform NMMILDIJDLE, Vector3 OPADFCOKLIM, int AEIPCNLMLBC, int MPICEBLKOLC, float CBPDHJBGEGM, float ELCJNOMMLIM, string IHFHGIAELOF, string GMBKPBMCOOC)
	{
		Camera camera = HODHLGHFCCN(CBPDHJBGEGM, ELCJNOMMLIM, NMMILDIJDLE);
		RenderTexture renderTexture = HOFEAEGMJNK(null, MPICEBLKOLC);
		PCPJCAFKHHC(camera, renderTexture, OPADFCOKLIM, AEIPCNLMLBC, MPICEBLKOLC);
		OrthoDepthParams orthoDepthParams = new OrthoDepthParams();
		orthoDepthParams.PKBKGFGNFBL(AEIPCNLMLBC, OPADFCOKLIM);
		BKIJJMKJHGB(renderTexture, IHFHGIAELOF);
		GMACICJIBBG(orthoDepthParams, GMBKPBMCOOC);
		FBLGOECNBDG.OHPHKOCAHFB(camera.gameObject);
		FBLGOECNBDG.NJPMBDONFMB(renderTexture);
	}

	public static RenderTexture PCPJCAFKHHC(Camera FIDKFDAAMKD, RenderTexture KOIDIPILIOK, Vector3 OPADFCOKLIM, int IBOODCPDJMI, int KBONOJDBCDC)
	{
		KOIDIPILIOK = HOFEAEGMJNK(KOIDIPILIOK, KBONOJDBCDC);
		FIDKFDAAMKD.orthographicSize = (float)IBOODCPDJMI * 0.5f;
		FIDKFDAAMKD.transform.position = OPADFCOKLIM;
		FIDKFDAAMKD.cullingMask = -17;
		FIDKFDAAMKD.targetTexture = KOIDIPILIOK;
		FIDKFDAAMKD.Render();
		return KOIDIPILIOK;
	}

	public static Camera HODHLGHFCCN(float CBPDHJBGEGM, float ELCJNOMMLIM, Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject("TopViewDepthCamera");
		gameObject.transform.parent = NMMILDIJDLE;
		Camera camera = gameObject.AddComponent<Camera>();
		camera.renderingPath = RenderingPath.Forward;
		camera.orthographic = true;
		camera.allowMSAA = false;
		camera.allowHDR = false;
		camera.nearClipPlane = CBPDHJBGEGM;
		camera.farClipPlane = ELCJNOMMLIM;
		camera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		camera.enabled = false;
		return camera;
	}
}
