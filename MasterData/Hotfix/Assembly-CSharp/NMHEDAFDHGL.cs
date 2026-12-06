using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMHEDAFDHGL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int COACHGFPJNP;

	private uint PENDIEFLNFK;

	private DBDIEABMGJH OFABLGPAKEE;

	private List<HKJDEHHCHOI> DBMCNAAGIHJ = new List<HKJDEHHCHOI>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Button AHPKDCHMMLK;

	private Button NLHEFBAELJH;

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(ELNDJNFKFON);
		AHPKDCHMMLK.HNHNMLLJGOI(NHLOMINDDPJ);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
	}

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO() || PENDIEFLNFK == 0)
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<ELCLECKEIGP>.Instance.EGHDNKPBLMM(PENDIEFLNFK, (int errCode) =>
		{
			if (errCode == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingLoadingPanel, 2);
			}
		});
	}

	private void GDMCELHGNGI(DBDIEABMGJH OIAPNLFMIFI)
	{
		if (OFABLGPAKEE != null)
		{
			OFABLGPAKEE.NKKEJDKGIKJ(JGOFOKFGDKI: false);
		}
		OFABLGPAKEE = OIAPNLFMIFI;
		OFABLGPAKEE.NKKEJDKGIKJ(JGOFOKFGDKI: true);
		PENDIEFLNFK = OIAPNLFMIFI.CNLKJNNKBBM;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PlantManager.FANOILGPCLJ(PENDIEFLNFK);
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		INBNNFDIENF();
		BLNADMDHGNK();
	}

	protected unsafe override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		//IL_000c: Invalid comparison between Unknown and F8
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_005a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
			if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				ushort num = *(ushort*)4;
				if ((int)/*Error near IL_004c: Stack underflow*/ > (int)num)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0051: Stack underflow*/ <= /*Error near IL_0051: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0053: Stack underflow*/ < /*Error near IL_0053: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0054: Stack underflow*/ = /*Error near IL_0054: Stack underflow*/;
				*(_003F*)(nint)/*Error near IL_0055: Stack underflow*/ = /*Error near IL_0055: Stack underflow*/;
				if ((int)/*Error near IL_0058: Stack underflow*/ < (int)checked((ushort)/*Error near IL_0056: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_005c: Stack underflow*/ <= 75)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_005e: Unknown opcode: 0x24*/;
			}
			if ((double)/*Error near IL_0011: Stack underflow*/ >= *(double*)(nint)/*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0012: Stack underflow*/ = /*Error near IL_0012: Stack underflow*/;
		}
		/*Error near IL_0012: Unknown opcode: 0xE4*/;
	}

	private void BLNADMDHGNK()
	{
		CMKMNMPAKDE.NDHGHLJMJKB = DBMCNAAGIHJ.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	public NMHEDAFDHGL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void INBNNFDIENF()
	{
		DBMCNAAGIHJ.Clear();
		foreach (HKJDEHHCHOI item in LKPKEOCIFAI.CHGHFLBEGFC.GetList())
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item.GCAFOENGOKM, HOMJKCMHFCE.AMIMOHLAOML.LobbyPlant))
			{
				DBMCNAAGIHJ.Add(item);
			}
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		DBDIEABMGJH dBDIEABMGJH = OIAPNLFMIFI.DMLAAAJAFLL as DBDIEABMGJH;
		dBDIEABMGJH.PKBKGFGNFBL(DBMCNAAGIHJ.get_Item(JFDBEBMJNEE).GCAFOENGOKM, GDMCELHGNGI);
		if (COACHGFPJNP == JFDBEBMJNEE)
		{
			GDMCELHGNGI(dBDIEABMGJH);
		}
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
}
