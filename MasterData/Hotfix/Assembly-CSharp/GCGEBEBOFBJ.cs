using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCGEBEBOFBJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<HCBIIIMOBAB> GBAMEGLECPJ = new List<HCBIIIMOBAB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild BKKECEKKCMN;

	protected override void CBNHIAGIGNK()
	{
		//IL_0004: Expected I4, but got I8
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)(long)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/* /*Error near IL_0007: ldloc 189 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void DCBJKOADICA()
	{
		Transform transform = BKKECEKKCMN.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Transform transform2 = null;
		int num = 1;
		for (int j = 0; j < LKPKEOCIFAI.GPDLOFGGDLB.Count; j++)
		{
			transform2 = ((transform.childCount <= num - 1) ? BKKECEKKCMN.GHHMGPGKEBD() : transform.GetChild(num - 1));
			HCBIIIMOBAB hCBIIIMOBAB = new HCBIIIMOBAB(transform2);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			switch (num)
			{
			case 2:
			{
				bool jLDANEKNAAH2 = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(40000) == 1;
				transform2.KJKHOEOBEPE(jLDANEKNAAH2);
				break;
			}
			case 5:
			{
				bool jLDANEKNAAH = ELCLECKEIGP.PCLGMFHGCAL();
				transform2.KJKHOEOBEPE(jLDANEKNAAH);
				break;
			}
			}
			hCBIIIMOBAB.PKBKGFGNFBL(num);
			num++;
			GBAMEGLECPJ.Add(hCBIIIMOBAB);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			CKDMOOBLNOK();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		MAIFJPCNBGP();
		NFEKOHPJLAA();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DCBJKOADICA();
		MAIFJPCNBGP();
		NFEKOHPJLAA();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = AEEILKBIADE;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		BKKECEKKCMN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpModeList");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MAIFJPCNBGP()
	{
		if (GBAMEGLECPJ != null && GBAMEGLECPJ.Count >= 1 && GBAMEGLECPJ.get_Item(0) != null)
		{
			GBAMEGLECPJ.get_Item(0).LIECKMJFODD(Singleton<CBKFICBBIIB>.Instance.BEBJNAPLKGO());
		}
		if (GBAMEGLECPJ != null && GBAMEGLECPJ.Count >= 2 && GBAMEGLECPJ.get_Item(1) != null)
		{
			GBAMEGLECPJ.get_Item(1).LIECKMJFODD(Singleton<MAIACLPCDLN>.Instance.GGLIODGANBO());
		}
		if (GBAMEGLECPJ != null && GBAMEGLECPJ.Count > 3 && GBAMEGLECPJ.get_Item(3) != null)
		{
			GBAMEGLECPJ.get_Item(3).LIECKMJFODD(Singleton<OCOKBDONLOK>.Instance.NJDMPAIDLJC());
		}
		if (GBAMEGLECPJ != null && GBAMEGLECPJ.Count > 4 && GBAMEGLECPJ.get_Item(4) != null)
		{
			GBAMEGLECPJ.get_Item(4).LIECKMJFODD(Singleton<ELCLECKEIGP>.Instance.ACCCGMPIKGO() > 0);
		}
	}

	public GCGEBEBOFBJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	private void CKDMOOBLNOK()
	{
		if (GBAMEGLECPJ == null || GBAMEGLECPJ.Count < 2 || Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG == null)
		{
			return;
		}
		int a = (int)Singleton<MAIACLPCDLN>.Instance.INEHBDGDOEG();
		int num = (int)Singleton<MAIACLPCDLN>.Instance.AFPKAGHEDDP();
		a = Mathf.Min(a, num);
		float eGFNLOJKJML = -1f;
		if (a > 0)
		{
			eGFNLOJKJML = 1f * (float)a / (float)num;
		}
		float kIGFCKJIJIA = -1f;
		long num2 = Singleton<MAIACLPCDLN>.Instance.MMMLBKGCNDO.Key;
		if (num2 != 0L)
		{
			JJMJDLIJMJC dataById = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(num2, ignoreEmpty: true);
			if (dataById != null)
			{
				uint num3 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
				long num4 = Singleton<MAIACLPCDLN>.Instance.CBOIJKANBII();
				num4 = (long)Mathf.Min(num4, num3);
				kIGFCKJIJIA = 1f * (float)num4 / (float)num3;
			}
		}
		GBAMEGLECPJ.get_Item(1).ACOPPHBBEJO(eGFNLOJKJML, kIGFCKJIJIA);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		MAIFJPCNBGP();
		NFEKOHPJLAA();
	}

	private void NFEKOHPJLAA()
	{
		Singleton<ELCLECKEIGP>.Instance.FHEHFHKMEEN(null);
		for (int i = 0; i < GBAMEGLECPJ.Count; i++)
		{
			GBAMEGLECPJ.get_Item(i).NCNJAKPJELF();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.DormEntrance);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		MAIFJPCNBGP();
		NFEKOHPJLAA();
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}
}
