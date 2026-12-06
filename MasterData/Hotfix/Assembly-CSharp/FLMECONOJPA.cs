using System.Collections.Generic;
using UnityEngine;

public class FLMECONOJPA : KIKJAOJAJON
{
	public class CMFCNMLHBJD
	{
		public KPNIDJECOML AEBGIGLHENM;

		public int PPAMLLPCBCM;

		public KPNIDJECOML PDNACHNPHEN;

		public int BJNIOCFBMMI;

		public KPNIDJECOML BAFKBOOAABP;

		public bool LPCOIPPACDF(DMKADGNKAHF DMLAAAJAFLL, int IMBDBDFDNLH)
		{
			if (IMBDBDFDNLH < OLCCKIFEKOG(DMLAAAJAFLL))
			{
				Debug.LogError($"[{(int)AEBGIGLHENM}{AEBGIGLHENM.ToString()}]设置值不合法，请策划检查配置：当前输入值{IMBDBDFDNLH}，设定最小值{OLCCKIFEKOG(DMLAAAJAFLL)}");
				return false;
			}
			if (ECFJNJHLJDG(DMLAAAJAFLL) != 0 && IMBDBDFDNLH > ECFJNJHLJDG(DMLAAAJAFLL))
			{
				Debug.LogError($"[{(int)AEBGIGLHENM}{AEBGIGLHENM.ToString()}]设置值不合法，请策划检查配置：当前输入值{IMBDBDFDNLH}，设定最大值{ECFJNJHLJDG(DMLAAAJAFLL)}");
				return false;
			}
			return true;
		}

		private int ECFJNJHLJDG(DMKADGNKAHF DMLAAAJAFLL)
		{
			if (BAFKBOOAABP == KPNIDJECOML.None)
			{
				if (BJNIOCFBMMI != 0)
				{
					return BJNIOCFBMMI;
				}
				return int.MaxValue;
			}
			return DMLAAAJAFLL.JOKJKBCBJAG((int)BAFKBOOAABP);
		}

		public int OPPPCHIEBML(DMKADGNKAHF DMLAAAJAFLL)
		{
			return ECFJNJHLJDG(DMLAAAJAFLL);
		}

		private int OLCCKIFEKOG(DMKADGNKAHF DMLAAAJAFLL)
		{
			if (PDNACHNPHEN == KPNIDJECOML.None)
			{
				return PPAMLLPCBCM;
			}
			return DMLAAAJAFLL.JOKJKBCBJAG((int)PDNACHNPHEN);
		}

		public CMFCNMLHBJD()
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

		public int DGFCIHCNDKP(DMKADGNKAHF DMLAAAJAFLL, int IMBDBDFDNLH)
		{
			IMBDBDFDNLH = Mathf.Clamp(IMBDBDFDNLH, OLCCKIFEKOG(DMLAAAJAFLL), ECFJNJHLJDG(DMLAAAJAFLL));
			return IMBDBDFDNLH;
		}
	}

	public class DJMAFFFABHA
	{
		public KPNIDJECOML AEBGIGLHENM;

		public KPNIDJECOML GJKNFBHKOMM;

		public int BDCJABPHONE(DMKADGNKAHF DMLAAAJAFLL)
		{
			int num = DMLAAAJAFLL.JOKJKBCBJAG((int)AEBGIGLHENM);
			int num2 = DMLAAAJAFLL.JOKJKBCBJAG((int)GJKNFBHKOMM);
			if (PIMNMKFKLGB(GJKNFBHKOMM))
			{
				long num3 = (long)num * (long)(1000 + num2) / 1000;
				if (num3 > int.MaxValue)
				{
					num = int.MaxValue;
				}
				else
				{
					num = (int)((num3 < int.MinValue) ? int.MinValue : num3);
				}
			}
			return num;
		}

		public DJMAFFFABHA()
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

	public class DEGJHGLDBHC
	{
		public KPNIDJECOML AEBGIGLHENM;

		public KPNIDJECOML IENMHCJKEIK;

		public KPNIDJECOML EDPICPFBJFJ;

		public KPNIDJECOML NBIJOBBLJFB;

		public int KOEBHNEGABE(DMKADGNKAHF DMLAAAJAFLL)
		{
			return NAFCBMKGBAO(DMLAAAJAFLL, EDPICPFBJFJ);
		}

		public DEGJHGLDBHC()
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

		public int NAFCBMKGBAO(DMKADGNKAHF DMLAAAJAFLL, KPNIDJECOML NHFDGLDLIGF)
		{
			if (NHFDGLDLIGF != KPNIDJECOML.None)
			{
				int num = DMLAAAJAFLL.JOKJKBCBJAG((int)NHFDGLDLIGF);
				if (NBIJOBBLJFB != KPNIDJECOML.None)
				{
					num = num * (1000 + DMLAAAJAFLL.JOKJKBCBJAG((int)NBIJOBBLJFB)) / 1000;
				}
				return num;
			}
			return 0;
		}
	}

	private HashSet<KPNIDJECOML> DKNNBMFHBLD = new HashSet<KPNIDJECOML>();

	private HashSet<KPNIDJECOML> JHIFLGGKNCC = new HashSet<KPNIDJECOML>();

	private HashSet<KPNIDJECOML> MNLEIHKLOHE = new HashSet<KPNIDJECOML>();

	private Dictionary<KPNIDJECOML, CMFCNMLHBJD> NHDLAHCFJIM = new Dictionary<KPNIDJECOML, CMFCNMLHBJD>(256);

	private Dictionary<KPNIDJECOML, DEGJHGLDBHC> CEHGAFFHLPK = new Dictionary<KPNIDJECOML, DEGJHGLDBHC>(16);

	private Dictionary<KPNIDJECOML, DJMAFFFABHA> IHJOAHOCIBP = new Dictionary<KPNIDJECOML, DJMAFFFABHA>(64);

	public static FLMECONOJPA IMEHFOJFKKB => DMAIBPDOCDD.PFHNHIIOKBJ.DGNOIAMIIEE<FLMECONOJPA>();

	public override bool CCMOBHOJGFE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static bool OOKLCHOBCJE(DMKADGNKAHF DMLAAAJAFLL, KPNIDJECOML PAPJDGEPNMB, int IMBDBDFDNLH)
	{
		if (IMEHFOJFKKB != null && IMEHFOJFKKB.NHDLAHCFJIM.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value.LPCOIPPACDF(DMLAAAJAFLL, IMBDBDFDNLH);
		}
		return true;
	}

	public static bool PIMNMKFKLGB(KPNIDJECOML PAPJDGEPNMB)
	{
		if (IMEHFOJFKKB != null)
		{
			return IMEHFOJFKKB.JHIFLGGKNCC.Contains(PAPJDGEPNMB);
		}
		return false;
	}

	public static bool GPHMCLEADKB(KPNIDJECOML PAPJDGEPNMB)
	{
		if (IMEHFOJFKKB != null)
		{
			return IMEHFOJFKKB.DKNNBMFHBLD.Contains(PAPJDGEPNMB);
		}
		return false;
	}

	public static void KMDFFHCDJAF(ref List<DEGJHGLDBHC> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null)
		{
			JPFCMHEDDEJ = new List<DEGJHGLDBHC>();
		}
		if (JPFCMHEDDEJ.Count > 0)
		{
			JPFCMHEDDEJ.Clear();
		}
		foreach (DEGJHGLDBHC value in IMEHFOJFKKB.CEHGAFFHLPK.Values)
		{
			JPFCMHEDDEJ.Add(value);
		}
	}

	public static bool OBPNGLOKAIB(KPNIDJECOML PAPJDGEPNMB, out KPNIDJECOML JMJPOGNDMID)
	{
		JMJPOGNDMID = KPNIDJECOML.None;
		if (IMEHFOJFKKB == null || !IMEHFOJFKKB.IHJOAHOCIBP.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return false;
		}
		JMJPOGNDMID = value.GJKNFBHKOMM;
		return true;
	}

	public override void NIJCKENBIHJ()
	{
		DKNNBMFHBLD.Clear();
		JHIFLGGKNCC.Clear();
		MNLEIHKLOHE.Clear();
		NHDLAHCFJIM.Clear();
		CEHGAFFHLPK.Clear();
		IHJOAHOCIBP.Clear();
	}

	public static int IHNPNCMKPID(DMKADGNKAHF DMLAAAJAFLL, KPNIDJECOML PAPJDGEPNMB)
	{
		if (IMEHFOJFKKB != null && IMEHFOJFKKB.NHDLAHCFJIM.TryGetValue(PAPJDGEPNMB, out var value))
		{
			int num = value.OPPPCHIEBML(DMLAAAJAFLL);
			if (num > 0 && num != int.MaxValue)
			{
				return num;
			}
		}
		return DMLAAAJAFLL.JOKJKBCBJAG((int)PAPJDGEPNMB);
	}

	public override void LPGHBBNLIFA()
	{
		LKPKEOCIFAI.JOADBBHMNJO.ForcePreLoadAll();
		foreach (HEOKCNMKBJH item in LKPKEOCIFAI.JOADBBHMNJO.GetList())
		{
			if (item.ICMBLMOGINJ)
			{
				DKNNBMFHBLD.Add((KPNIDJECOML)item.IHCHOJFOAAJ);
			}
			if (item.PODMOKGJGJN == 3)
			{
				JHIFLGGKNCC.Add((KPNIDJECOML)item.IHCHOJFOAAJ);
			}
			if (item.PAPJDGEPNMB == 1)
			{
				MNLEIHKLOHE.Add((KPNIDJECOML)item.IHCHOJFOAAJ);
			}
			if (item.LFCJNICELOF < 0 || item.LAHLKNPGAEJ > 0)
			{
				CMFCNMLHBJD cMFCNMLHBJD = new CMFCNMLHBJD();
				cMFCNMLHBJD.AEBGIGLHENM = (KPNIDJECOML)item.IHCHOJFOAAJ;
				if (item.LFCJNICELOF < 0)
				{
					cMFCNMLHBJD.PPAMLLPCBCM = item.LFCJNICELOF;
				}
				if (item.LAHLKNPGAEJ > 0)
				{
					cMFCNMLHBJD.BJNIOCFBMMI = item.LAHLKNPGAEJ;
				}
				NHDLAHCFJIM.Add(cMFCNMLHBJD.AEBGIGLHENM, cMFCNMLHBJD);
			}
			if (item.MBDCKNPMEJK && item.ACKECFPDCGA != 0)
			{
				DJMAFFFABHA dJMAFFFABHA = new DJMAFFFABHA();
				dJMAFFFABHA.AEBGIGLHENM = (KPNIDJECOML)item.ACKECFPDCGA;
				dJMAFFFABHA.GJKNFBHKOMM = (KPNIDJECOML)item.IHCHOJFOAAJ;
				IHJOAHOCIBP.Add(dJMAFFFABHA.AEBGIGLHENM, dJMAFFFABHA);
			}
		}
		LKPKEOCIFAI.CAOHMHMKGBM.ForcePreLoadAll();
		foreach (MECPPLIKDHH item2 in LKPKEOCIFAI.CAOHMHMKGBM.GetList())
		{
			KPNIDJECOML key = (KPNIDJECOML)item2.IHCHOJFOAAJ;
			if (!NHDLAHCFJIM.TryGetValue(key, out var value))
			{
				value = new CMFCNMLHBJD();
				value.AEBGIGLHENM = (KPNIDJECOML)item2.IHCHOJFOAAJ;
				NHDLAHCFJIM.Add(key, value);
			}
			value.BAFKBOOAABP = (KPNIDJECOML)item2.DJCDBMOOGCF;
		}
		LKPKEOCIFAI.BNJIFAAPLNA.ForcePreLoadAll();
		foreach (PKKIGCDGLHC item3 in LKPKEOCIFAI.BNJIFAAPLNA.GetList())
		{
			if (!CEHGAFFHLPK.TryGetValue((KPNIDJECOML)item3.PBCFNHDFBKI, out var value2))
			{
				value2 = new DEGJHGLDBHC();
				value2.AEBGIGLHENM = (KPNIDJECOML)item3.PBCFNHDFBKI;
				if (NHDLAHCFJIM.TryGetValue(value2.AEBGIGLHENM, out var value3) && value3.BAFKBOOAABP != value2.AEBGIGLHENM)
				{
					value2.IENMHCJKEIK = value3.BAFKBOOAABP;
				}
				CEHGAFFHLPK.Add(value2.AEBGIGLHENM, value2);
			}
			if (item3.AGAOPFLJEKG == 1)
			{
				value2.EDPICPFBJFJ = (KPNIDJECOML)item3.IHCHOJFOAAJ;
			}
			else if (item3.AGAOPFLJEKG == 2)
			{
				value2.NBIJOBBLJFB = (KPNIDJECOML)item3.IHCHOJFOAAJ;
			}
		}
	}

	public static int BDCJABPHONE(DMKADGNKAHF DMLAAAJAFLL, KPNIDJECOML PAPJDGEPNMB)
	{
		if (IMEHFOJFKKB.IHJOAHOCIBP.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value.BDCJABPHONE(DMLAAAJAFLL);
		}
		return DMLAAAJAFLL.JOKJKBCBJAG((int)PAPJDGEPNMB);
	}

	public static bool BDHKCOFGLNO(KPNIDJECOML PAPJDGEPNMB)
	{
		if (IMEHFOJFKKB != null)
		{
			return IMEHFOJFKKB.MNLEIHKLOHE.Contains(PAPJDGEPNMB);
		}
		return false;
	}

	public static int MENCPPOGDBP(DMKADGNKAHF DMLAAAJAFLL, KPNIDJECOML PAPJDGEPNMB, int IMBDBDFDNLH)
	{
		if (IMEHFOJFKKB != null && IMEHFOJFKKB.NHDLAHCFJIM.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value.DGFCIHCNDKP(DMLAAAJAFLL, IMBDBDFDNLH);
		}
		if (IMBDBDFDNLH < 0)
		{
			IMBDBDFDNLH = 0;
		}
		return IMBDBDFDNLH;
	}
}
