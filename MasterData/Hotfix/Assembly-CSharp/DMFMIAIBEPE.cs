using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMFMIAIBEPE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public uint HMCBOLNKGCD = 61902u;

	private List<uint> MPAONEAMNAJ = new List<uint>();

	private List<IFNLNCOCDMD> LMONCBPPNJA = new List<IFNLNCOCDMD>();

	private uint MHMBONKJNNK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton OMBLGEKENFA;

	private Button OEOODLHGMJK;

	private Button BDMFODGLDIC;

	private InputField IAKCILJDLCH;

	private Transform AHPHMGPDHDI;

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWorldBossGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		OEOODLHGMJK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AddBuff");
		OEOODLHGMJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		BDMFODGLDIC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Fight");
		IAKCILJDLCH = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInput_ActId");
		AHPHMGPDHDI = EBPOFLJGDIC.GMBACJEEACH<Transform>("Btn_WorldBoss");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(BDMFODGLDIC).onClick = MDGDIOIIJIB;
		if (IAKCILJDLCH != null)
		{
			IAKCILJDLCH.text = HMCBOLNKGCD.ToString();
		}
		AHPHMGPDHDI.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void MDGDIOIIJIB(GameObject PJIBLJBPEAO)
	{
		uint result = HMCBOLNKGCD;
		if (IAKCILJDLCH != null && !string.IsNullOrEmpty(IAKCILJDLCH.text))
		{
			uint.TryParse(IAKCILJDLCH.text, out result);
		}
		OOKDHKGILDA dataById = LKPKEOCIFAI.LFMBJIPJBMP.GetDataById(MHMBONKJNNK);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.GICFPAGICGE);
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.IHCHOJFOAAJ);
		StageOther aKBBDBGCBGD = new StageOther
		{
			WorldBoss = new ENLEFDLDMPJ
			{
				PHFCPKNENHD = MHMBONKJNNK,
				KPHCPDGPJBC = result
			}
		};
		Singleton<FBMILMFLJFI>.Instance.EFBJOCDDKAM(dataById2, hBPIDIGCCAA, aKBBDBGCBGD, NNGNJHHMKAJ: true);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWorldBossGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGameCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	public DMFMIAIBEPE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LKPKEOCIFAI.LFMBJIPJBMP.ForcePreLoadAll();
		List<OOKDHKGILDA> list = (from m in LKPKEOCIFAI.LFMBJIPJBMP.GetList()
			orderby m.GICFPAGICGE descending
			select m).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			MPAONEAMNAJ.Add(list.get_Item(num).BJHIGAPDGBP);
		}
		for (int num2 = 0; num2 < MPAONEAMNAJ.Count; num2++)
		{
			IFNLNCOCDMD iFNLNCOCDMD = new IFNLNCOCDMD(JFAHKNOBLNL.GHHMGPGKEBD());
			iFNLNCOCDMD.PKBKGFGNFBL(MPAONEAMNAJ.get_Item(num2), num2, KKNLBJGNNBB);
			LMONCBPPNJA.Add(iFNLNCOCDMD);
		}
		KKNLBJGNNBB(0);
	}

	private void KKNLBJGNNBB(int JFDBEBMJNEE)
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).OHAIOICGFAL(i == JFDBEBMJNEE);
		}
		MHMBONKJNNK = MPAONEAMNAJ.get_Item(JFDBEBMJNEE);
	}
}
