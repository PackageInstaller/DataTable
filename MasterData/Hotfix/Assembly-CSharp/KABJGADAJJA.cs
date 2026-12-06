using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KABJGADAJJA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint APNBFCPJJOB;

	private JJGBLJLHBGG CLFOFPABCMD;

	private uint IBEIABDLJKO;

	private uint MHMBONKJNNK;

	private JBMMFGFPBJJ EAKBNJDLFPE;

	private JBMMFGFPBJJ NLAAGNDLKBF;

	private List<JBMMFGFPBJJ> DPKCMOMPADB = new List<JBMMFGFPBJJ>();

	private bool BCKCJAKIAEE = true;

	private HashSet<uint> OKGPIMMCGBI = new HashSet<uint>();

	private Dictionary<uint, BAIKBMBFLNB> EBNGOKDCLIP = new Dictionary<uint, BAIKBMBFLNB>();

	private Dictionary<uint, IReadOnlyList<uint>> PGJGHPBAAKO = new Dictionary<uint, IReadOnlyList<uint>>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton OMBLGEKENFA;

	private Button HILCJOFGADC;

	private Button MLACPHGAGAB;

	private void BKAOENDIDNE(GameObject PJIBLJBPEAO)
	{
		BCKCJAKIAEE = true;
		if (EAKBNJDLFPE != null)
		{
			EAKBNJDLFPE.FFGCBKGDJDD(JMBBEPDJFAH: true);
		}
		OKGPIMMCGBI.Clear();
		for (int i = 0; i < DPKCMOMPADB.Count; i++)
		{
			DPKCMOMPADB.get_Item(i).FFGCBKGDJDD(JMBBEPDJFAH: false);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GEKMBEHJNCI(bool JMBBEPDJFAH)
	{
		BCKCJAKIAEE = JMBBEPDJFAH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PKNHGFDDNLO()
	{
		if (CLFOFPABCMD == null)
		{
			return;
		}
		CLFOFPABCMD.AKPEPGNLDKO = BCKCJAKIAEE;
		List<BAIKBMBFLNB> list = new List<BAIKBMBFLNB>();
		foreach (uint item in OKGPIMMCGBI)
		{
			if (EBNGOKDCLIP.TryGetValue(item, out var value))
			{
				list.Add(value);
			}
		}
		CLFOFPABCMD.KONHJJCNLFE = list;
	}

	private uint GADCKADEMNA()
	{
		uint num = 0u;
		for (int i = 0; i < LKPKEOCIFAI.IHPLHHGNJPN.Count; i++)
		{
			if (LKPKEOCIFAI.IHPLHHGNJPN[i].BJHIGAPDGBP > num)
			{
				num = LKPKEOCIFAI.IHPLHHGNJPN[i].BJHIGAPDGBP;
			}
		}
		return num;
	}

	private void KLMHKNGIILK()
	{
		uint num = GADCKADEMNA();
		KBBJDCJPABD kBBJDCJPABD = ((num != 0) ? LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(num) : null);
		string cKDEHPPKOEB = "最高等级公会科技Buff";
		if (kBBJDCJPABD != null && kBBJDCJPABD.CANCEBCIDKF != null && kBBJDCJPABD.CANCEBCIDKF.Count > 0)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<uint, uint> item in kBBJDCJPABD.CANCEBCIDKF)
			{
				if (item.Value != 0)
				{
					AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(item.Value, ignoreEmpty: true);
					if (dataById != null)
					{
						list.Add(dataById.MOLMKCBPIAH.EFBNCCHMFCE);
					}
				}
			}
			if (list.Count > 0)
			{
				cKDEHPPKOEB = string.Join(", ", list);
			}
		}
		EAKBNJDLFPE = new JBMMFGFPBJJ(JFAHKNOBLNL.GHHMGPGKEBD());
		EAKBNJDLFPE.IIFNMNNDCJO("【公会科技Buff】", cKDEHPPKOEB, POFJKLLLEKK: true, GEKMBEHJNCI);
	}

	private void MPAEMKNLFPH(MBODMMLLPAP LFEJAICLDNI)
	{
		for (int i = 0; i < DPKCMOMPADB.Count; i++)
		{
			DPKCMOMPADB.get_Item(i).MHEEICBDOEE();
			if (DPKCMOMPADB.get_Item(i).IIOABMACGMK != null)
			{
				Object.Destroy(DPKCMOMPADB.get_Item(i).IIOABMACGMK.gameObject);
			}
		}
		DPKCMOMPADB.Clear();
		OKGPIMMCGBI.Clear();
		PGJGHPBAAKO.Clear();
		EBNGOKDCLIP.Clear();
		uint num = LFEJAICLDNI.AHKECFPCJMB;
		new List<BAIKBMBFLNB>();
		List<uint> list = new List<uint>();
		List<BAIKBMBFLNB> list2 = new List<BAIKBMBFLNB>();
		for (int j = 0; j < LKPKEOCIFAI.BNHLMENJBNG.Count; j++)
		{
			BAIKBMBFLNB bAIKBMBFLNB = LKPKEOCIFAI.BNHLMENJBNG[j];
			if (bAIKBMBFLNB.NLCEOGLCJCH == num && !list.Contains(bAIKBMBFLNB.CPDJOLKJDGL))
			{
				list.Add(bAIKBMBFLNB.CPDJOLKJDGL);
				list2.Add(bAIKBMBFLNB);
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			uint num2 = list.get_Item(k);
			BAIKBMBFLNB bAIKBMBFLNB2 = list2.get_Item(k);
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num2);
			string text = ((dataById != null) ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : $"Buff_{num2}");
			string cKDEHPPKOEB = ((dataById != null) ? dataById.CBKAMNBKFLA.EFBNCCHMFCE : "");
			JBMMFGFPBJJ jBMMFGFPBJJ = new JBMMFGFPBJJ(JFAHKNOBLNL.GHHMGPGKEBD());
			jBMMFGFPBJJ.BBEOFKFPKNI(num2, text + "-" + num2, cKDEHPPKOEB, POFJKLLLEKK: false, (uint GJAJLFGAPBN, bool EMEDAGGALIB) =>
			{
				BKKMLDEDBDE(GJAJLFGAPBN, EMEDAGGALIB);
			});
			DPKCMOMPADB.Add(jBMMFGFPBJJ);
			EBNGOKDCLIP.set_Item(num2, bAIKBMBFLNB2);
			if (bAIKBMBFLNB2.CGFEDPBLFGO != null && bAIKBMBFLNB2.CGFEDPBLFGO.Count > 0)
			{
				PGJGHPBAAKO.set_Item(num2, (IReadOnlyList<uint>)bAIKBMBFLNB2.CGFEDPBLFGO);
			}
		}
		MAEKAFBAEFI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reset");
		MLACPHGAGAB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sure");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DPKCMOMPADB.Clear();
		OKGPIMMCGBI.Clear();
		BCKCJAKIAEE = true;
		LKPKEOCIFAI.BNHLMENJBNG.ForcePreLoadAll();
		LKPKEOCIFAI.IHPLHHGNJPN.ForcePreLoadAll();
		MBODMMLLPAP dataById = LKPKEOCIFAI.CGELICDEEND.GetDataById(APNBFCPJJOB);
		if (dataById == null)
		{
			Debug.LogError($"未找到SeasonId={APNBFCPJJOB}的赛季配置！");
			return;
		}
		uint num = dataById.HMOLKMKFDOI;
		for (int i = 0; i < LKPKEOCIFAI.CILKOPPBDIP.Count; i++)
		{
			if (LKPKEOCIFAI.CILKOPPBDIP[i].BJHIGAPDGBP == num)
			{
				MHMBONKJNNK = LKPKEOCIFAI.CILKOPPBDIP[i].BJHIGAPDGBP;
				IBEIABDLJKO = LKPKEOCIFAI.CILKOPPBDIP[i].IDKCAJBPGAD;
				break;
			}
		}
		KLMHKNGIILK();
		KBHFLHBAJIC(dataById);
		MPAEMKNLFPH(dataById);
	}

	private void MAEKAFBAEFI()
	{
		if (CLFOFPABCMD == null)
		{
			return;
		}
		BCKCJAKIAEE = CLFOFPABCMD.AKPEPGNLDKO;
		if (EAKBNJDLFPE != null)
		{
			EAKBNJDLFPE.FFGCBKGDJDD(BCKCJAKIAEE);
		}
		OKGPIMMCGBI.Clear();
		if (CLFOFPABCMD.KONHJJCNLFE != null)
		{
			foreach (BAIKBMBFLNB item in CLFOFPABCMD.KONHJJCNLFE)
			{
				OKGPIMMCGBI.Add(item.CPDJOLKJDGL);
			}
		}
		if (OKGPIMMCGBI.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < DPKCMOMPADB.Count; i++)
		{
			JBMMFGFPBJJ jBMMFGFPBJJ = DPKCMOMPADB.get_Item(i);
			if (OKGPIMMCGBI.Contains(jBMMFGFPBJJ.MCECGOJNAPA))
			{
				jBMMFGFPBJJ.FFGCBKGDJDD(JMBBEPDJFAH: true);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KBHFLHBAJIC(MBODMMLLPAP LFEJAICLDNI)
	{
		uint num = LFEJAICLDNI.CPDJOLKJDGL;
		string text = "无";
		string text2 = "当前赛季无当期Buff";
		if (num != 0)
		{
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num);
			if (dataById != null)
			{
				text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				text2 = dataById.CBKAMNBKFLA.EFBNCCHMFCE;
			}
		}
		NLAAGNDLKBF = new JBMMFGFPBJJ(JFAHKNOBLNL.GHHMGPGKEBD());
		NLAAGNDLKBF.BKEKBKEIDAG("【当期Buff(固定)】", text + ": " + text2);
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

	private void BKKMLDEDBDE(uint JDIOPLGDMBD, bool JMBBEPDJFAH)
	{
		if (JMBBEPDJFAH)
		{
			OKGPIMMCGBI.Add(JDIOPLGDMBD);
		}
		else
		{
			OKGPIMMCGBI.Remove(JDIOPLGDMBD);
		}
	}

	[CompilerGenerated]
	private void DJFNOINBPDO(uint GJAJLFGAPBN, bool EMEDAGGALIB)
	{
		BKKMLDEDBDE(GJAJLFGAPBN, EMEDAGGALIB);
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		PKNHGFDDNLO();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildBattleGMChooseBuffDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	private void DELCBPIJMND(RepeatedField<uint> ECIEEIFPAII, bool MDPJBABBKKA)
	{
		LKPKEOCIFAI.IHPLHHGNJPN.ForcePreLoadAll();
		KBBJDCJPABD kBBJDCJPABD = null;
		if (MDPJBABBKKA)
		{
			uint num = 0u;
			for (int i = 0; i < LKPKEOCIFAI.IHPLHHGNJPN.Count; i++)
			{
				if (LKPKEOCIFAI.IHPLHHGNJPN[i].BJHIGAPDGBP > num)
				{
					num = LKPKEOCIFAI.IHPLHHGNJPN[i].BJHIGAPDGBP;
				}
			}
			if (num != 0)
			{
				kBBJDCJPABD = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(num);
			}
		}
		else
		{
			uint num2 = 0u;
			if (Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG != null)
			{
				num2 = Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.CBLHHMLLKCE;
			}
			if (num2 != 0)
			{
				kBBJDCJPABD = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(num2);
			}
			if (kBBJDCJPABD == null)
			{
				uint num3 = 0u;
				for (int j = 0; j < LKPKEOCIFAI.IHPLHHGNJPN.Count; j++)
				{
					if (LKPKEOCIFAI.IHPLHHGNJPN[j].BJHIGAPDGBP > num3)
					{
						num3 = LKPKEOCIFAI.IHPLHHGNJPN[j].BJHIGAPDGBP;
					}
				}
				if (num3 != 0)
				{
					kBBJDCJPABD = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(num3);
				}
			}
		}
		if (kBBJDCJPABD == null || kBBJDCJPABD.MIDAGELLOHM.Count <= 0)
		{
			return;
		}
		foreach (uint item in kBBJDCJPABD.MIDAGELLOHM)
		{
			if (item != 0)
			{
				ECIEEIFPAII.Add(item);
			}
		}
	}

	public KABJGADAJJA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		CLFOFPABCMD = BLBAOLKJKLI.CEGOMBCLFEM as JJGBLJLHBGG;
		if (CLFOFPABCMD != null)
		{
			APNBFCPJJOB = CLFOFPABCMD.NEHAAJCANMG;
		}
	}

	private void DBIGIGFGCIF(GameObject PJIBLJBPEAO)
	{
		if (IBEIABDLJKO == 0)
		{
			Debug.LogError("赛季数据异常，无法进入战斗！");
			return;
		}
		PKNHGFDDNLO();
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		RepeatedField<uint> repeatedField2 = new RepeatedField<uint>();
		MBODMMLLPAP dataById = LKPKEOCIFAI.CGELICDEEND.GetDataById(APNBFCPJJOB);
		if (dataById != null && dataById.CPDJOLKJDGL != 0)
		{
			repeatedField.Add(dataById.CPDJOLKJDGL);
		}
		DELCBPIJMND(repeatedField, BCKCJAKIAEE);
		foreach (uint item in OKGPIMMCGBI)
		{
			if (!EBNGOKDCLIP.TryGetValue(item, out var value))
			{
				continue;
			}
			repeatedField.Add(value.CPDJOLKJDGL);
			if (value.CGFEDPBLFGO != null)
			{
				for (int i = 0; i < value.CGFEDPBLFGO.Count; i++)
				{
					repeatedField2.Add(value.CGFEDPBLFGO[i]);
				}
			}
		}
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(IBEIABDLJKO);
		if (dataById2 == null)
		{
			Debug.LogError($"未找到StageId={IBEIABDLJKO}的关卡配置！");
			return;
		}
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.IHCHOJFOAAJ);
		Singleton<FBMILMFLJFI>.Instance.AGLLKLJOKMM(dataById2, hBPIDIGCCAA, MHMBONKJNNK, repeatedField, repeatedField2, EOCNBIFFJHL: true);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildBattleGMChooseBuffDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildBattleGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGameCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = BKAOENDIDNE;
		MHCKECCEIAH.DCCGIKDBLPO(MLACPHGAGAB).onClick = DBIGIGFGCIF;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
