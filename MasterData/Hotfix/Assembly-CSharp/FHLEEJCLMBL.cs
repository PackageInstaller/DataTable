using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FHLEEJCLMBL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct MEMCFLGBBIM
	{
		public uint LBDGPDDJFGL;

		public int INBEPFFJIJG;
	}

	public class PMKELNJPFJC
	{
		public List<MEMCFLGBBIM> EGAIGOOFGAF;

		public PMKELNJPFJC()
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

	private List<MPCAEBJJGFD> FJCKKPPFOEF;

	private uint KBNNPFBJMDN;

	private int HJIEKEMOAPE;

	private bool JMCIPOJPNCN;

	private MCJBDEFFFFH IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController INOAGEMGOAL;

	private Image PGIFMLAOFJM;

	private Text GMDNGJAEOBJ;

	private Button EKLHLCICAGO;

	private Button DCIBENLFOJL;

	[CompilerGenerated]
	private void KIFJJIHLONL(object BPHHALPPCME)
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

	private void OMAFFBMLCHB(MPCAEBJJGFD OIAPNLFMIFI, Dictionary<int, MPCAEBJJGFD> LJGKMJIHDED)
	{
		if (LJGKMJIHDED.TryGetValue(OIAPNLFMIFI.IMJMMNPMIEH, out var value))
		{
			value.INBEPFFJIJG += OIAPNLFMIFI.INBEPFFJIJG;
		}
		else
		{
			LJGKMJIHDED.Add(OIAPNLFMIFI.IMJMMNPMIEH, OIAPNLFMIFI);
		}
	}

	public FHLEEJCLMBL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IGGJIGCDGHA = new MCJBDEFFFFH();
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

	private void JMNHLIFOIHJ()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(450052), HOMJKCMHFCE.OEFJKLGKDEC(450053), MessageBox.MNHIMMPCGOE.eMidBtn, (object BPHHALPPCME) =>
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
		}, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		INOAGEMGOAL.FNDPOPNPFMI = null;
		INOAGEMGOAL.PLPAJEHLGFB = null;
		IGGJIGCDGHA.FFPMIIBKNHD(null);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		INOAGEMGOAL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Item");
		PGIFMLAOFJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Cost");
		GMDNGJAEOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cost");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (!(MMCIMBBDCPD.CEGOMBCLFEM is PMKELNJPFJC pMKELNJPFJC))
		{
			LoggerHelper.Error("输入参数为空！！！");
			OBBAHOMKLNP();
			return;
		}
		KBNNPFBJMDN = 0u;
		HJIEKEMOAPE = 0;
		Dictionary<int, MPCAEBJJGFD> dictionary = new Dictionary<int, MPCAEBJJGFD>();
		for (int i = 0; i < pMKELNJPFJC.EGAIGOOFGAF.Count; i++)
		{
			MEMCFLGBBIM mEMCFLGBBIM = pMKELNJPFJC.EGAIGOOFGAF.get_Item(i);
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(mEMCFLGBBIM.LBDGPDDJFGL);
			JDJKFDGCPJN jDJKFDGCPJN = lDLDDKKCPLH.EKBNLNNDDCP();
			if (KBNNPFBJMDN == 0)
			{
				KBNNPFBJMDN = jDJKFDGCPJN.ODKBAMLOAGJ;
			}
			HJIEKEMOAPE += (int)jDJKFDGCPJN.EPGNAMCNAKN * mEMCFLGBBIM.INBEPFFJIJG;
			List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(lDLDDKKCPLH.MLJBDOFEPOG.AGIAEBKPEIM);
			for (int j = 0; j < list.Count; j++)
			{
				MPCAEBJJGFD mPCAEBJJGFD = list.get_Item(j);
				mPCAEBJJGFD.INBEPFFJIJG *= mEMCFLGBBIM.INBEPFFJIJG;
				OMAFFBMLCHB(mPCAEBJJGFD, dictionary);
			}
			IGGJIGCDGHA.AKGOOCLOIPL(mEMCFLGBBIM.LBDGPDDJFGL);
		}
		PGIFMLAOFJM.sprite = APCFNMEIDEM.NKNPPPJIJLH(KBNNPFBJMDN);
		GMDNGJAEOBJ.text = HJIEKEMOAPE.ToString();
		FJCKKPPFOEF = new List<MPCAEBJJGFD>(dictionary.Values);
		INOAGEMGOAL.NDHGHLJMJKB = FJCKKPPFOEF.Count;
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		if (JMCIPOJPNCN)
		{
			return;
		}
		if (HJIEKEMOAPE > Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KBNNPFBJMDN, 0L))
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KBNNPFBJMDN);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(450051, dataById.LOFOELMBDBM.EFBNCCHMFCE));
			}
			return;
		}
		PMKELNJPFJC pMKELNJPFJC = MMCIMBBDCPD.CEGOMBCLFEM as PMKELNJPFJC;
		List<HKJKHLJADLM> list = new List<HKJKHLJADLM>();
		for (int i = 0; i < pMKELNJPFJC.EGAIGOOFGAF.Count; i++)
		{
			MEMCFLGBBIM mEMCFLGBBIM = pMKELNJPFJC.EGAIGOOFGAF.get_Item(i);
			list.Add(new HKJKHLJADLM
			{
				LBDGPDDJFGL = mEMCFLGBBIM.LBDGPDDJFGL,
				BICEJEDAMEG = (uint)mEMCFLGBBIM.INBEPFFJIJG,
				KBNNPFBJMDN = KBNNPFBJMDN
			});
		}
		JMCIPOJPNCN = true;
		Singleton<OILGONAIODM>.Instance.NLMHHGFGBFP(list, (int NAPOICNDPCB) =>
		{
			OBBAHOMKLNP();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			JMCIPOJPNCN = false;
		});
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		INOAGEMGOAL.FNDPOPNPFMI = GMEFNBIMCGK;
		INOAGEMGOAL.PLPAJEHLGFB = LHHHPBKIBJF;
		IGGJIGCDGHA.FFPMIIBKNHD(JMNHLIFOIHJ);
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		IGGJIGCDGHA.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			MPCAEBJJGFD mPCAEBJJGFD = FJCKKPPFOEF.get_Item(JFDBEBMJNEE);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(mPCAEBJJGFD.IMJMMNPMIEH);
			mJHJCPICCOD.AGBIEHDPONB(dataById, mPCAEBJJGFD.INBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	[CompilerGenerated]
	private void NENFMBJJJAL(int NAPOICNDPCB)
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		JMCIPOJPNCN = false;
	}
}
