using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public static class HMGCLKPKLOA
{
	private class FEMNBCPBJJE
	{
		public GameObject PJIBLJBPEAO;

		public TextMeshPro JDIPBLFEOGD;

		public int JOMJCODONGM;

		public FEMNBCPBJJE()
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
	}

	private const string EPNLCAABMLB = "RF_HiddenTMP_LayoutProxy_";

	private static Dictionary<string, FEMNBCPBJJE> BPFIAEGFEME;

	private static bool PKBJKIJMCFB;

	public static void DIHAKJIOHGC()
	{
		Dictionary<string, FEMNBCPBJJE> dictionary = JHJPDAAAAJK();
		PKBJKIJMCFB = true;
		List<GameObject> list = new List<GameObject>();
		foreach (KeyValuePair<string, FEMNBCPBJJE> item in dictionary)
		{
			FEMNBCPBJJE value = item.Value;
			if (value != null && value.PJIBLJBPEAO != null)
			{
				list.Add(value.PJIBLJBPEAO);
			}
		}
		dictionary.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			ECMDDHBHEOG(list.get_Item(i));
		}
		PKBJKIJMCFB = false;
	}

	private static void IDPOIFOFJIC(string JJHIEGJDPCP, FEMNBCPBJJE AKOPIEPIMGE)
	{
		if (AKOPIEPIMGE != null && AKOPIEPIMGE.PJIBLJBPEAO != null)
		{
			ECMDDHBHEOG(AKOPIEPIMGE.PJIBLJBPEAO);
		}
		JHJPDAAAAJK().Remove(JJHIEGJDPCP);
	}

	public static void CLGIGBJFFBF(string JJHIEGJDPCP)
	{
		if (!string.IsNullOrEmpty(JJHIEGJDPCP) && !PKBJKIJMCFB && JHJPDAAAAJK().TryGetValue(JJHIEGJDPCP, out var value) && value != null)
		{
			IDPOIFOFJIC(JJHIEGJDPCP, value);
		}
	}

	private static void NHPKOPFCAGM(GameObject PJIBLJBPEAO, TextMeshPro JDIPBLFEOGD)
	{
		if (!(PJIBLJBPEAO == null) && !(JDIPBLFEOGD == null))
		{
			PJIBLJBPEAO.hideFlags = HideFlags.HideAndDontSave;
			JDIPBLFEOGD.richText = true;
			JDIPBLFEOGD.enableWordWrapping = false;
			JDIPBLFEOGD.overflowMode = TextOverflowModes.Overflow;
			if (JDIPBLFEOGD.rectTransform != null)
			{
				JDIPBLFEOGD.rectTransform.pivot = new Vector2(0.5f, 0.5f);
			}
			KHPGHHOAOFP(PJIBLJBPEAO, JDIPBLFEOGD);
		}
	}

	public static void GCOIBHGFMOC(string JJHIEGJDPCP)
	{
		if (!string.IsNullOrEmpty(JJHIEGJDPCP) && !PKBJKIJMCFB && JHJPDAAAAJK().TryGetValue(JJHIEGJDPCP, out var value) && value != null)
		{
			value.JOMJCODONGM = Mathf.Max(0, value.JOMJCODONGM - 1);
			if (value.JOMJCODONGM <= 0)
			{
				IDPOIFOFJIC(JJHIEGJDPCP, value);
			}
		}
	}

	private static Dictionary<string, FEMNBCPBJJE> JHJPDAAAAJK()
	{
		if (BPFIAEGFEME == null)
		{
			BPFIAEGFEME = new Dictionary<string, FEMNBCPBJJE>();
		}
		return BPFIAEGFEME;
	}

	public static void JFPJPPOHCPE(string JJHIEGJDPCP)
	{
		if (!string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			Dictionary<string, FEMNBCPBJJE> dictionary = JHJPDAAAAJK();
			if (!dictionary.TryGetValue(JJHIEGJDPCP, out var value) || value == null)
			{
				value = new FEMNBCPBJJE
				{
					JOMJCODONGM = 0
				};
				dictionary.set_Item(JJHIEGJDPCP, value);
			}
			value.JOMJCODONGM++;
		}
	}

	private static void KHPGHHOAOFP(GameObject PJIBLJBPEAO, TextMeshPro JDIPBLFEOGD)
	{
		if (PJIBLJBPEAO == null)
		{
			return;
		}
		MeshRenderer component = PJIBLJBPEAO.GetComponent<MeshRenderer>();
		if (component != null)
		{
			component.enabled = false;
		}
		CanvasRenderer component2 = PJIBLJBPEAO.GetComponent<CanvasRenderer>();
		if (component2 != null)
		{
			component2.cull = true;
		}
		if (JDIPBLFEOGD != null)
		{
			Renderer component3 = JDIPBLFEOGD.GetComponent<Renderer>();
			if (component3 != null)
			{
				component3.enabled = false;
			}
		}
	}

	private static FEMNBCPBJJE KNFNCLDECIH(string JJHIEGJDPCP)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return null;
		}
		Dictionary<string, FEMNBCPBJJE> dictionary = JHJPDAAAAJK();
		int jOMJCODONGM = 0;
		if (dictionary.TryGetValue(JJHIEGJDPCP, out var value) && value != null)
		{
			jOMJCODONGM = value.JOMJCODONGM;
			if (value.JDIPBLFEOGD != null && value.PJIBLJBPEAO != null)
			{
				return value;
			}
			if (value.PJIBLJBPEAO != null)
			{
				ECMDDHBHEOG(value.PJIBLJBPEAO);
			}
			dictionary.Remove(JJHIEGJDPCP);
		}
		GameObject gameObject = null;
		TextMeshPro textMeshPro = null;
		try
		{
			gameObject = new GameObject("RF_HiddenTMP_LayoutProxy_" + JJHIEGJDPCP);
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			textMeshPro = gameObject.AddComponent<TextMeshPro>();
			NHPKOPFCAGM(gameObject, textMeshPro);
		}
		catch (Exception exception)
		{
			if (gameObject != null)
			{
				ECMDDHBHEOG(gameObject);
			}
			Debug.LogException(exception);
			return null;
		}
		value = new FEMNBCPBJJE
		{
			PJIBLJBPEAO = gameObject,
			JDIPBLFEOGD = textMeshPro,
			JOMJCODONGM = jOMJCODONGM
		};
		dictionary.set_Item(JJHIEGJDPCP, value);
		return value;
	}

	private static void ECMDDHBHEOG(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)8 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public static TMP_TextInfo OOHNNFNGKFI(string JJHIEGJDPCP, string EFAOABPGIJN, TMP_FontAsset MHKLKGLANFF, float JANPGDKKKIN, FontStyles CMOOPCGNONF, Color FHFIGPNKCAN, bool NANKAPLKLCK, VertexGradient DOKLODAKENF, TextAlignmentOptions BBKENADMBEK, TextOverflowModes IHEFGJNAOPK, float GNEGHOPBLLC, float EIEJONJDDBA, float GHMCKNDAOBD, float EEMHHIDNKIA, bool HALGJGIBHAA, bool KNGDGHHAEGF, Vector2 MGFFFDOPEAO)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP) || MHKLKGLANFF == null)
		{
			return null;
		}
		FEMNBCPBJJE fEMNBCPBJJE = KNFNCLDECIH(JJHIEGJDPCP);
		if (fEMNBCPBJJE == null || fEMNBCPBJJE.JDIPBLFEOGD == null)
		{
			return null;
		}
		TextMeshPro jDIPBLFEOGD = fEMNBCPBJJE.JDIPBLFEOGD;
		jDIPBLFEOGD.richText = KNGDGHHAEGF;
		jDIPBLFEOGD.text = EFAOABPGIJN ?? string.Empty;
		jDIPBLFEOGD.font = MHKLKGLANFF;
		jDIPBLFEOGD.fontSize = JANPGDKKKIN;
		jDIPBLFEOGD.fontStyle = CMOOPCGNONF;
		jDIPBLFEOGD.color = FHFIGPNKCAN;
		jDIPBLFEOGD.enableVertexGradient = NANKAPLKLCK;
		if (NANKAPLKLCK)
		{
			jDIPBLFEOGD.colorGradient = DOKLODAKENF;
		}
		jDIPBLFEOGD.overflowMode = IHEFGJNAOPK;
		jDIPBLFEOGD.alignment = BBKENADMBEK;
		jDIPBLFEOGD.characterSpacing = GNEGHOPBLLC;
		jDIPBLFEOGD.wordSpacing = EIEJONJDDBA;
		jDIPBLFEOGD.lineSpacing = GHMCKNDAOBD;
		jDIPBLFEOGD.paragraphSpacing = EEMHHIDNKIA;
		jDIPBLFEOGD.enableWordWrapping = HALGJGIBHAA;
		if (jDIPBLFEOGD.rectTransform != null)
		{
			jDIPBLFEOGD.rectTransform.sizeDelta = MGFFFDOPEAO;
		}
		jDIPBLFEOGD.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true);
		return jDIPBLFEOGD.textInfo;
	}
}
