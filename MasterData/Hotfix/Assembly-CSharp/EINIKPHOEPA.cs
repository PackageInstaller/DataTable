using System.Collections.Generic;
using System.Text.RegularExpressions;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EINIKPHOEPA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<ILCPDMAMJHA> CJJCIOLPODH = new List<ILCPDMAMJHA>();

	private List<ILCPDMAMJHA> EBGNAKLHAGB = new List<ILCPDMAMJHA>();

	private uint NLOOJLFHGFP;

	private uint EKKKNAFMMLJ;

	private uint DLBCJPDGMDA;

	private RepeatedField<uint> JKBGKGOIKGN;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild NNHDAMEINNL;

	private ScrollListChild OMAGJEAKIBH;

	private InputField OHJADGDFBOB;

	private Button BDMFODGLDIC;

	private GFButton OMBLGEKENFA;

	private int AEADFNCEFKD(string EFBNCCHMFCE)
	{
		if (EFBNCCHMFCE != null && Regex.IsMatch(EFBNCCHMFCE, "^\\d+$"))
		{
			return int.Parse(EFBNCCHMFCE);
		}
		return 0;
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(BDMFODGLDIC).onClick = MDGDIOIIJIB;
		LKPKEOCIFAI.AOPHEMDDPPC.ForcePreLoadAll();
		LKPKEOCIFAI.EBHOKKADIEN.ForcePreLoadAll();
		LKPKEOCIFAI.IOFOIHGGGKN.ForcePreLoadAll();
		uint num = 1u;
		LKPKEOCIFAI.NLLCGKOLKID.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.NLLCGKOLKID.Count; i++)
		{
			if (LKPKEOCIFAI.NLLCGKOLKID[i].BJHIGAPDGBP != BMDIPEFJKEB.HALKIJFLACK)
			{
				num = (uint)Mathf.Max(num, LKPKEOCIFAI.NLLCGKOLKID[i].BJHIGAPDGBP);
			}
		}
		Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK = num;
		JKBGKGOIKGN = LKPKEOCIFAI.AGLDECIDLJE.GetDataById(Singleton<BDFHNBHCONP>.Instance.DFDPHAEAPJB.LHNKFCFEPCO)?.BJHIGAPDGBP;
		Singleton<BDFHNBHCONP>.Instance.DNDNKIGPCDN.Clear();
		OHJADGDFBOB.onValueChanged.AddListener(NNHMLKBGNLH);
		OHJADGDFBOB.placeholder.GetComponent<Text>().text = "请输入数字0--" + JKBGKGOIKGN.Count;
		MPCNKJNKGOL();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void NNHMLKBGNLH(string DOLLMPLBIIJ)
	{
		Singleton<BDFHNBHCONP>.Instance.DNDNKIGPCDN.Clear();
		int num = AEADFNCEFKD(DOLLMPLBIIJ);
		if (num > 0 && num <= JKBGKGOIKGN.Count)
		{
			for (int i = 0; i < num; i++)
			{
				Singleton<BDFHNBHCONP>.Instance.DNDNKIGPCDN.Add(JKBGKGOIKGN[i]);
			}
		}
		else
		{
			Debug.LogError("输入数值错误，数据清空");
		}
	}

	private void MDGDIOIIJIB(GameObject PJIBLJBPEAO)
	{
		LLDABKLNGOM.MEKFBNKOIPG = true;
		Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI = EKKKNAFMMLJ;
		Singleton<OMJKCNPMLBH>.Instance.CMOAPHLBAJD(Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK, NLOOJLFHGFP, DLBCJPDGMDA);
		Singleton<FBMILMFLJFI>.Instance.EMCKNBHCAHB();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void AHJIIOJMKPN(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		NLOOJLFHGFP = IHCHOJFOAAJ;
		for (int i = 0; i < CJJCIOLPODH.Count; i++)
		{
			CJJCIOLPODH.get_Item(i).CFFJJOLLPGB(i != JFDBEBMJNEE);
		}
	}

	public EINIKPHOEPA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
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

	private void DEIEKKJIEKC(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		EKKKNAFMMLJ = IHCHOJFOAAJ;
		DLBCJPDGMDA = LKPKEOCIFAI.EBHOKKADIEN[JFDBEBMJNEE].MKFKIGOPDGB;
		for (int i = 0; i < EBGNAKLHAGB.Count; i++)
		{
			EBGNAKLHAGB.get_Item(i).CFFJJOLLPGB(i != JFDBEBMJNEE);
		}
	}

	private void MPCNKJNKGOL()
	{
		for (int i = 0; i < LKPKEOCIFAI.AOPHEMDDPPC.Count; i++)
		{
			ILCPDMAMJHA iLCPDMAMJHA = new ILCPDMAMJHA(NNHDAMEINNL.GHHMGPGKEBD());
			iLCPDMAMJHA.PKBKGFGNFBL(i, LKPKEOCIFAI.AOPHEMDDPPC[i].BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.AOPHEMDDPPC[i].MOLMKCBPIAH), AHJIIOJMKPN);
			CJJCIOLPODH.Add(iLCPDMAMJHA);
		}
		AHJIIOJMKPN(0, LKPKEOCIFAI.AOPHEMDDPPC[0].IHCHOJFOAAJ);
		for (int j = 0; j < LKPKEOCIFAI.EBHOKKADIEN.Count; j++)
		{
			ILCPDMAMJHA iLCPDMAMJHA2 = new ILCPDMAMJHA(OMAGJEAKIBH.GHHMGPGKEBD());
			iLCPDMAMJHA2.PKBKGFGNFBL(j, LKPKEOCIFAI.EBHOKKADIEN[j].BJHIGAPDGBP, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.EBHOKKADIEN[j].MOLMKCBPIAH), DEIEKKJIEKC);
			EBGNAKLHAGB.Add(iLCPDMAMJHA2);
		}
		DEIEKKJIEKC(0, LKPKEOCIFAI.EBHOKKADIEN[0].IHCHOJFOAAJ);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NNHDAMEINNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Hero");
		OMAGJEAKIBH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Level");
		OHJADGDFBOB = EBPOFLJGDIC.GMBACJEEACH<InputField>("mInput_DeveLv");
		BDMFODGLDIC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Fight");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
	}
}
