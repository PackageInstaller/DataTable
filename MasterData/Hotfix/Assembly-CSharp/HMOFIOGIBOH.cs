using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMOFIOGIBOH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint HEHKKJEEAGM;

	private Dictionary<uint, uint> GDJIGAPJKDD = new Dictionary<uint, uint>();

	private List<uint> HLKFNCBEIOP = new List<uint>();

	private List<uint> GGLHIHJGOLI = new List<uint>();

	private uint MDHJALGAJJO;

	private uint JLNKDMLBPPH;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform CDJGOMODJAB;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private SuperGridScrollerController DGCPPIEOFKP;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	[CompilerGenerated]
	private void JAECDBPFDBP(int FBALCCPOKGO)
	{
		CGBMGEDJEOK.GIHGGCIHBLK(9701033);
		if (HLKFNCBEIOP.Count > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	[CompilerGenerated]
	private void OBPKFAGAFPM(GameObject PJIBLJBPEAO)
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

	public HMOFIOGIBOH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		HEHKKJEEAGM = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		DGCPPIEOFKP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpItemList");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	private void ONFMBHMIEGE(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as ODCPCCFKEHB).PKBKGFGNFBL(HLKFNCBEIOP.get_Item(JFDBEBMJNEE), (int)GDJIGAPJKDD.get_Item(HLKFNCBEIOP.get_Item(JFDBEBMJNEE)));
	}

	private void CHFPAKJLPCE(LoopGridViewItem BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ.DMLAAAJAFLL = new ODCPCCFKEHB(BPNAMLNEDMJ.transform);
	}

	private void JDBDBICNKME(uint IHCHOJFOAAJ, uint INBEPFFJIJG)
	{
		if (!HLKFNCBEIOP.Contains(IHCHOJFOAAJ))
		{
			HLKFNCBEIOP.Add(IHCHOJFOAAJ);
		}
		if (!GDJIGAPJKDD.ContainsKey(IHCHOJFOAAJ))
		{
			GDJIGAPJKDD.Add(IHCHOJFOAAJ, 0u);
		}
		GDJIGAPJKDD.get_Item(IHCHOJFOAAJ) += INBEPFFJIJG;
	}

	[CompilerGenerated]
	private void LIOCFCAJGFG(GameObject PJIBLJBPEAO)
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

	private void EPICANAEEGI(uint EGKGCKCLHHJ)
	{
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		if (!mHJIIPMGNOD.IBGHGNDLIEE.TryGetValue(EGKGCKCLHHJ, out var value))
		{
			return;
		}
		for (uint num = 1u; num <= value; num++)
		{
			GGKCKLIDHPP gGKCKLIDHPP = mHJIIPMGNOD.HIDCCMBLHGM(EGKGCKCLHHJ, num);
			if (gGKCKLIDHPP == null)
			{
				continue;
			}
			JDBDBICNKME(MHJIIPMGNOD.EFLHGEEMCOH(), gGKCKLIDHPP.BPIMMMILAEC);
			foreach (KeyValuePair<uint, uint> item in gGKCKLIDHPP.IMEAODHGMCO)
			{
				JDBDBICNKME(item.Key, item.Value);
			}
		}
		GGKCKLIDHPP gGKCKLIDHPP2 = mHJIIPMGNOD.HIDCCMBLHGM(EGKGCKCLHHJ, value);
		if (gGKCKLIDHPP2 == null || gGKCKLIDHPP2.IHAAMANEKNM != 3)
		{
			return;
		}
		string[] array = gGKCKLIDHPP2.ICMBLMOGINJ.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			uint num2 = uint.Parse(array2[0]);
			if (9001 == num2)
			{
				JLNKDMLBPPH += uint.Parse(array2[1]);
			}
			if (9002 == num2)
			{
				MDHJALGAJJO += uint.Parse(array2[1]);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KOEHMAECJNL()
	{
		foreach (KeyValuePair<uint, uint> item in GDJIGAPJKDD)
		{
			CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(item.Key);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.Key);
			GPJHOIEDJGH dataById3 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(dataById2.PAPJDGEPNMB);
			if (dataById != null && dataById3.PBGCNPNCGLD)
			{
				if (dataById3.HIOLAOAHEHF == 0)
				{
					MDHJALGAJJO += item.Value;
				}
				else if (dataById.EMEGDAPLNAB == 0)
				{
					MDHJALGAJJO++;
				}
				else
				{
					MDHJALGAJJO += (uint)Mathf.CeilToInt((float)item.Value / (float)dataById.EMEGDAPLNAB);
				}
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = KIDDODKFDKF;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		FNIHLHLFDAG();
		DGCPPIEOFKP.FNDPOPNPFMI = CHFPAKJLPCE;
		DGCPPIEOFKP.PLPAJEHLGFB = ONFMBHMIEGE;
		DGCPPIEOFKP.NDHGHLJMJKB = HLKFNCBEIOP.Count;
		DGCPPIEOFKP.FFBODONHIOJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void MNLDBPNKOLI(GameObject PJIBLJBPEAO)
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

	private void FNIHLHLFDAG()
	{
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		GDJIGAPJKDD.Clear();
		HLKFNCBEIOP.Clear();
		GGLHIHJGOLI.Clear();
		if (HEHKKJEEAGM == 0)
		{
			foreach (KeyValuePair<uint, uint> item in mHJIIPMGNOD.IBGHGNDLIEE)
			{
				GGLHIHJGOLI.Add(item.Key);
				EPICANAEEGI(item.Key);
			}
			KOEHMAECJNL();
			return;
		}
		GGKCKLIDHPP gGKCKLIDHPP = mHJIIPMGNOD.HIDCCMBLHGM(HEHKKJEEAGM, 1u);
		if (gGKCKLIDHPP == null)
		{
			return;
		}
		uint num = gGKCKLIDHPP.AGJDIIGPEPE;
		GGLHIHJGOLI.Add(HEHKKJEEAGM);
		EPICANAEEGI(HEHKKJEEAGM);
		bool flag = true;
		while (flag)
		{
			flag = false;
			foreach (KeyValuePair<uint, uint> item2 in mHJIIPMGNOD.IBGHGNDLIEE)
			{
				uint key = item2.Key;
				if (!GGLHIHJGOLI.Contains(key))
				{
					GGKCKLIDHPP gGKCKLIDHPP2 = mHJIIPMGNOD.HIDCCMBLHGM(key, 1u);
					if (gGKCKLIDHPP2 != null && gGKCKLIDHPP2.AGJDIIGPEPE == num && gGKCKLIDHPP2.KKOLAKHIGDP > gGKCKLIDHPP.KKOLAKHIGDP && mHJIIPMGNOD.DBGMOCLLBFF(num, gGKCKLIDHPP2.KKOLAKHIGDP - 1) < gGKCKLIDHPP2.ELHGIHEDDJJ)
					{
						GGLHIHJGOLI.Add(key);
						EPICANAEEGI(key);
						flag = true;
					}
				}
			}
		}
		KOEHMAECJNL();
	}

	private void KIDDODKFDKF(GameObject PJIBLJBPEAO)
	{
		int num = 0;
		int num2 = 0;
		foreach (JIBNNNKHFIB item in Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD)
		{
			if (item.BBIPLPPPFFN == null)
			{
				num++;
			}
		}
		foreach (JIBNNNKHFIB item2 in Singleton<MHJIIPMGNOD>.Instance.DBHFPEFLLHG)
		{
			if (item2.BBIPLPPPFFN == null)
			{
				num2++;
			}
		}
		if (num < JLNKDMLBPPH && num2 < MDHJALGAJJO)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2008039, MDHJALGAJJO, JLNKDMLBPPH), null, null, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
			return;
		}
		if (num < JLNKDMLBPPH)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2008038, JLNKDMLBPPH), null, null, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
			return;
		}
		if (num2 < MDHJALGAJJO)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2008040, MDHJALGAJJO), null, null, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.CLOCHLILJIE(HEHKKJEEAGM, (int FBALCCPOKGO) =>
		{
			CGBMGEDJEOK.GIHGGCIHBLK(9701033);
			if (HLKFNCBEIOP.Count > 0)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
		OBBAHOMKLNP();
	}
}
