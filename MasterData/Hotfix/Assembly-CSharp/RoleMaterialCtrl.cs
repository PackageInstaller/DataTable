using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using LogEngine;
using UnityEngine;

[ExecuteInEditMode]
public class RoleMaterialCtrl : MonoBehaviour, LHKHIPOIJKD
{
	public enum PKMKJKDGPHK
	{
		Alpha,
		AlphaDZ,
		BloomColor,
		BloomIntensity,
		Num
	}

	[CompilerGenerated]
	private sealed class FGEJNPBPKGK
	{
		public float lerp;

		public RoleMaterialCtrl _003C_003E4__this;

		internal void JGKHGLCKBFP(float x)
		{
			lerp = x;
		}

		public FGEJNPBPKGK()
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

		internal void EMALDMJBDHN()
		{
			_003C_003E4__this.GKIGCMNOPFK(lerp);
		}

		internal float EMOBAMMDAME()
		{
			return lerp;
		}
	}

	[CompilerGenerated]
	private sealed class EMKDJMJGFHB
	{
		public float lerp;

		public RoleMaterialCtrl _003C_003E4__this;

		internal void IIJDHBKPHDG(float x)
		{
			lerp = x;
		}

		internal void DGGMKBDCLGG()
		{
			_003C_003E4__this.GKIGCMNOPFK(lerp);
		}

		internal float EEGDBFILBNO()
		{
			return lerp;
		}

		public EMKDJMJGFHB()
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

	private GDOFNOAKFPP[] MOCAENCKMHE = new GDOFNOAKFPP[4];

	private List<GDOFNOAKFPP> IIPOGAMCKJH = new List<GDOFNOAKFPP>();

	private List<OINMIENMDMH> ILNFPMFJGED = new List<OINMIENMDMH>();

	private List<OINMIENMDMH> EBCBPENJJKP = new List<OINMIENMDMH>();

	public DACCCKOONAM roleMat;

	public Texture2D[] eyeTextures;

	public Vector2 eyeUV = Vector2.zero;

	private Vector2 PFMMFIKFNGI = Vector2.zero;

	public float eyeTex;

	private int FKJLHPPAKBJ;

	[CompilerGenerated]
	private KIOINEHAAON BOELOFMGCEF__BackingField;

	private FOLIEOFGDCF IOGFBKLIEBA;

	public KIOINEHAAON BOMIMINACPJ
	{
		[CompilerGenerated]
		get
		{
			return BOELOFMGCEF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BOELOFMGCEF__BackingField = value;
		}
	}

	public void KPAJPCHOEPJ(float NJGANAFNJKD)
	{
		if (roleMat != null)
		{
			roleMat.KPAJPCHOEPJ(NJGANAFNJKD);
		}
	}

	public void NIJCKENBIHJ()
	{
		if (roleMat == null)
		{
			KDFKFMAENDA();
			KIIKEEAJAKM();
			ILNFPMFJGED.Clear();
			EBCBPENJJKP.Clear();
		}
		else
		{
			DGGKOILCEBJ(1f);
			roleMat.OGAJPHOPEJG();
			KDFKFMAENDA();
			KIIKEEAJAKM();
			ILNFPMFJGED.Clear();
			EBCBPENJJKP.Clear();
		}
	}

	private void DIHEACKCLAM(GDOFNOAKFPP NPOONBKCEDO)
	{
		if (roleMat != null)
		{
			roleMat.KLAJNJKGGHF(NPOONBKCEDO.IMBDBDFDNLH);
		}
	}

	public void KLAJNJKGGHF(float BHCGKACPHII)
	{
		if (roleMat != null)
		{
			roleMat.KLAJNJKGGHF(BHCGKACPHII);
		}
	}

	private void KDFKFMAENDA()
	{
		GDOFNOAKFPP[] mOCAENCKMHE = MOCAENCKMHE;
		for (int i = 0; i < mOCAENCKMHE.Length; i++)
		{
			mOCAENCKMHE[i]?.GCOIBHGFMOC();
		}
		Array.Clear(MOCAENCKMHE, 0, MOCAENCKMHE.Length);
		IIPOGAMCKJH.Clear();
	}

	public void PNEJOCMFELL(Color OCNPADAJFLG, float GMLNMKJCLGK = 10f)
	{
		AKMPJOFBDFC(PKMKJKDGPHK.BloomColor, KDEONMIHJCC.Lerp, OCNPADAJFLG, GMLNMKJCLGK);
	}

	public void MPGBDIGEDLG(bool NMBFAHLNFFF)
	{
		if (roleMat != null)
		{
			roleMat.MPGBDIGEDLG(NMBFAHLNFFF);
		}
	}

	public void BAAPGCDOJJP()
	{
		if (roleMat != null)
		{
			roleMat.BAAPGCDOJJP();
		}
	}

	public void HMEAOPGLGBD(Color DEMILDDLMBN)
	{
		if (roleMat != null)
		{
			roleMat.HMEAOPGLGBD(DEMILDDLMBN);
		}
	}

	public void KFDHANEDMIN()
	{
		KAOHEJJDPAB(0f, Color.white);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (roleMat != null)
		{
			roleMat.OCJHPGDFPFE(AEGBDPPNNHC);
		}
	}

	private GDOFNOAKFPP AKMPJOFBDFC(PKMKJKDGPHK OEHBJHOIKDN, KDEONMIHJCC PAPJDGEPNMB, object OCNPADAJFLG, float GMLNMKJCLGK)
	{
		return AKMPJOFBDFC(OEHBJHOIKDN, PAPJDGEPNMB, OCNPADAJFLG, GMLNMKJCLGK, 0);
	}

	public void EMKJMNIPIHO(Color DEMILDDLMBN)
	{
		if (roleMat != null)
		{
			roleMat.EMKJMNIPIHO(DEMILDDLMBN);
		}
	}

	private void OnDestroy()
	{
		roleMat?.GCOIBHGFMOC();
		KDFKFMAENDA();
		foreach (OINMIENMDMH item in ILNFPMFJGED)
		{
			item.GCOIBHGFMOC();
		}
		ILNFPMFJGED.Clear();
		EBCBPENJJKP.Clear();
		IOGFBKLIEBA = null;
	}

	public void AFKHCIHKKNL(bool NMBFAHLNFFF)
	{
		if (roleMat != null)
		{
			roleMat.AFKHCIHKKNL(NMBFAHLNFFF);
		}
	}

	private GDOFNOAKFPP JLCNPLPGLEE(PKMKJKDGPHK OEHBJHOIKDN, KDEONMIHJCC PAPJDGEPNMB, object OCNPADAJFLG, float GMLNMKJCLGK = 10f)
	{
		switch (OEHBJHOIKDN)
		{
		case PKMKJKDGPHK.Alpha:
		{
			float num3 = roleMat.NCAKKBGLALN;
			float num4 = (float)OCNPADAJFLG;
			if (num3 == num4)
			{
				return null;
			}
			return new OFDLNAFDKHN(PAPJDGEPNMB, num3, num4, PDGOGJIMPML, GMLNMKJCLGK);
		}
		case PKMKJKDGPHK.AlphaDZ:
		{
			float oDLGJBEFNKN = roleMat.NCAKKBGLALN;
			float dMBANKANKKK = (float)OCNPADAJFLG;
			return new DFJEJJOPJPL(PAPJDGEPNMB, oDLGJBEFNKN, dMBANKANKKK, JPDEDDCKJED, GMLNMKJCLGK);
		}
		case PKMKJKDGPHK.BloomColor:
			return new EGOEEBPOCBD(PAPJDGEPNMB, 0f, 1f, PPDLOOLMGNE, GMLNMKJCLGK)
			{
				CONEILLICCH = roleMat.DAHICPIOKAM,
				JCECOLIPJCB = (Color)OCNPADAJFLG
			};
		case PKMKJKDGPHK.BloomIntensity:
		{
			float num = roleMat.KHJIEOBANPI;
			float num2 = (float)OCNPADAJFLG;
			if (num == num2)
			{
				return null;
			}
			return new OFDLNAFDKHN(PAPJDGEPNMB, num, num2, DIHEACKCLAM, GMLNMKJCLGK);
		}
		default:
			LoggerHelper.Error("未知的渐变特效！");
			return null;
		}
	}

	[CompilerGenerated]
	private void NJABPDCELJD(OJHOLIJLDHI NPOONBKCEDO)
	{
		ONLKDEBNODL(Mathf.Clamp01(NPOONBKCEDO.IMBDBDFDNLH));
	}

	public GDOFNOAKFPP EPLGGAICGID(BFFAANBHFPO BLBAOLKJKLI, KDEONMIHJCC PMKMHMOLIID)
	{
		GDOFNOAKFPP gDOFNOAKFPP = AKMPJOFBDFC(PKMKJKDGPHK.AlphaDZ, PMKMHMOLIID, BLBAOLKJKLI.KIKANGPFNOG, BLBAOLKJKLI.GMLNMKJCLGK, BLBAOLKJKLI);
		(gDOFNOAKFPP as DFJEJJOPJPL).BBCPBFDBLBM();
		gDOFNOAKFPP.Update();
		return gDOFNOAKFPP;
	}

	private void LMNJMNBMAND()
	{
		if (PFMMFIKFNGI != eyeUV)
		{
			roleMat.NGNIIEJPBPD(eyeUV);
			PFMMFIKFNGI = eyeUV;
		}
		int num = ((eyeTex >= (float)FKJLHPPAKBJ) ? Mathf.FloorToInt(eyeTex) : Mathf.CeilToInt(eyeTex));
		if (FKJLHPPAKBJ != num)
		{
			if (eyeTextures != null && eyeTex < (float)eyeTextures.Length)
			{
				roleMat.KPBLCBLOJDO(eyeTextures[num]);
			}
			FKJLHPPAKBJ = num;
		}
	}

	private void JPDEDDCKJED(GDOFNOAKFPP NPOONBKCEDO)
	{
		if (roleMat != null)
		{
			if (!NPOONBKCEDO.HPLEJNFMHJN<BFFAANBHFPO>(out var IMBDBDFDNLH))
			{
				LoggerHelper.Error("FadeProcAlphaDZ FadePassParam 参数错误");
			}
			else
			{
				roleMat.EBENAMPGCJE(NPOONBKCEDO.IMBDBDFDNLH, IMBDBDFDNLH);
			}
		}
	}

	public void CMHPDPOPLNE()
	{
		if (roleMat != null)
		{
			roleMat.CMHPDPOPLNE();
		}
	}

	public void ACOBPNJNGLC(float OCNPADAJFLG, float GMLNMKJCLGK = 10f)
	{
		AKMPJOFBDFC(PKMKJKDGPHK.BloomIntensity, KDEONMIHJCC.Lerp, OCNPADAJFLG, GMLNMKJCLGK);
	}

	private void PDGOGJIMPML(GDOFNOAKFPP NPOONBKCEDO)
	{
		if (roleMat != null)
		{
			roleMat.DGGKOILCEBJ(NPOONBKCEDO.IMBDBDFDNLH);
		}
	}

	public void KNEPBHAHGHF(Texture DILMMFILMGH, float LDFDKFBCNIF, float MKLGCENPBKL, float BKAHDCCPEHL = 0f)
	{
		KIIKEEAJAKM();
		DGGKOILCEBJ(1f);
		roleMat.HNCAAMOOPPE(DILMMFILMGH, FMDHHEJLPML: true);
		if (BKAHDCCPEHL >= LDFDKFBCNIF + MKLGCENPBKL)
		{
			ONLKDEBNODL(1f);
			return;
		}
		OJHOLIJLDHI oJHOLIJLDHI = new OJHOLIJLDHI(LDFDKFBCNIF, MKLGCENPBKL, (OJHOLIJLDHI NPOONBKCEDO) =>
		{
			ONLKDEBNODL(Mathf.Clamp01(NPOONBKCEDO.IMBDBDFDNLH));
		}, BKAHDCCPEHL);
		oJHOLIJLDHI.LHHNLIMKJJO(0f);
		ILNFPMFJGED.Add(oJHOLIJLDHI);
	}

	private void DHAMDCBPHML(uint OMDPMFDBGBO, bool IEKENHGJGHD)
	{
		if (OMDPMFDBGBO != 1)
		{
			return;
		}
		roleMat.AFKHCIHKKNL(NMBFAHLNFFF: false);
		if (IEKENHGJGHD)
		{
			GKIGCMNOPFK(0f);
			return;
		}
		EMKDJMJGFHB CS_0024_003C_003E8__locals6 = new EMKDJMJGFHB();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.lerp = 1f;
		DOTween.To(() => CS_0024_003C_003E8__locals6.lerp, (float x) =>
		{
			CS_0024_003C_003E8__locals6.lerp = x;
		}, 0f, 0.5f).OnUpdate(() =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.GKIGCMNOPFK(CS_0024_003C_003E8__locals6.lerp);
		});
	}

	public void FIDAKHOOELG(float LDFDKFBCNIF, float MKLGCENPBKL, uint CBKPFODNJLH, uint NIBPJNFAFLJ, bool IEKENHGJGHD)
	{
		roleMat.ELFPEGBBCIC();
		switch ((GFKFJCCPAGM)NIBPJNFAFLJ)
		{
		case GFKFJCCPAGM.Normal:
			if (CBKPFODNJLH == NIBPJNFAFLJ)
			{
				break;
			}
			{
				foreach (GFKFJCCPAGM value in Enum.GetValues(typeof(GFKFJCCPAGM)))
				{
					if (value != GFKFJCCPAGM.Normal)
					{
						DHAMDCBPHML((uint)value, IEKENHGJGHD);
					}
				}
				break;
			}
		case GFKFJCCPAGM.Stealth:
		{
			if (CBKPFODNJLH != NIBPJNFAFLJ)
			{
				DHAMDCBPHML(NIBPJNFAFLJ, IEKENHGJGHD);
			}
			roleMat.AFKHCIHKKNL(NMBFAHLNFFF: true);
			if (IEKENHGJGHD)
			{
				GKIGCMNOPFK(1f);
				break;
			}
			FGEJNPBPKGK CS_0024_003C_003E8__locals6 = new FGEJNPBPKGK();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.lerp = 0f;
			DOTween.To(() => CS_0024_003C_003E8__locals6.lerp, (float x) =>
			{
				CS_0024_003C_003E8__locals6.lerp = x;
			}, 1f, 0.5f).OnUpdate(() =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.GKIGCMNOPFK(CS_0024_003C_003E8__locals6.lerp);
			});
			break;
		}
		case GFKFJCCPAGM.Parasitism1:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eParasitism1) });
			break;
		case GFKFJCCPAGM.Parasitism2:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eParasitism2) });
			break;
		case GFKFJCCPAGM.Parasitism3:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eParasitism3) });
			break;
		case GFKFJCCPAGM.FrostLightning:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eFrostLightning1) });
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eFrostLightning2) });
			break;
		case GFKFJCCPAGM.PoisonGridLv1:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.ePoisonGridLv1) });
			break;
		case GFKFJCCPAGM.PoisonGridLv2:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.ePoisonGridLv2) });
			break;
		case GFKFJCCPAGM.PoisonGridLv3:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.ePoisonGridLv3) });
			break;
		case GFKFJCCPAGM.Freeze:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eFreeze) });
			break;
		case GFKFJCCPAGM.UAV:
			roleMat.ILKKMHPIJIB(new List<Material> { APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eUAV) });
			break;
		case GFKFJCCPAGM.Test:
		case GFKFJCCPAGM.Invisible:
		case (GFKFJCCPAGM)8:
		case GFKFJCCPAGM.EnemyMirror:
			break;
		}
	}

	public void JFGBOLHOGAF(float IMBDBDFDNLH)
	{
		if (roleMat != null)
		{
			roleMat.JFGBOLHOGAF(IMBDBDFDNLH);
		}
	}

	public void BNGCAIEBDAE(Color DEMILDDLMBN)
	{
		if (roleMat != null)
		{
			roleMat.BNGCAIEBDAE(DEMILDDLMBN);
		}
	}

	public void FELIHKPDNBG(bool DOPNDNCHIAB)
	{
		if (roleMat != null)
		{
			roleMat.FELIHKPDNBG(DOPNDNCHIAB);
		}
	}

	public void INKEHIOMEIF(Color IANNFBPEMEH)
	{
		if (roleMat != null)
		{
			roleMat.INKEHIOMEIF(IANNFBPEMEH);
		}
	}

	public void JDILFIPPPDL(FOLIEOFGDCF MJCGECFOFLP)
	{
		IOGFBKLIEBA = MJCGECFOFLP;
	}

	public void HKALNJECLMP(bool POOPONGOOKN)
	{
		if (roleMat != null)
		{
			StageSide jHFANBOIACB = ((!POOPONGOOKN) ? StageSide.Player1 : StageSide.Player2);
			roleMat.DEOACMKIOAA(jHFANBOIACB);
		}
	}

	public void DNBOGOLLHGD(Color DEMILDDLMBN)
	{
		if (roleMat != null)
		{
			roleMat.DNBOGOLLHGD(DEMILDDLMBN);
		}
	}

	public void CEDMHAJBHOE(float OCNPADAJFLG, float GMLNMKJCLGK = 10f)
	{
		AKMPJOFBDFC(PKMKJKDGPHK.Alpha, KDEONMIHJCC.Immediately, OCNPADAJFLG, GMLNMKJCLGK);
	}

	public void NBFJAKOOHBL(Color DEMILDDLMBN)
	{
		if (roleMat != null)
		{
			roleMat.NBFJAKOOHBL(DEMILDDLMBN);
		}
	}

	public void DHMJKBFNILJ(bool DOPNDNCHIAB)
	{
		if (roleMat != null)
		{
			roleMat.DHMJKBFNILJ(DOPNDNCHIAB);
		}
	}

	public void GKIGCMNOPFK(float HNCOOLDLPDC)
	{
		if (roleMat != null)
		{
			roleMat.GKIGCMNOPFK(HNCOOLDLPDC);
		}
	}

	public void EBENAMPGCJE(float IANNFBPEMEH)
	{
		if (roleMat != null)
		{
			GDOFNOAKFPP gDOFNOAKFPP = MOCAENCKMHE[1];
			gDOFNOAKFPP?.OFCHJEBIIKP();
			if (!gDOFNOAKFPP.HPLEJNFMHJN<BFFAANBHFPO>(out var IMBDBDFDNLH))
			{
				LoggerHelper.Error("FadeProcAlphaDZ FadePassParam 参数错误");
			}
			else
			{
				roleMat.EBENAMPGCJE(IANNFBPEMEH, IMBDBDFDNLH);
			}
		}
	}

	public void GBOOEJBFHHJ(Color DEMILDDLMBN)
	{
		if (roleMat != null)
		{
			roleMat.GBOOEJBFHHJ(DEMILDDLMBN);
		}
	}

	private GDOFNOAKFPP AKMPJOFBDFC<T>(PKMKJKDGPHK OEHBJHOIKDN, KDEONMIHJCC PAPJDGEPNMB, object OCNPADAJFLG, float GMLNMKJCLGK, T BLBAOLKJKLI)
	{
		GDOFNOAKFPP gDOFNOAKFPP = MOCAENCKMHE[(int)OEHBJHOIKDN];
		if (gDOFNOAKFPP != null)
		{
			gDOFNOAKFPP.GGMBBFPLMHH(PAPJDGEPNMB, OCNPADAJFLG, GMLNMKJCLGK);
			gDOFNOAKFPP.AOFGIMOJMBC(BLBAOLKJKLI);
			return gDOFNOAKFPP;
		}
		gDOFNOAKFPP = JLCNPLPGLEE(OEHBJHOIKDN, PAPJDGEPNMB, OCNPADAJFLG, GMLNMKJCLGK);
		if (gDOFNOAKFPP == null)
		{
			return null;
		}
		gDOFNOAKFPP.AOFGIMOJMBC(BLBAOLKJKLI);
		MOCAENCKMHE[(int)OEHBJHOIKDN] = gDOFNOAKFPP;
		IIPOGAMCKJH.Add(gDOFNOAKFPP);
		gDOFNOAKFPP.Update();
		return gDOFNOAKFPP;
	}

	public void KAOHEJJDPAB(float FMDDONDECMJ, Color DEMILDDLMBN)
	{
		if (roleMat != null)
		{
			roleMat.KAOHEJJDPAB(FMDDONDECMJ, DEMILDDLMBN);
		}
	}

	public void DGGKOILCEBJ(float IANNFBPEMEH)
	{
		if (roleMat != null)
		{
			MOCAENCKMHE[0]?.OFCHJEBIIKP();
			roleMat.DGGKOILCEBJ(IANNFBPEMEH);
		}
	}

	private void PPDLOOLMGNE(GDOFNOAKFPP NPOONBKCEDO)
	{
		if (roleMat != null && NPOONBKCEDO is EGOEEBPOCBD eGOEEBPOCBD)
		{
			roleMat.INKEHIOMEIF(eGOEEBPOCBD.DEMILDDLMBN);
		}
	}

	public void IJFHAOLGLMI(Color DEMILDDLMBN, Color EOGEDDFNELD, float JFNOPJALJEH, out Color IHBJJEHFHHC, out float EMOKCGOMDDN)
	{
		IHBJJEHFHHC = Color.white;
		EMOKCGOMDDN = 0f;
		if (roleMat != null)
		{
			roleMat.IJFHAOLGLMI(DEMILDDLMBN, EOGEDDFNELD, JFNOPJALJEH, out IHBJJEHFHHC, out EMOKCGOMDDN);
		}
	}

	public void KIIKEEAJAKM()
	{
		for (int num = ILNFPMFJGED.Count - 1; num >= 0; num--)
		{
			if (ILNFPMFJGED.get_Item(num) is OJHOLIJLDHI oJHOLIJLDHI)
			{
				oJHOLIJLDHI.GCOIBHGFMOC();
				ILNFPMFJGED.RemoveAt(num);
			}
		}
		if (roleMat != null)
		{
			roleMat.HNCAAMOOPPE(null, FMDHHEJLPML: false);
			roleMat.ONLKDEBNODL(0f);
			roleMat.EJONPNGLGBN(1f);
		}
	}

	public void Update()
	{
		for (int num = IIPOGAMCKJH.Count - 1; num >= 0; num--)
		{
			GDOFNOAKFPP gDOFNOAKFPP = IIPOGAMCKJH.get_Item(num);
			gDOFNOAKFPP.Update();
			if (gDOFNOAKFPP.IDHNLKIIHLM)
			{
				for (int i = 0; i < MOCAENCKMHE.Length; i++)
				{
					if (MOCAENCKMHE[i] == gDOFNOAKFPP)
					{
						MOCAENCKMHE[i] = null;
						break;
					}
				}
				IIPOGAMCKJH.RemoveAt(num);
			}
		}
		EBCBPENJJKP.Clear();
		EBCBPENJJKP.AddRange(ILNFPMFJGED);
		float num2 = ((IOGFBKLIEBA != null) ? IOGFBKLIEBA.EELCGOKKNAE : 1f);
		foreach (OINMIENMDMH item in EBCBPENJJKP)
		{
			item.LHHNLIMKJJO(Time.deltaTime * num2);
			if (item.JKPOJKJHLAM)
			{
				ILNFPMFJGED.Remove(item);
				item.GCOIBHGFMOC();
			}
		}
		LMNJMNBMAND();
	}

	public void ONLKDEBNODL(float HNCOOLDLPDC)
	{
		if (roleMat != null)
		{
			roleMat.ONLKDEBNODL(HNCOOLDLPDC);
			roleMat.EJONPNGLGBN(Mathf.Clamp(1f - HNCOOLDLPDC * 2f, 0f, 1f));
		}
	}
}
