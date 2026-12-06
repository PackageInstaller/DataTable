using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PDKKCMKOBFH
{
	private class ODGPGPMGCGF : IDisposable
	{
		private readonly PDKKCMKOBFH KEAFOAHCIBK;

		private readonly RectTransform GIHAPHLNCEF;

		private readonly ICPNNLGDPIM NAKAJGEGJLN;

		private readonly UIScrollArea ILKJMGLLLAJ;

		private readonly RectTransform IGCMLFPNIFG;

		private readonly float PPKIGPIGBBO;

		public ODGPGPMGCGF(PDKKCMKOBFH GPFGOBALKKM, RectTransform NLAPLMOGJLC, ICPNNLGDPIM LNGFPOLKLOJ, UIScrollArea FHPEIBHNCNJ, RectTransform FCMKJABEDAA, float MKEMAJFGGCH)
		{
			KEAFOAHCIBK = GPFGOBALKKM;
			GIHAPHLNCEF = NLAPLMOGJLC;
			NAKAJGEGJLN = LNGFPOLKLOJ;
			ILKJMGLLLAJ = FHPEIBHNCNJ;
			IGCMLFPNIFG = FCMKJABEDAA;
			PPKIGPIGBBO = MKEMAJFGGCH;
		}

		public void Dispose()
		{
			NAKAJGEGJLN.Dispose();
			KEAFOAHCIBK.IAOGLLPHLGP = GIHAPHLNCEF;
			IGCMLFPNIFG.sizeDelta = new Vector2(0f, NAKAJGEGJLN.EIDIBPDDAPG);
			ILKJMGLLLAJ.LBKOJJKONDJ(NAKAJGEGJLN.EIDIBPDDAPG, PPKIGPIGBBO);
		}
	}

	private class DNMGAIHNOPM : IDisposable
	{
		private readonly PDKKCMKOBFH KEAFOAHCIBK;

		private readonly AJMHJCDCOGL GIHAPHLNCEF;

		public DNMGAIHNOPM(PDKKCMKOBFH GPFGOBALKKM, Action<AJMHJCDCOGL> GHMDDJNJGPG)
		{
			KEAFOAHCIBK = GPFGOBALKKM;
			GIHAPHLNCEF = GPFGOBALKKM.LDONGFEPOPE;
			GPFGOBALKKM.LDONGFEPOPE = GIHAPHLNCEF.MIAONEDPMMA();
			GHMDDJNJGPG?.Invoke(GPFGOBALKKM.LDONGFEPOPE);
		}

		public void Dispose()
		{
			KEAFOAHCIBK.LDONGFEPOPE = GIHAPHLNCEF;
		}
	}

	private class ICPNNLGDPIM : IDisposable
	{
		private readonly PDKKCMKOBFH KEAFOAHCIBK;

		private readonly RectTransform GIHAPHLNCEF;

		private readonly bool BJMFMLNJAPO;

		private readonly LEJFFFDIHEO HGPODEEDBEF;

		private readonly List<LEJFFFDIHEO> MMJCEBFMHCC = new List<LEJFFFDIHEO>();

		private readonly float HKDEMKGHOPI;

		private readonly float POGAHKAPFAM;

		public RectTransform KLHFEKGGHDN => HGPODEEDBEF.KLHFEKGGHDN;

		public float EIDIBPDDAPG => HGPODEEDBEF.EIDIBPDDAPG;

		public float HEFGPFHEHCH => Mathf.Max(HGPODEEDBEF.HBGMFPIEBEO - HKDEMKGHOPI * 2f, 0f);

		public void Dispose()
		{
			KEAFOAHCIBK.FBMNLPLJCII.Pop();
			KEAFOAHCIBK.IAOGLLPHLGP = GIHAPHLNCEF;
			float num = 0f;
			float num2 = 0f;
			foreach (LEJFFFDIHEO item in MMJCEBFMHCC)
			{
				if (BJMFMLNJAPO)
				{
					num2 += item.EIDIBPDDAPG + POGAHKAPFAM;
					num = Mathf.Max(num, item.HBGMFPIEBEO);
				}
				else
				{
					num += item.HBGMFPIEBEO + POGAHKAPFAM;
					num2 = Mathf.Max(num2, item.EIDIBPDDAPG);
				}
			}
			if (MMJCEBFMHCC.Count > 0)
			{
				num -= POGAHKAPFAM;
				num2 -= POGAHKAPFAM;
			}
			HGPODEEDBEF.EIDIBPDDAPG = (HGPODEEDBEF.NJDJJBBAIAM ? HGPODEEDBEF.EIDIBPDDAPG : (num2 + HKDEMKGHOPI * 2f));
			HGPODEEDBEF.HBGMFPIEBEO = (HGPODEEDBEF.PCBMJIADLBH ? HGPODEEDBEF.HBGMFPIEBEO : (num + HKDEMKGHOPI * 2f));
			HGPODEEDBEF.KLHFEKGGHDN.sizeDelta = new Vector2(HGPODEEDBEF.PCBMJIADLBH ? HGPODEEDBEF.HBGMFPIEBEO : 0f, HGPODEEDBEF.EIDIBPDDAPG);
		}

		public void JLMICOGNMBA()
		{
			float num = HKDEMKGHOPI;
			float num2 = 0f - HKDEMKGHOPI;
			foreach (LEJFFFDIHEO item in MMJCEBFMHCC)
			{
				if (BJMFMLNJAPO)
				{
					float eIDIBPDDAPG = item.EIDIBPDDAPG;
					if (item.PCBMJIADLBH)
					{
						item.KLHFEKGGHDN.anchorMin = new Vector2(0f, 1f);
						item.KLHFEKGGHDN.anchorMax = new Vector2(0f, 1f);
						item.KLHFEKGGHDN.pivot = new Vector2(0f, 1f);
						item.KLHFEKGGHDN.sizeDelta = new Vector2(item.HBGMFPIEBEO, eIDIBPDDAPG);
						item.KLHFEKGGHDN.anchoredPosition = new Vector2(num, num2);
					}
					else
					{
						item.KLHFEKGGHDN.anchorMin = new Vector2(0f, 1f);
						item.KLHFEKGGHDN.anchorMax = new Vector2(1f, 1f);
						item.KLHFEKGGHDN.pivot = new Vector2(0.5f, 1f);
						item.KLHFEKGGHDN.sizeDelta = new Vector2((0f - HKDEMKGHOPI) * 2f, eIDIBPDDAPG);
						item.KLHFEKGGHDN.anchoredPosition = new Vector2(0f, num2);
					}
					num2 -= eIDIBPDDAPG + POGAHKAPFAM;
				}
				else
				{
					float hBGMFPIEBEO = item.HBGMFPIEBEO;
					float num3 = (item.NJDJJBBAIAM ? item.EIDIBPDDAPG : Mathf.Max(HGPODEEDBEF.EIDIBPDDAPG - HKDEMKGHOPI * 2f, 0f));
					item.KLHFEKGGHDN.anchorMin = new Vector2(0f, 1f);
					item.KLHFEKGGHDN.anchorMax = new Vector2(0f, 1f);
					item.KLHFEKGGHDN.pivot = new Vector2(0f, 1f);
					item.KLHFEKGGHDN.sizeDelta = new Vector2(hBGMFPIEBEO, num3);
					item.KLHFEKGGHDN.anchoredPosition = new Vector2(num, (0f - (HGPODEEDBEF.EIDIBPDDAPG - num3)) * 0.5f);
					num += hBGMFPIEBEO + POGAHKAPFAM;
				}
			}
		}

		public ICPNNLGDPIM(PDKKCMKOBFH GPFGOBALKKM, bool LOAIICGOGCJ, float FGCMPAFPBJP, float KLCPEBDGJAM, bool GMMOMGEMNBG)
		{
			KEAFOAHCIBK = GPFGOBALKKM;
			BJMFMLNJAPO = LOAIICGOGCJ;
			HKDEMKGHOPI = GPFGOBALKKM.LDONGFEPOPE.LPLBCMMCIGL;
			POGAHKAPFAM = GPFGOBALKKM.LDONGFEPOPE.AMIGGLGELMO;
			GIHAPHLNCEF = GPFGOBALKKM.IAOGLLPHLGP;
			bool flag = FGCMPAFPBJP > 0f;
			HGPODEEDBEF = new LEJFFFDIHEO(LOAIICGOGCJ ? "Column" : "Row", GIHAPHLNCEF, GMMOMGEMNBG, BBPHIDJDMJC: false);
			if (GMMOMGEMNBG)
			{
				HGPODEEDBEF.PKOLECOIGEK(GPFGOBALKKM.LDONGFEPOPE.PKOLECOIGEK, GPFGOBALKKM.LDONGFEPOPE.CDMJDHGJKLE, GPFGOBALKKM.LDONGFEPOPE.EAEOCKOMKAO, GPFGOBALKKM.LDONGFEPOPE.GKJHBLMNMOA);
			}
			float num = Mathf.Max(GIHAPHLNCEF.rect.width - HKDEMKGHOPI * 2f, 0f);
			HGPODEEDBEF.PCBMJIADLBH = flag;
			HGPODEEDBEF.HBGMFPIEBEO = (flag ? FGCMPAFPBJP : (LOAIICGOGCJ ? num : 0f));
			HGPODEEDBEF.EIDIBPDDAPG = KLCPEBDGJAM;
			HGPODEEDBEF.NJDJJBBAIAM = KLCPEBDGJAM > 0f;
			GPFGOBALKKM.HBADCEFODGB(HGPODEEDBEF);
			GPFGOBALKKM.IAOGLLPHLGP = HGPODEEDBEF.KLHFEKGGHDN;
			GPFGOBALKKM.FBMNLPLJCII.Push(this);
			GPFGOBALKKM.BGIANMNHGNP.Add(this);
		}

		public void LDLOOKIHCMO(LEJFFFDIHEO NMHIDLMLBHE)
		{
			MMJCEBFMHCC.Add(NMHIDLMLBHE);
		}
	}

	[CompilerGenerated]
	private sealed class GDAKHCDHNHO
	{
		public LEJFFFDIHEO caption;

		public string label;

		public Action<float> onChanged;

		internal void BCGHKKLJKLE(float v)
		{
			if (caption.ODABMLGKIBL != null)
			{
				caption.ODABMLGKIBL.text = $"{label} {v:0.#}";
			}
			if (onChanged != null)
			{
				onChanged(v);
			}
		}

		public GDAKHCDHNHO()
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

	[CompilerGenerated]
	private sealed class MOEKFLIHNCJ
	{
		public JGLPGNCALJA dropdown;

		internal void MJNHENOCJNI()
		{
			dropdown.IBPDCPJCJML();
		}

		public MOEKFLIHNCJ()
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

	private static readonly Color NIJCKENBIHJ = new Color(0f, 0f, 0f, 0f);

	private readonly RuntimeCharacterTimelineTestUIManager JCHMDFLIJAF;

	private readonly Stack<ICPNNLGDPIM> FBMNLPLJCII = new Stack<ICPNNLGDPIM>();

	private readonly List<ICPNNLGDPIM> BGIANMNHGNP = new List<ICPNNLGDPIM>();

	private readonly float CAIMOOKJPFN;

	private AJMHJCDCOGL LDONGFEPOPE = new AJMHJCDCOGL();

	private RectTransform IAOGLLPHLGP;

	private bool ECLNEBJBDGN;

	internal bool HAIBBIIIGBI;

	internal LEJFFFDIHEO MEEDMDMIPFM;

	[CompilerGenerated]
	private RectTransform NLHILBLILJG__BackingField;

	public RectTransform OFMOPAJIEJF
	{
		[CompilerGenerated]
		get
		{
			return NLHILBLILJG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLHILBLILJG__BackingField = value;
		}
	}

	public AJMHJCDCOGL LCEHLPICPCJ => LDONGFEPOPE;

	public RectTransform CPBCCELOMJJ => IAOGLLPHLGP;

	public LEJFFFDIHEO GOLAOIABNFD(string EFAOABPGIJN)
	{
		return ODABMLGKIBL(EFAOABPGIJN, 20);
	}

	public LEJFFFDIHEO GPCAEFFCAME(Sprite IFECOKPIPNB, float MICLJJNHJEA)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Icon", IAOGLLPHLGP, FOILLLMNMHF: true, BBPHIDJDMJC: false);
		lEJFFFDIHEO.FHOHKHLGAMM(MICLJJNHJEA, MICLJJNHJEA);
		lEJFFFDIHEO.CGGDBKDMMPF.sprite = IFECOKPIPNB;
		lEJFFFDIHEO.CGGDBKDMMPF.preserveAspect = true;
		lEJFFFDIHEO.CGGDBKDMMPF.enabled = IFECOKPIPNB != null;
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	private void HBADCEFODGB(LEJFFFDIHEO NMHIDLMLBHE)
	{
		if (!ECLNEBJBDGN)
		{
			if (MEEDMDMIPFM == null && FBMNLPLJCII.Count == 0)
			{
				MEEDMDMIPFM = NMHIDLMLBHE;
			}
			if (FBMNLPLJCII.Count > 0)
			{
				FBMNLPLJCII.Peek().LDLOOKIHCMO(NMHIDLMLBHE);
			}
		}
	}

	public LEJFFFDIHEO ODABMLGKIBL(string EFAOABPGIJN, int JANPGDKKKIN, Color DEMILDDLMBN, Func<string> NEBONKLGHPI)
	{
		LEJFFFDIHEO lEJFFFDIHEO = ODABMLGKIBL(EFAOABPGIJN, JANPGDKKKIN, DEMILDDLMBN);
		if (NEBONKLGHPI != null)
		{
			lEJFFFDIHEO.AMGEEMKONGM.AddComponent<UITextSync>().LPGHBBNLIFA(lEJFFFDIHEO.ODABMLGKIBL, NEBONKLGHPI);
		}
		return lEJFFFDIHEO;
	}

	internal PDKKCMKOBFH(RuntimeCharacterTimelineTestUIManager EIPIMJNNHOG, RectTransform IIHMKDNGOAA, bool PKILOEAGIBG, float CIOGKNEJEEA = 0f)
	{
		JCHMDFLIJAF = EIPIMJNNHOG;
		IAOGLLPHLGP = IIHMKDNGOAA;
		HAIBBIIIGBI = PKILOEAGIBG;
		OFMOPAJIEJF = IIHMKDNGOAA;
		CAIMOOKJPFN = CIOGKNEJEEA;
	}

	public void OBBAHOMKLNP()
	{
		if (HAIBBIIIGBI && JCHMDFLIJAF != null)
		{
			JCHMDFLIJAF.NFEPNFKPKKJ();
		}
	}

	public LEJFFFDIHEO DBNEFOPCMLM(float KLCPEBDGJAM)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Spacer", IAOGLLPHLGP, FOILLLMNMHF: false, BBPHIDJDMJC: false);
		lEJFFFDIHEO.FHOHKHLGAMM(0f, KLCPEBDGJAM);
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	public LEJFFFDIHEO NEJFFKHNOIK(string NKBLLIDEIHL, Sprite HJANMMINPGN, float MICLJJNHJEA, bool AEGBDPPNNHC, Action FAPMMFAGJFE)
	{
		LEJFFFDIHEO lEJFFFDIHEO = EFDKONBCKGP(NKBLLIDEIHL, FAPMMFAGJFE, TextAlignmentOptions.Center, 0f, HJANMMINPGN);
		lEJFFFDIHEO.FHOHKHLGAMM(MICLJJNHJEA, MICLJJNHJEA);
		if (lEJFFFDIHEO.JBLBDHAHGEC != null)
		{
			RectTransform kLHFEKGGHDN = lEJFFFDIHEO.JBLBDHAHGEC.KLHFEKGGHDN;
			kLHFEKGGHDN.anchorMin = new Vector2(0.5f, 0.5f);
			kLHFEKGGHDN.anchorMax = new Vector2(0.5f, 0.5f);
			kLHFEKGGHDN.pivot = new Vector2(0.5f, 0.5f);
			kLHFEKGGHDN.sizeDelta = new Vector2(MICLJJNHJEA - 22f, MICLJJNHJEA - 22f);
			kLHFEKGGHDN.anchoredPosition = new Vector2(0f, 8f);
		}
		if (lEJFFFDIHEO.GBOIIGCIENC != null)
		{
			RectTransform kLHFEKGGHDN2 = lEJFFFDIHEO.GBOIIGCIENC.KLHFEKGGHDN;
			kLHFEKGGHDN2.anchorMin = new Vector2(0f, 0f);
			kLHFEKGGHDN2.anchorMax = new Vector2(1f, 0f);
			kLHFEKGGHDN2.pivot = new Vector2(0.5f, 0f);
			kLHFEKGGHDN2.sizeDelta = new Vector2(-6f, 16f);
			kLHFEKGGHDN2.anchoredPosition = new Vector2(0f, 2f);
		}
		if (AEGBDPPNNHC)
		{
			lEJFFFDIHEO.PKOLECOIGEK(GFHFGNBNGKC.EGMKEHBDOOF, GFHFGNBNGKC.EGMKEHBDOOF, 5, 0);
		}
		return lEJFFFDIHEO;
	}

	public LEJFFFDIHEO EFDKONBCKGP(string NKBLLIDEIHL, Action FAPMMFAGJFE, TextAlignmentOptions AFFHHDKCOLM = TextAlignmentOptions.Center, float BJFFANCPAAL = 0f, Sprite HJANMMINPGN = null)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Button", IAOGLLPHLGP, FOILLLMNMHF: true, BBPHIDJDMJC: false);
		lEJFFFDIHEO.PKOLECOIGEK(LDONGFEPOPE.PKOLECOIGEK, LDONGFEPOPE.CDMJDHGJKLE, LDONGFEPOPE.EAEOCKOMKAO, LDONGFEPOPE.GKJHBLMNMOA);
		lEJFFFDIHEO.LFOBCGNGCPB(FAPMMFAGJFE);
		float num = BJFFANCPAAL;
		if (HJANMMINPGN != null)
		{
			float num2 = 22f;
			LEJFFFDIHEO lEJFFFDIHEO2 = new LEJFFFDIHEO("Icon", lEJFFFDIHEO.KLHFEKGGHDN, FOILLLMNMHF: true, BBPHIDJDMJC: false);
			lEJFFFDIHEO2.KLHFEKGGHDN.anchorMin = new Vector2(0f, 0.5f);
			lEJFFFDIHEO2.KLHFEKGGHDN.anchorMax = new Vector2(0f, 0.5f);
			lEJFFFDIHEO2.KLHFEKGGHDN.pivot = new Vector2(0f, 0.5f);
			lEJFFFDIHEO2.KLHFEKGGHDN.sizeDelta = new Vector2(num2, num2);
			lEJFFFDIHEO2.KLHFEKGGHDN.anchoredPosition = new Vector2((BJFFANCPAAL > 0f) ? BJFFANCPAAL : 6f, 0f);
			lEJFFFDIHEO2.CGGDBKDMMPF.sprite = HJANMMINPGN;
			lEJFFFDIHEO2.CGGDBKDMMPF.preserveAspect = true;
			lEJFFFDIHEO.JBLBDHAHGEC = lEJFFFDIHEO2;
			num += num2 + 4f;
		}
		LEJFFFDIHEO lEJFFFDIHEO3 = new LEJFFFDIHEO("Label", lEJFFFDIHEO.KLHFEKGGHDN, FOILLLMNMHF: false, BBPHIDJDMJC: true);
		lEJFFFDIHEO3.CNKNDIFCNKF();
		lEJFFFDIHEO3.MEGBENKDIPG(NKBLLIDEIHL, LDONGFEPOPE.OLOLAFLOAEM, LDONGFEPOPE.JMINAJFPGHL, AFFHHDKCOLM);
		if (num > 0f && lEJFFFDIHEO3.ODABMLGKIBL != null)
		{
			lEJFFFDIHEO3.ODABMLGKIBL.margin = new Vector4(num, 0f, BJFFANCPAAL, 0f);
		}
		lEJFFFDIHEO.HBGMFPIEBEO = Mathf.Max(lEJFFFDIHEO3.AJEJFOILEOG(LDONGFEPOPE.OLOLAFLOAEM) + num + BJFFANCPAAL, 64f);
		lEJFFFDIHEO.GBOIIGCIENC = lEJFFFDIHEO3;
		lEJFFFDIHEO.EIDIBPDDAPG = 28f;
		lEJFFFDIHEO.NJDJJBBAIAM = true;
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	public IDisposable HEJPILMKMAL(float FGCMPAFPBJP = 0f, float KLCPEBDGJAM = 0f, bool GMMOMGEMNBG = false)
	{
		return new ICPNNLGDPIM(this, LOAIICGOGCJ: true, FGCMPAFPBJP, KLCPEBDGJAM, GMMOMGEMNBG);
	}

	public IDisposable CPKMPFHDBDO(float KLCPEBDGJAM, bool PMPFKPHJBBP = true, float MKEMAJFGGCH = 0f, Action<float> JDKBFNLOEIK = null, Action<RectTransform, RectTransform> FLHJDGIHEFM = null)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Scroll", IAOGLLPHLGP, FOILLLMNMHF: true, BBPHIDJDMJC: false);
		lEJFFFDIHEO.FHOHKHLGAMM(0f, KLCPEBDGJAM);
		if (PMPFKPHJBBP)
		{
			lEJFFFDIHEO.PKOLECOIGEK(LDONGFEPOPE.PKOLECOIGEK, LDONGFEPOPE.CDMJDHGJKLE, LDONGFEPOPE.EAEOCKOMKAO, LDONGFEPOPE.GKJHBLMNMOA);
		}
		else
		{
			lEJFFFDIHEO.PKOLECOIGEK(NIJCKENBIHJ, NIJCKENBIHJ, LDONGFEPOPE.EAEOCKOMKAO, 0);
		}
		lEJFFFDIHEO.AMGEEMKONGM.AddComponent<RectMask2D>();
		UIScrollArea uIScrollArea = lEJFFFDIHEO.AMGEEMKONGM.AddComponent<UIScrollArea>();
		HBADCEFODGB(lEJFFFDIHEO);
		if (FBMNLPLJCII.Count == 0)
		{
			NDCKDMIDAJH(lEJFFFDIHEO, LDONGFEPOPE.LPLBCMMCIGL);
		}
		RectTransform rectTransform = (RectTransform)new GameObject("Content", typeof(RectTransform))
		{
			layer = lEJFFFDIHEO.AMGEEMKONGM.layer
		}.transform;
		rectTransform.SetParent(lEJFFFDIHEO.KLHFEKGGHDN, worldPositionStays: false);
		rectTransform.anchorMin = new Vector2(0f, 1f);
		rectTransform.anchorMax = new Vector2(1f, 1f);
		rectTransform.pivot = new Vector2(0.5f, 1f);
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		rectTransform.anchoredPosition = Vector2.zero;
		rectTransform.sizeDelta = Vector2.zero;
		RectTransform iAOGLLPHLGP = IAOGLLPHLGP;
		IAOGLLPHLGP = rectTransform;
		bool eCLNEBJBDGN = ECLNEBJBDGN;
		ECLNEBJBDGN = true;
		ICPNNLGDPIM iCPNNLGDPIM = new ICPNNLGDPIM(this, LOAIICGOGCJ: true, 0f, 0f, GMMOMGEMNBG: false);
		ECLNEBJBDGN = eCLNEBJBDGN;
		iCPNNLGDPIM.KLHFEKGGHDN.anchorMin = new Vector2(0f, 1f);
		iCPNNLGDPIM.KLHFEKGGHDN.anchorMax = new Vector2(1f, 1f);
		iCPNNLGDPIM.KLHFEKGGHDN.pivot = new Vector2(0.5f, 1f);
		iCPNNLGDPIM.KLHFEKGGHDN.anchoredPosition = Vector2.zero;
		uIScrollArea.LPGHBBNLIFA(lEJFFFDIHEO.KLHFEKGGHDN, rectTransform, MKEMAJFGGCH, JDKBFNLOEIK);
		FLHJDGIHEFM?.Invoke(lEJFFFDIHEO.KLHFEKGGHDN, rectTransform);
		return new ODGPGPMGCGF(this, iAOGLLPHLGP, iCPNNLGDPIM, uIScrollArea, rectTransform, MKEMAJFGGCH);
	}

	internal static void NDCKDMIDAJH(LEJFFFDIHEO NMHIDLMLBHE, float POGFAPOBIHG)
	{
		NMHIDLMLBHE.KLHFEKGGHDN.anchorMin = new Vector2(0f, 1f);
		NMHIDLMLBHE.KLHFEKGGHDN.anchorMax = new Vector2(1f, 1f);
		NMHIDLMLBHE.KLHFEKGGHDN.pivot = new Vector2(0.5f, 1f);
		NMHIDLMLBHE.KLHFEKGGHDN.sizeDelta = new Vector2((0f - POGFAPOBIHG) * 2f, NMHIDLMLBHE.KLHFEKGGHDN.sizeDelta.y);
		NMHIDLMLBHE.KLHFEKGGHDN.anchoredPosition = new Vector2(0f, NMHIDLMLBHE.KLHFEKGGHDN.anchoredPosition.y);
	}

	public IDisposable APKANOENDKA(Action<AJMHJCDCOGL> GHMDDJNJGPG)
	{
		return new DNMGAIHNOPM(this, GHMDDJNJGPG);
	}

	public unsafe LEJFFFDIHEO JLGEDILCNOB()
	{
		using (APKANOENDKA((AJMHJCDCOGL st) =>
		{
			//IL_0004: Invalid comparison between I4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)(*(ushort*)(nint)/*Error near IL_0003: Stack underflow*/) < (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(long*)(nint)/*Error near IL_0007: Stack underflow*/;
			_ = 0;
			/*Error near IL_0008: Unknown opcode: 0xC7*/;
		}))
		{
			return IFGFPEEOAAO(0f, 1f);
		}
	}

	public void FEHIJELCCGI(int CCFNJIAIHMB, int OMAMMEBJIGF, float HPFIIAAENEO, float EGALDDHOONF, Action<int> GMHHKBNKMBD)
	{
		if (CCFNJIAIHMB <= 0 || OMAMMEBJIGF <= 0)
		{
			return;
		}
		for (int i = 0; i < CCFNJIAIHMB; i += OMAMMEBJIGF)
		{
			using (KNMOONJHJPI(0f, HPFIIAAENEO))
			{
				for (int j = i; j < i + OMAMMEBJIGF && j < CCFNJIAIHMB; j++)
				{
					GMHHKBNKMBD(j);
				}
			}
			DBNEFOPCMLM(EGALDDHOONF);
		}
	}

	public LEJFFFDIHEO ODABMLGKIBL(string EFAOABPGIJN, int JANPGDKKKIN = 0, Color? DEMILDDLMBN = null)
	{
		int num = ((JANPGDKKKIN > 0) ? JANPGDKKKIN : LDONGFEPOPE.OLOLAFLOAEM);
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Text", IAOGLLPHLGP, FOILLLMNMHF: false, BBPHIDJDMJC: true);
		lEJFFFDIHEO.MEGBENKDIPG(EFAOABPGIJN, num, DEMILDDLMBN ?? LDONGFEPOPE.JMINAJFPGHL, TextAlignmentOptions.Left);
		lEJFFFDIHEO.HBGMFPIEBEO = lEJFFFDIHEO.AJEJFOILEOG(num);
		lEJFFFDIHEO.EIDIBPDDAPG = (float)num * 1.6f;
		lEJFFFDIHEO.NJDJJBBAIAM = true;
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	public LEJFFFDIHEO BEIFIPMNHPA(INMFMEFPLDH MPAEEPBKAFK, float FGCMPAFPBJP = 0f, float KLCPEBDGJAM = 0f, bool GMMOMGEMNBG = false)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("SubPanel", IAOGLLPHLGP, GMMOMGEMNBG, BBPHIDJDMJC: false);
		if (GMMOMGEMNBG)
		{
			lEJFFFDIHEO.PKOLECOIGEK(LDONGFEPOPE.PKOLECOIGEK, LDONGFEPOPE.CDMJDHGJKLE, LDONGFEPOPE.EAEOCKOMKAO, LDONGFEPOPE.GKJHBLMNMOA);
		}
		lEJFFFDIHEO.FHOHKHLGAMM(FGCMPAFPBJP, KLCPEBDGJAM);
		HBADCEFODGB(lEJFFFDIHEO);
		float cIOGKNEJEEA = ((FGCMPAFPBJP > 0f) ? FGCMPAFPBJP : ANCELHPMBAL());
		PDKKCMKOBFH pDKKCMKOBFH = new PDKKCMKOBFH(JCHMDFLIJAF, lEJFFFDIHEO.KLHFEKGGHDN, PKILOEAGIBG: false, cIOGKNEJEEA);
		using (pDKKCMKOBFH.APKANOENDKA((AJMHJCDCOGL st) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ > /*Error near IL_0012: ldloc 199 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}))
		{
			using (pDKKCMKOBFH.HEJPILMKMAL())
			{
				MPAEEPBKAFK.LCDPGLOIAGK(pDKKCMKOBFH);
			}
		}
		pDKKCMKOBFH.HCDNCNAOHCF();
		if (KLCPEBDGJAM <= 0f && pDKKCMKOBFH.MEEDMDMIPFM != null)
		{
			lEJFFFDIHEO.EIDIBPDDAPG = pDKKCMKOBFH.MEEDMDMIPFM.EIDIBPDDAPG;
			lEJFFFDIHEO.JBBOHAIBAIC();
		}
		return lEJFFFDIHEO;
	}

	private float ANCELHPMBAL()
	{
		if (FBMNLPLJCII.Count > 0)
		{
			return FBMNLPLJCII.Peek().HEFGPFHEHCH;
		}
		return CAIMOOKJPFN;
	}

	public JGLPGNCALJA BPAFMCOEENE(string NALCKFGODDJ, Sprite EIPCIGDHAKB, IList<string> EGDBNFCGDDA, IList<Sprite> GGLECCBNDAP, int FNABKCDNAAD, Action<int> APPJLJHDCIE)
	{
		MOEKFLIHNCJ CS_0024_003C_003E8__locals4 = new MOEKFLIHNCJ();
		CS_0024_003C_003E8__locals4.dropdown = null;
		LEJFFFDIHEO lEJFFFDIHEO;
		using (ELAKAENEKKJ())
		{
			lEJFFFDIHEO = EFDKONBCKGP(NALCKFGODDJ + " ▼", () =>
			{
				CS_0024_003C_003E8__locals4.dropdown.IBPDCPJCJML();
			}, TextAlignmentOptions.Left, 8f, EIPCIGDHAKB);
		}
		lEJFFFDIHEO.FHOHKHLGAMM(320f, lEJFFFDIHEO.EIDIBPDDAPG);
		CS_0024_003C_003E8__locals4.dropdown = new JGLPGNCALJA(lEJFFFDIHEO, EGDBNFCGDDA, GGLECCBNDAP, FNABKCDNAAD, APPJLJHDCIE, OFMOPAJIEJF);
		return CS_0024_003C_003E8__locals4.dropdown;
	}

	private IDisposable ELAKAENEKKJ()
	{
		return APKANOENDKA((AJMHJCDCOGL st) =>
		{
			st.PKOLECOIGEK = GFHFGNBNGKC.HFMCDDPKIHL;
		});
	}

	public unsafe LEJFFFDIHEO LIELPGJGMMN(float DPFPGBEJCDM = 1f)
	{
		using (APKANOENDKA((AJMHJCDCOGL st) =>
		{
			//IL_0004: Invalid comparison between I4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)(*(ushort*)(nint)/*Error near IL_0003: Stack underflow*/) < (int)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(long*)(nint)/*Error near IL_0007: Stack underflow*/;
			_ = 0;
			/*Error near IL_0008: Unknown opcode: 0xC7*/;
		}))
		{
			return IFGFPEEOAAO(DPFPGBEJCDM);
		}
	}

	public void FEIICBGIENJ(HDAEODGPAGK MPAEEPBKAFK, Action LBICNHFEIDA = null)
	{
		if (JCHMDFLIJAF != null)
		{
			JCHMDFLIJAF.FEIICBGIENJ(MPAEEPBKAFK, LBICNHFEIDA);
		}
	}

	public LEJFFFDIHEO BKALOLICHLB(string IMBDBDFDNLH, Action<string> HFKLDPGBDIK, float FGCMPAFPBJP = 0f, string LPFCFCPOCMH = null, bool NBLHLBOKNHI = false, Func<string> NEBONKLGHPI = null)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("InputField", IAOGLLPHLGP, FOILLLMNMHF: false, BBPHIDJDMJC: false);
		lEJFFFDIHEO.FHOHKHLGAMM((FGCMPAFPBJP > 0f) ? FGCMPAFPBJP : 320f, 24f);
		TMP_InputField jGKAHBPHPFO = GBLIKJEFNMK.BLBJIGAMKKL(lEJFFFDIHEO.KLHFEKGGHDN, IMBDBDFDNLH, LDONGFEPOPE.JMINAJFPGHL, LDONGFEPOPE.OLOLAFLOAEM, HFKLDPGBDIK, LPFCFCPOCMH, NBLHLBOKNHI);
		if (NEBONKLGHPI != null)
		{
			lEJFFFDIHEO.AMGEEMKONGM.AddComponent<UIInputSync>().LPGHBBNLIFA(jGKAHBPHPFO, NEBONKLGHPI);
		}
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	public LEJFFFDIHEO IHMCNCEOPEE(string NKBLLIDEIHL, float AHODKMPDNEP, float HIDMHKCBMGC, float IMBDBDFDNLH, Action<float> JBFIEGDMDHP, Func<float> NEBONKLGHPI = null)
	{
		GDAKHCDHNHO CS_0024_003C_003E8__locals9 = new GDAKHCDHNHO();
		CS_0024_003C_003E8__locals9.label = NKBLLIDEIHL;
		CS_0024_003C_003E8__locals9.onChanged = JBFIEGDMDHP;
		CS_0024_003C_003E8__locals9.caption = ODABMLGKIBL($"{CS_0024_003C_003E8__locals9.label} {IMBDBDFDNLH:0.#}", 12, GFHFGNBNGKC.IIKACOPPOAI);
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Slider", IAOGLLPHLGP, FOILLLMNMHF: false, BBPHIDJDMJC: false);
		lEJFFFDIHEO.FHOHKHLGAMM(0f, 20f);
		Slider slider = GBLIKJEFNMK.MBGAKCOIGPA(lEJFFFDIHEO.KLHFEKGGHDN, AHODKMPDNEP, HIDMHKCBMGC, IMBDBDFDNLH, (float v) =>
		{
			if (CS_0024_003C_003E8__locals9.caption.ODABMLGKIBL != null)
			{
				CS_0024_003C_003E8__locals9.caption.ODABMLGKIBL.text = $"{CS_0024_003C_003E8__locals9.label} {v:0.#}";
			}
			if (CS_0024_003C_003E8__locals9.onChanged != null)
			{
				CS_0024_003C_003E8__locals9.onChanged(v);
			}
		});
		if (NEBONKLGHPI != null)
		{
			slider.gameObject.AddComponent<UISliderSync>().LPGHBBNLIFA(slider, NEBONKLGHPI);
		}
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	public LEJFFFDIHEO IFGFPEEOAAO(float FGCMPAFPBJP = 0f, float KLCPEBDGJAM = 0f)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Panel", IAOGLLPHLGP, FOILLLMNMHF: true, BBPHIDJDMJC: false);
		lEJFFFDIHEO.FHOHKHLGAMM(FGCMPAFPBJP, KLCPEBDGJAM);
		lEJFFFDIHEO.PKOLECOIGEK(LDONGFEPOPE.PKOLECOIGEK, LDONGFEPOPE.CDMJDHGJKLE, LDONGFEPOPE.EAEOCKOMKAO, LDONGFEPOPE.GKJHBLMNMOA);
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	public IDisposable KNMOONJHJPI(float FGCMPAFPBJP = 0f, float KLCPEBDGJAM = 0f, bool GMMOMGEMNBG = false)
	{
		return new ICPNNLGDPIM(this, LOAIICGOGCJ: false, FGCMPAFPBJP, KLCPEBDGJAM, GMMOMGEMNBG);
	}

	public LEJFFFDIHEO IBPDCPJCJML(string NKBLLIDEIHL, bool KAMOOMIPGHD, Action<bool> JBFIEGDMDHP)
	{
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Toggle", IAOGLLPHLGP, FOILLLMNMHF: false, BBPHIDJDMJC: false);
		lEJFFFDIHEO.FHOHKHLGAMM(0f, 22f);
		GBLIKJEFNMK.ODGIMKIEMDE(lEJFFFDIHEO.KLHFEKGGHDN, NKBLLIDEIHL, KAMOOMIPGHD, LDONGFEPOPE.JMINAJFPGHL, LDONGFEPOPE.OLOLAFLOAEM, JBFIEGDMDHP);
		HBADCEFODGB(lEJFFFDIHEO);
		return lEJFFFDIHEO;
	}

	internal void HCDNCNAOHCF()
	{
		if (MEEDMDMIPFM != null && OFMOPAJIEJF != null && !MEEDMDMIPFM.PCBMJIADLBH)
		{
			NDCKDMIDAJH(MEEDMDMIPFM, 0f);
		}
		for (int i = 0; i < BGIANMNHGNP.Count; i++)
		{
			BGIANMNHGNP.get_Item(i).JLMICOGNMBA();
		}
	}
}
