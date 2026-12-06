using System;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class MMAFDPDBBEK
{
	private GameObject MGOHIEPEEMM;

	private MeshFilter EBGPNMOJGMC;

	private Material BGIMEOIEOCB;

	private RenderTexture AAEKIHMJKBD;

	private float OBFKLICFNDG;

	private Camera NOBOLIFIBCB;

	private static Vector3[] DJBNIKHBKLI;

	private static Vector2[] GIFOBCKGPNB;

	private static int[] AIOLDMPCILF;

	private static Vector3[] OGFJNDACCJI;

	private void JAFFGJABDPF()
	{
		if (NOBOLIFIBCB == null)
		{
			Debug.LogError("Camera创建失败");
		}
		else if (!Mathf.Approximately(OBFKLICFNDG, NOBOLIFIBCB.fieldOfView))
		{
			OBFKLICFNDG = NOBOLIFIBCB.fieldOfView;
			Mesh mesh = new Mesh
			{
				name = "ScreenQuadMesh"
			};
			float num = NOBOLIFIBCB.nearClipPlane + 0.01f;
			float num2 = num * Mathf.Tan(NOBOLIFIBCB.fieldOfView * 0.5f * ((float)Math.PI / 180f));
			float num3 = num2 * NOBOLIFIBCB.aspect;
			OGFJNDACCJI[0] = new Vector3(0f - num3, 0f - num2, num);
			OGFJNDACCJI[1] = new Vector3(num3, 0f - num2, num);
			OGFJNDACCJI[2] = new Vector3(0f - num3, num2, num);
			OGFJNDACCJI[3] = new Vector3(num3, num2, num);
			mesh.Clear();
			mesh.vertices = OGFJNDACCJI;
			mesh.triangles = AIOLDMPCILF;
			mesh.uv = GIFOBCKGPNB;
			mesh.normals = DJBNIKHBKLI;
			mesh.RecalculateBounds();
			mesh.RecalculateTangents();
			EBGPNMOJGMC.sharedMesh = mesh;
		}
	}

	static MMAFDPDBBEK()
	{
		OGFJNDACCJI = new Vector3[4];
		DJBNIKHBKLI = new Vector3[4]
		{
			-Vector3.forward,
			-Vector3.forward,
			-Vector3.forward,
			-Vector3.forward
		};
		GIFOBCKGPNB = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		AIOLDMPCILF = new int[6] { 0, 2, 1, 2, 3, 1 };
	}

	public MMAFDPDBBEK(Camera NBKOHMKKJII)
	{
		NOBOLIFIBCB = NBKOHMKKJII;
		MGOHIEPEEMM = new GameObject("ScreenMask");
		MGOHIEPEEMM.transform.SetParent(NBKOHMKKJII.transform);
		MGOHIEPEEMM.transform.localPosition = Vector3.zero;
		MGOHIEPEEMM.transform.localRotation = Quaternion.identity;
		EBGPNMOJGMC = MGOHIEPEEMM.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = MGOHIEPEEMM.AddComponent<MeshRenderer>();
		BGIMEOIEOCB = new Material(Shader.Find("Unlit/Texture"));
		BGIMEOIEOCB.renderQueue = 2700;
		meshRenderer.material = BGIMEOIEOCB;
		MGOHIEPEEMM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void FJCKNDEFDKB()
	{
		JAFFGJABDPF();
		RenderTexture postProcessResultRT = PostProcessPass._PostProcessResultRT;
		if (postProcessResultRT == null)
		{
			Debug.LogError("rt创建失败");
			return;
		}
		if (BGIMEOIEOCB == null)
		{
			Debug.LogError("material创建失败");
			return;
		}
		if (AAEKIHMJKBD == null || AAEKIHMJKBD.width != postProcessResultRT.width || AAEKIHMJKBD.height != postProcessResultRT.height)
		{
			AAEKIHMJKBD = new RenderTexture(postProcessResultRT.width, postProcessResultRT.height, 0, RenderTextureFormat.ARGB32);
			BGIMEOIEOCB.mainTexture = AAEKIHMJKBD;
		}
		Graphics.Blit(postProcessResultRT, AAEKIHMJKBD);
		if (MGOHIEPEEMM == null)
		{
			Debug.LogError("meshl创建失败");
		}
		else
		{
			MGOHIEPEEMM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void BNMIMODLHDJ()
	{
		MGOHIEPEEMM.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (IFONOONFFFM.DHJHGPKPPKI() && AAEKIHMJKBD != null)
		{
			AAEKIHMJKBD.Release();
			AAEKIHMJKBD = null;
		}
	}
}
