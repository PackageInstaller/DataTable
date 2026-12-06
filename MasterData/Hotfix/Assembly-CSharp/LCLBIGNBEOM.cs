using System;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class LCLBIGNBEOM : IDisposable
{
	private const string ALLEMIEIOLJ = "[AiSys] Runtime Text Renderer";

	private const float EDNOKDBCLCH = 0.12f;

	private const int OLOLAFLOAEM = 48;

	private GameObject CCLFBNOBDNI;

	private TextMesh KANFNOLLOHK;

	private MeshRenderer KHGBLHKHELF;

	public void GGNNEMEMGOE(Vector3 MJKKFAGFKPA, string EFAOABPGIJN, Color DEMILDDLMBN)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			FCHGPGONDMM(KGLHBNLBMMA: false);
			return;
		}
		DDLKHAELANA();
		CCLFBNOBDNI.transform.position = MJKKFAGFKPA;
		KANFNOLLOHK.text = EFAOABPGIJN;
		KANFNOLLOHK.color = DEMILDDLMBN;
		KHGBLHKHELF.enabled = true;
		Camera camera = Camera.main ?? Camera.current;
		if (camera != null)
		{
			CCLFBNOBDNI.transform.rotation = Quaternion.LookRotation(CCLFBNOBDNI.transform.position - camera.transform.position, Vector3.up);
		}
	}

	private static Font BDLOLCOEHLF()
	{
		try
		{
			return Resources.GetBuiltinResource<Font>("Arial.ttf");
		}
		catch
		{
			return null;
		}
	}

	public void Dispose()
	{
		if (CCLFBNOBDNI != null)
		{
			UnityEngine.Object.DestroyImmediate(CCLFBNOBDNI);
			CCLFBNOBDNI = null;
			KANFNOLLOHK = null;
			KHGBLHKHELF = null;
		}
	}

	public LCLBIGNBEOM()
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

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (KHGBLHKHELF != null)
		{
			KHGBLHKHELF.enabled = KGLHBNLBMMA;
		}
	}

	private void DDLKHAELANA()
	{
		if (KANFNOLLOHK != null)
		{
			return;
		}
		CCLFBNOBDNI = new GameObject("[AiSys] Runtime Text Renderer")
		{
			hideFlags = HideFlags.DontSave
		};
		KANFNOLLOHK = CCLFBNOBDNI.AddComponent<TextMesh>();
		KANFNOLLOHK.font = BDLOLCOEHLF();
		KANFNOLLOHK.fontSize = 48;
		KANFNOLLOHK.characterSize = 0.12f;
		KANFNOLLOHK.anchor = TextAnchor.MiddleCenter;
		KANFNOLLOHK.alignment = TextAlignment.Center;
		KHGBLHKHELF = CCLFBNOBDNI.GetComponent<MeshRenderer>();
		if (KHGBLHKHELF != null)
		{
			if (KANFNOLLOHK.font != null)
			{
				KHGBLHKHELF.sharedMaterial = KANFNOLLOHK.font.material;
			}
			KHGBLHKHELF.shadowCastingMode = ShadowCastingMode.Off;
			KHGBLHKHELF.receiveShadows = false;
		}
	}
}
