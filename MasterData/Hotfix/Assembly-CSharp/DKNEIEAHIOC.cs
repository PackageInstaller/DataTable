using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKNEIEAHIOC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct DBOPEEKIBCA
	{
		public GameObject ILBHDFODPJI;

		public Text LOFOELMBDBM;

		public GameObject DBMGCJDABAL;

		public Animator JDGOHEHIKAG;

		public CHODPMCJLBO DMLAAAJAFLL;
	}

	[CompilerGenerated]
	private sealed class FAKIGDLFAOB
	{
		public DKNEIEAHIOC _003C_003E4__this;

		public DBOPEEKIBCA cell;

		public FAKIGDLFAOB()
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

		internal void EPAGFENEDNO(GameObject x)
		{
			_003C_003E4__this.BJEIHGNFBLJ(cell.DMLAAAJAFLL);
		}
	}

	private List<DBOPEEKIBCA> NNLDNLJLPOK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OMBLGEKENFA;

	private GFButton EOEFCKDNDBN;

	private GFButton ALCNDGNNJGF;

	private GFButton BMFLGJDEFJK;

	private GFButton JCBJKLNHLGF;

	private GFButton OJKEEIGLIKB;

	private GFButton IIKPLPNJAAO;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public DKNEIEAHIOC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LPAPFMNOBOE();
		FJNHIPFPBME();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private DBOPEEKIBCA HFDJAMHIMAA(GameObject IIHMKDNGOAA, int JFDBEBMJNEE)
	{
		FAKIGDLFAOB CS_0024_003C_003E8__locals13 = new FAKIGDLFAOB();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.cell = default;
		CS_0024_003C_003E8__locals13.cell.ILBHDFODPJI = IIHMKDNGOAA;
		CS_0024_003C_003E8__locals13.cell.LOFOELMBDBM = IIHMKDNGOAA.transform.Find("Root/TextName").GetComponent<Text>();
		CS_0024_003C_003E8__locals13.cell.DBMGCJDABAL = IIHMKDNGOAA.transform.Find("Root/TextName/Trans_RedPoint").gameObject;
		CS_0024_003C_003E8__locals13.cell.JDGOHEHIKAG = IIHMKDNGOAA.GetComponent<Animator>();
		CS_0024_003C_003E8__locals13.cell.DMLAAAJAFLL = LKPKEOCIFAI.EPGCKDBGPPF.GetDataById(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals13.cell.LOFOELMBDBM.text = CS_0024_003C_003E8__locals13.cell.DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals13.cell.ILBHDFODPJI).onClick = (GameObject x) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.BJEIHGNFBLJ(CS_0024_003C_003E8__locals13.cell.DMLAAAJAFLL);
		};
		return CS_0024_003C_003E8__locals13.cell;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Home");
		ALCNDGNNJGF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Story");
		BMFLGJDEFJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hard");
		JCBJKLNHLGF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Plot");
		OJKEEIGLIKB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Loading");
		IIKPLPNJAAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FestivalCare");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PHLDJPJEFPJ()
	{
		foreach (DBOPEEKIBCA item in NNLDNLJLPOK)
		{
			if (item.DMLAAAJAFLL.HDLBLNMJEIF == 1)
			{
				item.DBMGCJDABAL.SetActive(Singleton<DMDCDBLCFBL>.Instance.LEFFGHBDIIE());
			}
			item.JDGOHEHIKAG.SetBool("Bool", !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(item.DMLAAAJAFLL.AKJFLNJEBCF));
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		PHLDJPJEFPJ();
	}

	private void BJEIHGNFBLJ(CHODPMCJLBO DMLAAAJAFLL)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMLAAAJAFLL.AKJFLNJEBCF))
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(DMLAAAJAFLL.AKJFLNJEBCF);
			if (dataById.KAABCJHOAGA == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(dataById.FJPEDDJOIPP[0], ignoreEmpty: true).LFGKLDPELDJ.EFBNCCHMFCE);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.FPJJNNELKBC.GetDataById(dataById.FJPEDDJOIPP[0], ignoreEmpty: true).BFMLOLHOLPC.EFBNCCHMFCE);
			}
		}
		else if (DMLAAAJAFLL.HDLBLNMJEIF == 1)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordEnterPanelV2, 0);
		}
		else if (DMLAAAJAFLL.HDLBLNMJEIF == 2)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordEnterPanelV2, 1);
		}
		else if (DMLAAAJAFLL.HDLBLNMJEIF == 3)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterPanelV2);
		}
		else if (DMLAAAJAFLL.HDLBLNMJEIF == 4)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterCGLoadingPanel);
		}
		else if (DMLAAAJAFLL.HDLBLNMJEIF == 5)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterFestivalCarePanel);
		}
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterAtlasPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
	}

	private void LPAPFMNOBOE()
	{
		NNLDNLJLPOK = new List<DBOPEEKIBCA>();
		NNLDNLJLPOK.Add(HFDJAMHIMAA(ALCNDGNNJGF.gameObject, 1));
		NNLDNLJLPOK.Add(HFDJAMHIMAA(BMFLGJDEFJK.gameObject, 2));
		NNLDNLJLPOK.Add(HFDJAMHIMAA(JCBJKLNHLGF.gameObject, 3));
		NNLDNLJLPOK.Add(HFDJAMHIMAA(OJKEEIGLIKB.gameObject, 4));
		NNLDNLJLPOK.Add(HFDJAMHIMAA(IIKPLPNJAAO.gameObject, 5));
		UIRedPointWatcher.FNHOIPPPNIL(NNLDNLJLPOK.get_Item(3).DBMGCJDABAL.transform, "Main/Archives/ArchivesCenterAtlas/LoadingCG");
		UIRedPointWatcher.FNHOIPPPNIL(NNLDNLJLPOK.get_Item(4).DBMGCJDABAL.transform, "Main/Archives/ArchivesCenterAtlas/Archives_FestivalCare");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PHLDJPJEFPJ();
	}
}
