using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public abstract class IIHFENCJAGM
{
	public struct DJPNABPJLNH
	{
		private List<float> CNNHNJDAADI;

		private float KALCLKHNFMC;

		public string EFAOABPGIJN;

		public float DOEAEDOOEGH => KALCLKHNFMC;

		public List<float> PEAJCNPBNPH => CNNHNJDAADI;

		public int CCFNJIAIHMB
		{
			get
			{
				if (CNNHNJDAADI != null)
				{
					return CNNHNJDAADI.Count;
				}
				return 1;
			}
		}

		private Vector2 LDLOOKIHCMO(IIHFENCJAGM OHGNCLJIIIE, Vector2 BLDENLPOKIM, float FGCMPAFPBJP, float NEOOPPGEANC, float KJGKEJJHPEL, List<NIHBKMJAKPI> CMEGDKFJNDL, float KLCPEBDGJAM, ref bool FIHPBCNDOAF)
		{
			if (BLDENLPOKIM.x + FGCMPAFPBJP > NEOOPPGEANC)
			{
				NIHBKMJAKPI nIHBKMJAKPI = CMEGDKFJNDL.BILBGGNPGLN();
				nIHBKMJAKPI.MDLJCPCEJCM = BLDENLPOKIM.x;
				if (FIHPBCNDOAF)
				{
					nIHBKMJAKPI.JNMGEKPDOCF = Mathf.Max(nIHBKMJAKPI.JNMGEKPDOCF, KLCPEBDGJAM);
				}
				BLDENLPOKIM.x = KJGKEJJHPEL + FGCMPAFPBJP;
				CMEGDKFJNDL.Add(new NIHBKMJAKPI(new Vector2(BLDENLPOKIM.x, KLCPEBDGJAM)));
				BLDENLPOKIM.y += KLCPEBDGJAM;
			}
			else
			{
				BLDENLPOKIM.x += FGCMPAFPBJP;
			}
			FIHPBCNDOAF = true;
			return BLDENLPOKIM;
		}

		public Vector2 MCHDLFOLIFB(IIHFENCJAGM OHGNCLJIIIE, Vector2 BLDENLPOKIM, List<NIHBKMJAKPI> CMEGDKFJNDL, float NEOOPPGEANC, float KJGKEJJHPEL, float KLCPEBDGJAM, ILBDMBKPNMG HOLGLJJKALN, float JKGJGFLIAPD, ref bool FIHPBCNDOAF)
		{
			if (BLDENLPOKIM.x != 0f)
			{
				NIHBKMJAKPI nIHBKMJAKPI = CMEGDKFJNDL.BILBGGNPGLN();
				nIHBKMJAKPI.MDLJCPCEJCM = BLDENLPOKIM.x;
				if (FIHPBCNDOAF)
				{
					nIHBKMJAKPI.JNMGEKPDOCF = Mathf.Max(nIHBKMJAKPI.JNMGEKPDOCF, KLCPEBDGJAM);
				}
				BLDENLPOKIM.x = KJGKEJJHPEL;
				BLDENLPOKIM.y += nIHBKMJAKPI.JNMGEKPDOCF;
				FIHPBCNDOAF = false;
				CMEGDKFJNDL.Add(new NIHBKMJAKPI(new Vector2(KJGKEJJHPEL, 0f)));
			}
			if (HOLGLJJKALN != null)
			{
				float LEDKBCLFLEL = 0f;
				while (!HOLGLJJKALN.LELAAMKKANP(BLDENLPOKIM.x, BLDENLPOKIM.y, JKGJGFLIAPD, KLCPEBDGJAM, out LEDKBCLFLEL))
				{
					BLDENLPOKIM.x = LEDKBCLFLEL;
					if (BLDENLPOKIM.x + JKGJGFLIAPD > NEOOPPGEANC)
					{
						BLDENLPOKIM.x = KJGKEJJHPEL;
						CMEGDKFJNDL.Add(new NIHBKMJAKPI(new Vector2(KJGKEJJHPEL, KLCPEBDGJAM)));
						BLDENLPOKIM.y += KLCPEBDGJAM;
					}
				}
			}
			if (CNNHNJDAADI != null)
			{
				for (int i = 0; i < CNNHNJDAADI.Count; i++)
				{
					BLDENLPOKIM = LDLOOKIHCMO(OHGNCLJIIIE, BLDENLPOKIM, CNNHNJDAADI.get_Item(i), NEOOPPGEANC, KJGKEJJHPEL, CMEGDKFJNDL, KLCPEBDGJAM, ref FIHPBCNDOAF);
				}
			}
			else
			{
				BLDENLPOKIM = LDLOOKIHCMO(OHGNCLJIIIE, BLDENLPOKIM, KALCLKHNFMC, NEOOPPGEANC, KJGKEJJHPEL, CMEGDKFJNDL, KLCPEBDGJAM, ref FIHPBCNDOAF);
			}
			CMEGDKFJNDL.BILBGGNPGLN().MDLJCPCEJCM = BLDENLPOKIM.x;
			return BLDENLPOKIM;
		}

		public DJPNABPJLNH(float FGCMPAFPBJP)
		{
			EFAOABPGIJN = string.Empty;
			KALCLKHNFMC = FGCMPAFPBJP;
			CNNHNJDAADI = null;
		}

		public DJPNABPJLNH(List<float> FEFICGLDAAL)
		{
			EFAOABPGIJN = string.Empty;
			CNNHNJDAADI = FEFICGLDAAL;
			KALCLKHNFMC = 0f;
			for (int i = 0; i < CNNHNJDAADI.Count; i++)
			{
				KALCLKHNFMC += FEFICGLDAAL.get_Item(i);
			}
		}

		public override string ToString()
		{
			return $"text:{EFAOABPGIJN} w:{DOEAEDOOEGH}";
		}
	}

	public FGANGLLJFLN AGFOOEIJDHF;

	private float IGJELBJGMIM;

	protected float PGKEACMEAMM;

	public AJIEJDBINKM EBIMMICBLBA = AJIEJDBINKM.Null;

	protected static List<DJPNABPJLNH> NCLALBFDEEI = new List<DJPNABPJLNH>();

	protected bool OOFPKAHMBLL;

	public bool EOIDMMMBIJJ;

	public bool OBMPOCGHBMN;

	public Rect BJCIEKDGDBB;

	public Color PBDOOFDDHFM;

	public CKCADBKLFPD OCFDEGFMFBN = CKCADBKLFPD.Default;

	[CompilerGenerated]
	private object OPHMGDEEFJC__BackingField;

	public Action<IIHFENCJAGM> EKCJKBOBMJC;

	public object KADMGCKFHND
	{
		[CompilerGenerated]
		get
		{
			return OPHMGDEEFJC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OPHMGDEEFJC__BackingField = value;
		}
	}

	public long LHJLGPFDHLL
	{
		get
		{
			long num = 0L;
			if (EOIDMMMBIJJ)
			{
				num = -2147483648L;
			}
			if (OBMPOCGHBMN)
			{
				num += 1073741824;
				num += (byte)BJCIEKDGDBB.xMin << 26;
				num += (byte)BJCIEKDGDBB.xMax << 22;
				num += (byte)BJCIEKDGDBB.yMin << 18;
				num += (byte)BJCIEKDGDBB.yMax << 14;
			}
			return num;
		}
	}

	protected virtual void JONLAGJMGLD(out List<DJPNABPJLNH> PEAJCNPBNPH, float MGKACLJINJA)
	{
		NCLALBFDEEI.Clear();
		NCLALBFDEEI.Add(new DJPNABPJLNH(IBBEGEDOOMP()));
		PEAJCNPBNPH = NCLALBFDEEI;
	}

	public virtual void LEFEMHFPPKA(FIELNDEOJKJ.PALLJGMOBIP EPCMFJADIGC)
	{
		IGJELBJGMIM = EPCMFJADIGC.FIMMHEJBJEB;
		EOIDMMMBIJJ = EPCMFJADIGC.OJMBNIEPHOE;
		OCFDEGFMFBN = EPCMFJADIGC.OCFDEGFMFBN;
		PBDOOFDDHFM = EPCMFJADIGC.MMDKNPEHOJJ;
		OBMPOCGHBMN = EPCMFJADIGC.JIKIEOKAGKL;
		if (EPCMFJADIGC.JIKIEOKAGKL)
		{
			BJCIEKDGDBB = EPCMFJADIGC.MGLICIHLKGH;
		}
		else
		{
			BJCIEKDGDBB.Set(0f, 0f, 0f, 0f);
		}
	}

	public virtual void IPPLJAEKFGE(ref Vector2 FCAMGODHEKP, List<NIHBKMJAKPI> CMEGDKFJNDL, float NEOOPPGEANC, float MGKACLJINJA)
	{
		PGKEACMEAMM = IGJELBJGMIM * MGKACLJINJA;
		JONLAGJMGLD(out var PEAJCNPBNPH, MGKACLJINJA);
		float num = FDHMBFCAHEK();
		NGHEEMOMLDN(ref FCAMGODHEKP.x, NEOOPPGEANC);
		if (PEAJCNPBNPH.Count == 0)
		{
			return;
		}
		ILBDMBKPNMG iLBDMBKPNMG = AGFOOEIJDHF.OMGCMPMJPAC;
		bool FIHPBCNDOAF = false;
		int num2 = 0;
		while (num2 < PEAJCNPBNPH.Count)
		{
			float num3 = PEAJCNPBNPH.get_Item(num2).DOEAEDOOEGH;
			float LEDKBCLFLEL = 0f;
			if (KBEBLHEANKM.LHPJEEKKJCE() && LanguageUtilities.IsLatinLanguage() && PEAJCNPBNPH.get_Item(num2).EFAOABPGIJN == " ")
			{
				float num4 = FCAMGODHEKP.x + num3;
				for (int i = num2 + 1; i < PEAJCNPBNPH.Count && !(PEAJCNPBNPH.get_Item(i).EFAOABPGIJN == " "); i++)
				{
					num4 += PEAJCNPBNPH.get_Item(i).DOEAEDOOEGH;
				}
				if (num4 > NEOOPPGEANC)
				{
					FCAMGODHEKP.x = NEOOPPGEANC - num3 - 1f;
				}
			}
			if (FCAMGODHEKP.x + num3 > NEOOPPGEANC)
			{
				FCAMGODHEKP = PEAJCNPBNPH.get_Item(num2).MCHDLFOLIFB(this, FCAMGODHEKP, CMEGDKFJNDL, NEOOPPGEANC, PGKEACMEAMM, num, iLBDMBKPNMG, num3, ref FIHPBCNDOAF);
				num2++;
			}
			else if (iLBDMBKPNMG != null && !iLBDMBKPNMG.LELAAMKKANP(FCAMGODHEKP.x, FCAMGODHEKP.y, num3, num, out LEDKBCLFLEL))
			{
				FCAMGODHEKP.x = LEDKBCLFLEL;
			}
			else
			{
				FCAMGODHEKP.x += num3;
				FIHPBCNDOAF = true;
				num2++;
			}
		}
		NIHBKMJAKPI nIHBKMJAKPI = CMEGDKFJNDL.BILBGGNPGLN();
		nIHBKMJAKPI.MDLJCPCEJCM = FCAMGODHEKP.x;
		nIHBKMJAKPI.JNMGEKPDOCF = Mathf.Max(num, nIHBKMJAKPI.JNMGEKPDOCF);
		if (OOFPKAHMBLL)
		{
			CMEGDKFJNDL.Add(new NIHBKMJAKPI(Vector2.zero));
			FCAMGODHEKP.y += num;
			FCAMGODHEKP.x = PGKEACMEAMM;
		}
	}

	protected abstract void MOFPHGPGKND();

	public void GGIOCLHMGOO(bool ODKPJDPIGOE)
	{
		OOFPKAHMBLL = ODKPJDPIGOE;
	}

	public virtual void GGMBBFPLMHH(FGANGLLJFLN BPHHALPPCME, AJIEJDBINKM IBOJCACMDJD)
	{
		OOFPKAHMBLL = false;
		AGFOOEIJDHF = BPHHALPPCME;
		EBIMMICBLBA = IBOJCACMDJD;
		IGJELBJGMIM = 0f;
	}

	public virtual void APMPKCCHNPN()
	{
	}

	public abstract float IBBEGEDOOMP();

	public void GCOIBHGFMOC()
	{
		PBDOOFDDHFM = Color.white;
		OOFPKAHMBLL = false;
		AGFOOEIJDHF = null;
		EBIMMICBLBA = AJIEJDBINKM.Null;
		EOIDMMMBIJJ = false;
		OBMPOCGHBMN = false;
		BJCIEKDGDBB.Set(0f, 0f, 0f, 0f);
		KADMGCKFHND = null;
		MOFPHGPGKND();
		if (EKCJKBOBMJC != null)
		{
			EKCJKBOBMJC(this);
			EKCJKBOBMJC = null;
		}
	}

	public abstract float FDHMBFCAHEK();

	protected static float DPBGPKPCBOL(FGANGLLJFLN AGFOOEIJDHF, AJIEJDBINKM EBIMMICBLBA, float NEOOPPGEANC, float CMGCKPNONMI, float KJGKEJJHPEL)
	{
		if (EBIMMICBLBA == AJIEJDBINKM.Null)
		{
			EBIMMICBLBA = AGFOOEIJDHF.BFJLIJLCNDM;
		}
		float result = 0f;
		switch (EBIMMICBLBA)
		{
		case AJIEJDBINKM.UpperRight:
		case AJIEJDBINKM.MiddleRight:
		case AJIEJDBINKM.LowerRight:
			result = NEOOPPGEANC - CMGCKPNONMI;
			break;
		case AJIEJDBINKM.UpperLeft:
		case AJIEJDBINKM.MiddleLeft:
		case AJIEJDBINKM.LowerLeft:
			result = KJGKEJJHPEL;
			break;
		case AJIEJDBINKM.UpperCenter:
		case AJIEJDBINKM.MiddleCenter:
		case AJIEJDBINKM.LowerCenter:
			result = (NEOOPPGEANC - CMGCKPNONMI) / 2f;
			break;
		}
		return result;
	}

	public abstract void DILPHDJAIMG(float NEOOPPGEANC, DFFIGFFNPIC MFEGNJHOFCM, ref float MDLJCPCEJCM, ref uint LCPDOKBEDEK, List<NIHBKMJAKPI> CMEGDKFJNDL, float AIJEGINEDJP, float FFEENLBCEIF);

	public virtual void PPILHJNHNNK()
	{
	}

	protected virtual void NGHEEMOMLDN(ref float MDLJCPCEJCM, float NEOOPPGEANC)
	{
	}

	public bool EFHNDKHKEBN()
	{
		return OOFPKAHMBLL;
	}
}
