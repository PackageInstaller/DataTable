using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using UnityEngine;

public class EEEDIEHKNPC
{
	[Serializable]
	public class BuffDetailInfo
	{
		public class AGLEMGDJHPF
		{
			public readonly Dictionary<uint, BuffDetailInfo> APCOECHGBLA = new Dictionary<uint, BuffDetailInfo>();

			public readonly Dictionary<uint, BuffDetailInfo> JMOCPDKFKDN = new Dictionary<uint, BuffDetailInfo>();
		}

		[CompilerGenerated]
		private sealed class EDFABHFMLDH
		{
			public long battleUnitId;

			public uint buffId;

			public EDFABHFMLDH()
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

			internal string POPCMIHIIGL(Match match)
			{
				string text = "0";
				if (battleUnitId == 0L)
				{
					return text ?? "";
				}
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.FCEHIPINJJN(battleUnitId);
				if (gEDOJPFMCMG != null)
				{
					string value = match.Groups.get_Item(1).Value;
					string value2 = match.Groups.get_Item(3).Value;
					string value3 = match.Groups.get_Item(4).Value;
					int aBIKPGCLHEO = 0;
					FPJOLKOMCBK fPJOLKOMCBK = gEDOJPFMCMG.JLDFADONOKJ((int)buffId);
					PJLEIDKGLKF fFHHEDHHANC = new PJLEIDKGLKF
					{
						FPGKENIBIPO = int.Parse(value),
						OJKBFIEBHEG = (fPJOLKOMCBK?.OLGAMPAGFCE ?? gEDOJPFMCMG.GPNEDNDNELJ),
						JFBBMOEJDOK = gEDOJPFMCMG.GPNEDNDNELJ,
						OIDKCGKEADL = gEDOJPFMCMG.GPNEDNDNELJ
					};
					if (Singleton<OGNDAJIEOHA>.Instance.BOEAEJOGBBO is PGOGDHDBMMD pGOGDHDBMMD)
					{
						aBIKPGCLHEO = pGOGDHDBMMD.CBHKLEJGNCA(fFHHEDHHANC);
					}
					text = ((long)DEDPKNFAKFP(aBIKPGCLHEO, value2, float.Parse(value3))).ToString();
				}
				return text ?? "";
			}
		}

		[CompilerGenerated]
		private sealed class DNOIKFMFBED
		{
			public FEAOJHGABFL unit;

			public DNOIKFMFBED()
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

			internal string GGMKHPHLEOK(Match match)
			{
				string text = "0";
				if (unit == null)
				{
					return text ?? "";
				}
				if (int.Parse(match.Groups.get_Item(1).Value) != unit.MCGAGLHLLPG)
				{
					return text ?? "";
				}
				return $"{unit.GCLIKLFGELO}";
			}
		}

		private uint BuffId;

		private int BuffLayer;

		private List<uint> FromBuffIds;

		public string Name;

		public string BuffDetailDes;

		public string BuffSimpleDetailDes;

		private uint GunGrade;

		private List<uint> TanlentSkillList;

		private StageSide StageSide;

		private List<BuffDetailInfo> m_ExBuffInfos;

		public bool IsDuplicate;

		private static readonly string ExpressionPattern = "\\{%([-]?\\d+(\\.\\d+)?)([\\+\\-\\*/])([-]?\\d+(\\.\\d+)?)\\}";

		private static readonly string AccDmgPattern = "\\{\\&(\\d+)\\}";

		public List<BuffDetailInfo> ExBuffInfos => m_ExBuffInfos;

		private string JHKJJGPHMJG(uint JDIOPLGDMBD, long ALPLFNJDEKA, string FKHAGALLAID)
		{
			EDFABHFMLDH CS_0024_003C_003E8__locals5 = new EDFABHFMLDH();
			CS_0024_003C_003E8__locals5.battleUnitId = ALPLFNJDEKA;
			CS_0024_003C_003E8__locals5.buffId = JDIOPLGDMBD;
			return Regex.Replace(FKHAGALLAID, ExpressionPattern, (Match match) =>
			{
				string text = "0";
				if (CS_0024_003C_003E8__locals5.battleUnitId == 0L)
				{
					return text ?? "";
				}
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.FCEHIPINJJN(CS_0024_003C_003E8__locals5.battleUnitId);
				if (gEDOJPFMCMG != null)
				{
					string value = match.Groups.get_Item(1).Value;
					string value2 = match.Groups.get_Item(3).Value;
					string value3 = match.Groups.get_Item(4).Value;
					int aBIKPGCLHEO = 0;
					FPJOLKOMCBK fPJOLKOMCBK = gEDOJPFMCMG.JLDFADONOKJ((int)CS_0024_003C_003E8__locals5.buffId);
					PJLEIDKGLKF fFHHEDHHANC = new PJLEIDKGLKF
					{
						FPGKENIBIPO = int.Parse(value),
						OJKBFIEBHEG = (fPJOLKOMCBK?.OLGAMPAGFCE ?? gEDOJPFMCMG.GPNEDNDNELJ),
						JFBBMOEJDOK = gEDOJPFMCMG.GPNEDNDNELJ,
						OIDKCGKEADL = gEDOJPFMCMG.GPNEDNDNELJ
					};
					if (Singleton<OGNDAJIEOHA>.Instance.BOEAEJOGBBO is PGOGDHDBMMD pGOGDHDBMMD)
					{
						aBIKPGCLHEO = pGOGDHDBMMD.CBHKLEJGNCA(fFHHEDHHANC);
					}
					text = ((long)DEDPKNFAKFP(aBIKPGCLHEO, value2, float.Parse(value3))).ToString();
				}
				return text ?? "";
			});
		}

		public BuffDetailInfo(uint JDIOPLGDMBD, string LOFOELMBDBM, string PMFCCJJFPCF, List<uint> PNHDIFPAHHL, bool GKHIJJPDAGD, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, uint LCPCHEOGNBE = 0u, long EABNGBIIPKG = 0L, int NGBOGOGCBDD = 0, AGLEMGDJHPF HINCFBMEOPK = null)
		{
			HINCFBMEOPK = HINCFBMEOPK ?? new AGLEMGDJHPF();
			BuffId = JDIOPLGDMBD;
			BuffLayer = NGBOGOGCBDD;
			Name = LOFOELMBDBM;
			if (PNHDIFPAHHL != null)
			{
				FromBuffIds = new List<uint>(PNHDIFPAHHL.Count);
				FromBuffIds.AddRange(PNHDIFPAHHL);
			}
			m_ExBuffInfos = new List<BuffDetailInfo>();
			GunGrade = LNEABCGEHLO;
			if (DNBGBAGEJLG != null)
			{
				TanlentSkillList = new List<uint>();
				foreach (uint item in DNBGBAGEJLG)
				{
					TanlentSkillList.Add(item);
				}
			}
			else
			{
				TanlentSkillList = null;
			}
			StageSide = ECPLMNIMDGH;
			PMFCCJJFPCF = JHKJJGPHMJG(JDIOPLGDMBD, EABNGBIIPKG, PMFCCJJFPCF);
			PMFCCJJFPCF = LNMBNMFHKFH(PMFCCJJFPCF, EABNGBIIPKG);
			BuffDetailInfo value2;
			if (GKHIJJPDAGD)
			{
				BuffDetailDes = PMFCCJJFPCF;
				BuffSimpleDetailDes = PMFCCJJFPCF;
				if (LCPCHEOGNBE != 0 && HINCFBMEOPK.JMOCPDKFKDN.TryGetValue(LCPCHEOGNBE, out var value))
				{
					IsDuplicate = true;
					BuffDetailDes = value.BuffDetailDes;
					BuffSimpleDetailDes = value.BuffSimpleDetailDes;
					return;
				}
				if (LCPCHEOGNBE != 0)
				{
					HINCFBMEOPK.JMOCPDKFKDN.Add(LCPCHEOGNBE, this);
				}
				BLBKEAPKLDN(LCPCHEOGNBE, GunGrade, TanlentSkillList, StageSide, EABNGBIIPKG, HINCFBMEOPK);
				BuffDetailDes = IJCNMMPMJHA(LCPCHEOGNBE, PMFCCJJFPCF, m_ExBuffInfos);
				BuffSimpleDetailDes = OFFGEKDGLFP(LCPCHEOGNBE, PMFCCJJFPCF, m_ExBuffInfos);
			}
			else if (JDIOPLGDMBD != 0 && HINCFBMEOPK.APCOECHGBLA.TryGetValue(JDIOPLGDMBD, out value2))
			{
				IsDuplicate = true;
				BuffDetailDes = value2.BuffDetailDes;
				BuffSimpleDetailDes = value2.BuffSimpleDetailDes;
			}
			else
			{
				if (JDIOPLGDMBD != 0)
				{
					HINCFBMEOPK.APCOECHGBLA.Add(JDIOPLGDMBD, this);
				}
				if (FromBuffIds == null || !FromBuffIds.Contains(JDIOPLGDMBD))
				{
					ACDFJLLFICH(JDIOPLGDMBD, GunGrade, TanlentSkillList, StageSide, EABNGBIIPKG, HINCFBMEOPK);
				}
				BuffDetailDes = IGANPNONCIM(JDIOPLGDMBD, PMFCCJJFPCF, m_ExBuffInfos, FromBuffIds, BuffLayer);
				BuffSimpleDetailDes = JDCFDEGHAOK(JDIOPLGDMBD, PMFCCJJFPCF, m_ExBuffInfos, FromBuffIds, BuffLayer);
			}
		}

		public static string JDCFDEGHAOK(uint CMIJCFHPPEM, string AHNGDJFGGCL, List<BuffDetailInfo> HEPFGNFKAMD, List<uint> PNHDIFPAHHL, int NGBOGOGCBDD = 0)
		{
			int fHHHHHIMABG = ((Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null) ? Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH : 0);
			HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0);
			AMOLJFDNBBA aMOLJFDNBBA = EAEGOBPPEJE.BJEJEBJDPHP(CMIJCFHPPEM, jJHIEGJDPCP);
			if (aMOLJFDNBBA == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			foreach (BuffDetailInfo item in HEPFGNFKAMD)
			{
				list.Add(item.Name);
			}
			if (AHNGDJFGGCL == null)
			{
				AHNGDJFGGCL = aMOLJFDNBBA.JNKJGPLPKNN.EFBNCCHMFCE;
			}
			string text = "";
			try
			{
				string format = AHNGDJFGGCL;
				object[] args = list.ToArray();
				return string.Format(format, args);
			}
			catch (Exception value)
			{
				if (PNHDIFPAHHL == null || !PNHDIFPAHHL.Contains(CMIJCFHPPEM))
				{
					Debug.LogError($"策划测试用:出错Buffid: {CMIJCFHPPEM} descStr {AHNGDJFGGCL} result长度 {list.Count}");
					Console.WriteLine(value);
				}
				return "";
			}
		}

		public static string IJCNMMPMJHA(uint LCPCHEOGNBE, string AHNGDJFGGCL, List<BuffDetailInfo> HEPFGNFKAMD)
		{
			string format = "<keyword={1}>{0}</keyword>";
			List<string> list = new List<string>();
			foreach (BuffDetailInfo item in HEPFGNFKAMD)
			{
				string arg = Convert.ToBase64String(CIGNDCKJLMF.NDOOMPLEEBK(item));
				list.Add(string.Format(format, item.Name, arg));
			}
			string text = "";
			try
			{
				object[] args = list.ToArray();
				return string.Format(AHNGDJFGGCL, args);
			}
			catch (Exception value)
			{
				Debug.LogError($"策划测试用:出错BattleDictionary id: {LCPCHEOGNBE} descStr {AHNGDJFGGCL} result长度 {list.Count}");
				Console.WriteLine(value);
				return "";
			}
		}

		private static float DEDPKNFAKFP(int ABIKPGCLHEO, string JKFKNACPHGC, float HHJOHDHGIAB)
		{
			switch (JKFKNACPHGC)
			{
			case "+":
				return (float)ABIKPGCLHEO + HHJOHDHGIAB;
			case "-":
				return (float)ABIKPGCLHEO - HHJOHDHGIAB;
			case "*":
				return (float)ABIKPGCLHEO * HHJOHDHGIAB;
			case "/":
				if (HHJOHDHGIAB == 0f)
				{
					return 0f;
				}
				return (float)ABIKPGCLHEO / HHJOHDHGIAB;
			default:
				return ABIKPGCLHEO;
			}
		}

		private string ACDFJLLFICH(uint LIAFPOGJFCL, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, long ALPLFNJDEKA = 0L, AGLEMGDJHPF HINCFBMEOPK = null)
		{
			string result = "";
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(LIAFPOGJFCL);
			if (dataById == null)
			{
				return result;
			}
			if (dataById.EKLCJLPPFLD == string.Empty)
			{
				return result;
			}
			if (m_ExBuffInfos == null)
			{
				m_ExBuffInfos = new List<BuffDetailInfo>();
			}
			List<BuffDetailInfo> exBuffInfos = m_ExBuffInfos;
			string[] array = dataById.EKLCJLPPFLD.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				uint EDMPIAMDMIG = 0u;
				string LOFOELMBDBM = "";
				string BFMLOLHOLPC = "";
				bool gKHIJJPDAGD = false;
				uint lCPCHEOGNBE = 0u;
				string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array2.Length >= 2)
				{
					string s = array2[0];
					string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
					if (int.TryParse(s, out var result2))
					{
						int num = int.Parse(array3[0]);
						switch (result2)
						{
						case 0:
						{
							if (num == -1)
							{
								if (array3.Length >= 3)
								{
									uint aBNGDBLPMBD = uint.Parse(array3[1]);
									int jANHBPLIPCA = int.Parse(array3[2]);
									HJLEOPHFMJJ(ref EDMPIAMDMIG, ref LOFOELMBDBM, ref BFMLOLHOLPC, LIAFPOGJFCL, aBNGDBLPMBD, jANHBPLIPCA, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, ALPLFNJDEKA);
								}
								break;
							}
							int fHHHHHIMABG = ((Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null) ? Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH : 0);
							CLKDCLJABPD(ALPLFNJDEKA, out var EJPEBFLLLEB);
							HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(LNEABCGEHLO), EJPEBFLLLEB);
							AMOLJFDNBBA aMOLJFDNBBA = EAEGOBPPEJE.BJEJEBJDPHP((uint)num, jJHIEGJDPCP);
							if (aMOLJFDNBBA != null)
							{
								EDMPIAMDMIG = (uint)num;
								LOFOELMBDBM = aMOLJFDNBBA.MOLMKCBPIAH.EFBNCCHMFCE;
								BFMLOLHOLPC = aMOLJFDNBBA.CBKAMNBKFLA.EFBNCCHMFCE;
							}
							break;
						}
						case 1:
						{
							EDMPIAMDMIG = 0u;
							AHJIMGAIABH dataById2 = LKPKEOCIFAI.BJBDPEHLHCN.GetDataById(num);
							if (dataById2 != null)
							{
								LOFOELMBDBM = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
								BFMLOLHOLPC = dataById2.CBKAMNBKFLA.EFBNCCHMFCE;
								lCPCHEOGNBE = (uint)num;
							}
							else
							{
								BFMLOLHOLPC = HOMJKCMHFCE.OEFJKLGKDEC(num);
							}
							gKHIJJPDAGD = true;
							break;
						}
						}
					}
				}
				if (EDMPIAMDMIG != LIAFPOGJFCL)
				{
					List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
					if (FromBuffIds != null)
					{
						list.AddRange(FromBuffIds);
					}
					list.Add(LIAFPOGJFCL);
					BuffDetailInfo item = new BuffDetailInfo(EDMPIAMDMIG, LOFOELMBDBM, BFMLOLHOLPC, list, gKHIJJPDAGD, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, lCPCHEOGNBE, ALPLFNJDEKA, 0, HINCFBMEOPK);
					exBuffInfos.Add(item);
					global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
				}
			}
			return result;
		}

		private string BLBKEAPKLDN(uint HCIMFNDHGDH, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, long ALPLFNJDEKA = 0L, AGLEMGDJHPF HINCFBMEOPK = null)
		{
			string result = "";
			AHJIMGAIABH dataById = LKPKEOCIFAI.BJBDPEHLHCN.GetDataById(HCIMFNDHGDH);
			if (dataById == null)
			{
				return result;
			}
			if (dataById.EKLCJLPPFLD == string.Empty)
			{
				return result;
			}
			if (m_ExBuffInfos == null)
			{
				m_ExBuffInfos = new List<BuffDetailInfo>();
			}
			List<BuffDetailInfo> exBuffInfos = m_ExBuffInfos;
			string[] array = dataById.EKLCJLPPFLD.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			for (int i = 0; i < array.Length; i++)
			{
				uint jDIOPLGDMBD = 0u;
				string lOFOELMBDBM = "";
				string pMFCCJJFPCF = "";
				bool gKHIJJPDAGD = false;
				uint lCPCHEOGNBE = 0u;
				string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array2.Length >= 2)
				{
					string s = array2[0];
					string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
					if (int.TryParse(s, out var result2))
					{
						int num = int.Parse(array3[0]);
						switch (result2)
						{
						case 0:
						{
							if (num == -1)
							{
								Debug.LogError("BattleDictionary ： 策划乱配 不允许的模式");
								break;
							}
							int fHHHHHIMABG = ((Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null) ? Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH : 0);
							CLKDCLJABPD(ALPLFNJDEKA, out var EJPEBFLLLEB);
							HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(LNEABCGEHLO), EJPEBFLLLEB);
							AMOLJFDNBBA aMOLJFDNBBA = EAEGOBPPEJE.BJEJEBJDPHP((uint)num, jJHIEGJDPCP);
							if (aMOLJFDNBBA != null)
							{
								jDIOPLGDMBD = (uint)num;
								lOFOELMBDBM = aMOLJFDNBBA.MOLMKCBPIAH.EFBNCCHMFCE;
								pMFCCJJFPCF = aMOLJFDNBBA.CBKAMNBKFLA.EFBNCCHMFCE;
							}
							break;
						}
						case 1:
						{
							jDIOPLGDMBD = 0u;
							AHJIMGAIABH dataById2 = LKPKEOCIFAI.BJBDPEHLHCN.GetDataById(num);
							if (dataById2 != null)
							{
								lOFOELMBDBM = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
								pMFCCJJFPCF = dataById2.CBKAMNBKFLA.EFBNCCHMFCE;
								lCPCHEOGNBE = (uint)num;
							}
							else
							{
								pMFCCJJFPCF = HOMJKCMHFCE.OEFJKLGKDEC(num);
							}
							gKHIJJPDAGD = true;
							break;
						}
						}
					}
				}
				BuffDetailInfo item = new BuffDetailInfo(jDIOPLGDMBD, lOFOELMBDBM, pMFCCJJFPCF, FromBuffIds, gKHIJJPDAGD, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, lCPCHEOGNBE, ALPLFNJDEKA, 0, HINCFBMEOPK);
				exBuffInfos.Add(item);
			}
			return result;
		}

		private string LNMBNMFHKFH(string FKHAGALLAID, long ALPLFNJDEKA)
		{
			DNOIKFMFBED CS_0024_003C_003E8__locals5 = new DNOIKFMFBED();
			CS_0024_003C_003E8__locals5.unit = null;
			if (ALPLFNJDEKA != 0L)
			{
				CS_0024_003C_003E8__locals5.unit = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.FCEHIPINJJN(ALPLFNJDEKA) as FEAOJHGABFL;
			}
			return Regex.Replace(FKHAGALLAID, AccDmgPattern, (Match match) =>
			{
				string text = "0";
				if (CS_0024_003C_003E8__locals5.unit == null)
				{
					return text ?? "";
				}
				return (int.Parse(match.Groups.get_Item(1).Value) != CS_0024_003C_003E8__locals5.unit.MCGAGLHLLPG) ? (text ?? "") : $"{CS_0024_003C_003E8__locals5.unit.GCLIKLFGELO}";
			});
		}

		private void HJLEOPHFMJJ(ref uint EDMPIAMDMIG, ref string LOFOELMBDBM, ref string BFMLOLHOLPC, uint CMIJCFHPPEM, uint ABNGDBLPMBD, int JANHBPLIPCA, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, long EABNGBIIPKG = 0L)
		{
			//IL_000b: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_000d: Stack underflow*/ < ((long[])3611953989282512703L)[4])
			{
				/*Error near IL_000d: Invalid branch target*/;
			}
			if (0 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = -1.0917083E-26f;
		}

		public static string IGANPNONCIM(uint CMIJCFHPPEM, string AHNGDJFGGCL, List<BuffDetailInfo> HEPFGNFKAMD, List<uint> PNHDIFPAHHL, int NGBOGOGCBDD = 0)
		{
			int fHHHHHIMABG = ((Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null) ? Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH : 0);
			HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0);
			AMOLJFDNBBA aMOLJFDNBBA = EAEGOBPPEJE.BJEJEBJDPHP(CMIJCFHPPEM, jJHIEGJDPCP);
			if (aMOLJFDNBBA == null)
			{
				return null;
			}
			string format = "<keyword={1}>{0}</keyword>";
			List<string> list = new List<string>();
			foreach (BuffDetailInfo item in HEPFGNFKAMD)
			{
				string arg = Convert.ToBase64String(CIGNDCKJLMF.NDOOMPLEEBK(item));
				list.Add(string.Format(format, item.Name, arg));
			}
			if (AHNGDJFGGCL == null)
			{
				AHNGDJFGGCL = aMOLJFDNBBA.JNKJGPLPKNN.EFBNCCHMFCE;
			}
			string text = "";
			try
			{
				string format2 = AHNGDJFGGCL;
				object[] args = list.ToArray();
				return string.Format(format2, args);
			}
			catch (Exception value)
			{
				if (PNHDIFPAHHL == null || !PNHDIFPAHHL.Contains(CMIJCFHPPEM))
				{
					Debug.LogError($"策划测试用:出错Buffid: {CMIJCFHPPEM} descStr {AHNGDJFGGCL} result长度 {list.Count}");
					Console.WriteLine(value);
				}
				return "";
			}
		}

		public static string OFFGEKDGLFP(uint LCPCHEOGNBE, string AHNGDJFGGCL, List<BuffDetailInfo> HEPFGNFKAMD)
		{
			List<string> list = new List<string>();
			foreach (BuffDetailInfo item in HEPFGNFKAMD)
			{
				list.Add(item.Name);
			}
			string text = "";
			try
			{
				object[] args = list.ToArray();
				return string.Format(AHNGDJFGGCL, args);
			}
			catch (Exception value)
			{
				Debug.LogError($"策划测试用:出错BattleDictionary id: {LCPCHEOGNBE} descStr {AHNGDJFGGCL} result长度 {list.Count}");
				Console.WriteLine(value);
				return "";
			}
		}
	}

	private uint EEFPHMEGNJB;

	private int JOFKANPGNHN;

	private List<uint> PCBNKNMDPFI;

	private StageSide HPMLIOLJFFH;

	private Dictionary<uint, List<BuffDetailInfo>> CPANBKGBCHA = new Dictionary<uint, List<BuffDetailInfo>>();

	private long DOMKCPKOOAG;

	public void HFJKIOJDCEP(uint CMIJCFHPPEM)
	{
		OGEJGNJBJII(CMIJCFHPPEM, EEFPHMEGNJB, PCBNKNMDPFI, HPMLIOLJFFH, DOMKCPKOOAG, JOFKANPGNHN);
	}

	private string OGEJGNJBJII(uint CMIJCFHPPEM, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, long FNMCIJPMCMN = 0L, int DHJIOFCGOEL = 0)
	{
		string result = "";
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		int fHHHHHIMABG = ((Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null) ? Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH : DHJIOFCGOEL);
		if (dataById == null)
		{
			return result;
		}
		List<BuffDetailInfo> list;
		if (!CPANBKGBCHA.ContainsKey(CMIJCFHPPEM))
		{
			list = new List<BuffDetailInfo>();
			CPANBKGBCHA.Add(CMIJCFHPPEM, list);
		}
		else
		{
			list = CPANBKGBCHA.get_Item(CMIJCFHPPEM);
		}
		CLKDCLJABPD(FNMCIJPMCMN, out var EJPEBFLLLEB);
		string[] array = dataById.BLIKAPHDBMJ(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(LNEABCGEHLO), EJPEBFLLLEB)).Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (array.Length == 1 && string.IsNullOrEmpty(array[0]))
		{
			return result;
		}
		for (int i = 0; i < array.Length; i++)
		{
			uint EDMPIAMDMIG = 0u;
			string LOFOELMBDBM = "";
			string BFMLOLHOLPC = "";
			bool gKHIJJPDAGD = false;
			uint lCPCHEOGNBE = 0u;
			string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array2.Length >= 2)
			{
				string s = array2[0];
				string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (int.TryParse(s, out var result2))
				{
					int num = int.Parse(array3[0]);
					switch (result2)
					{
					case 0:
					{
						if (num == -1)
						{
							if (array3.Length >= 3)
							{
								uint aBNGDBLPMBD = uint.Parse(array3[1]);
								int jANHBPLIPCA = int.Parse(array3[2]);
								DAKGHNIBIOL(ref EDMPIAMDMIG, ref LOFOELMBDBM, ref BFMLOLHOLPC, CMIJCFHPPEM, aBNGDBLPMBD, jANHBPLIPCA, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, FNMCIJPMCMN);
							}
							break;
						}
						CLKDCLJABPD(FNMCIJPMCMN, out var EJPEBFLLLEB2);
						HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(LNEABCGEHLO), EJPEBFLLLEB2);
						AMOLJFDNBBA aMOLJFDNBBA = EAEGOBPPEJE.BJEJEBJDPHP((uint)num, jJHIEGJDPCP);
						if (aMOLJFDNBBA != null)
						{
							EDMPIAMDMIG = (uint)num;
							LOFOELMBDBM = aMOLJFDNBBA.MOLMKCBPIAH.EFBNCCHMFCE;
							BFMLOLHOLPC = aMOLJFDNBBA.CBKAMNBKFLA.EFBNCCHMFCE;
						}
						break;
					}
					case 1:
					{
						EDMPIAMDMIG = 0u;
						AHJIMGAIABH dataById2 = LKPKEOCIFAI.BJBDPEHLHCN.GetDataById(num);
						if (dataById2 != null)
						{
							LOFOELMBDBM = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
							BFMLOLHOLPC = dataById2.CBKAMNBKFLA.EFBNCCHMFCE;
							lCPCHEOGNBE = (uint)num;
						}
						else
						{
							BFMLOLHOLPC = HOMJKCMHFCE.OEFJKLGKDEC(num);
						}
						gKHIJJPDAGD = true;
						break;
					}
					}
				}
			}
			BuffDetailInfo.AGLEMGDJHPF hINCFBMEOPK = new BuffDetailInfo.AGLEMGDJHPF();
			BuffDetailInfo item = new BuffDetailInfo(EDMPIAMDMIG, LOFOELMBDBM, BFMLOLHOLPC, null, gKHIJJPDAGD, LNEABCGEHLO, DNBGBAGEJLG, ECPLMNIMDGH, lCPCHEOGNBE, FNMCIJPMCMN, 0, hINCFBMEOPK);
			list.Add(item);
		}
		return result;
	}

	public List<BuffDetailInfo> DAGLMGBFNMC(uint CMIJCFHPPEM)
	{
		if (CPANBKGBCHA.ContainsKey(CMIJCFHPPEM))
		{
			return CPANBKGBCHA.get_Item(CMIJCFHPPEM);
		}
		return null;
	}

	private static void CLKDCLJABPD(long EABNGBIIPKG, out (int, int)[] EJPEBFLLLEB)
	{
		EJPEBFLLLEB = null;
		if (EABNGBIIPKG <= 0)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.FCEHIPINJJN(EABNGBIIPKG);
		if (gEDOJPFMCMG == null || !(gEDOJPFMCMG is FEAOJHGABFL { DIKIAIPKKEG: { Count: not 0 } readOnlyList }))
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>(readOnlyList.Count);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = readOnlyList.get_Item(i);
			if (fPJOLKOMCBK != null && !fPJOLKOMCBK.LADOMFNPHAO)
			{
				list.Add((fPJOLKOMCBK.MCECGOJNAPA, fPJOLKOMCBK.NGPABPFGPOL));
			}
		}
		if (list.Count > 0)
		{
			EJPEBFLLLEB = list.ToArray();
		}
	}

	public EEEDIEHKNPC(uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, long EABNGBIIPKG = 0L, int FHHHHHIMABG = 0)
	{
		EEFPHMEGNJB = LNEABCGEHLO;
		JOFKANPGNHN = FHHHHHIMABG;
		if (DNBGBAGEJLG != null)
		{
			PCBNKNMDPFI = new List<uint>();
			foreach (uint item in DNBGBAGEJLG)
			{
				PCBNKNMDPFI.Add(item);
			}
		}
		HPMLIOLJFFH = ECPLMNIMDGH;
		DOMKCPKOOAG = EABNGBIIPKG;
	}

	private void DAKGHNIBIOL(ref uint EDMPIAMDMIG, ref string LOFOELMBDBM, ref string BFMLOLHOLPC, uint CMIJCFHPPEM, uint ABNGDBLPMBD, int JANHBPLIPCA, uint LNEABCGEHLO = 0u, List<uint> DNBGBAGEJLG = null, StageSide ECPLMNIMDGH = StageSide.Player1, long EABNGBIIPKG = 0L)
	{
		//IL_000b: Invalid comparison between Unknown and I8
		if ((long)/*Error near IL_000d: Stack underflow*/ < ((long[])3611953989282512703L)[4])
		{
			/*Error near IL_000d: Invalid branch target*/;
		}
		if (0 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -1.0917083E-26f;
	}
}
