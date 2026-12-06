using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBKHEEPIIEB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private DNMPLKKIBAI IEHJGDFOIFB;

	private List<uint> CPPOILMEJPB = new List<uint>();

	private List<LNHECHIEIEM> BHKOIAIBCON = new List<LNHECHIEIEM>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Button DFKHKPJCBEP;

	private Button HLBCLDBCECP;

	private Button GDAFPBPJKPG;

	private Button KOBDCEGGJPP;

	private ScrollListChild FAALMOIFKAC;

	private void FEDEEEMEKGJ(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public DBKHEEPIIEB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as DNMPLKKIBAI;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(IEHJGDFOIFB.NKNNAHPMMIP);
		KNJIPKOPCLH dataById2 = LKPKEOCIFAI.KFMKALECNJI.GetDataById(dataById.EAHLKOBOILN);
		for (int i = 0; i < dataById2.AHIMLLJCLLP.Count; i++)
		{
			if (Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(dataById2.AHIMLLJCLLP[i]) != dataById2.AHIMLLJCLLP[i])
			{
				CPPOILMEJPB.Add(dataById2.AHIMLLJCLLP[i]);
			}
		}
		for (int j = 0; j < CPPOILMEJPB.Count; j++)
		{
			if (BHKOIAIBCON.Count <= j)
			{
				LNHECHIEIEM item = new LNHECHIEIEM(FAALMOIFKAC.GHHMGPGKEBD());
				BHKOIAIBCON.Add(item);
			}
			BHKOIAIBCON.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
			BHKOIAIBCON.get_Item(j).DBIHBHBKAKF(CPPOILMEJPB.get_Item(j));
			BHKOIAIBCON.get_Item(j).JCCCOIDAKJJ(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(j).OCJHPGDFPFE(AEGBDPPNNHC: false);
			BHKOIAIBCON.get_Item(j).EMHCKCOAOMA(AEGBDPPNNHC: false);
			BHKOIAIBCON.get_Item(j).KBAKEFCFKAF(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(j).PPKPAOCJDDE(ENJJOABNCPO: false);
			BHKOIAIBCON.get_Item(j).NOCOECGLCHM(IDJOLHPECMD: false);
			BHKOIAIBCON.get_Item(j).CNDIAJBCCCM(JHCEDHODBOE: false);
			BHKOIAIBCON.get_Item(j).OLMPNMAHAEE(ENJJOABNCPO: false);
		}
	}

	private void JDADJMFPEOK(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
		{
			if (null != BarrackHelper.IMEHFOJFKKB)
			{
				BarrackHelper.JNODPEICECO.IFCMBCDCDEO();
			}
			int[] lCHDHKPOFMB = new int[2]
			{
				(int)Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(CPPOILMEJPB.get_Item(0)),
				1
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrPowerUpPanelV3, lCHDHKPOFMB);
		});
		Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ(KLPOLAPCBLG: true, KFAEDMADGKO: false, MELKPIBOHNJ: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KOBDCEGGJPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ok");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FEDEEEMEKGJ;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = FEDEEEMEKGJ;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = FEDEEEMEKGJ;
		MHCKECCEIAH.DCCGIKDBLPO(KOBDCEGGJPP).onClick = JDADJMFPEOK;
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

	[CompilerGenerated]
	private void HOHKBIPIENM()
	{
		if (null != BarrackHelper.IMEHFOJFKKB)
		{
			BarrackHelper.JNODPEICECO.IFCMBCDCDEO();
		}
		int[] lCHDHKPOFMB = new int[2]
		{
			(int)Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(CPPOILMEJPB.get_Item(0)),
			1
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrPowerUpPanelV3, lCHDHKPOFMB);
	}
}
