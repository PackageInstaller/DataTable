using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;

public class DACCCKOONAM
{
	protected class OGJHECHBGCD
	{
		private string HMHHIFJBHLG;

		private string MGDLLJELEBO;

		private Material KJJAKMPCLFB;

		private Material MPCKAEJLBJH;

		private Material DCCIBGEGOBM;

		private string AGLANNGGLHH = string.Empty;

		private Renderer HIIALMJGPIK;

		private int HNLFPDPOPLJ = -1;

		private bool MNPPNONHIIK;

		private bool COMMHBPFEFJ;

		private bool KKCLACKCIED = true;

		private bool MFPLIAPIJMM;

		private bool BNLNACNJFHK;

		private bool BBPLDGJIPMK;

		private bool MEEDJKFMLEE;

		private Material GCPGNICFEPD;

		private Material HAJEEMFPLPM;

		private Color EHNAMGNIENL;

		private Color HMCNOHMFFOG;

		private Color NFCODCGEFGH;

		private Color CHPGICDMJDA;

		private Color FJLJJHKDOAM;

		private float NKNGOMJOGHH;

		public Renderer FHMHHHPDLHO => HIIALMJGPIK;

		private void KNDMIGLPOLP()
		{
			PJJMDJHGHPD(KJJAKMPCLFB);
			LGABGEDAAEI();
			GCFILGHFDMN.GACAJENNBML(KJJAKMPCLFB);
		}

		public void INKEHIOMEIF(Color DEMILDDLMBN)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.NJOCIDPOPIM))
			{
				KJJAKMPCLFB.SetColor(FJHBAODIMPM.NJOCIDPOPIM, DEMILDDLMBN);
			}
		}

		public void EBENAMPGCJE(float NCAKKBGLALN)
		{
			if (NCAKKBGLALN < 0.99f)
			{
				if (MPCKAEJLBJH == null)
				{
					bool flag = HIIALMJGPIK == null || HIIALMJGPIK.gameObject.layer == KBEBLHEANKM.HFBHJCMDEBI;
					MPCKAEJLBJH = new Material(flag ? APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eCharTransparentDZ) : APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eEnemyTransparent));
				}
				PJJMDJHGHPD(MPCKAEJLBJH);
				KIHPBOLBCKL(FJHBAODIMPM.GLEKMAEDCLH, NCAKKBGLALN);
			}
			else
			{
				MFPNEMCEOLB();
			}
		}

		public void HMEAOPGLGBD(Color DEMILDDLMBN)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.HEADDGKOJDM))
			{
				DEMILDDLMBN.a = KJJAKMPCLFB.GetColor(FJHBAODIMPM.HEADDGKOJDM).a;
				KJJAKMPCLFB.SetColor(FJHBAODIMPM.HEADDGKOJDM, DEMILDDLMBN);
			}
		}

		public void GCOIBHGFMOC()
		{
			BNHHADEGMEP();
			if (null != DCCIBGEGOBM)
			{
				UnityEngine.Object.Destroy(DCCIBGEGOBM);
				DCCIBGEGOBM = null;
			}
			FAACJNEEKPB.ENABIIDNBLG(KJJAKMPCLFB, MIKOCHOFHKA: false);
			KJJAKMPCLFB = null;
			HIIALMJGPIK = null;
		}

		public void GDLOFMJIAKO(int GHBFKLPCHBB, Texture IMBDBDFDNLH)
		{
			if (KJJAKMPCLFB != null)
			{
				KJJAKMPCLFB.SetTexture(GHBFKLPCHBB, IMBDBDFDNLH);
			}
		}

		public void KPAJPCHOEPJ(float NJGANAFNJKD)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.HOIMHDBDPND))
			{
				KJJAKMPCLFB.SetFloat(FJHBAODIMPM.HOIMHDBDPND, NJGANAFNJKD);
			}
		}

		public void LIGFHHIOPEO(Color DEMILDDLMBN)
		{
			GCFILGHFDMN.HHBCGEAPHLP(KJJAKMPCLFB, NMBFAHLNFFF: true);
			GCFILGHFDMN.LIGFHHIOPEO(KJJAKMPCLFB, DEMILDDLMBN);
		}

		private void MFPNEMCEOLB()
		{
			PJJMDJHGHPD(KJJAKMPCLFB);
		}

		public void HNCAAMOOPPE(Texture DILMMFILMGH, bool IIABDGBJKII)
		{
			GCFILGHFDMN.KDJHMOOBFOD(KJJAKMPCLFB, BNLNACNJFHK, IIABDGBJKII);
			if (IIABDGBJKII)
			{
				LFLBDCIIPNO(FAACJNEEKPB.PFAIMPNOOBD.eNone, StageSide.NAN);
				GCFILGHFDMN.JJJIGCDEING(KJJAKMPCLFB, DILMMFILMGH);
			}
		}

		public void DNBOGOLLHGD(Color DEMILDDLMBN)
		{
			AFKKMELOHCL(BMOHPPJLGFH: true);
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.JAGAIKDPKOH))
			{
				KJJAKMPCLFB.SetColor(FJHBAODIMPM.JAGAIKDPKOH, DEMILDDLMBN);
			}
		}

		private bool LJNHFCOFLGK(Material DJJEAPHOLIM)
		{
			Material material = new Material(DJJEAPHOLIM);
			HEGNNADBCIL.ENHEOMIDOEC(KJJAKMPCLFB, material);
			return PJJMDJHGHPD(material);
		}

		public void FELIHKPDNBG(bool NMBFAHLNFFF)
		{
			if (!(KJJAKMPCLFB == null))
			{
				FAACJNEEKPB.ENABIIDNBLG(KJJAKMPCLFB, !NMBFAHLNFFF);
				KJJAKMPCLFB.SetShaderPassEnabled("GFCharUnderBG", NMBFAHLNFFF);
				KJJAKMPCLFB.SetShaderPassEnabled("GFCharUnderBGOutline", NMBFAHLNFFF);
			}
		}

		public void KLAJNJKGGHF(float IANNFBPEMEH)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.PAJIJIILLNA))
			{
				KJJAKMPCLFB.SetFloat(FJHBAODIMPM.PAJIJIILLNA, IANNFBPEMEH);
			}
		}

		public void EBENAMPGCJE(MDIEFLOMDFB JOCOAFOLNIN, float NCAKKBGLALN = 1f)
		{
			if (NCAKKBGLALN > 0.99f)
			{
				MFPNEMCEOLB();
				return;
			}
			switch (JOCOAFOLNIN)
			{
			case MDIEFLOMDFB.Opaque:
				MFPNEMCEOLB();
				break;
			case MDIEFLOMDFB.HalfTransparent:
				if (DCCIBGEGOBM == null)
				{
					DCCIBGEGOBM = new Material(APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eHalfTransparent));
				}
				LJNHFCOFLGK(DCCIBGEGOBM);
				KIHPBOLBCKL(FJHBAODIMPM.JLNENFKIPCM, NCAKKBGLALN);
				break;
			case MDIEFLOMDFB.FullTransparent:
				if (MPCKAEJLBJH == null)
				{
					bool flag = HIIALMJGPIK == null || HIIALMJGPIK.gameObject.layer == KBEBLHEANKM.HFBHJCMDEBI;
					MPCKAEJLBJH = new Material(flag ? APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eCharTransparentDZ) : APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eEnemyTransparent));
				}
				PJJMDJHGHPD(MPCKAEJLBJH);
				KIHPBOLBCKL(FJHBAODIMPM.GLEKMAEDCLH, NCAKKBGLALN);
				break;
			}
		}

		public void AHIGNPGGMNC()
		{
			BBPLDGJIPMK = true;
			MEEDJKFMLEE = true;
			if (HIIALMJGPIK == null)
			{
				return;
			}
			int num = Mathf.Max(0, HNLFPDPOPLJ);
			Material[] sharedMaterials = HIIALMJGPIK.sharedMaterials;
			if (num >= sharedMaterials.Length)
			{
				return;
			}
			Material material = DFBFPIPEODI.JGDDILGAMFH(HIIALMJGPIK, num, sharedMaterials[num]);
			if (material != null && (material == KJJAKMPCLFB || material == MPCKAEJLBJH || material == DCCIBGEGOBM || material == HAJEEMFPLPM))
			{
				if (sharedMaterials[num] != material)
				{
					sharedMaterials[num] = material;
					HIIALMJGPIK.sharedMaterials = sharedMaterials;
				}
				DFBFPIPEODI.CKDMCFDNHPE(HIIALMJGPIK, num, material, "DarKovRoleMaterials", DHLPDGCONAB: false);
				GCPGNICFEPD = material;
			}
			else if (GCPGNICFEPD != null)
			{
				DFBFPIPEODI.LOFLGAOOICE(HIIALMJGPIK, num, GCPGNICFEPD, "DarKovRoleMaterials");
				GCPGNICFEPD = null;
			}
		}

		public void BCMEFLPKMEA(bool JLDANEKNAAH)
		{
			GCFILGHFDMN.GLGNLIEPAEE(KJJAKMPCLFB, BNLNACNJFHK, JLDANEKNAAH);
			if (JLDANEKNAAH)
			{
				GCFILGHFDMN.KFDOOBPJEHC(KJJAKMPCLFB, DOPNDNCHIAB: true);
				GCFILGHFDMN.LPFOILBJLOJ(KJJAKMPCLFB, new Color(0.7f, 0.93f, 0.97f));
				GCFILGHFDMN.HPAFEHIIFFH(KJJAKMPCLFB, 0.18f);
				GCFILGHFDMN.IABOOAMNHFC(KJJAKMPCLFB, 25f);
			}
		}

		public void DLFPACIBLOF(float FMDDONDECMJ, Color DEMILDDLMBN)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.HLCDCPHCHIC))
			{
				KJJAKMPCLFB.SetFloat(FJHBAODIMPM.HLCDCPHCHIC, FMDDONDECMJ);
			}
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.JMEOIGBOGOJ))
			{
				KJJAKMPCLFB.SetColor(FJHBAODIMPM.JMEOIGBOGOJ, DEMILDDLMBN);
			}
		}

		private bool PJJMDJHGHPD(Material DJJEAPHOLIM)
		{
			if (HIIALMJGPIK == null || DJJEAPHOLIM == null || AGLANNGGLHH == DJJEAPHOLIM.name)
			{
				return false;
			}
			AGLANNGGLHH = DJJEAPHOLIM.name;
			PEONJKIKKOC(DJJEAPHOLIM);
			return true;
		}

		public void FBODMJNGBKK()
		{
			FAACJNEEKPB.FBODMJNGBKK(KJJAKMPCLFB, HMHHIFJBHLG, BNLNACNJFHK);
		}

		public void ILFFCIKFIDD()
		{
			GCFILGHFDMN.LIGFHHIOPEO(KJJAKMPCLFB, Color.black);
			GCFILGHFDMN.HHBCGEAPHLP(KJJAKMPCLFB, NMBFAHLNFFF: false);
		}

		public void JFGBOLHOGAF(float FGCMPAFPBJP)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.OIBNCPDEMMM))
			{
				KJJAKMPCLFB.SetFloat(FJHBAODIMPM.OIBNCPDEMMM, FGCMPAFPBJP);
			}
		}

		public void DGGKOILCEBJ(float NCAKKBGLALN)
		{
			if (NCAKKBGLALN < 0.99f)
			{
				if (MPCKAEJLBJH == null)
				{
					bool flag = HIIALMJGPIK == null || HIIALMJGPIK.gameObject.layer == KBEBLHEANKM.HFBHJCMDEBI;
					MPCKAEJLBJH = new Material(flag ? APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eCharTransparent) : APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eEnemyTransparent));
				}
				PJJMDJHGHPD(MPCKAEJLBJH);
				MPCKAEJLBJH.SetFloat(FJHBAODIMPM.GLEKMAEDCLH, NCAKKBGLALN);
			}
			else
			{
				MFPNEMCEOLB();
			}
		}

		public void GBOOEJBFHHJ(Color DEMILDDLMBN)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.NPNMIOCGEKH))
			{
				KJJAKMPCLFB.SetColor(FJHBAODIMPM.NPNMIOCGEKH, DEMILDDLMBN);
			}
		}

		private void JEEIDEGDMJD(Material GBHHJDCNCLH, int LIIAEDJDEMG)
		{
			HAJEEMFPLPM = GBHHJDCNCLH;
			if (BBPLDGJIPMK)
			{
				DFBFPIPEODI.CKDMCFDNHPE(HIIALMJGPIK, LIIAEDJDEMG, GBHHJDCNCLH, "DarKovRoleMaterials");
				if (LIIAEDJDEMG == Mathf.Max(0, HNLFPDPOPLJ))
				{
					GCPGNICFEPD = GBHHJDCNCLH;
				}
			}
		}

		public void JEOAIODMKAC(int GHBFKLPCHBB, Vector2 IMBDBDFDNLH)
		{
			if (KJJAKMPCLFB != null)
			{
				KJJAKMPCLFB.SetTextureOffset(GHBFKLPCHBB, IMBDBDFDNLH);
			}
		}

		public void NLGABDHCNLG(int JFDBEBMJNEE)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.HLFGBPKOMEN))
			{
				KJJAKMPCLFB.SetFloat(FJHBAODIMPM.HLFGBPKOMEN, JFDBEBMJNEE);
			}
		}

		public void JDDIPKFHKPI()
		{
			if (HIIALMJGPIK.name.Contains("face") && !BNLNACNJFHK)
			{
				if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.PKMMNMPJFNI))
				{
					KJJAKMPCLFB.SetFloat(FJHBAODIMPM.PKMMNMPJFNI, 1f);
				}
				if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.FGNFAKMBEKI))
				{
					KJJAKMPCLFB.SetFloat(FJHBAODIMPM.FGNFAKMBEKI, 0.2f);
				}
			}
		}

		public void PAEGMPDEDII(float HNCOOLDLPDC)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.JLNENFKIPCM))
			{
				KIHPBOLBCKL(FJHBAODIMPM.JLNENFKIPCM, HNCOOLDLPDC);
			}
		}

		public void NBFJAKOOHBL(Color DEMILDDLMBN)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.LPBPKOIGBDC))
			{
				KJJAKMPCLFB.SetColor(FJHBAODIMPM.LPBPKOIGBDC, DEMILDDLMBN);
			}
		}

		public bool DNMGBAKKOCC()
		{
			return COMMHBPFEFJ;
		}

		public void OCJHPGDFPFE(bool AEGBDPPNNHC)
		{
			MFPLIAPIJMM = AEGBDPPNNHC;
			KJJAKMPCLFB.SetShaderPassEnabled("GFOutline", KKCLACKCIED && !AEGBDPPNNHC);
		}

		public void LFLBDCIIPNO(FAACJNEEKPB.PFAIMPNOOBD HGBLKEFCIBG, StageSide JHFANBOIACB)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.HEADDGKOJDM))
			{
				if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.CNAPHFDDINH) && JHFANBOIACB != StageSide.NAN)
				{
					KJJAKMPCLFB.SetFloat(FJHBAODIMPM.CNAPHFDDINH, (JHFANBOIACB != StageSide.Player1) ? 1 : 0);
				}
				if (HGBLKEFCIBG == FAACJNEEKPB.PFAIMPNOOBD.eNone)
				{
					KJJAKMPCLFB.SetShaderPassEnabled("GFOutline", enabled: false);
					KJJAKMPCLFB.SetShaderPassEnabled("GFCharUnderBGOutline", enabled: false);
					KJJAKMPCLFB.SetShaderPassEnabled("GFStencilOutline", enabled: false);
					KJJAKMPCLFB.SetShaderPassEnabled("GFStencilBGOutline", enabled: false);
					KJJAKMPCLFB.SetShaderPassEnabled("GFStencilUnderBG", enabled: false);
				}
				else
				{
					KJJAKMPCLFB.SetShaderPassEnabled("GFCharUnderBGOutline", HGBLKEFCIBG != FAACJNEEKPB.PFAIMPNOOBD.eCommonNoBG);
					KJJAKMPCLFB.SetShaderPassEnabled("GFStencilOutline", enabled: false);
					KJJAKMPCLFB.SetShaderPassEnabled("GFStencilBGOutline", enabled: false);
					KJJAKMPCLFB.SetShaderPassEnabled("GFStencilUnderBG", enabled: false);
				}
			}
		}

		private void PEONJKIKKOC(Material DJJEAPHOLIM)
		{
			if (-1 == HNLFPDPOPLJ)
			{
				HIIALMJGPIK.material = DJJEAPHOLIM;
				JEEIDEGDMJD(DJJEAPHOLIM, 0);
				return;
			}
			Material[] materials = HIIALMJGPIK.materials;
			if (HNLFPDPOPLJ >= materials.Length || HNLFPDPOPLJ < 0)
			{
				LoggerHelper.Error($"{HIIALMJGPIK.gameObject.name} 角色模型材质状态异常! mMatIndex = {HNLFPDPOPLJ} materials.Length = {materials.Length} sharedMaterials.Length = {HIIALMJGPIK.sharedMaterials.Length}");
				return;
			}
			materials[HNLFPDPOPLJ] = DJJEAPHOLIM;
			HIIALMJGPIK.materials = materials;
			JEEIDEGDMJD(DJJEAPHOLIM, HNLFPDPOPLJ);
			if (MNPPNONHIIK)
			{
				HIIALMJGPIK.material = DJJEAPHOLIM;
				JEEIDEGDMJD(DJJEAPHOLIM, 0);
			}
		}

		public OGJHECHBGCD(Renderer BBDIJKAODIH, Material DJJEAPHOLIM, int JFDBEBMJNEE, bool HGLDJBJGBHH)
		{
			if (BBDIJKAODIH == null || DJJEAPHOLIM == null)
			{
				LoggerHelper.Error($"Create MatInfo Error rd = {null == BBDIJKAODIH} ||  mat = {null == DJJEAPHOLIM}");
				return;
			}
			HMHHIFJBHLG = DJJEAPHOLIM.name.Split(FOLNGIKNDAM.LBPMBKDOPID).Last().Split(FOLNGIKNDAM.IHMGJIJCMDE)[0];
			MGDLLJELEBO = DJJEAPHOLIM.name;
			HIIALMJGPIK = BBDIJKAODIH;
			HNLFPDPOPLJ = JFDBEBMJNEE;
			KJJAKMPCLFB = DJJEAPHOLIM;
			MNPPNONHIIK = HIIALMJGPIK.sharedMaterial.name == KJJAKMPCLFB.name;
			COMMHBPFEFJ = KJJAKMPCLFB.renderQueue == 2024;
			BNLNACNJFHK = HGLDJBJGBHH;
			KNDMIGLPOLP();
			GKAFCJIGBDI();
		}

		public void CMHPDPOPLNE()
		{
			GBOOEJBFHHJ(EHNAMGNIENL);
			EMKJMNIPIHO(NFCODCGEFGH);
			DNBOGOLLHGD(CHPGICDMJDA);
			JFGBOLHOGAF(0f);
			AFKKMELOHCL(BMOHPPJLGFH: false);
			NBFJAKOOHBL(FJLJJHKDOAM);
			KPAJPCHOEPJ(NKNGOMJOGHH);
		}

		public void GKIGCMNOPFK(float HNCOOLDLPDC)
		{
			GCFILGHFDMN.GKIGCMNOPFK(KJJAKMPCLFB, HNCOOLDLPDC);
		}

		public void LICGHJLOLHE()
		{
			if (HIIALMJGPIK == null || KJJAKMPCLFB == null)
			{
				return;
			}
			if (MEEDJKFMLEE)
			{
				int num = Mathf.Max(0, HNLFPDPOPLJ);
				Material[] sharedMaterials = HIIALMJGPIK.sharedMaterials;
				if (num >= sharedMaterials.Length)
				{
					return;
				}
				Material material = DFBFPIPEODI.JGDDILGAMFH(HIIALMJGPIK, num, sharedMaterials[num]);
				if (material != KJJAKMPCLFB && material != HAJEEMFPLPM)
				{
					return;
				}
			}
			AGLANNGGLHH = KJJAKMPCLFB.name;
			PEONJKIKKOC(KJJAKMPCLFB);
		}

		public void ONLKDEBNODL(float HNCOOLDLPDC)
		{
			GCFILGHFDMN.ONLKDEBNODL(KJJAKMPCLFB, HNCOOLDLPDC);
		}

		public void EMKJMNIPIHO(Color DEMILDDLMBN)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.CEKNPPLBMAH))
			{
				KJJAKMPCLFB.SetColor(FJHBAODIMPM.CEKNPPLBMAH, DEMILDDLMBN);
			}
		}

		public void IJFHAOLGLMI(Color DEMILDDLMBN, Color EOGEDDFNELD, float JFNOPJALJEH, out Color IHBJJEHFHHC, out float EMOKCGOMDDN)
		{
			GCFILGHFDMN.IJFHAOLGLMI(KJJAKMPCLFB, DEMILDDLMBN, EOGEDDFNELD, JFNOPJALJEH, out IHBJJEHFHHC, out EMOKCGOMDDN);
		}

		public void BNHHADEGMEP()
		{
			if (BBPLDGJIPMK)
			{
				BBPLDGJIPMK = false;
				if (GCPGNICFEPD != null)
				{
					DFBFPIPEODI.LOFLGAOOICE(HIIALMJGPIK, Mathf.Max(0, HNLFPDPOPLJ), GCPGNICFEPD, "DarKovRoleMaterials");
				}
				GCPGNICFEPD = null;
			}
		}

		public void AFKHCIHKKNL(bool NMBFAHLNFFF)
		{
			GCFILGHFDMN.PEODIDDFLHG(KJJAKMPCLFB, BNLNACNJFHK, NMBFAHLNFFF);
			if (NMBFAHLNFFF)
			{
				KKCLACKCIED = false;
				return;
			}
			KKCLACKCIED = true;
			GCFILGHFDMN.GKIGCMNOPFK(KJJAKMPCLFB, 0f);
		}

		public void AFKKMELOHCL(bool BMOHPPJLGFH)
		{
			if (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.LADLHKKBFKD))
			{
				KJJAKMPCLFB.SetFloat(FJHBAODIMPM.LADLHKKBFKD, BMOHPPJLGFH ? 1 : 0);
			}
		}

		private void GKAFCJIGBDI()
		{
			EHNAMGNIENL = (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.NPNMIOCGEKH) ? KJJAKMPCLFB.GetColor(FJHBAODIMPM.NPNMIOCGEKH) : Color.white);
			HMCNOHMFFOG = (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.HEADDGKOJDM) ? KJJAKMPCLFB.GetColor(FJHBAODIMPM.HEADDGKOJDM) : Color.white);
			NFCODCGEFGH = (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.CEKNPPLBMAH) ? KJJAKMPCLFB.GetColor(FJHBAODIMPM.CEKNPPLBMAH) : Color.white);
			CHPGICDMJDA = (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.JAGAIKDPKOH) ? KJJAKMPCLFB.GetColor(FJHBAODIMPM.JAGAIKDPKOH) : Color.white);
			FJLJJHKDOAM = (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.LPBPKOIGBDC) ? KJJAKMPCLFB.GetColor(FJHBAODIMPM.LPBPKOIGBDC) : Color.white);
			NKNGOMJOGHH = (KJJAKMPCLFB.HasProperty(FJHBAODIMPM.HOIMHDBDPND) ? KJJAKMPCLFB.GetFloat(FJHBAODIMPM.HOIMHDBDPND) : 1f);
		}

		public void LGABGEDAAEI()
		{
			if (!(KJJAKMPCLFB == null))
			{
				GCFILGHFDMN.LIGFHHIOPEO(KJJAKMPCLFB, Color.black);
			}
		}

		public void MPGBDIGEDLG(bool NMBFAHLNFFF)
		{
			GCFILGHFDMN.OMIFMFAADOA(KJJAKMPCLFB, BNLNACNJFHK, NMBFAHLNFFF);
		}

		public void KIHPBOLBCKL(int JJHIEGJDPCP, float IMBDBDFDNLH)
		{
			if (HIIALMJGPIK == null)
			{
				return;
			}
			if (HNLFPDPOPLJ != -1)
			{
				Material[] materials = HIIALMJGPIK.materials;
				if (HNLFPDPOPLJ >= materials.Length || HNLFPDPOPLJ < 0)
				{
					Debug.LogError($"{HIIALMJGPIK.gameObject.name} 角色模型材质状态异常! mMatIndex = {HNLFPDPOPLJ} materials.Length = {materials.Length} sharedMaterials.Length = {HIIALMJGPIK.sharedMaterials.Length}", HIIALMJGPIK);
				}
				else
				{
					materials[HNLFPDPOPLJ].SetFloat(JJHIEGJDPCP, IMBDBDFDNLH);
					HIIALMJGPIK.materials = materials;
				}
			}
			else
			{
				Material material = HIIALMJGPIK.material;
				material?.SetFloat(JJHIEGJDPCP, IMBDBDFDNLH);
				HIIALMJGPIK.material = material;
			}
		}
	}

	protected class JBFNAMDKOHH : IDisposable
	{
		private Material[] CIPMNOINALK;

		private Material[] LIPPBNAPDFF;

		private readonly bool PIKIKAFDMEM;

		private bool BNLNACNJFHK;

		[CompilerGenerated]
		private Renderer KJBDOGGBICM__BackingField;

		private List<int> CJLMMBAHPAO = new List<int>();

		private List<OGJHECHBGCD> MMHHIANKEAN = new List<OGJHECHBGCD>();

		public Renderer BBDIJKAODIH
		{
			[CompilerGenerated]
			get
			{
				return KJBDOGGBICM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KJBDOGGBICM__BackingField = value;
			}
		}

		private void BKEHFCJHIFM(Material DJJEAPHOLIM)
		{
			Material[] array = new Material[CIPMNOINALK.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = PKLLMMLMGOJ(DJJEAPHOLIM, CIPMNOINALK[i]);
			}
			BBDIJKAODIH.materials = array;
		}

		private Material PKLLMMLMGOJ(Material BGJCEOECFAM, Material FFICGABDJHM)
		{
			Material material = new Material(BGJCEOECFAM);
			if (FFICGABDJHM.HasProperty(FJHBAODIMPM.HNMINPNLJAL))
			{
				material.SetTexture(FJHBAODIMPM.OGGFPCMLIMB, FFICGABDJHM.GetTexture(FJHBAODIMPM.HNMINPNLJAL));
			}
			else if (FFICGABDJHM.HasProperty(FJHBAODIMPM.OGGFPCMLIMB))
			{
				material.SetTexture(FJHBAODIMPM.OGGFPCMLIMB, FFICGABDJHM.GetTexture(FJHBAODIMPM.OGGFPCMLIMB));
			}
			return material;
		}

		public void KNDMIGLPOLP()
		{
			if (BBDIJKAODIH == null)
			{
				return;
			}
			if (CIPMNOINALK != null)
			{
				if (PIKIKAFDMEM)
				{
					Material[] sharedMaterials = BBDIJKAODIH.sharedMaterials;
					for (int i = 0; i < sharedMaterials.Length && i < CIPMNOINALK.Length; i++)
					{
						Material material = ((LIPPBNAPDFF != null && i < LIPPBNAPDFF.Length) ? LIPPBNAPDFF[i] : null);
						Material material2 = DFBFPIPEODI.JGDDILGAMFH(BBDIJKAODIH, i, sharedMaterials[i]);
						if (material != null && material2 == material)
						{
							DFBFPIPEODI.LOFLGAOOICE(BBDIJKAODIH, i, material, "DarKovRoleMaterials");
							sharedMaterials[i] = CIPMNOINALK[i];
						}
					}
					BBDIJKAODIH.sharedMaterials = sharedMaterials;
					LIPPBNAPDFF = null;
				}
				else
				{
					BBDIJKAODIH.materials = CIPMNOINALK;
				}
			}
			ELFPEGBBCIC();
		}

		public void HKHAIEPJKNN(Material DJJEAPHOLIM, bool GDLEAGKKBOD = false)
		{
			if (BBDIJKAODIH == null)
			{
				return;
			}
			if (CIPMNOINALK == null)
			{
				CIPMNOINALK = BBDIJKAODIH.materials;
				if (PIKIKAFDMEM)
				{
					for (int i = 0; i < CIPMNOINALK.Length; i++)
					{
						CIPMNOINALK[i] = DFBFPIPEODI.JGDDILGAMFH(BBDIJKAODIH, i, CIPMNOINALK[i]);
					}
				}
			}
			if (GDLEAGKKBOD)
			{
				BKEHFCJHIFM(DJJEAPHOLIM);
			}
			else if (CIPMNOINALK.Length > 1)
			{
				Material[] array = new Material[CIPMNOINALK.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = DJJEAPHOLIM;
				}
				BBDIJKAODIH.materials = array;
			}
			else
			{
				BBDIJKAODIH.material = DJJEAPHOLIM;
			}
			if (!PIKIKAFDMEM)
			{
				return;
			}
			LIPPBNAPDFF = BBDIJKAODIH.sharedMaterials;
			if (GDLEAGKKBOD)
			{
				for (int k = 0; k < LIPPBNAPDFF.Length; k++)
				{
					DFBFPIPEODI.CKDMCFDNHPE(BBDIJKAODIH, k, LIPPBNAPDFF[k], "DarKovRoleMaterials", DHLPDGCONAB: false);
				}
			}
		}

		public void GCOIBHGFMOC()
		{
			ELFPEGBBCIC();
			CIPMNOINALK = null;
			LIPPBNAPDFF = null;
			BBDIJKAODIH = null;
		}

		public void ELFPEGBBCIC()
		{
			if (CJLMMBAHPAO != null && CJLMMBAHPAO.Count > 0)
			{
				Material[] materials = BBDIJKAODIH.materials;
				Material[] array = new Material[materials.Length - CJLMMBAHPAO.Count];
				int num = 0;
				for (int i = 0; i < materials.Length; i++)
				{
					if (!CJLMMBAHPAO.Contains(i))
					{
						array[num] = materials[i];
						num++;
					}
				}
				BBDIJKAODIH.materials = array;
				CJLMMBAHPAO.Clear();
			}
			foreach (OGJHECHBGCD item in MMHHIANKEAN)
			{
				item.GCOIBHGFMOC();
			}
			MMHHIANKEAN.Clear();
		}

		public JBFNAMDKOHH(Renderer BBDIJKAODIH, bool HGNBBLKAJPG = false)
		{
			this.BBDIJKAODIH = BBDIJKAODIH;
			PIKIKAFDMEM = HGNBBLKAJPG;
			BNLNACNJFHK = IFONOONFFFM.GBAGPDADFNN();
		}

		public void Dispose()
		{
			GCOIBHGFMOC();
		}

		public void ELNPBNOFOEI(float NCAKKBGLALN)
		{
			foreach (OGJHECHBGCD item in MMHHIANKEAN)
			{
				item.DGGKOILCEBJ(NCAKKBGLALN);
			}
		}

		public void ILKKMHPIJIB(List<Material> OFOFIIGMFLK)
		{
			Material[] materials = BBDIJKAODIH.materials;
			Material[] array = new Material[materials.Length + OFOFIIGMFLK.Count];
			int num = 0;
			Material[] array2 = materials;
			foreach (Material material in array2)
			{
				array[num] = material;
				num++;
			}
			Dictionary<int, Material> dictionary = new Dictionary<int, Material>();
			foreach (Material item2 in OFOFIIGMFLK)
			{
				Material value = (array[num] = item2);
				CJLMMBAHPAO.Add(num);
				dictionary.Add(num, value);
				num++;
			}
			BBDIJKAODIH.materials = array;
			foreach (KeyValuePair<int, Material> item3 in dictionary)
			{
				OGJHECHBGCD item = new OGJHECHBGCD(BBDIJKAODIH, item3.Value, item3.Key, BNLNACNJFHK);
				MMHHIANKEAN.Add(item);
			}
		}

		public void JHPBPHNNDNB(bool NMBFAHLNFFF)
		{
			if (!(BBDIJKAODIH == null))
			{
				BBDIJKAODIH.enabled = NMBFAHLNFFF;
			}
		}
	}

	private float GKAMCCNLDGH = 1f;

	private MDIEFLOMDFB PJCLAOIEMLH;

	private bool HGNIPEHLOGP;

	private bool JNBCCEEMLIP;

	private float HJKGGHNKPHO;

	private Color IDGCFGDAACE = Color.white;

	private Color BJFDNEOIBOA = Color.white;

	private Color OIKGPBGGJML = Color.white;

	private Color COLBBKAMPNE = Color.black;

	private Color POENGJDAJBL = Color.white;

	private Color LOHFCHJJGHO = Color.white;

	private Color INALKJEHOJF = Color.white;

	private Color BHNMILJOIMI = Color.white;

	private float NIFPHBFEOBH = 1f;

	private float BMNNBJKKPGG;

	private float OGKNKFCJHKE;

	protected static string OGFCFKMEILI = "gf_shader/character";

	private int GOAGHLMCKBM = Shader.PropertyToID("_AdditionalAlpha");

	protected List<OGJHECHBGCD> EEHDDDMMJEN;

	private bool PPBPLIBKIOC = true;

	private bool MEMHICICCOP;

	private bool IFJOPPEDDIC = true;

	private Renderer[] GHALIFMEJBO;

	private List<Renderer> MIIFJDFCDAP;

	private List<Renderer> DMCJEHJFHMN;

	private readonly List<AttachedEffectRoot> MIGAFCAEGPL = new List<AttachedEffectRoot>();

	private Material PFOCHKBJJNK;

	protected StageSide IAFHCILEGPE;

	private bool BNLNACNJFHK;

	private bool PIKIKAFDMEM;

	protected List<JBFNAMDKOHH> OEKJMPFAMML = new List<JBFNAMDKOHH>();

	private bool BJEBLLHMJII = true;

	private const string GAKDNDBBLMN = "RenderType";

	private const string KBBNCIAOILE = "GfCharacter";

	public int DGEDHPKNNCI => OEKJMPFAMML.Count;

	public float NCAKKBGLALN => GKAMCCNLDGH;

	public Color DAHICPIOKAM => BJFDNEOIBOA;

	public float KHJIEOBANPI => BMNNBJKKPGG;

	public void KLAJNJKGGHF(float IANNFBPEMEH)
	{
		if (BMNNBJKKPGG != IANNFBPEMEH)
		{
			BMNNBJKKPGG = IANNFBPEMEH;
			AFGCICCKKOA();
		}
	}

	public virtual void OGAJPHOPEJG()
	{
		GKAMCCNLDGH = 1f;
		PJCLAOIEMLH = MDIEFLOMDFB.Opaque;
		JNBCCEEMLIP = false;
		HGNIPEHLOGP = false;
		KPAJPCHOEPJ(1f);
		COLBBKAMPNE = Color.black;
		for (int i = 0; i < OEKJMPFAMML.Count; i++)
		{
			OEKJMPFAMML.get_Item(i).KNDMIGLPOLP();
		}
		for (int j = 0; j < EEHDDDMMJEN.Count; j++)
		{
			EEHDDDMMJEN.get_Item(j)?.LICGHJLOLHE();
			EEHDDDMMJEN.get_Item(j)?.LGABGEDAAEI();
		}
		HJGMHCFOEGN();
		OGEKBPDABDD();
	}

	private void JDDIPKFHKPI()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).JDDIPKFHKPI();
		}
	}

	public void BAAPGCDOJJP()
	{
		COLBBKAMPNE = Color.black;
		FBOHAIGENLB();
	}

	protected virtual void PNNCCMOGOMB()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).GBOOEJBFHHJ(OIKGPBGGJML);
		}
	}

	public void MPGBDIGEDLG(bool NMBFAHLNFFF)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).MPGBDIGEDLG(NMBFAHLNFFF);
		}
	}

	public void NBFJAKOOHBL(Color DEMILDDLMBN)
	{
		if (!(BHNMILJOIMI == DEMILDDLMBN))
		{
			BHNMILJOIMI = DEMILDDLMBN;
			MOMNKELBNGB();
		}
	}

	public void ILKKMHPIJIB(List<Material> OFOFIIGMFLK)
	{
		foreach (JBFNAMDKOHH item in OEKJMPFAMML)
		{
			item.ILKKMHPIJIB(OFOFIIGMFLK);
		}
		OGEKBPDABDD();
	}

	public virtual void DEOACMKIOAA(StageSide JHFANBOIACB)
	{
		IAFHCILEGPE = JHFANBOIACB;
		MGELEELBENL();
	}

	public void KPAJPCHOEPJ(float NJGANAFNJKD)
	{
		if (NIFPHBFEOBH != NJGANAFNJKD)
		{
			NIFPHBFEOBH = NJGANAFNJKD;
			KKOJHKGKOII();
		}
	}

	public void HNCAAMOOPPE(Texture DILMMFILMGH, bool FMDHHEJLPML)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).HNCAAMOOPPE(DILMMFILMGH, FMDHHEJLPML);
		}
	}

	protected virtual void MCOPPCMOMKM()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).LIGFHHIOPEO(COLBBKAMPNE);
		}
	}

	public virtual void LPGHBBNLIFA(GameObject IOJPEFJHEJM, Material HGIPGNOFGAM, StageSide JHFANBOIACB, bool EHDKPCDHHBC = false)
	{
		PFOCHKBJJNK = HGIPGNOFGAM;
		List<Renderer> list = ListPool<Renderer>.Get();
		list.Clear();
		if (MIIFJDFCDAP == null)
		{
			MIIFJDFCDAP = new List<Renderer>();
		}
		MIIFJDFCDAP.Clear();
		if (DMCJEHJFHMN == null)
		{
			DMCJEHJFHMN = new List<Renderer>();
		}
		DMCJEHJFHMN.Clear();
		Renderer[] componentsInChildren = IOJPEFJHEJM.GetComponentsInChildren<Renderer>(includeInactive: true);
		IOJPEFJHEJM.GetComponentsInChildren(includeInactive: true, MIGAFCAEGPL);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (!(null == renderer) && !AttachedEffectRoot.FPALKCAPAFH(renderer.transform, MIGAFCAEGPL))
			{
				if (MOCIKHEPPPE(renderer.transform, "PureEffect"))
				{
					DMCJEHJFHMN.Add(renderer);
				}
				else if (renderer is ParticleSystemRenderer || MOCIKHEPPPE(renderer.transform, "ModelEffect"))
				{
					MIIFJDFCDAP.Add(renderer);
				}
				else if (!EHEFABEDBKE(renderer))
				{
					list.Add(renderer);
				}
			}
		}
		EKNIOKLBICG component = IOJPEFJHEJM.GetComponent<EKNIOKLBICG>();
		if (component != null && component.FCDBLAMILHO != null)
		{
			Transform[] array2 = component.FCDBLAMILHO;
			for (int i = 0; i < array2.Length; i++)
			{
				Renderer renderer2 = array2[i]?.GetComponent<Renderer>();
				if (!(null == renderer2))
				{
					list.Add(renderer2);
				}
			}
		}
		GHALIFMEJBO = list.ToArray();
		IAFHCILEGPE = JHFANBOIACB;
		ListPool<Renderer>.Release(list);
		BNLNACNJFHK = IFONOONFFFM.GBAGPDADFNN();
		DMGBNACLDNK(EHDKPCDHHBC);
		DAMFCKPLDOM();
		HJGMHCFOEGN();
		JDDIPKFHKPI();
		OGEKBPDABDD();
	}

	public virtual void KPBLCBLOJDO(Texture2D AJFJAIAOOCK)
	{
	}

	public void KAOHEJJDPAB(float IMBDBDFDNLH, Color DEMILDDLMBN)
	{
		HJKGGHNKPHO = IMBDBDFDNLH;
		IDGCFGDAACE = DEMILDDLMBN;
		MPONADGCOLD();
	}

	public void DNBOGOLLHGD(Color DEMILDDLMBN)
	{
		if (!(INALKJEHOJF == DEMILDDLMBN))
		{
			INALKJEHOJF = DEMILDDLMBN;
			GPKAFHLEBGO();
		}
	}

	public virtual void LLNELMECHDM(GameObject IOJPEFJHEJM, bool EHDKPCDHHBC = false)
	{
		if (GHALIFMEJBO == null)
		{
			return;
		}
		List<Renderer> list = ListPool<Renderer>.Get();
		list.Clear();
		if (MIIFJDFCDAP == null)
		{
			MIIFJDFCDAP = new List<Renderer>();
		}
		MIIFJDFCDAP.Clear();
		if (DMCJEHJFHMN == null)
		{
			DMCJEHJFHMN = new List<Renderer>();
		}
		DMCJEHJFHMN.Clear();
		Renderer[] componentsInChildren = IOJPEFJHEJM.GetComponentsInChildren<Renderer>(includeInactive: true);
		IOJPEFJHEJM.GetComponentsInChildren(includeInactive: true, MIGAFCAEGPL);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (!(null == renderer) && !AttachedEffectRoot.FPALKCAPAFH(renderer.transform, MIGAFCAEGPL))
			{
				if (MOCIKHEPPPE(renderer.transform, "PureEffect"))
				{
					DMCJEHJFHMN.Add(renderer);
				}
				else if (renderer is ParticleSystemRenderer || MOCIKHEPPPE(renderer.transform, "ModelEffect"))
				{
					MIIFJDFCDAP.Add(renderer);
				}
				else if (!EHEFABEDBKE(renderer))
				{
					list.Add(renderer);
				}
			}
		}
		List<Renderer> list2 = GHALIFMEJBO.ToList();
		list2?.RemoveAll((Renderer rd) => rd == null || rd.Equals(null));
		OEKJMPFAMML?.RemoveAll((JBFNAMDKOHH vaildRds) => vaildRds.BBDIJKAODIH == null || vaildRds.BBDIJKAODIH.Equals(null));
		if (EEHDDDMMJEN != null)
		{
			for (int num = EEHDDDMMJEN.Count - 1; num >= 0; num--)
			{
				if (EEHDDDMMJEN.get_Item(num).FHMHHHPDLHO == null)
				{
					if (PIKIKAFDMEM)
					{
						DFBFPIPEODI.HHLLEKAAJPN(EEHDDDMMJEN.get_Item(num).FHMHHHPDLHO);
					}
					EEHDDDMMJEN.get_Item(num).GCOIBHGFMOC();
					EEHDDDMMJEN.RemoveAt(num);
				}
			}
		}
		List<Renderer> list3 = new List<Renderer>();
		foreach (Renderer item in list)
		{
			if (!list2.Contains(item))
			{
				list2.Add(item);
				list3.Add(item);
			}
		}
		GHALIFMEJBO = list2.ToArray();
		ListPool<Renderer>.Release(list);
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			if (HJGDHFCIEFH(list3.get_Item(num2)))
			{
				OEKJMPFAMML?.Add(new JBFNAMDKOHH(list3.get_Item(num2), PIKIKAFDMEM));
			}
		}
		if (PFOCHKBJJNK != null)
		{
			EKABFMCLCFC(PFOCHKBJJNK, EHDKPCDHHBC);
		}
		DAMFCKPLDOM();
		HJGMHCFOEGN();
		JDDIPKFHKPI();
		OGEKBPDABDD();
	}

	public void OGEKBPDABDD(bool FEAKADKGAIF)
	{
		if (!PIKIKAFDMEM || EEHDDDMMJEN == null)
		{
			return;
		}
		foreach (OGJHECHBGCD item in EEHDDDMMJEN)
		{
			item.AHIGNPGGMNC();
		}
		if (GHALIFMEJBO != null)
		{
			Renderer[] gHALIFMEJBO = GHALIFMEJBO;
			for (int i = 0; i < gHALIFMEJBO.Length; i++)
			{
				DFBFPIPEODI.EEJJFDLAEAG(gHALIFMEJBO[i], FEAKADKGAIF);
			}
		}
	}

	public static DACCCKOONAM NIDCEEDEBIH(GameObject FPGEFLMBLHH, KLFLCLAAAAC PAPJDGEPNMB, StageSide JHFANBOIACB, bool HGNBBLKAJPG = false)
	{
		DACCCKOONAM dACCCKOONAM = null;
		Material hGIPGNOFGAM = null;
		switch (PAPJDGEPNMB)
		{
		case KLFLCLAAAAC.eGun:
			dACCCKOONAM = new CNFAJBALCBL();
			break;
		case KLFLCLAAAAC.eEnemy:
			dACCCKOONAM = new FADAGOJEAJC();
			break;
		case KLFLCLAAAAC.eMech:
			dACCCKOONAM = new MFPBGOMKNCP();
			break;
		case KLFLCLAAAAC.eTranslate:
			hGIPGNOFGAM = new Material(APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eTranslateRole));
			dACCCKOONAM = new DACCCKOONAM();
			break;
		case KLFLCLAAAAC.eBeacon:
			hGIPGNOFGAM = new Material(APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.ePremoveRole));
			dACCCKOONAM = new DACCCKOONAM();
			break;
		case KLFLCLAAAAC.eSummoned:
			dACCCKOONAM = new DACCCKOONAM();
			break;
		case KLFLCLAAAAC.eEnemyWarning:
			hGIPGNOFGAM = new Material(APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eEnemyWarning));
			dACCCKOONAM = new FBBKEGJHCMN();
			break;
		case KLFLCLAAAAC.eInteraction:
			dACCCKOONAM = new DACCCKOONAM();
			break;
		}
		if (dACCCKOONAM == null)
		{
			LoggerHelper.Error("无法创建角色模型材质组件，未知的模型类型:" + PAPJDGEPNMB);
		}
		else
		{
			dACCCKOONAM.PIKIKAFDMEM = HGNBBLKAJPG && Application.isPlaying;
			dACCCKOONAM.LPGHBBNLIFA(FPGEFLMBLHH, hGIPGNOFGAM, JHFANBOIACB, PAPJDGEPNMB == KLFLCLAAAAC.eBeacon);
			dACCCKOONAM.MGELEELBENL();
		}
		return dACCCKOONAM;
	}

	public void GNOBPGCDHLJ(Material DJJEAPHOLIM)
	{
		PFOCHKBJJNK = DJJEAPHOLIM;
	}

	public Renderer MNEDMFGCKFP(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OEKJMPFAMML.Count)
		{
			return null;
		}
		return OEKJMPFAMML.get_Item(JFDBEBMJNEE).BBDIJKAODIH;
	}

	public void GCOIBHGFMOC()
	{
		if (PIKIKAFDMEM)
		{
			foreach (OGJHECHBGCD item in EEHDDDMMJEN)
			{
				item.BNHHADEGMEP();
			}
			if (GHALIFMEJBO != null)
			{
				Renderer[] gHALIFMEJBO = GHALIFMEJBO;
				for (int i = 0; i < gHALIFMEJBO.Length; i++)
				{
					DFBFPIPEODI.HHLLEKAAJPN(gHALIFMEJBO[i]);
				}
			}
			PIKIKAFDMEM = false;
		}
		OGAJPHOPEJG();
		GHALIFMEJBO = null;
		foreach (OGJHECHBGCD item2 in EEHDDDMMJEN)
		{
			item2.GCOIBHGFMOC();
		}
		EEHDDDMMJEN.Clear();
		foreach (JBFNAMDKOHH item3 in OEKJMPFAMML)
		{
			item3.GCOIBHGFMOC();
		}
		OEKJMPFAMML.Clear();
		MIIFJDFCDAP.Clear();
		DMCJEHJFHMN.Clear();
		UnityEngine.Object.Destroy(PFOCHKBJJNK);
	}

	public void EJONPNGLGBN(float HNCOOLDLPDC)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).PAEGMPDEDII(HNCOOLDLPDC);
		}
	}

	public virtual void MGELEELBENL()
	{
		FAACJNEEKPB.PFAIMPNOOBD mGOPAAIBMGG = FAACJNEEKPB.MGOPAAIBMGG;
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).LFLBDCIIPNO(mGOPAAIBMGG, IAFHCILEGPE);
		}
	}

	public void BNGCAIEBDAE(Renderer[] AJIMMKEHFMD, Color DEMILDDLMBN)
	{
		if (EEHDDDMMJEN == null || AJIMMKEHFMD == null || AJIMMKEHFMD.Length == 0)
		{
			return;
		}
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			OGJHECHBGCD oGJHECHBGCD = EEHDDDMMJEN.get_Item(i);
			if (oGJHECHBGCD == null || oGJHECHBGCD.FHMHHHPDLHO == null)
			{
				continue;
			}
			for (int j = 0; j < AJIMMKEHFMD.Length; j++)
			{
				if (AJIMMKEHFMD[j] != null && oGJHECHBGCD.FHMHHHPDLHO == AJIMMKEHFMD[j])
				{
					oGJHECHBGCD.LIGFHHIOPEO(DEMILDDLMBN);
					break;
				}
			}
		}
	}

	protected virtual void FEKFBGPKMDL()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).JFGBOLHOGAF(OGKNKFCJHKE);
		}
	}

	public void EMKJMNIPIHO(Color DEMILDDLMBN)
	{
		if (!(POENGJDAJBL == DEMILDDLMBN))
		{
			LOHFCHJJGHO = DEMILDDLMBN;
			JPAHGKBNDHK();
		}
	}

	protected virtual void KPEEFALDKKI()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).INKEHIOMEIF(BJFDNEOIBOA);
		}
	}

	public void EBENAMPGCJE(float NCAKKBGLALN, BFFAANBHFPO BLBAOLKJKLI, bool EECAHFGOACI = false)
	{
		if (Mathf.Abs(GKAMCCNLDGH - NCAKKBGLALN) < float.Epsilon)
		{
			return;
		}
		GKAMCCNLDGH = NCAKKBGLALN;
		foreach (Renderer item in MIIFJDFCDAP)
		{
			if (item != null)
			{
				item.enabled = GKAMCCNLDGH > 0.99f;
			}
		}
		if (PFOCHKBJJNK != null)
		{
			PFOCHKBJJNK.SetFloat(FJHBAODIMPM.GLEKMAEDCLH, GKAMCCNLDGH);
			return;
		}
		try
		{
			for (int i = 0; i < EEHDDDMMJEN.Count; i++)
			{
				if (EEHDDDMMJEN.get_Item(i) != null)
				{
					if (EECAHFGOACI)
					{
						EEHDDDMMJEN.get_Item(i).EBENAMPGCJE(GKAMCCNLDGH);
					}
					else
					{
						EEHDDDMMJEN.get_Item(i).EBENAMPGCJE(BLBAOLKJKLI.DCNCKLOKFJM, GKAMCCNLDGH);
					}
				}
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public void GKIGCMNOPFK(float HNCOOLDLPDC)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).GKIGCMNOPFK(HNCOOLDLPDC);
		}
	}

	private void DAMFCKPLDOM()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).FBODMJNGBKK();
		}
	}

	public void BNGCAIEBDAE(Color DEMILDDLMBN)
	{
		if (!(COLBBKAMPNE == DEMILDDLMBN))
		{
			COLBBKAMPNE = DEMILDDLMBN;
			MCOPPCMOMKM();
		}
	}

	public virtual void DHMJKBFNILJ(bool NMBFAHLNFFF)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).BCMEFLPKMEA(JLDANEKNAAH: true);
		}
	}

	public virtual void OGJKMGLPIMP()
	{
	}

	public void MBICLIHEICG(uint BJEEFAMCJLI)
	{
		Renderer[] gHALIFMEJBO = GHALIFMEJBO;
		for (int i = 0; i < gHALIFMEJBO.Length; i++)
		{
			gHALIFMEJBO[i].renderingLayerMask = BJEEFAMCJLI;
		}
	}

	public void ONLKDEBNODL(float HNCOOLDLPDC)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).ONLKDEBNODL(HNCOOLDLPDC);
		}
	}

	protected virtual bool HJGDHFCIEFH(Renderer BBDIJKAODIH)
	{
		if (PIKIKAFDMEM)
		{
			DFBFPIPEODI.IMEHFOJFKKB?.AKELCNMADKC(BBDIJKAODIH);
		}
		if (BBDIJKAODIH.sharedMaterials != null && BBDIJKAODIH.sharedMaterials.Length > 1 && BBDIJKAODIH.materials != null)
		{
			for (int i = 0; i < BBDIJKAODIH.sharedMaterials.Length; i++)
			{
				EDDAJCEDING(BBDIJKAODIH, i);
			}
			return true;
		}
		if (BBDIJKAODIH.sharedMaterial != null)
		{
			EDDAJCEDING(BBDIJKAODIH);
			return true;
		}
		return false;
	}

	private bool EHEFABEDBKE(Renderer PIKMELFJMGI)
	{
		return PIKMELFJMGI.gameObject.GetComponentInParent<RoleMaterialExclude>() != null;
	}

	public void BMGLNDLLGJO(bool NMBFAHLNFFF)
	{
		if (BJEBLLHMJII != NMBFAHLNFFF)
		{
			BJEBLLHMJII = NMBFAHLNFFF;
			for (int i = 0; i < OEKJMPFAMML.Count; i++)
			{
				OEKJMPFAMML.get_Item(i).JHPBPHNNDNB(NMBFAHLNFFF);
			}
		}
	}

	private static bool COMAENCKEDN(Material DJJEAPHOLIM)
	{
		if (DJJEAPHOLIM == null)
		{
			return false;
		}
		string name = DJJEAPHOLIM.name;
		if (!name.Contains("CharTransparent") && !name.Contains("EnemyTransparent"))
		{
			return name.Contains("HalfTransparent");
		}
		return true;
	}

	protected virtual void FBOHAIGENLB()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).ILFFCIKFIDD();
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).OCJHPGDFPFE(AEGBDPPNNHC);
		}
	}

	protected virtual void AFGCICCKKOA()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).KLAJNJKGGHF(BMNNBJKKPGG);
		}
	}

	public void EBENAMPGCJE(float NCAKKBGLALN)
	{
		EBENAMPGCJE(NCAKKBGLALN, BFFAANBHFPO.KFEPNBEHGIC, EECAHFGOACI: true);
	}

	public void IJFHAOLGLMI(Color DEMILDDLMBN, Color EOGEDDFNELD, float JFNOPJALJEH, out Color IHBJJEHFHHC, out float EMOKCGOMDDN)
	{
		IHBJJEHFHHC = Color.white;
		EMOKCGOMDDN = 0f;
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).IJFHAOLGLMI(DEMILDDLMBN, EOGEDDFNELD, JFNOPJALJEH, out IHBJJEHFHHC, out EMOKCGOMDDN);
		}
	}

	private bool MOCIKHEPPPE(Transform PPJGFEAOAKE, string LCHEENAAGGA)
	{
		while (PPJGFEAOAKE != null)
		{
			if (PPJGFEAOAKE.CompareTag(LCHEENAAGGA))
			{
				return true;
			}
			PPJGFEAOAKE = PPJGFEAOAKE.parent;
		}
		return false;
	}

	protected virtual void JPAHGKBNDHK()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).EMKJMNIPIHO(LOHFCHJJGHO);
		}
	}

	protected virtual void GPKAFHLEBGO()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).DNBOGOLLHGD(INALKJEHOJF);
		}
	}

	public void IBHLNCGFODE(int MOOIAKONNFG)
	{
		if (GHALIFMEJBO != null)
		{
			for (int i = 0; i < GHALIFMEJBO.Length; i++)
			{
				GHALIFMEJBO[i].gameObject.layer = MOOIAKONNFG;
			}
		}
	}

	public void GBOOEJBFHHJ(Color DEMILDDLMBN)
	{
		if (!(OIKGPBGGJML == DEMILDDLMBN))
		{
			OIKGPBGGJML = DEMILDDLMBN;
			PNNCCMOGOMB();
		}
	}

	public void ELFPEGBBCIC()
	{
		foreach (JBFNAMDKOHH item in OEKJMPFAMML)
		{
			item.ELFPEGBBCIC();
		}
		OGEKBPDABDD();
	}

	protected virtual void MPONADGCOLD()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).DLFPACIBLOF(HJKGGHNKPHO, IDGCFGDAACE);
		}
	}

	public virtual void NGNIIEJPBPD(Vector2 GOKNMDIDKNB)
	{
	}

	public virtual void CMHPDPOPLNE()
	{
		if (EEHDDDMMJEN != null)
		{
			for (int i = 0; i < EEHDDDMMJEN.Count; i++)
			{
				EEHDDDMMJEN.get_Item(i).CMHPDPOPLNE();
			}
			BJFDNEOIBOA = Color.white;
			OIKGPBGGJML = Color.white;
			POENGJDAJBL = Color.white;
			LOHFCHJJGHO = Color.white;
			INALKJEHOJF = Color.white;
		}
	}

	protected virtual void FKBOMCNEAMC()
	{
		foreach (Renderer item in MIIFJDFCDAP)
		{
			if (item != null)
			{
				item.enabled = GKAMCCNLDGH > 0.99f;
			}
		}
		if (PFOCHKBJJNK != null)
		{
			PFOCHKBJJNK.SetFloat(FJHBAODIMPM.GLEKMAEDCLH, GKAMCCNLDGH);
			return;
		}
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).DGGKOILCEBJ(GKAMCCNLDGH);
		}
		for (int j = 0; j < OEKJMPFAMML.Count; j++)
		{
			OEKJMPFAMML.get_Item(j).ELNPBNOFOEI(GKAMCCNLDGH);
		}
	}

	protected void DMGBNACLDNK(bool EHDKPCDHHBC = false)
	{
		if (GHALIFMEJBO == null)
		{
			return;
		}
		if (EEHDDDMMJEN == null)
		{
			EEHDDDMMJEN = new List<OGJHECHBGCD>();
		}
		else
		{
			EEHDDDMMJEN.Clear();
		}
		OEKJMPFAMML.Clear();
		for (int i = 0; i < GHALIFMEJBO.Length; i++)
		{
			if (HJGDHFCIEFH(GHALIFMEJBO[i]))
			{
				OEKJMPFAMML.Add(new JBFNAMDKOHH(GHALIFMEJBO[i], PIKIKAFDMEM));
			}
		}
		if (PFOCHKBJJNK != null)
		{
			EKABFMCLCFC(PFOCHKBJJNK, EHDKPCDHHBC);
		}
	}

	public void KJJHONEABAD(float IMBDBDFDNLH)
	{
		PFOCHKBJJNK?.SetFloat(GOAGHLMCKBM, IMBDBDFDNLH);
	}

	public void LABGPBNBCIE(bool KGLHBNLBMMA)
	{
		MEMHICICCOP = true;
		IFJOPPEDDIC = KGLHBNLBMMA;
		HJGMHCFOEGN();
	}

	private void EDDAJCEDING(Renderer BBDIJKAODIH, int JFDBEBMJNEE = -1)
	{
		Material dJJEAPHOLIM = ((JFDBEBMJNEE != -1) ? BBDIJKAODIH.materials[JFDBEBMJNEE] : BBDIJKAODIH.material);
		Material material = ((JFDBEBMJNEE != -1) ? BBDIJKAODIH.sharedMaterials[JFDBEBMJNEE] : BBDIJKAODIH.sharedMaterial);
		if (COMAENCKEDN(dJJEAPHOLIM) && material != null && !COMAENCKEDN(material))
		{
			dJJEAPHOLIM = material;
			if (PIKIKAFDMEM && Application.isPlaying)
			{
				dJJEAPHOLIM = new Material(material);
			}
		}
		EEHDDDMMJEN.Add(new OGJHECHBGCD(BBDIJKAODIH, dJJEAPHOLIM, JFDBEBMJNEE, BNLNACNJFHK));
	}

	protected virtual void MOMNKELBNGB()
	{
		PFOCHKBJJNK?.SetColor("_maine_color", BHNMILJOIMI);
	}

	public void INKEHIOMEIF(Color DEMILDDLMBN)
	{
		if (!(BJFDNEOIBOA == DEMILDDLMBN))
		{
			BJFDNEOIBOA = DEMILDDLMBN;
			KPEEFALDKKI();
		}
	}

	public void HMEAOPGLGBD(Color DEMILDDLMBN)
	{
		if (!(Math.Abs(POENGJDAJBL.r - DEMILDDLMBN.r) < float.Epsilon) || !(Math.Abs(POENGJDAJBL.g - DEMILDDLMBN.g) < float.Epsilon) || !(Math.Abs(POENGJDAJBL.b - DEMILDDLMBN.b) < float.Epsilon))
		{
			POENGJDAJBL = DEMILDDLMBN;
			DJNGILIOMEF();
		}
	}

	public void JFGBOLHOGAF(float IMBDBDFDNLH)
	{
		if (OGKNKFCJHKE != IMBDBDFDNLH)
		{
			OGKNKFCJHKE = IMBDBDFDNLH;
			FEKFBGPKMDL();
		}
	}

	public void AFKHCIHKKNL(bool NMBFAHLNFFF)
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).AFKHCIHKKNL(NMBFAHLNFFF);
		}
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (!(Mathf.Abs(GKAMCCNLDGH - NCAKKBGLALN) < float.Epsilon))
		{
			GKAMCCNLDGH = NCAKKBGLALN;
			FKBOMCNEAMC();
		}
	}

	public void JJPAINHJPAG()
	{
		MEMHICICCOP = false;
		IFJOPPEDDIC = true;
		HJGMHCFOEGN();
	}

	public void NLGABDHCNLG(int JFDBEBMJNEE)
	{
		JFDBEBMJNEE = Mathf.Min(JFDBEBMJNEE, 3);
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).NLGABDHCNLG(JFDBEBMJNEE);
		}
	}

	private void HJGMHCFOEGN()
	{
		if (EEHDDDMMJEN != null)
		{
			bool nMBFAHLNFFF = PPBPLIBKIOC && (!MEMHICICCOP || IFJOPPEDDIC);
			for (int i = 0; i < EEHDDDMMJEN.Count; i++)
			{
				EEHDDDMMJEN.get_Item(i).FELIHKPDNBG(nMBFAHLNFFF);
			}
		}
	}

	public void OGEKBPDABDD()
	{
		OGEKBPDABDD(FEAKADKGAIF: false);
	}

	protected virtual void KKOJHKGKOII()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).KPAJPCHOEPJ(NIFPHBFEOBH);
		}
	}

	public static void IGOLKHAFFFB(GameObject LLJMDMEOLKJ, KLFLCLAAAAC PAPJDGEPNMB, DACCCKOONAM BENLCAGKOJI)
	{
		BENLCAGKOJI.LLNELMECHDM(LLJMDMEOLKJ, PAPJDGEPNMB == KLFLCLAAAAC.eBeacon);
	}

	public void FELIHKPDNBG(bool NMBFAHLNFFF)
	{
		PPBPLIBKIOC = NMBFAHLNFFF;
		HJGMHCFOEGN();
	}

	public void EKABFMCLCFC(Material DJJEAPHOLIM, bool EHDKPCDHHBC = false)
	{
		for (int i = 0; i < OEKJMPFAMML.Count; i++)
		{
			OEKJMPFAMML.get_Item(i).HKHAIEPJKNN(DJJEAPHOLIM, EHDKPCDHHBC);
		}
		OGEKBPDABDD(FEAKADKGAIF: true);
	}

	protected virtual void DJNGILIOMEF()
	{
		for (int i = 0; i < EEHDDDMMJEN.Count; i++)
		{
			EEHDDDMMJEN.get_Item(i).HMEAOPGLGBD(POENGJDAJBL);
		}
	}
}
