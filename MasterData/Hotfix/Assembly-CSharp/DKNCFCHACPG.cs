using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKNCFCHACPG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DPINGADEAFM
	{
		public uint GAHABLCMKJK;

		public uint PHFCPKNENHD;

		public uint GICFPAGICGE;

		public uint EOMOKLFNFME;

		public bool FANNMHCFGOP;

		public DPINGADEAFM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class BKNACMNBDBC
	{
		public IILCJCLDEJN stageCfg;

		public BKNACMNBDBC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class FCLAJDELBGP
	{
		public uint missionId;

		public BKNACMNBDBC CS_0024_003C_003E8__locals1;

		internal bool CFDALOPONPB(DPINGADEAFM o)
		{
			if (o.PHFCPKNENHD == missionId)
			{
				return o.GAHABLCMKJK == CS_0024_003C_003E8__locals1.stageCfg.ADOJIOMJMAD;
			}
			return false;
		}

		public FCLAJDELBGP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private List<DPINGADEAFM> EOCHOGEODJC = new List<DPINGADEAFM>();

	private List<CCFBLKCHDCA> LMONCBPPNJA = new List<CCFBLKCHDCA>();

	private uint NLMHKIEOFGJ;

	private uint JDEJBDBHDCH;

	private bool JKJOEGDCBJG;

	private uint IBEIABDLJKO;

	public static string GKMMLFMNOBG = "Local_UniteGMChooseBuffKey";

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton OMBLGEKENFA;

	private Button OEOODLHGMJK;

	private Button BDMFODGLDIC;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EOCHOGEODJC.Clear();
		LMONCBPPNJA.Clear();
		LKPKEOCIFAI.FPKOMFAIDIE.ForcePreLoadAll();
		LKPKEOCIFAI.DJHHOPIHPFD.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.FPKOMFAIDIE.Count; i++)
		{
			for (int j = 0; j < LKPKEOCIFAI.FPKOMFAIDIE[i].PFDFBLLGMIF.Count; j++)
			{
				BKNACMNBDBC bKNACMNBDBC = new BKNACMNBDBC();
				bKNACMNBDBC.stageCfg = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(LKPKEOCIFAI.FPKOMFAIDIE[i].PFDFBLLGMIF[j]);
				if (bKNACMNBDBC.stageCfg == null || !bKNACMNBDBC.stageCfg.ANPOOLOPBPL)
				{
					continue;
				}
				FCLAJDELBGP CS_0024_003C_003E8__locals13 = new FCLAJDELBGP();
				CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = bKNACMNBDBC;
				CS_0024_003C_003E8__locals13.missionId = LKPKEOCIFAI.FPKOMFAIDIE[i].PHFCPKNENHD;
				if (!EOCHOGEODJC.Any((DPINGADEAFM o) => o.PHFCPKNENHD == CS_0024_003C_003E8__locals13.missionId && o.GAHABLCMKJK == CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.ADOJIOMJMAD))
				{
					DPINGADEAFM item = new DPINGADEAFM
					{
						PHFCPKNENHD = CS_0024_003C_003E8__locals13.missionId,
						GAHABLCMKJK = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.ADOJIOMJMAD,
						GICFPAGICGE = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.MKFKIGOPDGB,
						EOMOKLFNFME = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.DBDMHNGGMGH,
						FANNMHCFGOP = false
					};
					EOCHOGEODJC.Add(item);
					if (CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.DBDMHNGGMGH != 0)
					{
						EOCHOGEODJC.Add(new DPINGADEAFM
						{
							PHFCPKNENHD = CS_0024_003C_003E8__locals13.missionId,
							GAHABLCMKJK = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.ADOJIOMJMAD,
							GICFPAGICGE = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.MKFKIGOPDGB,
							EOMOKLFNFME = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.stageCfg.DBDMHNGGMGH,
							FANNMHCFGOP = true
						});
					}
				}
			}
		}
		EOCHOGEODJC = EOCHOGEODJC.OrderByDescending((DPINGADEAFM o) => o.GAHABLCMKJK).ToList();
		for (int num = 0; num < EOCHOGEODJC.Count; num++)
		{
			CCFBLKCHDCA cCFBLKCHDCA = new CCFBLKCHDCA(JFAHKNOBLNL.GHHMGPGKEBD());
			cCFBLKCHDCA.CMOAPHLBAJD(EOCHOGEODJC.get_Item(num).GAHABLCMKJK, num, KKNLBJGNNBB, EOCHOGEODJC.get_Item(num).FANNMHCFGOP);
			LMONCBPPNJA.Add(cCFBLKCHDCA);
		}
		KKNLBJGNNBB(0);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void KKNLBJGNNBB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < EOCHOGEODJC.Count)
		{
			for (int i = 0; i < LMONCBPPNJA.Count; i++)
			{
				LMONCBPPNJA.get_Item(i).OHAIOICGFAL(i == JFDBEBMJNEE);
			}
			JDEJBDBHDCH = EOCHOGEODJC.get_Item(JFDBEBMJNEE).PHFCPKNENHD;
			NLMHKIEOFGJ = EOCHOGEODJC.get_Item(JFDBEBMJNEE).GAHABLCMKJK;
			JKJOEGDCBJG = EOCHOGEODJC.get_Item(JFDBEBMJNEE).FANNMHCFGOP;
			IBEIABDLJKO = (JKJOEGDCBJG ? EOCHOGEODJC.get_Item(JFDBEBMJNEE).EOMOKLFNFME : EOCHOGEODJC.get_Item(JFDBEBMJNEE).GICFPAGICGE);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MDGDIOIIJIB(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL(2f);
		if (JDEJBDBHDCH == 0 || NLMHKIEOFGJ == 0)
		{
			return;
		}
		uint jDEJBDBHDCH = JDEJBDBHDCH;
		IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(NLMHKIEOFGJ);
		uint num = (JKJOEGDCBJG ? dataById.DBDMHNGGMGH : dataById.MKFKIGOPDGB);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		string text = PlayerPrefs.GetString(OKNHPBLDMFL(jDEJBDBHDCH, num), "");
		List<uint> list = new List<uint>();
		if (text.Length > 0)
		{
			list = (from s in text.Split('#')
				select uint.Parse(s)).ToList();
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			repeatedField.Add(list.get_Item(num2));
		}
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.IHCHOJFOAAJ);
		Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(dataById2, hBPIDIGCCAA, jDEJBDBHDCH, repeatedField, KENDHBLOKBB: true, FGLMOKPIEGA: true);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIUniteGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGameCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	public DKNCFCHACPG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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
		Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG((int error) =>
		{
			if (Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN != null)
			{
				foreach (KeyValuePair<uint, JDENBPILABA> item in Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN)
				{
					if (item.Value.BFNMHCFDELN == AEJILDMIJJK.FinishOne)
					{
						Singleton<KILGDGPEMBF>.Instance.PEBEHADOMOH(item.Key);
					}
				}
			}
		});
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(OEOODLHGMJK).onClick = AKLMJGJJLOL;
		MHCKECCEIAH.DCCGIKDBLPO(BDMFODGLDIC).onClick = MDGDIOIIJIB;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL(2f);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIUniteGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		OEOODLHGMJK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AddBuff");
		BDMFODGLDIC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Fight");
	}

	public static string OKNHPBLDMFL(uint EMOAEIIAJCD, uint PAPNJOHELJJ)
	{
		return $"{GKMMLFMNOBG}_{EMOAEIIAJCD}_{PAPNJOHELJJ}";
	}

	private void AKLMJGJJLOL(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL(2f);
			if (JDEJBDBHDCH != 0)
			{
				uint jDEJBDBHDCH = JDEJBDBHDCH;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteGMChooseBuffDialog, new JADJMDBHNKC.EBMKGOMPJNG
				{
					PHFCPKNENHD = jDEJBDBHDCH,
					FANNMHCFGOP = JKJOEGDCBJG,
					GICFPAGICGE = IBEIABDLJKO
				}, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
			}
		}
	}
}
