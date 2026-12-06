using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGHJGDPHOJK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button KNLDCCFGPJA;

	private Text EJOMMLGEKAG;

	private Text FEDFOIJHMJD;

	private Button PMKDKGNBJKK;

	private Button HLBCLDBCECP;

	private AFPKLFPMJAL OGCLCOGKKAK = new AFPKLFPMJAL();

	private AKLKGLFMKGO OFKFLIPBELF = new AKLKGLFMKGO();

	private HashSet<uint> PFDBJALBNDP = new HashSet<uint>();

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	private void JMNMINPMCAD(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueTalentDialog);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LPODCIIGHID.GGBAEPMBPOH<MLCPNJOKPEL>(AFKDMDMGOAJ.MsgScRougeUnlockTalent, ACOFPLIJNCF, FPDPCLKGMJF.Main);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EFPLOAKMJLD>(AFKDMDMGOAJ.MsgScUpdateItem, BNNMALFKLGH);
		OGCLCOGKKAK.FALCDMCOLAO();
		OFKFLIPBELF.FALCDMCOLAO();
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		OGCLCOGKKAK.MEDCBIBEOLG();
	}

	public AGHJGDPHOJK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	private void ACOFPLIJNCF(MLCPNJOKPEL IHIJNGMLPPK)
	{
		foreach (uint item in IHIJNGMLPPK.AFCJNMJPIJP)
		{
			OGCLCOGKKAK.OBMDDMMDFFM(item);
		}
		CGECMKLPJAO();
		OFKFLIPBELF.OOBMAFNFHCM();
	}

	private void BNNMALFKLGH(EFPLOAKMJLD IGEOLOFOELG)
	{
		if (PBHNNFLPLEH.GMBACJEEACH().LBJADEGGCHJ.Contains(IGEOLOFOELG.HFECNFHCGGM))
		{
			PFDBJALBNDP.Clear();
			AHADIJFKFAO.KFGACMBNEHO(PBHNNFLPLEH.GMBACJEEACH().DMPGPBOGBFI, ref PFDBJALBNDP, AHADIJFKFAO.EIGPDLAGGJK);
			OGCLCOGKKAK.HANEFCHDJFJ(PFDBJALBNDP);
			EJOMMLGEKAG.text = PBHNNFLPLEH.GMBACJEEACH().PKCAEDPCBPD.ToString();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		LPODCIIGHID.LAJFHCIHOJL<MLCPNJOKPEL>(AFKDMDMGOAJ.MsgScRougeUnlockTalent, ACOFPLIJNCF, FPDPCLKGMJF.Main);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EFPLOAKMJLD>(AFKDMDMGOAJ.MsgScUpdateItem, BNNMALFKLGH);
		PBHNNFLPLEH.GMBACJEEACH().HGMKMKCOHII(PBHNNFLPLEH.GMBACJEEACH().OKCJAANBEPE);
		OGCLCOGKKAK.FFEPMHOEBGL(PBHNNFLPLEH.GMBACJEEACH().DMPGPBOGBFI);
	}

	private void CKDNEEMPJJB(uint IHCHOJFOAAJ)
	{
		OGCLCOGKKAK.CKDNEEMPJJB(IHCHOJFOAAJ);
		if (IHCHOJFOAAJ == 0)
		{
			OFKFLIPBELF.BNMIMODLHDJ();
			return;
		}
		NodeTree.Node node = OGCLCOGKKAK.HBHPEJABANN(IHCHOJFOAAJ);
		if (node != null)
		{
			OFKFLIPBELF.HCNACLAIJAB(node);
		}
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		OMBLGEKENFA = component.GMBACJEEACH<Button>("mBtn_Back");
		EJOMMLGEKAG = component.GMBACJEEACH<Text>("mText_TalentNum");
		FEDFOIJHMJD = component.GMBACJEEACH<Text>("mText_ActiveTalent");
		PMKDKGNBJKK = component.GMBACJEEACH<Button>("mBtn_TalentOverview");
		HLBCLDBCECP = component.GMBACJEEACH<Button>("mBtn_Cancel");
		OGCLCOGKKAK.LPGHBBNLIFA(component, CKDNEEMPJJB);
		OFKFLIPBELF.LPGHBBNLIFA(component);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(PMKDKGNBJKK).onClick = JMNMINPMCAD;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = BELMFFBCGBO;
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		CKDNEEMPJJB(0u);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		EJOMMLGEKAG.text = PBHNNFLPLEH.GMBACJEEACH().PKCAEDPCBPD.ToString();
		FEDFOIJHMJD.text = $"{PBHNNFLPLEH.GMBACJEEACH().GPIPPDONHIK()}/{PBHNNFLPLEH.GMBACJEEACH().OCKBGLHBJIJ()}";
		OGCLCOGKKAK.OOBMAFNFHCM();
	}
}
