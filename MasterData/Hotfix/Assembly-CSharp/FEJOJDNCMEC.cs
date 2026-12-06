using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEJOJDNCMEC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private PGHMBNNMMOF ECHGALCCLNJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text JDHONFBEKIM;

	private RectTransform OIOKIKDKOBG;

	private GFButton OLMHONHKILE;

	private GFButton MAJPGIIDHEA;

	private RectTransform AJICGEMDODC;

	private Text CGGEMOFEJLN;

	private GFButton MLPNHLDIAML;

	private RectTransform PKOMOOGAFHI;

	private Text OIHDJFPAFEC;

	private GFButton KFAEDOGGEPL;

	private RectTransform JJIFHJMIBNG;

	private void DNDBKIGAABC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!Singleton<KILCFJOMFKF>.Instance.CPFDFBDLDFF())
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(826099), HOMJKCMHFCE.OEFJKLGKDEC(826090), (object NAPOICNDPCB) =>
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
			});
		}
		else
		{
			ECHGALCCLNJ.FMLOJIJGJJI();
			KEFMEPLOKMG();
		}
	}

	private void DMKMCNCELGC()
	{
		HKKENFBBLHD();
		if (Singleton<KILCFJOMFKF>.Instance.JOAIDCCABBH())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoLevelUpPanel);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.PBMFFGLCOGD(LKPKEOCIFAI.POPKBLDKFOI.DOGECIEFANO);
			Vector3 nOKKGPADENC = default;
			for (int i = 0; i < 3 && i < LKPKEOCIFAI.POPKBLDKFOI.DGBCAJACHOC.Count; i++)
			{
				nOKKGPADENC.set_Item(i, (float)LKPKEOCIFAI.POPKBLDKFOI.DGBCAJACHOC[i]);
			}
			Vector3 kKJALPIDBAM = default;
			for (int j = 0; j < 3 && j < LKPKEOCIFAI.POPKBLDKFOI.EHGAKKEMNJA.Count; j++)
			{
				kKJALPIDBAM.set_Item(j, (float)LKPKEOCIFAI.POPKBLDKFOI.EHGAKKEMNJA[j]);
			}
			MEILPKNECHC gCHJIGEGKLP = new MEILPKNECHC(nOKKGPADENC, kKJALPIDBAM, DEAJCGFKOEH: false, OOEHIOJKNBP: true, FJKFFLNMCMA: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP, null, 35f);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
		}
		HKKENFBBLHD();
		ECHGALCCLNJ.FMLOJIJGJJI();
		KEFMEPLOKMG();
		Singleton<KILCFJOMFKF>.Instance.NBAOFJKCNNE();
	}

	private void OFKLALFDBEB()
	{
		OGPLBKGLGLJ dataById = LKPKEOCIFAI.AEHGBILKNHA.GetDataById(Singleton<KILCFJOMFKF>.Instance.PCIEIPDLPGP());
		int num = 0;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.AmoTesco, dataById.BJHIGAPDGBP[i]))
			{
				num++;
			}
		}
		OIHDJFPAFEC.text = $"{num}/{dataById.BJHIGAPDGBP.Count}";
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ECHGALCCLNJ.FMLOJIJGJJI();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(MAJPGIIDHEA).onClick = LNIPKIKNMCJ;
		MHCKECCEIAH.DCCGIKDBLPO(OLMHONHKILE).onClick = KPGKLCHAKDD;
		MHCKECCEIAH.DCCGIKDBLPO(MLPNHLDIAML).onClick = GHEEKICPKAM;
		MHCKECCEIAH.DCCGIKDBLPO(KFAEDOGGEPL).onClick = DNNAEHEMMFB;
		Singleton<MessageSystemEx>.Instance.AddListener(42150u, DNDBKIGAABC);
	}

	private void IPPHGLHMOEI()
	{
		HKKENFBBLHD();
		DMKMCNCELGC();
		OFKLALFDBEB();
	}

	private void KPGKLCHAKDD(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoProductDetailsDialog);
	}

	private void HKKENFBBLHD()
	{
		JDHONFBEKIM.text = OKIDDACBIPG.PCDDHOILLKH(Singleton<KILCFJOMFKF>.Instance.CBLHHMLLKCE, 56);
	}

	private void DNNAEHEMMFB(GameObject ILBHDFODPJI)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	public FEJOJDNCMEC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0009: Stack underflow*/ <= ((long[])/*Error near IL_0007: Stack underflow*/)[32])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ > /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Read out of bounds.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		OIOKIKDKOBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MainEntrance");
		OLMHONHKILE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GoodsListDetail");
		MAJPGIIDHEA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MerchantDetail");
		AJICGEMDODC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chat");
		CGGEMOFEJLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chat");
		MLPNHLDIAML = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LevelInfo");
		PKOMOOGAFHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelRedPoint");
		OIHDJFPAFEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TaskInfo");
		KFAEDOGGEPL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Task");
		JJIFHJMIBNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskRedPoint");
	}

	private void KEFMEPLOKMG()
	{
		string text = BJIHOPHEFAE.JOMDGNHKKAO(ECGONJPEEOB.MainEntrancePanel);
		if (!string.IsNullOrEmpty(text))
		{
			AJICGEMDODC.KJKHOEOBEPE(JLDANEKNAAH: true);
			CGGEMOFEJLN.text = text;
		}
		else
		{
			AJICGEMDODC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		ECHGALCCLNJ.MHEEICBDOEE();
		if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.KBMLGJFDGAN(LKPKEOCIFAI.POPKBLDKFOI.DOGECIEFANO);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
		}
		base.FALCDMCOLAO();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MAJPGIIDHEA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(OLMHONHKILE).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MLPNHLDIAML).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KFAEDOGGEPL).onClick = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(42150u, DNDBKIGAABC);
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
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

	private void GHEEKICPKAM(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoLvRewardPanel);
	}

	[CompilerGenerated]
	private void GEAKGDKJINP(object NAPOICNDPCB)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ECHGALCCLNJ = new PGHMBNNMMOF(OIOKIKDKOBG);
		UIRedPointWatcher.FNHOIPPPNIL(JJIFHJMIBNG, "Main/OnlyLobby/MaylingProcurement/TaskRewards");
		BAPLPIKFMKH();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		ECHGALCCLNJ.FMLOJIJGJJI();
	}

	private void LNIPKIKNMCJ(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoSupplierPanel);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IPPHGLHMOEI();
	}
}
