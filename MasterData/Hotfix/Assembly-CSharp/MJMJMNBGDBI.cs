using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class MJMJMNBGDBI : IIHFENCJAGM
{
	private struct KEPBJFAINBB
	{
		public DFFIGFFNPIC MFEGNJHOFCM;

		public float MDLJCPCEJCM;

		public uint LCPDOKBEDEK;

		public List<NIHBKMJAKPI> CMEGDKFJNDL;

		public AJIEJDBINKM FJDOMPNANNC;

		public float AIJEGINEDJP;

		public float FFEENLBCEIF;

		public StringBuilder NLPHAFMBOPM;

		public float MGKACLJINJA;

		private Vector2 COEMJGJPAEK;

		private float JKCIGILAKCM;

		private MJMJMNBGDBI NMHIDLMLBHE;

		private float NEOOPPGEANC;

		private float MKKFDCHMDDK;

		public void GGNNEMEMGOE(MJMJMNBGDBI OHGNCLJIIIE, float KJGKEJJHPEL)
		{
			NMHIDLMLBHE = OHGNCLJIIIE;
			COEMJGJPAEK = new Vector2(MDLJCPCEJCM + AIJEGINEDJP, FFEENLBCEIF);
			for (int i = 0; i < LCPDOKBEDEK; i++)
			{
				COEMJGJPAEK.y += CMEGDKFJNDL.get_Item(i).JNMGEKPDOCF;
			}
			if (NEOOPPGEANC == 0f)
			{
				return;
			}
			JKCIGILAKCM = IIHFENCJAGM.DPBGPKPCBOL(OHGNCLJIIIE.AGFOOEIJDHF, FJDOMPNANNC, NEOOPPGEANC, CMEGDKFJNDL.get_Item((int)LCPDOKBEDEK).MDLJCPCEJCM, 0f);
			MKKFDCHMDDK = NMHIDLMLBHE.FDHMBFCAHEK();
			NLPHAFMBOPM.Remove(0, NLPHAFMBOPM.Length);
			ILBDMBKPNMG iLBDMBKPNMG = OHGNCLJIIIE.AGFOOEIJDHF.OMGCMPMJPAC;
			int num = 0;
			float LEDKBCLFLEL = 0f;
			for (int j = 0; j < NMHIDLMLBHE.NGFHDJGIJMC.Count; j++)
			{
				DJPNABPJLNH dJPNABPJLNH = NMHIDLMLBHE.NGFHDJGIJMC.get_Item(j);
				float num2 = dJPNABPJLNH.DOEAEDOOEGH;
				if (KBEBLHEANKM.LHPJEEKKJCE() && LanguageUtilities.IsLatinLanguage() && dJPNABPJLNH.EFAOABPGIJN == " ")
				{
					float num3 = MDLJCPCEJCM + num2;
					for (int k = j + 1; k < NMHIDLMLBHE.NGFHDJGIJMC.Count && !(NMHIDLMLBHE.NGFHDJGIJMC.get_Item(k).EFAOABPGIJN == " "); k++)
					{
						num3 += NMHIDLMLBHE.NGFHDJGIJMC.get_Item(k).DOEAEDOOEGH;
					}
					if (num3 > NEOOPPGEANC)
					{
						MDLJCPCEJCM = NEOOPPGEANC - num2 - 1f;
					}
				}
				if (MDLJCPCEJCM + num2 > NEOOPPGEANC)
				{
					if (MDLJCPCEJCM != 0f)
					{
						CKOOCDHBGEC(HMHGLMHMOEN: true, iLBDMBKPNMG, KJGKEJJHPEL);
					}
					if (dJPNABPJLNH.PEAJCNPBNPH == null)
					{
						if (MDLJCPCEJCM + dJPNABPJLNH.DOEAEDOOEGH > NEOOPPGEANC)
						{
							CKOOCDHBGEC(HMHGLMHMOEN: true, iLBDMBKPNMG, KJGKEJJHPEL);
							continue;
						}
						MDLJCPCEJCM += dJPNABPJLNH.DOEAEDOOEGH;
						NLPHAFMBOPM.Append(NMHIDLMLBHE.ABAIBHOCALF.get_Chars(num++));
						continue;
					}
					int num4 = 0;
					while (num4 < dJPNABPJLNH.PEAJCNPBNPH.Count)
					{
						if (MDLJCPCEJCM != 0f && MDLJCPCEJCM + dJPNABPJLNH.PEAJCNPBNPH.get_Item(num4) > NEOOPPGEANC)
						{
							CKOOCDHBGEC(HMHGLMHMOEN: true, iLBDMBKPNMG, KJGKEJJHPEL);
							continue;
						}
						MDLJCPCEJCM += dJPNABPJLNH.PEAJCNPBNPH.get_Item(num4);
						NLPHAFMBOPM.Append(NMHIDLMLBHE.ABAIBHOCALF.get_Chars(num++));
						num4++;
					}
				}
				else if (!iLBDMBKPNMG.LELAAMKKANP(MDLJCPCEJCM, COEMJGJPAEK.y, num2, MKKFDCHMDDK, out LEDKBCLFLEL))
				{
					CKOOCDHBGEC(HMHGLMHMOEN: false, iLBDMBKPNMG, KJGKEJJHPEL);
					MDLJCPCEJCM = LEDKBCLFLEL;
					COEMJGJPAEK.x = LEDKBCLFLEL;
					j--;
				}
				else
				{
					int num5 = dJPNABPJLNH.CCFNJIAIHMB;
					NLPHAFMBOPM.Append(NMHIDLMLBHE.ABAIBHOCALF.Substring(num, num5));
					num += num5;
					MDLJCPCEJCM += num2;
				}
			}
			if (NLPHAFMBOPM.Length != 0)
			{
				CKOOCDHBGEC(HMHGLMHMOEN: false, iLBDMBKPNMG, KJGKEJJHPEL);
			}
			if (NMHIDLMLBHE.OOFPKAHMBLL)
			{
				LCPDOKBEDEK++;
				MDLJCPCEJCM = KJGKEJJHPEL;
			}
		}

		public KEPBJFAINBB(float NEOOPPGEANC, DFFIGFFNPIC MFEGNJHOFCM, float MDLJCPCEJCM, uint LCPDOKBEDEK, List<NIHBKMJAKPI> CMEGDKFJNDL, AJIEJDBINKM FJDOMPNANNC, float AIJEGINEDJP, float FFEENLBCEIF, StringBuilder NLPHAFMBOPM)
		{
			this.NEOOPPGEANC = NEOOPPGEANC;
			this.MFEGNJHOFCM = MFEGNJHOFCM;
			this.MDLJCPCEJCM = MDLJCPCEJCM;
			this.LCPDOKBEDEK = LCPDOKBEDEK;
			this.CMEGDKFJNDL = CMEGDKFJNDL;
			this.FJDOMPNANNC = FJDOMPNANNC;
			this.AIJEGINEDJP = AIJEGINEDJP;
			this.FFEENLBCEIF = FFEENLBCEIF;
			MGKACLJINJA = 1f;
			JKCIGILAKCM = 0f;
			COEMJGJPAEK = Vector2.zero;
			NMHIDLMLBHE = null;
			MKKFDCHMDDK = 0f;
			this.NLPHAFMBOPM = NLPHAFMBOPM;
		}

		private void CKOOCDHBGEC(bool HMHGLMHMOEN, ILBDMBKPNMG OMGCMPMJPAC, float KJGKEJJHPEL)
		{
			if (NLPHAFMBOPM.Length != 0)
			{
				NIHBKMJAKPI ePKAPFGDHLC = CMEGDKFJNDL.get_Item((int)LCPDOKBEDEK);
				Rect oDKMBEEDKME = new Rect(COEMJGJPAEK.x + JKCIGILAKCM, COEMJGJPAEK.y, MDLJCPCEJCM - COEMJGJPAEK.x + AIJEGINEDJP, NMHIDLMLBHE.FDHMBFCAHEK());
				MFEGNJHOFCM.HBBELCOIJFF(ePKAPFGDHLC, NMHIDLMLBHE, NLPHAFMBOPM.ToString(), oDKMBEEDKME);
				NLPHAFMBOPM.Remove(0, NLPHAFMBOPM.Length);
			}
			if (HMHGLMHMOEN)
			{
				LCPDOKBEDEK++;
				MDLJCPCEJCM = KJGKEJJHPEL;
				COEMJGJPAEK.x = AIJEGINEDJP;
				COEMJGJPAEK.y = FFEENLBCEIF;
				for (int i = 0; i < LCPDOKBEDEK; i++)
				{
					COEMJGJPAEK.y += CMEGDKFJNDL.get_Item(i).JNMGEKPDOCF;
				}
				if (LCPDOKBEDEK >= CMEGDKFJNDL.Count)
				{
					LCPDOKBEDEK--;
				}
				JKCIGILAKCM = IIHFENCJAGM.DPBGPKPCBOL(NMHIDLMLBHE.AGFOOEIJDHF, FJDOMPNANNC, NEOOPPGEANC, CMEGDKFJNDL.get_Item((int)LCPDOKBEDEK).MDLJCPCEJCM, KJGKEJJHPEL);
				if (!OMGCMPMJPAC.LELAAMKKANP(COEMJGJPAEK.x + JKCIGILAKCM, COEMJGJPAEK.y, 1f, NMHIDLMLBHE.FDHMBFCAHEK(), out var LEDKBCLFLEL))
				{
					COEMJGJPAEK.x = LEDKBCLFLEL - JKCIGILAKCM;
					MDLJCPCEJCM = COEMJGJPAEK.x;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class GPAJHJIFKFM
	{
		public MJMJMNBGDBI _003C_003E4__this;

		public int fontsize;

		public float wordSpacing;

		public float unitsPerPixel;

		public GPAJHJIFKFM()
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

		internal float BOMJMDBJLDI(char code)
		{
			return ((float)BKAFKJMAGNK.KOCMGFEGBKC(_003C_003E4__this.LKNGCMLKGGK, fontsize, _003C_003E4__this.GJONMDEENPA, code) + wordSpacing) * unitsPerPixel;
		}
	}

	private Vector2 MICLJJNHJEA = Vector2.zero;

	private List<DJPNABPJLNH> NGFHDJGIJMC = new List<DJPNABPJLNH>();

	public string ABAIBHOCALF;

	public Font LKNGCMLKGGK;

	public int ANGHCGIPIMM;

	public FontStyle GJONMDEENPA;

	public bool GILFNMBEINC;

	public bool BJFOIBMBLFL;

	public bool EOOFFGOAHHH;

	public bool KGKJPGLBMDA;

	public int DAOLHMMLBOC;

	public CLGGIBJLNAJ OMDPMFDBGBO;

	public Color HCCFOHFCGHI;

	public Vector2 KOGNPAGPIFG;

	public virtual Color ILNDAJOHOEM => PBDOOFDDHFM;

	public new long LHJLGPFDHLL
	{
		get
		{
			long num = base.LHJLGPFDHLL;
			if (KGKJPGLBMDA)
			{
				num += 8192;
			}
			if (EOOFFGOAHHH)
			{
				num += 8192;
			}
			return num;
		}
	}

	public override float IBBEGEDOOMP()
	{
		return MICLJJNHJEA.x;
	}

	protected override void JONLAGJMGLD(out List<DJPNABPJLNH> PEAJCNPBNPH, float MGKACLJINJA)
	{
		GPAJHJIFKFM CS_0024_003C_003E8__locals11 = new GPAJHJIFKFM();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		PEAJCNPBNPH = NGFHDJGIJMC;
		NGFHDJGIJMC.Clear();
		if (ABAIBHOCALF.Length == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals11.unitsPerPixel = 1f / MGKACLJINJA;
		CS_0024_003C_003E8__locals11.fontsize = (int)((float)ANGHCGIPIMM * MGKACLJINJA);
		MICLJJNHJEA.x = 0f;
		MICLJJNHJEA.y = (float)BKAFKJMAGNK.MGCKJLAGFFI(LKNGCMLKGGK, CS_0024_003C_003E8__locals11.fontsize, GJONMDEENPA) * CS_0024_003C_003E8__locals11.unitsPerPixel;
		CS_0024_003C_003E8__locals11.wordSpacing = AGFOOEIJDHF.NNFLBGMNAPL(LKNGCMLKGGK);
		Func<char, float> func = (char code) => ((float)BKAFKJMAGNK.KOCMGFEGBKC(CS_0024_003C_003E8__locals11._003C_003E4__this.LKNGCMLKGGK, CS_0024_003C_003E8__locals11.fontsize, CS_0024_003C_003E8__locals11._003C_003E4__this.GJONMDEENPA, code) + CS_0024_003C_003E8__locals11.wordSpacing) * CS_0024_003C_003E8__locals11.unitsPerPixel;
		DBIANFOEHMN dBIANFOEHMN = AGFOOEIJDHF.EFMILNNJGHC;
		if (dBIANFOEHMN == null)
		{
			for (int num = 0; num < ABAIBHOCALF.Length; num++)
			{
				DJPNABPJLNH item = new DJPNABPJLNH(func(ABAIBHOCALF.get_Chars(num)));
				item.EFAOABPGIJN = ABAIBHOCALF.get_Chars(num).ToString() ?? "";
				PEAJCNPBNPH.Add(item);
			}
		}
		else
		{
			dBIANFOEHMN.PMMLALJJHCH(ABAIBHOCALF, PEAJCNPBNPH, func);
		}
		for (int num2 = 0; num2 < NGFHDJGIJMC.Count; num2++)
		{
			MICLJJNHJEA.x += NGFHDJGIJMC.get_Item(num2).DOEAEDOOEGH;
		}
	}

	public bool BLMLNBGIMEK(MJMJMNBGDBI OHGNCLJIIIE)
	{
		if (LKNGCMLKGGK == OHGNCLJIIIE.LKNGCMLKGGK && ANGHCGIPIMM == OHGNCLJIIIE.ANGHCGIPIMM && GJONMDEENPA == OHGNCLJIIIE.GJONMDEENPA)
		{
			return true;
		}
		return false;
	}

	protected virtual bool COADJLLFDFK()
	{
		return GILFNMBEINC;
	}

	public virtual bool AIJPFPMHPFO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void LEFEMHFPPKA(FIELNDEOJKJ.PALLJGMOBIP EPCMFJADIGC)
	{
		base.LEFEMHFPPKA(EPCMFJADIGC);
		LKNGCMLKGGK = EPCMFJADIGC.MHKLKGLANFF;
		GILFNMBEINC = EPCMFJADIGC.CLMJDFBEBED;
		ANGHCGIPIMM = EPCMFJADIGC.JANPGDKKKIN;
		GJONMDEENPA = EPCMFJADIGC.CMOOPCGNONF;
		BJFOIBMBLFL = EPCMFJADIGC.CBONCODIJLB;
		EOOFFGOAHHH = EPCMFJADIGC.NAAJAFFHMPC;
		KGKJPGLBMDA = EPCMFJADIGC.NAGEIHNCILP;
		DAOLHMMLBOC = EPCMFJADIGC.LDDALIAFBCE;
		OMDPMFDBGBO = EPCMFJADIGC.OMDPMFDBGBO;
		HCCFOHFCGHI = EPCMFJADIGC.HCCFOHFCGHI;
		KOGNPAGPIFG = EPCMFJADIGC.KOGNPAGPIFG;
	}

	public void LDNKIJLFIKG(out CharacterInfo CBJNHMPKKCN)
	{
		if (!LKNGCMLKGGK.GetCharacterInfo('_', out CBJNHMPKKCN, 20, FontStyle.Bold))
		{
			LKNGCMLKGGK.RequestCharactersInTexture("_", 20, FontStyle.Bold);
			LKNGCMLKGGK.GetCharacterInfo('_', out CBJNHMPKKCN, 20, FontStyle.Bold);
		}
	}

	public override void DILPHDJAIMG(float NEOOPPGEANC, DFFIGFFNPIC MFEGNJHOFCM, ref float MDLJCPCEJCM, ref uint LCPDOKBEDEK, List<NIHBKMJAKPI> CMEGDKFJNDL, float AIJEGINEDJP, float FFEENLBCEIF)
	{
		if (LKNGCMLKGGK == null)
		{
			return;
		}
		global::BJFOHJBJDFL<StringBuilder> bJFOHJBJDFL = AFNJPFGGDIH.DEEGJFCEPEH();
		try
		{
			KEPBJFAINBB kEPBJFAINBB = new KEPBJFAINBB(NEOOPPGEANC, MFEGNJHOFCM, MDLJCPCEJCM, LCPDOKBEDEK, CMEGDKFJNDL, EBIMMICBLBA, AIJEGINEDJP, FFEENLBCEIF, bJFOHJBJDFL.IMBDBDFDNLH);
			kEPBJFAINBB.GGNNEMEMGOE(this, PGKEACMEAMM);
			MDLJCPCEJCM = kEPBJFAINBB.MDLJCPCEJCM;
			LCPDOKBEDEK = kEPBJFAINBB.LCPDOKBEDEK;
		}
		finally
		{
			((IDisposable)bJFOHJBJDFL/*cast due to constrained. prefix*/).Dispose();
		}
	}

	protected override void MOFPHGPGKND()
	{
		ABAIBHOCALF = null;
		LKNGCMLKGGK = null;
		ANGHCGIPIMM = 0;
		GILFNMBEINC = false;
		EOOFFGOAHHH = false;
		KGKJPGLBMDA = false;
		DAOLHMMLBOC = 0;
	}

	public override void GGMBBFPLMHH(FGANGLLJFLN BPHHALPPCME, AJIEJDBINKM IBOJCACMDJD)
	{
		base.GGMBBFPLMHH(BPHHALPPCME, IBOJCACMDJD);
		LKNGCMLKGGK = null;
		GILFNMBEINC = false;
		BJFOIBMBLFL = false;
	}

	public override float FDHMBFCAHEK()
	{
		return MICLJJNHJEA.y;
	}
}
