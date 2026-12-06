using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KNEJPAAENOH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IHAHABMKGHE
	{
		public int PLNDEKDFFBJ;

		public List<uint> LFEPCEKEBFI;

		public IHAHABMKGHE()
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
	private sealed class PMCAJFMPOIA
	{
		public GNHHLMOFCEC.LIDIICAHPEO targetType;

		public PMCAJFMPOIA()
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

		internal void LOIFHBNIDOF(GameObject go)
		{
			GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, targetType);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
		}
	}

	private static readonly int POCODBPIKJM = Animator.StringToHash("Previous");

	private static readonly int MCHDLFOLIFB = Animator.StringToHash("Next");

	private static readonly int KLCGMMOJFGE = Animator.StringToHash("Visual");

	private IHAHABMKGHE JKDLNFGCMHA;

	private NKGGOFPEMDB PPHAAGKJIKL;

	private Transform ADOABENJKPN;

	private GameObject FCHHGADPFNI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Animator KNLOEPNJDIK;

	private Button EOEFCKDNDBN;

	private Text DCLHIBHKHKB;

	private Text EGBPIIPKODL;

	private Text JNIFLDMOINM;

	private Image JACADCHOLAN;

	private Text INMIDPCGPMI;

	private RectTransform DLBOLDEHEIP;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NABPEJGNHFA;

	private Text AEAANHJJKCO;

	private Text HOPPPGNNMCK;

	private RectTransform HNGPCDBALEO;

	private Text AMOAJGPOAAL;

	private Button JNANCDEFBOB;

	private BarrackCameraManager JPLAOKPLEJF => BarrackHelper.JPLAOKPLEJF;

	private KPAPOJAFCEN JNODPEICECO => BarrackHelper.JNODPEICECO;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PPHAAGKJIKL = new NKGGOFPEMDB(DLBOLDEHEIP, DLBOLDEHEIP);
		BAPLPIKFMKH();
		HFGOMCBNPIP();
	}

	public KNEJPAAENOH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		JKDLNFGCMHA = BLBAOLKJKLI.CEGOMBCLFEM as IHAHABMKGHE;
	}

	private void PFICLEPBOCG()
	{
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(LLODOHKONNJ.NPFPMHCCFCH);
		JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Weapon);
		Singleton<KELJMBAIJAC>.Instance.ADBEDPFPPGB(KELJMBAIJAC.DLCGLEACMJL.Overview, ICMIEHAKDDN: false);
		JPLAOKPLEJF.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: true);
		JPLAOKPLEJF.CPOEAPPAFAB();
		JNODPEICECO?.OEEGIHNKBGK(ECACABAAFDJ: false);
	}

	private void MNAHINJNOCM()
	{
		JKDLNFGCMHA.PLNDEKDFFBJ--;
		if (JKDLNFGCMHA.PLNDEKDFFBJ < 0)
		{
			JKDLNFGCMHA.PLNDEKDFFBJ = 0;
		}
		HFGOMCBNPIP();
		HHCFHJJGPMA(JKDLNFGCMHA.LFEPCEKEBFI.get_Item(JKDLNFGCMHA.PLNDEKDFFBJ));
		KNLOEPNJDIK.SetTrigger(POCODBPIKJM);
	}

	private void FFBDAFEOKGF()
	{
		KNLOEPNJDIK.SetBool(KLCGMMOJFGE, value: false);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PFICLEPBOCG();
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(LLODOHKONNJ.NPFPMHCCFCH);
		ADOABENJKPN = JPLAOKPLEJF.JIOEMOJHACM.transform.Find("Panel");
		FCHHGADPFNI = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Handbook/HandBookWeaponSkinBg.prefab", JPLAOKPLEJF.JIOEMOJHACM.transform);
		ADOABENJKPN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCHHGADPFNI.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<KELJMBAIJAC>.Instance.LIHEPEOLCDH(ACEKNIOGINA);
		Singleton<KELJMBAIJAC>.Instance.ENOHOOMPAOA(FFBDAFEOKGF);
		HHCFHJJGPMA(JKDLNFGCMHA.LFEPCEKEBFI.get_Item(JKDLNFGCMHA.PLNDEKDFFBJ));
	}

	protected override void CBNHIAGIGNK()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.15f);
		base.CBNHIAGIGNK();
	}

	private void NMNEPKJHMBE()
	{
		JKDLNFGCMHA.PLNDEKDFFBJ++;
		if (JKDLNFGCMHA.PLNDEKDFFBJ >= JKDLNFGCMHA.LFEPCEKEBFI.Count)
		{
			JKDLNFGCMHA.PLNDEKDFFBJ = JKDLNFGCMHA.LFEPCEKEBFI.Count - 1;
		}
		HFGOMCBNPIP();
		HHCFHJJGPMA(JKDLNFGCMHA.LFEPCEKEBFI.get_Item(JKDLNFGCMHA.PLNDEKDFFBJ));
		KNLOEPNJDIK.SetTrigger(MCHDLFOLIFB);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = JDCDBANLCCB;
		PPHAAGKJIKL.FEJIFPHPEGM(MNAHINJNOCM);
		PPHAAGKJIKL.COLOPNEGPOD(NMNEPKJHMBE);
	}

	private void DDGJGDKJJMG(MKMOGDHAEGO MHAHJLGMLEO, bool MLAEJJNBIAI)
	{
		uint num = LKPKEOCIFAI.HPDDIGJLPNE.GetDataById(MHAHJLGMLEO.PAPJDGEPNMB).BJHIGAPDGBP[0];
		HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(num, null, null, HOLJOACHMPG: true, MHAHJLGMLEO.IHCHOJFOAAJ);
		CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(num);
		cCLIEPEBJPB.OGJKFNOHBJN(eGPCDADEGAM);
		Singleton<KELJMBAIJAC>.Instance.KBPEOFBDIHK(cCLIEPEBJPB, EALCPMALNGP: true, MLAEJJNBIAI, MGJCCLKOJLI: false);
		if (MLAEJJNBIAI)
		{
			Singleton<KELJMBAIJAC>.Instance.CBMCAILKABF();
		}
		else
		{
			Singleton<KELJMBAIJAC>.Instance.JFLLFOBKDNC();
		}
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HHCFHJJGPMA(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JNIFLDMOINM.text = dataById.HPIFBBHAPHL.EFBNCCHMFCE;
		JACADCHOLAN.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL, JACADCHOLAN.color.a);
		MKMOGDHAEGO dataById2 = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(PLNOKHGIEKN.HFKGKBDACPP((LGKMAACCKOO)dataById.PAPJDGEPNMB, dataById.IHCHOJFOAAJ));
		if (dataById2 != null)
		{
			PMCAJFMPOIA CS_0024_003C_003E8__locals2 = new PMCAJFMPOIA();
			bool flag = Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(60u, dataById2.IHCHOJFOAAJ);
			Text aEAANHJJKCO = AEAANHJJKCO;
			string text = (HOPPPGNNMCK.text = dataById.GOLBJICPKEE.ToString());
			aEAANHJJKCO.text = text;
			DLKGNKNFGEA.KJKHOEOBEPE(!flag);
			NABPEJGNHFA.KJKHOEOBEPE(flag);
			CAAHGJBFEFC dataById3 = LKPKEOCIFAI.BDFGLDMDAMM.GetDataById(dataById2.OMOIMIHMAFF);
			EGBPIIPKODL.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
			EPNHOJCKGEP dataById4 = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(dataById2.PAPJDGEPNMB);
			INMIDPCGPMI.text = HOMJKCMHFCE.OEFJKLGKDEC(590035, dataById4.LOFOELMBDBM.EFBNCCHMFCE);
			CS_0024_003C_003E8__locals2.targetType = (dataById2.IICELMMHJHB ? GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect : GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
			MHCKECCEIAH.DCCGIKDBLPO(JNANCDEFBOB).onClick = (GameObject go) =>
			{
				GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, CS_0024_003C_003E8__locals2.targetType);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
			};
			RectTransform rectTransform = JNANCDEFBOB.transform.Find("Root/Trans_IconPaint")?.GetComponent<RectTransform>();
			RectTransform rectTransform2 = JNANCDEFBOB.transform.Find("Root/Trans_IconEffect")?.GetComponent<RectTransform>();
			rectTransform?.EJIOKCJNFOL(!dataById2.IICELMMHJHB);
			if ((object)rectTransform2 != null)
			{
				rectTransform2.EJIOKCJNFOL(dataById2.IICELMMHJHB);
			}
			HNGPCDBALEO.KJKHOEOBEPE(!flag);
			AMOAJGPOAAL.text = dataById2.GIJJAKIBKHF.EFBNCCHMFCE;
			DDGJGDKJJMG(dataById2, flag);
			Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)dataById.PAPJDGEPNMB, dataById2.IHCHOJFOAAJ);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EGBPIIPKODL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StyleName");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		INMIDPCGPMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunType");
		DLBOLDEHEIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContainer_ArrowButton");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		AEAANHJJKCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointNumLock");
		HOPPPGNNMCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PointNumUnlock");
		HNGPCDBALEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockState");
		AMOAJGPOAAL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnlockTip");
		JNANCDEFBOB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Effect");
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: false);
		JPLAOKPLEJF.DEJNBOGKFLG();
		Singleton<KELJMBAIJAC>.Instance.LDKOOJIPNPH();
		Singleton<KELJMBAIJAC>.Instance.DLJCFKCDACF();
		Singleton<KELJMBAIJAC>.Instance.DHMKLAHFEDD();
		JNODPEICECO?.OEEGIHNKBGK(ECACABAAFDJ: true);
		ADOABENJKPN.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FCHHGADPFNI);
		FCHHGADPFNI = null;
		GIJKHKOKNJF();
		PPHAAGKJIKL?.MHEEICBDOEE();
		PPHAAGKJIKL = null;
		JPLAOKPLEJF.DEJNBOGKFLG();
		JNODPEICECO?.OEEGIHNKBGK(ECACABAAFDJ: true);
		Singleton<KELJMBAIJAC>.Instance.LDKOOJIPNPH();
		base.FALCDMCOLAO();
	}

	private void HFGOMCBNPIP()
	{
		PPHAAGKJIKL.DHMMAECJJPA.KJKHOEOBEPE(JKDLNFGCMHA.PLNDEKDFFBJ > 0);
		PPHAAGKJIKL.KHOEHFIDBCE.KJKHOEOBEPE(JKDLNFGCMHA.PLNDEKDFFBJ < JKDLNFGCMHA.LFEPCEKEBFI.Count - 1);
	}

	private void GIJKHKOKNJF()
	{
		PPHAAGKJIKL.FEJIFPHPEGM(null);
		PPHAAGKJIKL.OCLLDACDFED(null);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = JDCDBANLCCB;
	}

	private void ACEKNIOGINA()
	{
		KNLOEPNJDIK.SetBool(KLCGMMOJFGE, value: true);
	}
}
