using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEBIIOMNFNP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private IKNJDCOHGPN OFFKBMHLHEF;

	private List<OAMMEFDJPHD> LMONCBPPNJA = new List<OAMMEFDJPHD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private GFButton EHFJEJHOAMK;

	private GFButton DOFNGLIAFPM;

	private GFButton KCDAOMMNMGC;

	private GFButton BDNEBEGMCFD;

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		LMONCBPPNJA.Clear();
		base.FALCDMCOLAO();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, OMBLGEKENFA);
		OAMMEFDJPHD item = new OAMMEFDJPHD(EHFJEJHOAMK.transform);
		LMONCBPPNJA.Add(item);
		OAMMEFDJPHD item2 = new OAMMEFDJPHD(DOFNGLIAFPM.transform);
		LMONCBPPNJA.Add(item2);
		OAMMEFDJPHD item3 = new OAMMEFDJPHD(KCDAOMMNMGC.transform);
		LMONCBPPNJA.Add(item3);
		OAMMEFDJPHD item4 = new OAMMEFDJPHD(BDNEBEGMCFD.transform);
		LMONCBPPNJA.Add(item4);
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).MPJLIKCKPBC(LFOBCGNGCPB);
			LMONCBPPNJA.get_Item(i).PKBKGFGNFBL(i, "", "");
		}
		BLNADMDHGNK();
	}

	private void LFOBCGNGCPB(int JFDBEBMJNEE)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2HandbookEndingsPanel);
			break;
		case 1:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2HandbookEventsPanel);
			break;
		case 2:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2HandbookPreciousPanel);
			break;
		case 3:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2HandbookChipsPanel);
			break;
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLNADMDHGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		EHFJEJHOAMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item1");
		DOFNGLIAFPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item2");
		KCDAOMMNMGC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item3");
		BDNEBEGMCFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item4");
	}

	private void BLNADMDHGNK()
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			switch (i)
			{
			case 0:
				LMONCBPPNJA.get_Item(i).LIECKMJFODD(OFFKBMHLHEF.KDLMMKDBNIE.EDGGADHEBKF());
				LMONCBPPNJA.get_Item(i).EFNODPDPDBH(OFFKBMHLHEF.KDLMMKDBNIE.BMKFOLIDFEP());
				break;
			case 1:
				LMONCBPPNJA.get_Item(i).LIECKMJFODD(OFFKBMHLHEF.KDLMMKDBNIE.LLGLPMBAPHJ());
				LMONCBPPNJA.get_Item(i).EFNODPDPDBH(OFFKBMHLHEF.KDLMMKDBNIE.BGCCBEACOFK());
				break;
			case 2:
				LMONCBPPNJA.get_Item(i).LIECKMJFODD(OFFKBMHLHEF.KDLMMKDBNIE.HMOINLCBFEO());
				LMONCBPPNJA.get_Item(i).EFNODPDPDBH(OFFKBMHLHEF.KDLMMKDBNIE.GODGHCKMCND());
				break;
			case 3:
				LMONCBPPNJA.get_Item(i).LIECKMJFODD(OFFKBMHLHEF.KDLMMKDBNIE.DJBHOBIDLLK());
				LMONCBPPNJA.get_Item(i).EFNODPDPDBH(OFFKBMHLHEF.KDLMMKDBNIE.CMLPCPOACCC());
				break;
			}
		}
	}

	public DEBIIOMNFNP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		OFFKBMHLHEF = IKNJDCOHGPN.GMBACJEEACH();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}
}
