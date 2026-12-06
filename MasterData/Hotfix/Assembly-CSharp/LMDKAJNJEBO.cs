using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LMDKAJNJEBO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private DKHEGGIMPPA AIBIHJEFMHE;

	private uint EBMGMDGAEDA;

	private DBDIEABMGJH OFABLGPAKEE;

	private List<uint> MEANMPIFOEP = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Button AHPKDCHMMLK;

	private Button NLHEFBAELJH;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KJFKOMLDANH()
	{
		AIBIHJEFMHE = Singleton<ELCLECKEIGP>.Instance.CFOEENOLJBD();
		if (AIBIHJEFMHE != null)
		{
			MEANMPIFOEP.Clear();
			MEANMPIFOEP.AddRange(AIBIHJEFMHE.OBBENMOKKDI);
		}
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

	[CompilerGenerated]
	private void DHFHPEKMIJD()
	{
		CMKNOACCHDI();
	}

	[CompilerGenerated]
	private void OINIGPICCHE(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			OBBAHOMKLNP();
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
			{
				CMKNOACCHDI();
			});
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		DBDIEABMGJH dBDIEABMGJH = OIAPNLFMIFI.DMLAAAJAFLL as DBDIEABMGJH;
		dBDIEABMGJH.LDFKGAAOFGF(MEANMPIFOEP.get_Item(JFDBEBMJNEE), LLHEJGFBALC);
		if (EBMGMDGAEDA == dBDIEABMGJH.BGCBLIDGLOJ || (EBMGMDGAEDA == 0 && JFDBEBMJNEE == 0))
		{
			LLHEJGFBALC(dBDIEABMGJH);
		}
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(ELNDJNFKFON);
		AHPKDCHMMLK.HNHNMLLJGOI(AAADCEFLBOK);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void BLNADMDHGNK()
	{
		CMKMNMPAKDE.NDHGHLJMJKB = MEANMPIFOEP.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LLHEJGFBALC(DBDIEABMGJH OIAPNLFMIFI)
	{
		if (OFABLGPAKEE != null)
		{
			OFABLGPAKEE.NKKEJDKGIKJ(JGOFOKFGDKI: false);
		}
		OFABLGPAKEE = OIAPNLFMIFI;
		OFABLGPAKEE.NKKEJDKGIKJ(JGOFOKFGDKI: true);
		EBMGMDGAEDA = OIAPNLFMIFI.BGCBLIDGLOJ;
	}

	public LMDKAJNJEBO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	private void CMKNOACCHDI()
	{
		if (EBMGMDGAEDA == 0)
		{
			return;
		}
		FMCLFCIIDMF dataById = LKPKEOCIFAI.OPJFBJJCGGB.GetDataById(EBMGMDGAEDA);
		uint curSelFlowerRoomId = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId;
		if (dataById != null && dataById.FDAEGMHEKFB.ContainsKey(curSelFlowerRoomId))
		{
			uint num = dataById.FDAEGMHEKFB[curSelFlowerRoomId];
			if (num != 0)
			{
				BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(num);
				bIMHIAPDNGO.FOPAOAMGKIC = "FlowerPlantingInviteChr";
				bIMHIAPDNGO.HPPLELFEEAN = false;
				bIMHIAPDNGO.LOBDJJIGDGJ = false;
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		KJFKOMLDANH();
		BLNADMDHGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
	}

	private unsafe void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((/*Error near IL_0004: Stack underflow*/ ^ /*Error near IL_0004: Stack underflow*/) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_000a: Stack underflow*/ = /*Error near IL_000a: Stack underflow*/;
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void AAADCEFLBOK(GameObject PJIBLJBPEAO)
	{
		if (AIBIHJEFMHE == null)
		{
			return;
		}
		Singleton<ELCLECKEIGP>.Instance.BEDGDJOGPAH(AIBIHJEFMHE.GOLBJICPKEE, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				OBBAHOMKLNP();
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
				{
					CMKNOACCHDI();
				});
			}
		});
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}
}
