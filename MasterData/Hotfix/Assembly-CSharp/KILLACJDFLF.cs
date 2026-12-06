using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KILLACJDFLF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LGGFCEPJGDE
	{
		public LMHDAELCOLA JACLDJBGGFG;

		public LGGFCEPJGDE()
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

	private LGGFCEPJGDE PMPAIBDPJIO;

	private GameObject FNCDHOLBGOH;

	private readonly string GIFCBPJGECN = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_interaction/Lobby_drunk_vfx.prefab";

	private bool CEKAFPAFLKP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text OMMBMAJFKKG;

	private Button GDAFPBPJKPG;

	private Button AHPKDCHMMLK;

	private Button GLPJIOOPPGJ;

	private ScrollListChild LHLAAEDHKGI;

	private Image GCLAMIDCKEG;

	private Button LJGMIJIELDI;

	private void NDDLOGLJINA()
	{
		if (CEKAFPAFLKP)
		{
			return;
		}
		if (LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(604L).CEOKEPGOGPE)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CEIHKPENCBM(() =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
				{
					_ = 5;
					/*Error near IL_0001: Unknown opcode: 0xED*/;
				});
				Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
			}, NLDOADIGHNG);
		}
		else
		{
			NLDOADIGHNG();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleIndexPanel);
		}
	}

	[CompilerGenerated]
	private void IGOEOLIKMOG(object BPHHALPPCME)
	{
		CEKAFPAFLKP = false;
	}

	private void NLDOADIGHNG()
	{
		if (!CEKAFPAFLKP)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(585, OJMOIPJBCCA: true, CIMKLHIOGBO: true);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(40044, OJMOIPJBCCA: false, CIMKLHIOGBO: true);
			if (PMPAIBDPJIO.JACLDJBGGFG.AJOLAJPPONJ)
			{
				FPDGKFAJDAB();
			}
		}
	}

	private void FPDGKFAJDAB()
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(GIFCBPJGECN, AOAOLMJNPGJ);
	}

	private void OBDBNNJGOEP(PlayableDirector GJLMNAGABCP)
	{
		if (GJLMNAGABCP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FNCDHOLBGOH);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BLNADMDHGNK();
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMMBMAJFKKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameCafe");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		LHLAAEDHKGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeList");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LJGMIJIELDI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGo");
	}

	private void BLNADMDHGNK()
	{
		CEKAFPAFLKP = true;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			CEKAFPAFLKP = false;
		});
		PMPAIBDPJIO = (LGGFCEPJGDE)MMCIMBBDCPD.CEGOMBCLFEM;
		AHPKDCHMMLK.ABKMCKCGHPF(NLDOADIGHNG);
		GLPJIOOPPGJ.ABKMCKCGHPF(NDDLOGLJINA);
		LJGMIJIELDI.ABKMCKCGHPF(CCDCIHJABAO);
		LMHDAELCOLA jACLDJBGGFG = Singleton<ELCLECKEIGP>.Instance.BHBFLCLOHOL(PMPAIBDPJIO.JACLDJBGGFG.NFFKJPBFJEF);
		OMMBMAJFKKG.text = PMPAIBDPJIO.JACLDJBGGFG.OCOOAOBGNGM;
		LHLAAEDHKGI.PNIJEOPHBEE();
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/Buff/{PMPAIBDPJIO.JACLDJBGGFG.JBIEBLGOLKF}"));
		new FMPMCGNJNPB(LHLAAEDHKGI.JBJILGPFMHJ()).BGHBFEPJFGG(jACLDJBGGFG);
	}

	private void AOAOLMJNPGJ(string LJOKKHADJFE, Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		FNCDHOLBGOH = (GameObject)BPHHALPPCME;
		PlayableDirector component = FNCDHOLBGOH.GetComponent<PlayableDirector>();
		component.Play();
		component.stopped += OBDBNNJGOEP;
	}

	private void CCDCIHJABAO()
	{
		NLDOADIGHNG();
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(417L);
		if (dataById != null)
		{
			IOKLAPKIICI.PJGMCHGLMAD(dataById);
		}
	}

	public KILLACJDFLF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
	}
}
