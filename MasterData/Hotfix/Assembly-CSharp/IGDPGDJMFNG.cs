using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IGDPGDJMFNG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OBOAGPIMCCH
	{
		public uint AJDACFIIJIL;

		public int JFDBEBMJNEE;

		public OBOAGPIMCCH()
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

	private OBOAGPIMCCH BLBAOLKJKLI;

	private FFBBIJDNCNP FIFLLEEPLAF;

	private List<FJLEPBIOPKO> HLKKPDNIFDB = new List<FJLEPBIOPKO>();

	private int PLNDEKDFFBJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text MDPHBEDHNFI;

	private Text EGGFMCMCMOK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollRect PDJJOBMDNOC;

	private Image FOBCCEGPHCE;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		PDJJOBMDNOC = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_TextList");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public IGDPGDJMFNG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		this.BLBAOLKJKLI = BLBAOLKJKLI.CEGOMBCLFEM as OBOAGPIMCCH;
		if (this.BLBAOLKJKLI == null)
		{
			this.BLBAOLKJKLI = new OBOAGPIMCCH
			{
				AJDACFIIJIL = 1001u
			};
		}
		FIFLLEEPLAF = LKPKEOCIFAI.GOKEGKGDPKA.GetDataById(this.BLBAOLKJKLI.AJDACFIIJIL);
		EPMHLOBFAAK(this.BLBAOLKJKLI.AJDACFIIJIL);
	}

	private void LOOKMMBCDJL()
	{
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void DCALLAHEDKC()
	{
		FOBCCEGPHCE.sprite = APCFNMEIDEM.CJNGONEAOEM("Season", FIFLLEEPLAF.PEFKNNBECBM);
		MDPHBEDHNFI.text = HLKKPDNIFDB.get_Item(PLNDEKDFFBJ).FGEANDDHBBM.EFBNCCHMFCE;
		ALECGJNLLNK.text = $"{BLBAOLKJKLI.JFDBEBMJNEE + 1:D2}";
		if (FIFLLEEPLAF.HPLPFCECJKG == 2)
		{
			LOOKMMBCDJL();
		}
		else if (FIFLLEEPLAF.HPLPFCECJKG == 3)
		{
			GCCBNGAEOIA();
		}
	}

	private void DNBBEIKFFEO()
	{
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	public void DLOFEACKEEJ()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
	}

	private void GCCBNGAEOIA()
	{
		Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(FIFLLEEPLAF.JBCIIOFOBAC);
		HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(FIFLLEEPLAF.JBCIIOFOBAC);
		AOKOAENIODH dataById2 = LKPKEOCIFAI.NEEDPLDMGCG.GetDataById(dataById.EOEGAAFJLHM[0]);
		LKPKEOCIFAI.DPDEIFLOINK.GetDataById(dataById2.LOAHMCHNFJN);
	}

	private void GFLBMHNJPDB(FJLEPBIOPKO DMLAAAJAFLL)
	{
		EGGFMCMCMOK.text = DMLAAAJAFLL.EFAOABPGIJN.EFBNCCHMFCE;
		PDJJOBMDNOC.verticalNormalizedPosition = 1f;
	}

	private void EPMHLOBFAAK(uint HNPMAKOFEGO)
	{
		HLKKPDNIFDB.Clear();
		foreach (uint item in LKPKEOCIFAI.HLPJKOCHDPE.GetDataById(HNPMAKOFEGO).EFKMDBBEEEG)
		{
			FJLEPBIOPKO dataById = LKPKEOCIFAI.MEEBLACBAEL.GetDataById(item);
			HLKKPDNIFDB.Add(dataById);
		}
		HLKKPDNIFDB = HLKKPDNIFDB.OrderBy((FJLEPBIOPKO o) => o.LMACECNLIBK).ToList();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		GFLBMHNJPDB(HLKKPDNIFDB.get_Item(PLNDEKDFFBJ));
		DCALLAHEDKC();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
		PLNDEKDFFBJ = 0;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		DNBBEIKFFEO();
	}
}
