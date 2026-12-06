using System;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBNGNGKDJFD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ENCJFDHMJJH
	{
		public GJKBMAMJKND DFINMOLOEBI;

		public ENCJFDHMJJH()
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

	private bool KPIIBPNOJAO;

	private ENCJFDHMJJH GBHNMMKGOCC;

	private bool ADKJDILGEMJ;

	private string GLEOALBFKBK = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/CookBuff/Lobby_PhotoWall.prefab";

	private Vector3 JBCFLDEJODI = new Vector3(-30.68f, 20.77f, -81.328f);

	private Vector3 BCGDMHNDDGN = new Vector3(0f, 180f, 0f);

	private Vector3 KPGMJIFJKJF = new Vector3(0f, 90f, 0f);

	private Vector3 OEPEPDAFPDD = new Vector3(-14.5f, 20f, -61.2f);

	private GameObject DHIFNAJHFNB;

	private uint CHPFFEPOFPN = 1u;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button FEMLMBNDBHM;

	private Animator KNLOEPNJDIK;

	private void AOAOLMJNPGJ(string LJOKKHADJFE, UnityEngine.Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		DHIFNAJHFNB = (GameObject)BPHHALPPCME;
		if (ADKJDILGEMJ)
		{
			UnityEngine.Object.Destroy(DHIFNAJHFNB);
		}
		CinemachineVirtualCamera componentInChildren = DHIFNAJHFNB.GetComponentInChildren<CinemachineVirtualCamera>();
		componentInChildren.transform.position = ((CHPFFEPOFPN == 1) ? JBCFLDEJODI : OEPEPDAFPDD);
		componentInChildren.transform.rotation = Quaternion.Euler((CHPFFEPOFPN == 1) ? BCGDMHNDDGN : KPGMJIFJKJF);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FEMLMBNDBHM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Save");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void PFNGBIFCMKD()
	{
		KNLOEPNJDIK.SetTrigger("FadeOut");
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPictureSelPanel, CHPFFEPOFPN);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (KPIIBPNOJAO)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
		}
		KPIIBPNOJAO = false;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		KNLOEPNJDIK.SetTrigger("FadeIn");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PICKKKEKINO();
		HBACGGGLJHI();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.AGHPPJKMKIN(HAMJCPFIONN: false);
		GBHNMMKGOCC = (ENCJFDHMJJH)MMCIMBBDCPD.CEGOMBCLFEM;
		KPIIBPNOJAO = true;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		ADKJDILGEMJ = false;
		if (GBHNMMKGOCC?.DFINMOLOEBI == null)
		{
			return;
		}
		foreach (DFAMFLNIKOJ item in LKPKEOCIFAI.GIEJBFOJPGA.GetList())
		{
			if (item.HGDCIDANMCL == GBHNMMKGOCC.DFINMOLOEBI.JKFOMDOOEEJ.FCPGFIFHLFO)
			{
				CHPFFEPOFPN = item.FLOPBLBKBDI;
				break;
			}
		}
	}

	private void HBACGGGLJHI()
	{
		FEMLMBNDBHM.ABKMCKCGHPF(PFNGBIFCMKD);
		NLHEFBAELJH.ABKMCKCGHPF(NLDOADIGHNG);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, NLDOADIGHNG);
	}

	public override void KOEBHNEGABE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool CEHPAIFMFEJ = false, bool HCBGDFJMKCK = false)
	{
		base.KOEBHNEGABE(CALAGKJPPDG, LCHDHKPOFMB, CEHPAIFMFEJ, HCBGDFJMKCK);
		KNLOEPNJDIK.SetTrigger("FadeIn");
	}

	public GBNGNGKDJFD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	private void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		try
		{
			if (GBHNMMKGOCC?.DFINMOLOEBI != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr?.BLPDIPMOJAA(GBHNMMKGOCC.DFINMOLOEBI, LDAKAGLHNGM: false);
				GBHNMMKGOCC.DFINMOLOEBI.JKFOMDOOEEJ.IDLGIOCPGGO(JMIBAFKJDJF: true);
			}
			else
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(20203u)?.IDLGIOCPGGO(JMIBAFKJDJF: true);
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DHIFNAJHFNB);
		ADKJDILGEMJ = true;
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.AGHPPJKMKIN(HAMJCPFIONN: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
	}

	private void PICKKKEKINO()
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(GLEOALBFKBK, AOAOLMJNPGJ);
	}
}
