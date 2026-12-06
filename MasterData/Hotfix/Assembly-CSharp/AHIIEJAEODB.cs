using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

internal sealed class AHIIEJAEODB
{
	[CompilerGenerated]
	private sealed class MBOBKBBODOF
	{
		public Vector2 mapPosition;

		public AHIIEJAEODB _003C_003E4__this;

		public MBOBKBBODOF()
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

		internal void PPBEDMLJEHD()
		{
			_003C_003E4__this.KDFLJMFPHLC?.Invoke(mapPosition);
		}
	}

	private const int JEFFACHBOMO = 64;

	private const float AAHHJCBIJDP = 3f;

	private const float BNFPJIAEPGM = 180f;

	private readonly ScrollListChild GCKPICKEBLK;

	private readonly Func<Vector3, Vector2> JKLKFELDALK;

	private readonly Action<Vector2> KDFLJMFPHLC;

	private readonly Dictionary<uint, RectTransform> EGHGPCFJOFA = new Dictionary<uint, RectTransform>();

	private readonly Dictionary<uint, ALNKANBDHEJ> LMONCBPPNJA = new Dictionary<uint, ALNKANBDHEJ>();

	private readonly Dictionary<string, Sprite> MDLALGLKFNG = new Dictionary<string, Sprite>();

	private readonly HashSet<uint> EPJPJPIGMEF = new HashSet<uint>();

	private readonly List<RectTransform> CHABJKIFIMN = new List<RectTransform>(64);

	private static Vector2 IGBHFPKMNKC(Vector3 NMKNAJPAIIM, NHBPMKLECML KFDHPCJLIPL)
	{
		if (KFDHPCJLIPL.LCKEDANPIDG == null)
		{
			return new Vector2(NMKNAJPAIIM.x, NMKNAJPAIIM.y);
		}
		Vector3 vector = KFDHPCJLIPL.LCKEDANPIDG.InverseTransformPoint(NMKNAJPAIIM);
		return new Vector2(vector.x, vector.y);
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<uint, ALNKANBDHEJ> item in LMONCBPPNJA)
		{
			item.Value?.MHEEICBDOEE();
		}
		for (int i = 0; i < CHABJKIFIMN.Count; i++)
		{
			if (CHABJKIFIMN.get_Item(i) != null)
			{
				UnityEngine.Object.Destroy(CHABJKIFIMN.get_Item(i).gameObject);
			}
		}
		CHABJKIFIMN.Clear();
		EGHGPCFJOFA.Clear();
		LMONCBPPNJA.Clear();
		MDLALGLKFNG.Clear();
		EPJPJPIGMEF.Clear();
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	private void AMAEPOLKNIO(bool KGLHBNLBMMA)
	{
		for (int i = 0; i < CHABJKIFIMN.Count; i++)
		{
			CHABJKIFIMN.get_Item(i)?.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
		}
	}

	public void HDOHIOILNED()
	{
		EPJPJPIGMEF.Clear();
		foreach (KeyValuePair<uint, RectTransform> item in EGHGPCFJOFA)
		{
			RectTransform value = item.Value;
			if ((object)value != null)
			{
				value.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
		AMAEPOLKNIO(KGLHBNLBMMA: false);
	}

	private void EFBPEIDKPEM(NHBPMKLECML KFDHPCJLIPL)
	{
		if (!KFDHPCJLIPL.PNMNDEILBFP)
		{
			AMAEPOLKNIO(KGLHBNLBMMA: false);
			return;
		}
		FLIAAAAIKIK(KFDHPCJLIPL);
		for (int i = 0; i < 64; i++)
		{
			float f = (float)Math.PI * 2f * (float)i / 64f;
			float f2 = (float)Math.PI * 2f * (float)(i + 1) / 64f;
			Vector2 fEJNILNCPEL = KFDHPCJLIPL.LLNFIDOBHCG + new Vector2(Mathf.Cos(f) * KFDHPCJLIPL.EAEOCKOMKAO.x, Mathf.Sin(f) * KFDHPCJLIPL.EAEOCKOMKAO.y);
			Vector2 bHPNAHLMIHE = KFDHPCJLIPL.LLNFIDOBHCG + new Vector2(Mathf.Cos(f2) * KFDHPCJLIPL.EAEOCKOMKAO.x, Mathf.Sin(f2) * KFDHPCJLIPL.EAEOCKOMKAO.y);
			GJEKDIEAHKI(CHABJKIFIMN.get_Item(i), fEJNILNCPEL, bHPNAHLMIHE);
		}
	}

	private static bool JLPBLNPKLPJ(Vector3 NMKNAJPAIIM, NHBPMKLECML KFDHPCJLIPL)
	{
		if (KFDHPCJLIPL.EPMPEPJEPOA == null)
		{
			return false;
		}
		Vector2 point = KFDHPCJLIPL.EPMPEPJEPOA.InverseTransformPoint(NMKNAJPAIIM);
		return KFDHPCJLIPL.GHIHNFMHHOA.Contains(point);
	}

	private static bool FJJGFHONOFI(Vector2 IJNFBOAPPNP, NHBPMKLECML KFDHPCJLIPL, out Vector2 MCAAPEKMOIM, out Vector2 MAFGBGEHLBJ)
	{
		MCAAPEKMOIM = Vector2.zero;
		MAFGBGEHLBJ = IJNFBOAPPNP - KFDHPCJLIPL.LLNFIDOBHCG;
		if (MAFGBGEHLBJ.sqrMagnitude <= 0.0001f || KFDHPCJLIPL.EAEOCKOMKAO.x <= 0.0001f || KFDHPCJLIPL.EAEOCKOMKAO.y <= 0.0001f)
		{
			return false;
		}
		float num = MAFGBGEHLBJ.x / KFDHPCJLIPL.EAEOCKOMKAO.x;
		float num2 = MAFGBGEHLBJ.y / KFDHPCJLIPL.EAEOCKOMKAO.y;
		float num3 = num * num + num2 * num2;
		if (num3 <= 0.0001f)
		{
			return false;
		}
		float num4 = 1f / Mathf.Sqrt(num3);
		MCAAPEKMOIM = KFDHPCJLIPL.LLNFIDOBHCG + MAFGBGEHLBJ * num4;
		MAFGBGEHLBJ.Normalize();
		return true;
	}

	private RectTransform OMLIMJLLEAM(uint IHCHOJFOAAJ)
	{
		if (EGHGPCFJOFA.TryGetValue(IHCHOJFOAAJ, out var value) && value != null)
		{
			return value;
		}
		Transform transform = GCKPICKEBLK.JBJILGPFMHJ();
		if (transform == null)
		{
			return null;
		}
		value = (transform as RectTransform) ?? transform.GetComponent<RectTransform>();
		ALNKANBDHEJ value2 = new ALNKANBDHEJ(transform);
		EGHGPCFJOFA.set_Item(IHCHOJFOAAJ, value);
		LMONCBPPNJA.set_Item(IHCHOJFOAAJ, value2);
		return value;
	}

	public void COLDJCAAFOG(List<EKBHOIHCBHH> AEHOBKJIEPP, NHBPMKLECML KFDHPCJLIPL, float GNMBMKEBIKP, HashSet<uint> GPMDAMNPOOM)
	{
		if (GCKPICKEBLK == null || JKLKFELDALK == null || AEHOBKJIEPP == null)
		{
			HDOHIOILNED();
			return;
		}
		EPJPJPIGMEF.Clear();
		GPMDAMNPOOM?.Clear();
		EFBPEIDKPEM(KFDHPCJLIPL);
		for (int i = 0; i < AEHOBKJIEPP.Count; i++)
		{
			MBOBKBBODOF CS_0024_003C_003E8__locals5 = new MBOBKBBODOF();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			EKBHOIHCBHH dMLAAAJAFLL = AEHOBKJIEPP.get_Item(i);
			if (!IBAOMFIEEMO(dMLAAAJAFLL))
			{
				continue;
			}
			CS_0024_003C_003E8__locals5.mapPosition = JKLKFELDALK(dMLAAAJAFLL.PKGABAEELAA);
			Vector3 nMKNAJPAIIM = JIFEJPFDIPD(CS_0024_003C_003E8__locals5.mapPosition, KFDHPCJLIPL);
			if (JLPBLNPKLPJ(nMKNAJPAIIM, KFDHPCJLIPL) || !FJJGFHONOFI(IGBHFPKMNKC(nMKNAJPAIIM, KFDHPCJLIPL), KFDHPCJLIPL, out var MCAAPEKMOIM, out var MAFGBGEHLBJ))
			{
				continue;
			}
			Vector2 anchoredPosition = NMPFLBHCFKE(MCAAPEKMOIM, KFDHPCJLIPL);
			RectTransform rectTransform = OMLIMJLLEAM(dMLAAAJAFLL.BJHIGAPDGBP);
			if (!(rectTransform == null))
			{
				EPJPJPIGMEF.Add(dMLAAAJAFLL.BJHIGAPDGBP);
				GPMDAMNPOOM?.Add(dMLAAAJAFLL.BJHIGAPDGBP);
				rectTransform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				rectTransform.gameObject.name = (string.IsNullOrEmpty(dMLAAAJAFLL.IKCBLPCLLLK) ? $"地图边缘气泡-{dMLAAAJAFLL.BJHIGAPDGBP}" : ("地图边缘气泡-" + dMLAAAJAFLL.IKCBLPCLLLK));
				rectTransform.anchoredPosition = anchoredPosition;
				rectTransform.rotation = Quaternion.identity;
				rectTransform.localScale = Vector3.one * GNMBMKEBIKP;
				string pNGCMDKCJHK = (string.IsNullOrEmpty(dMLAAAJAFLL.MDNDIBPPOFD) ? GOICCGMDDHH.NOCFNKLGEPM(dMLAAAJAFLL.MHEOFPKFHEI) : dMLAAAJAFLL.MDNDIBPPOFD);
				Sprite sprite = HLBHOANMMLK(pNGCMDKCJHK);
				if (sprite == null)
				{
					string pNGCMDKCJHK2 = (string.IsNullOrEmpty(dMLAAAJAFLL.LKGDECGIPMG) ? GOICCGMDDHH.NOCFNKLGEPM(dMLAAAJAFLL.JKPIMGKIPGP) : dMLAAAJAFLL.LKGDECGIPMG);
					sprite = HLBHOANMMLK(pNGCMDKCJHK2);
				}
				float dFIIIILKPPN = (0f - Mathf.Atan2(MAFGBGEHLBJ.x, MAFGBGEHLBJ.y)) * 57.29578f + 180f;
				ALNKANBDHEJ aLNKANBDHEJ = LMONCBPPNJA.get_Item(dMLAAAJAFLL.BJHIGAPDGBP);
				Color color = ((dMLAAAJAFLL.MIAAHFLBBPC.a > 0f) ? dMLAAAJAFLL.MIAAHFLBBPC : DAJPEDJKCPJ.IAEMHDLCLEH);
				aLNKANBDHEJ.PKBKGFGNFBL(sprite, dFIIIILKPPN, color, () =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.KDFLJMFPHLC?.Invoke(CS_0024_003C_003E8__locals5.mapPosition);
				});
				aLNKANBDHEJ.JBOLBNLPJDK(dMLAAAJAFLL.AFCKCGOPEPP == GMKOGKNBNCK.Quest, color);
				aLNKANBDHEJ.FEENCLBGFPF(GNMBMKEBIKP);
			}
		}
		foreach (KeyValuePair<uint, RectTransform> item in EGHGPCFJOFA)
		{
			if (!EPJPJPIGMEF.Contains(item.Key) && item.Value != null)
			{
				item.Value.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
		}
	}

	public AHIIEJAEODB(ScrollListChild OKPCKJFLLPD, Func<Vector3, Vector2> GGJHKFGJJLN, Action<Vector2> PNGLNLIOABE)
	{
		GCKPICKEBLK = OKPCKJFLLPD;
		JKLKFELDALK = GGJHKFGJJLN;
		KDFLJMFPHLC = PNGLNLIOABE;
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	private void FLIAAAAIKIK(NHBPMKLECML KFDHPCJLIPL)
	{
		while (CHABJKIFIMN.Count < 64)
		{
			GameObject gameObject = new GameObject($"MapBubbleDebugEllipse_{CHABJKIFIMN.Count}");
			gameObject.transform.SetParent((KFDHPCJLIPL.LCKEDANPIDG != null) ? KFDHPCJLIPL.LCKEDANPIDG : GCKPICKEBLK.transform, worldPositionStays: false);
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			Image image = gameObject.AddComponent<Image>();
			image.color = new Color(1f, 0.1f, 0.08f, 0.85f);
			image.raycastTarget = false;
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			CHABJKIFIMN.Add(rectTransform);
		}
		Transform transform = ((KFDHPCJLIPL.LCKEDANPIDG != null) ? KFDHPCJLIPL.LCKEDANPIDG : GCKPICKEBLK.transform);
		for (int i = 0; i < CHABJKIFIMN.Count; i++)
		{
			if (CHABJKIFIMN.get_Item(i) != null && CHABJKIFIMN.get_Item(i).parent != transform)
			{
				CHABJKIFIMN.get_Item(i).SetParent(transform, worldPositionStays: false);
			}
		}
	}

	private static Vector3 JIFEJPFDIPD(Vector2 IJNFBOAPPNP, NHBPMKLECML KFDHPCJLIPL)
	{
		if (!(KFDHPCJLIPL.FPNONOHPDHI != null))
		{
			return new Vector3(IJNFBOAPPNP.x, IJNFBOAPPNP.y, 0f);
		}
		return KFDHPCJLIPL.FPNONOHPDHI.TransformPoint(IJNFBOAPPNP);
	}

	private static Vector2 NMPFLBHCFKE(Vector2 NHGHDIGPNPG, NHBPMKLECML KFDHPCJLIPL)
	{
		if (KFDHPCJLIPL.LCKEDANPIDG == null || KFDHPCJLIPL.DAJAOCGNKLF == null)
		{
			return NHGHDIGPNPG;
		}
		Vector3 position = KFDHPCJLIPL.LCKEDANPIDG.TransformPoint(NHGHDIGPNPG);
		return KFDHPCJLIPL.DAJAOCGNKLF.InverseTransformPoint(position);
	}

	private static void GJEKDIEAHKI(RectTransform OCMBBOHMIPN, Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE)
	{
		if (!(OCMBBOHMIPN == null))
		{
			Vector2 vector = BHPNAHLMIHE - FEJNILNCPEL;
			OCMBBOHMIPN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			OCMBBOHMIPN.anchoredPosition = (FEJNILNCPEL + BHPNAHLMIHE) * 0.5f;
			OCMBBOHMIPN.sizeDelta = new Vector2(vector.magnitude, 3f);
			OCMBBOHMIPN.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(vector.y, vector.x) * 57.29578f);
		}
	}

	private Sprite HLBHOANMMLK(string PNGCMDKCJHK)
	{
		if (string.IsNullOrEmpty(PNGCMDKCJHK))
		{
			return null;
		}
		if (!MDLALGLKFNG.TryGetValue(PNGCMDKCJHK, out var value))
		{
			value = PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(PNGCMDKCJHK);
			MDLALGLKFNG.set_Item(PNGCMDKCJHK, value);
		}
		return value;
	}

	private static bool IBAOMFIEEMO(EKBHOIHCBHH DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.BJHIGAPDGBP != 0 && (!string.IsNullOrEmpty(DMLAAAJAFLL.MHEOFPKFHEI) || !string.IsNullOrEmpty(DMLAAAJAFLL.JKPIMGKIPGP)))
		{
			return !OELPNCEHFFN.IJGMGDJEFKI(DMLAAAJAFLL.BJHIGAPDGBP);
		}
		return false;
	}
}
