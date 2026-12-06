using System;
using System.Collections.Generic;

public static class KJFMEJDLHDM
{
	public enum EFCCGNFNEBK
	{
		QuestStatus = 12,
		TargetStatus
	}

	public sealed class MIHJFIFKHNI
	{
		public bool FMHHEHFIOLK;

		public readonly List<HIAMLFIEGDM> JBPDIDKHCFN = new List<HIAMLFIEGDM>();
	}

	public sealed class HIAMLFIEGDM
	{
		public bool FMHHEHFIOLK;

		public readonly List<GJDHMOHBOCG> BCFFJAPFJGK = new List<GJDHMOHBOCG>();
	}

	public sealed class GJDHMOHBOCG
	{
		public string CPDICJMKIHI;

		public bool FMHHEHFIOLK;

		public string LMKCPOKACKF;

		public string DDJNMIDFOMD;

		public GJDHMOHBOCG()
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

	private enum ACMDNDBGBHI
	{
		None,
		NoValidCondition,
		EmptyConditionGroup,
		MalformedCondition,
		ParseFailed,
		UnknownConditionType,
		QuestProxyMissing,
		QuestGroupMissing,
		QuestStatusMismatch,
		TargetRepositoryMissing,
		TargetMissing,
		TargetStatusMismatch
	}

	private struct LMEHMODBGHN
	{
		public ACMDNDBGBHI NLCEOGLCJCH;

		public string CPDICJMKIHI;

		public uint BJHIGAPDGBP;

		public int AGPDMNHDGLP;

		public int JKAKINLNNDF;

		public PABGMDOBDPM PNJFNFMIEAA;

		public bool CHBHOPHEGHL;

		public EFCCGNFNEBK EDMLKLAIHBN;
	}

	private static readonly char[] GABGADNOJLN = new char[1] { '|' };

	private static readonly char[] FIGBAFMHMDH = new char[1] { '&' };

	private static readonly char[] PBINIDKFDOC = new char[4] { '-', ':', ',', ' ' };

	private static int BIFGFEMKIMM(PABGMDOBDPM DCNCKLOKFJM)
	{
		return DCNCKLOKFJM switch
		{
			PABGMDOBDPM.CanAccept => 0, 
			PABGMDOBDPM.Doing => 1, 
			PABGMDOBDPM.CanFinish => 1, 
			PABGMDOBDPM.Finished => 2, 
			_ => 0, 
		};
	}

	public static bool AGBJJACKJAO(string PFOFCACPCLG)
	{
		LMEHMODBGHN AJLHBJPOONA;
		return AGBJJACKJAO(PFOFCACPCLG, out AJLHBJPOONA);
	}

	private static bool ALLBNBMMEHA(uint MBEJEOAELJK, int IDEJNDKLOOG, out LMEHMODBGHN AJLHBJPOONA)
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null)
		{
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.QuestProxyMissing
			};
			return false;
		}
		if (!lKPOBDHKNKA.KMPCABJPFMF(MBEJEOAELJK, out var NLNIODAMACF) || NLNIODAMACF == null)
		{
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.QuestGroupMissing,
				BJHIGAPDGBP = MBEJEOAELJK,
				AGPDMNHDGLP = IDEJNDKLOOG
			};
			return false;
		}
		int num = BIFGFEMKIMM(NLNIODAMACF.BFNMHCFDELN);
		if (num != IDEJNDKLOOG)
		{
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.QuestStatusMismatch,
				BJHIGAPDGBP = MBEJEOAELJK,
				AGPDMNHDGLP = IDEJNDKLOOG,
				JKAKINLNNDF = num,
				PNJFNFMIEAA = NLNIODAMACF.BFNMHCFDELN
			};
			return false;
		}
		AJLHBJPOONA = new LMEHMODBGHN
		{
			JKAKINLNNDF = num,
			PNJFNFMIEAA = NLNIODAMACF.BFNMHCFDELN
		};
		return true;
	}

	private static bool OHOMLMLBEGN(string FJPEDDJOIPP, out LMEHMODBGHN OBDDFJPIFFI, List<HIAMLFIEGDM> FDHAKJMAHMA = null)
	{
		OBDDFJPIFFI = new LMEHMODBGHN
		{
			NLCEOGLCJCH = ACMDNDBGBHI.NoValidCondition
		};
		if (string.IsNullOrWhiteSpace(FJPEDDJOIPP))
		{
			return true;
		}
		string[] array = FJPEDDJOIPP.Split(GABGADNOJLN, StringSplitOptions.RemoveEmptyEntries);
		bool flag = false;
		bool result = false;
		for (int i = 0; i < array.Length; i++)
		{
			HIAMLFIEGDM hIAMLFIEGDM = ((FDHAKJMAHMA == null) ? null : new HIAMLFIEGDM());
			bool flag2 = GEFCMDIFMIC(array[i], out var AJLHBJPOONA, hIAMLFIEGDM?.BCFFJAPFJGK);
			if (hIAMLFIEGDM != null)
			{
				hIAMLFIEGDM.FMHHEHFIOLK = flag2;
				FDHAKJMAHMA.Add(hIAMLFIEGDM);
			}
			if (flag2)
			{
				if (FDHAKJMAHMA == null)
				{
					return true;
				}
				result = true;
			}
			else if (!flag)
			{
				OBDDFJPIFFI = AJLHBJPOONA;
				flag = true;
			}
		}
		return result;
	}

	public static MIHJFIFKHNI MLHKAJMOIDA(string FJPEDDJOIPP)
	{
		MIHJFIFKHNI mIHJFIFKHNI = new MIHJFIFKHNI();
		mIHJFIFKHNI.FMHHEHFIOLK = OHOMLMLBEGN(FJPEDDJOIPP, out var _, mIHJFIFKHNI.JBPDIDKHCFN);
		return mIHJFIFKHNI;
	}

	private static string BIOCGDIFALF(LMEHMODBGHN CBJNHMPKKCN)
	{
		return CBJNHMPKKCN.EDMLKLAIHBN switch
		{
			EFCCGNFNEBK.QuestStatus => $"QuestGroup {CBJNHMPKKCN.BJHIGAPDGBP} 状态 = {CBJNHMPKKCN.AGPDMNHDGLP}", 
			EFCCGNFNEBK.TargetStatus => $"Target {CBJNHMPKKCN.BJHIGAPDGBP} 状态 = {CBJNHMPKKCN.AGPDMNHDGLP}", 
			_ => "type-id-status（type 支持 12 / 13）", 
		};
	}

	private static bool AGBJJACKJAO(string PFOFCACPCLG, out LMEHMODBGHN AJLHBJPOONA)
	{
		string[] array = PFOFCACPCLG.Split(PBINIDKFDOC, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 3)
		{
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.MalformedCondition,
				CPDICJMKIHI = PFOFCACPCLG
			};
			return false;
		}
		if (!int.TryParse(array[0].Trim(), out var result) || !uint.TryParse(array[1].Trim(), out var result2) || !int.TryParse(array[2].Trim(), out var result3))
		{
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.ParseFailed,
				CPDICJMKIHI = PFOFCACPCLG
			};
			return false;
		}
		bool result4;
		switch ((EFCCGNFNEBK)result)
		{
		case EFCCGNFNEBK.QuestStatus:
			result4 = ALLBNBMMEHA(result2, result3, out AJLHBJPOONA);
			break;
		case EFCCGNFNEBK.TargetStatus:
			result4 = IAFLOJCKJLE(result2, result3, out AJLHBJPOONA);
			break;
		default:
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.UnknownConditionType,
				CPDICJMKIHI = PFOFCACPCLG,
				JKAKINLNNDF = result
			};
			return false;
		}
		AJLHBJPOONA.EDMLKLAIHBN = (EFCCGNFNEBK)result;
		AJLHBJPOONA.BJHIGAPDGBP = result2;
		AJLHBJPOONA.AGPDMNHDGLP = result3;
		return result4;
	}

	private static int PFCOIBAPMIE(GHCJGELIJML NLNIODAMACF, BAFGDOHJGHK IEELGIJIDAL)
	{
		if (IEELGIJIDAL.CHBHOPHEGHL)
		{
			return 1;
		}
		IReadOnlyList<BAFGDOHJGHK> readOnlyList = NLNIODAMACF.EHOMLJOEPPB();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i)?.AEBGIGLHENM == IEELGIJIDAL.AEBGIGLHENM)
			{
				return 0;
			}
		}
		return 0;
	}

	private static bool GEFCMDIFMIC(string OFOMJENAGCM, out LMEHMODBGHN AJLHBJPOONA, List<GJDHMOHBOCG> LGGHICKHLGC = null)
	{
		string[] array = OFOMJENAGCM.Split(FIGBAFMHMDH, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.EmptyConditionGroup,
				CPDICJMKIHI = OFOMJENAGCM
			};
			return false;
		}
		AJLHBJPOONA = default;
		bool flag = true;
		for (int i = 0; i < array.Length; i++)
		{
			bool flag2 = AGBJJACKJAO(array[i], out var AJLHBJPOONA2);
			LGGHICKHLGC?.Add(new GJDHMOHBOCG
			{
				CPDICJMKIHI = array[i],
				FMHHEHFIOLK = flag2,
				LMKCPOKACKF = BIOCGDIFALF(AJLHBJPOONA2),
				DDJNMIDFOMD = DHGPGANDHHD(AJLHBJPOONA2)
			});
			if (!flag2)
			{
				if (flag)
				{
					AJLHBJPOONA = AJLHBJPOONA2;
				}
				if (LGGHICKHLGC == null)
				{
					return false;
				}
				flag = false;
			}
		}
		return flag;
	}

	private static string DHGPGANDHHD(LMEHMODBGHN CBJNHMPKKCN)
	{
		switch (CBJNHMPKKCN.NLCEOGLCJCH)
		{
		case ACMDNDBGBHI.MalformedCondition:
			return "条件格式错误，字段不足";
		case ACMDNDBGBHI.ParseFailed:
			return "条件参数无法解析为数字";
		case ACMDNDBGBHI.UnknownConditionType:
			return $"未知条件类型 {CBJNHMPKKCN.JKAKINLNNDF}";
		case ACMDNDBGBHI.QuestProxyMissing:
			return "QuestProxy 未初始化";
		case ACMDNDBGBHI.QuestGroupMissing:
			return "QuestGroup 不存在，不按状态 0 处理";
		case ACMDNDBGBHI.TargetRepositoryMissing:
			return "Quest Repository 未初始化";
		case ACMDNDBGBHI.TargetMissing:
			return "Target 不存在，不按状态 0 处理";
		default:
			if (CBJNHMPKKCN.EDMLKLAIHBN != EFCCGNFNEBK.QuestStatus)
			{
				return $"{CBJNHMPKKCN.JKAKINLNNDF}（IsFinished={CBJNHMPKKCN.CHBHOPHEGHL}）";
			}
			return $"{CBJNHMPKKCN.JKAKINLNNDF}（{CBJNHMPKKCN.PNJFNFMIEAA}）";
		}
	}

	private static bool IAFLOJCKJLE(uint MDGKPNMCALN, int IDEJNDKLOOG, out LMEHMODBGHN AJLHBJPOONA)
	{
		List<GHCJGELIJML> list = JCFBEKBMEJI.DALEECININJ?.CPFACOEBHLF?.CELHLAAMEDA();
		if (list == null)
		{
			AJLHBJPOONA = new LMEHMODBGHN
			{
				NLCEOGLCJCH = ACMDNDBGBHI.TargetRepositoryMissing
			};
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			GHCJGELIJML gHCJGELIJML = list.get_Item(i);
			if (gHCJGELIJML != null && gHCJGELIJML.HOAOCHJOAKC(MDGKPNMCALN, out var KLNKAJLCJLM) && KLNKAJLCJLM != null)
			{
				int num = PFCOIBAPMIE(gHCJGELIJML, KLNKAJLCJLM);
				if (num != IDEJNDKLOOG)
				{
					AJLHBJPOONA = new LMEHMODBGHN
					{
						NLCEOGLCJCH = ACMDNDBGBHI.TargetStatusMismatch,
						BJHIGAPDGBP = MDGKPNMCALN,
						AGPDMNHDGLP = IDEJNDKLOOG,
						JKAKINLNNDF = num,
						CHBHOPHEGHL = KLNKAJLCJLM.CHBHOPHEGHL
					};
					return false;
				}
				AJLHBJPOONA = new LMEHMODBGHN
				{
					JKAKINLNNDF = num,
					CHBHOPHEGHL = KLNKAJLCJLM.CHBHOPHEGHL
				};
				return true;
			}
		}
		AJLHBJPOONA = new LMEHMODBGHN
		{
			NLCEOGLCJCH = ACMDNDBGBHI.TargetMissing,
			BJHIGAPDGBP = MDGKPNMCALN,
			AGPDMNHDGLP = IDEJNDKLOOG
		};
		return false;
	}

	public static bool NNANHFAGKBI(string FJPEDDJOIPP, uint CLJKOPMDEHI, uint FOOPLJMAJNO, string LIGGJPMKCOI)
	{
		bool flag = OHOMLMLBEGN(FJPEDDJOIPP, out var OBDDFJPIFFI);
		if (!flag)
		{
			GJMJJGHHOKJ(CLJKOPMDEHI, FOOPLJMAJNO, LIGGJPMKCOI, FJPEDDJOIPP, OBDDFJPIFFI);
		}
		return flag;
	}

	private static void GJMJJGHHOKJ(uint CLJKOPMDEHI, uint FOOPLJMAJNO, string LIGGJPMKCOI, string FJPEDDJOIPP, LMEHMODBGHN FEIMEFLPJGM)
	{
	}
}
