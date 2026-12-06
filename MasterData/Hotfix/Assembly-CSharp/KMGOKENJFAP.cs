using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KMGOKENJFAP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> EOCHOGEODJC = new List<uint>();

	private List<NGAMLGHMCPJ> LMONCBPPNJA = new List<NGAMLGHMCPJ>();

	private uint MHMBONKJNNK;

	public static string PNFPCHIFICO = "Local_MythicGMChooseBuffKey";

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton OMBLGEKENFA;

	private Button OEOODLHGMJK;

	private Button BDMFODGLDIC;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		OEOODLHGMJK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AddBuff");
		BDMFODGLDIC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Fight");
	}

	private void KKNLBJGNNBB(int JFDBEBMJNEE)
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).OHAIOICGFAL(i == JFDBEBMJNEE);
		}
		MHMBONKJNNK = EOCHOGEODJC.get_Item(JFDBEBMJNEE);
	}

	public KMGOKENJFAP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(OEOODLHGMJK).onClick = AKLMJGJJLOL;
		MHCKECCEIAH.DCCGIKDBLPO(BDMFODGLDIC).onClick = MDGDIOIIJIB;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIMythicGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	private void MDGDIOIIJIB(GameObject PJIBLJBPEAO)
	{
		string text = PlayerPrefs.GetString(PNFPCHIFICO, "");
		List<uint> list = new List<uint>();
		if (text.Length > 0)
		{
			list = (from s in text.Split('#')
				select uint.Parse(s)).ToList();
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		for (int num = 0; num < list.Count; num++)
		{
			repeatedField.Add(list.get_Item(num));
		}
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(MHMBONKJNNK);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.GICFPAGICGE);
		uint mHMBONKJNNK = MHMBONKJNNK;
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.IHCHOJFOAAJ);
		Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(dataById2, hBPIDIGCCAA, mHMBONKJNNK, repeatedField, KENDHBLOKBB: true, FGLMOKPIEGA: true);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIMythicGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGameCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	private void AKLMJGJJLOL(GameObject PJIBLJBPEAO)
	{
		uint num = 0u;
		LKPKEOCIFAI.PFANBALMIKP.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.PFANBALMIKP.Count; i++)
		{
			if (LKPKEOCIFAI.PFANBALMIKP[i].BJHIGAPDGBP == MHMBONKJNNK)
			{
				num = LKPKEOCIFAI.PFANBALMIKP[i].BJHIGAPDGBP;
			}
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMythicGMChooseBuffDialog, num, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LKPKEOCIFAI.PFANBALMIKP.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.PFANBALMIKP.Count; i++)
		{
			EOCHOGEODJC.Add(LKPKEOCIFAI.PFANBALMIKP[i].BJHIGAPDGBP);
		}
		EOCHOGEODJC = EOCHOGEODJC.OrderByDescending((uint o) => o).ToList();
		for (int num = 0; num < EOCHOGEODJC.Count; num++)
		{
			NGAMLGHMCPJ nGAMLGHMCPJ = new NGAMLGHMCPJ(JFAHKNOBLNL.GHHMGPGKEBD());
			nGAMLGHMCPJ.NGDNONAJLAP(EOCHOGEODJC.get_Item(num), num, KKNLBJGNNBB, OGIKBKDOLDH: false);
			LMONCBPPNJA.Add(nGAMLGHMCPJ);
		}
		KKNLBJGNNBB(0);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
