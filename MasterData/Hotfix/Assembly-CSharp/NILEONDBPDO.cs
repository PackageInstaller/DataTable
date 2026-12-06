using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NILEONDBPDO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ODDPMJKMCMB
	{
		public uint BBADBPKMNDA;

		public ODDPMJKMCMB()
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

	private uint BBADBPKMNDA;

	private uint FJLKCMJILKD;

	private List<uint> POEKCBAKJAJ = new List<uint>();

	private List<GJNFJPCIJEJ> ILGGFPCLDGM = new List<GJNFJPCIJEJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController JBOBDDPIHMG;

	private Button KGBCMHPKFJI;

	private RectTransform HOGCKGNCCJC;

	private UIReplaceSkin PHCECPODPJA;

	private void AIMJNFHFIIJ(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			HFKAEGCLGKO.ECGBIBIKJPB(BBADBPKMNDA, KGKLCFEOLPC.ReasonSub2TotalScore);
			IPPHGLHMOEI();
		}
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		GJNFJPCIJEJ gJNFJPCIJEJ = (GJNFJPCIJEJ)(OIAPNLFMIFI.DMLAAAJAFLL = new GJNFJPCIJEJ(OIAPNLFMIFI.HEBBAPGFALO));
		gJNFJPCIJEJ.KLGKJEGPMID(GFBDMOBJMCJ);
		ILGGFPCLDGM.Add(gJNFJPCIJEJ);
	}

	[CompilerGenerated]
	private int BCCJPFICBNH(uint EPKAPFGDHLC, uint JEOBKKJDPFE)
	{
		bool flag = Singleton<BNDNAEHHCIL>.Instance.LABEIMIAFAG(BBADBPKMNDA, EPKAPFGDHLC);
		bool value = Singleton<BNDNAEHHCIL>.Instance.LABEIMIAFAG(BBADBPKMNDA, JEOBKKJDPFE);
		int num = flag.CompareTo(value);
		if (num != 0)
		{
			return num;
		}
		KOKAKOFIFFO dataById = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(EPKAPFGDHLC);
		KOKAKOFIFFO dataById2 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(JEOBKKJDPFE);
		flag = FJLKCMJILKD >= dataById.ELFHGHBOKBE;
		value = FJLKCMJILKD >= dataById2.ELFHGHBOKBE;
		num = flag.CompareTo(value);
		if (num != 0)
		{
			return -num;
		}
		return dataById.ELFHGHBOKBE.CompareTo(dataById2.ELFHGHBOKBE);
	}

	private void IPPHGLHMOEI()
	{
		for (int i = 0; i < ILGGFPCLDGM.Count; i++)
		{
			GJNFJPCIJEJ gJNFJPCIJEJ = ILGGFPCLDGM.get_Item(i);
			ILGGFPCLDGM.get_Item(i).BHHGAGMDCOK(Singleton<BNDNAEHHCIL>.Instance.LABEIMIAFAG(BBADBPKMNDA, gJNFJPCIJEJ.IHCHOJFOAAJ));
		}
		HOGCKGNCCJC.KJKHOEOBEPE(Singleton<BNDNAEHHCIL>.Instance.GKMDLFIODKD(BBADBPKMNDA));
	}

	private void GFBDMOBJMCJ(uint IHCHOJFOAAJ)
	{
		Singleton<BNDNAEHHCIL>.Instance.CIMCNOKJKEM(BBADBPKMNDA, IHCHOJFOAAJ, AIMJNFHFIIJ);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
		KGBCMHPKFJI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ReceiveAll");
		HOGCKGNCCJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReceiveAll");
		PHCECPODPJA = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is GJNFJPCIJEJ gJNFJPCIJEJ)
		{
			KOKAKOFIFFO dataById = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(POEKCBAKJAJ.get_Item(JFDBEBMJNEE));
			gJNFJPCIJEJ.PKBKGFGNFBL(dataById, FJLKCMJILKD);
			gJNFJPCIJEJ.BHHGAGMDCOK(Singleton<BNDNAEHHCIL>.Instance.LABEIMIAFAG(BBADBPKMNDA, dataById.IHCHOJFOAAJ));
		}
	}

	protected override void ALOHINJCNFG()
	{
		JBOBDDPIHMG.OOBMAFNFHCM();
		base.ALOHINJCNFG();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(KGBCMHPKFJI).onClick = CKKKILHPGEH;
		JBOBDDPIHMG.FNDPOPNPFMI = GKLOCCJHCMN;
		JBOBDDPIHMG.PLPAJEHLGFB = LONFKADMIAH;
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

	private void CKKKILHPGEH(GameObject ILBHDFODPJI)
	{
		Singleton<BNDNAEHHCIL>.Instance.PCGINNLPLPO(BBADBPKMNDA, AIMJNFHFIIJ);
	}

	public NILEONDBPDO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is ODDPMJKMCMB oDDPMJKMCMB)
		{
			BBADBPKMNDA = oDDPMJKMCMB.BBADBPKMNDA;
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KGBCMHPKFJI).onClick = null;
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		FJLKCMJILKD = Singleton<BNDNAEHHCIL>.Instance.IFMCBPKOOHA(BBADBPKMNDA);
		MHJLIKCPLAK mHJLIKCPLAK = HFKAEGCLGKO.HBECPFFJHJI(BBADBPKMNDA);
		LAPHOCNKJFP dataById = LKPKEOCIFAI.LCKCEDAJEGM.GetDataById(mHJLIKCPLAK.CJBFOMICCDN);
		POEKCBAKJAJ.Clear();
		POEKCBAKJAJ.AddRange(dataById.BJHIGAPDGBP);
		POEKCBAKJAJ.Sort((uint EPKAPFGDHLC, uint JEOBKKJDPFE) =>
		{
			bool flag = Singleton<BNDNAEHHCIL>.Instance.LABEIMIAFAG(BBADBPKMNDA, EPKAPFGDHLC);
			bool value = Singleton<BNDNAEHHCIL>.Instance.LABEIMIAFAG(BBADBPKMNDA, JEOBKKJDPFE);
			int num = flag.CompareTo(value);
			if (num != 0)
			{
				return num;
			}
			KOKAKOFIFFO dataById2 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(EPKAPFGDHLC);
			KOKAKOFIFFO dataById3 = LKPKEOCIFAI.BELLGAOIHCL.GetDataById(JEOBKKJDPFE);
			flag = FJLKCMJILKD >= dataById2.ELFHGHBOKBE;
			value = FJLKCMJILKD >= dataById3.ELFHGHBOKBE;
			num = flag.CompareTo(value);
			return (num != 0) ? (-num) : dataById2.ELFHGHBOKBE.CompareTo(dataById3.ELFHGHBOKBE);
		});
		JBOBDDPIHMG.FHFAPLPACHG(POEKCBAKJAJ.Count);
		HOGCKGNCCJC.KJKHOEOBEPE(Singleton<BNDNAEHHCIL>.Instance.GKMDLFIODKD(BBADBPKMNDA));
		HFKAEGCLGKO.HODENJDBHLB(BBADBPKMNDA, PHCECPODPJA);
	}
}
