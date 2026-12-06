using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class LBKOMPDOMNL
{
	private enum DHBPGPGLMKH : byte
	{
		FsmSwitch,
		SkillCast,
		TurnSegOpen,
		TurnSegEnd,
		Goal,
		GoalClosed,
		Phase,
		Drive,
		SelfHeal,
		FallbackEnd,
		Zombie
	}

	private struct NCEBODMKHLJ
	{
		public int JBKOCGAADFA;

		public DHBPGPGLMKH NLCEOGLCJCH;

		public float PHEDDMOBEBD;

		public float DKLDMOIJKBG;

		public float BFGJOGCONKD;

		public float CDMEHKGLCEE;

		public string NHJEFBEGKPH;

		public string GJANHEBIMCI;

		public string MGBPFJAHFIL;
	}

	private sealed class HOCGIDBDJPJ
	{
		public float CCKEABGMHLM;

		public float MMNJMLOIMLA;

		public string EIOOPGFIEMP;

		public bool HPEKMNEPCBH;

		public float OFAKLHPBOEC;

		public int JENPFBCPOOE;

		public float JBDLDCBPIIL;

		public float AACGFLDNDAI;

		public float LCJGGAEFMJB;

		public byte CIELGAHLNKA;

		public bool FGAIBMIPPEG;

		public bool DCLMANMNKMM;

		public float BDJECAOIHOI;

		public float FJNALNAKOOF;

		public float CPGHDBAEENP;

		public byte CPENAGNJKIO;

		public int FPMMDCHINFM;

		public int PPEHPPFMLJC;

		public string EHNGCGBKDIF;

		public float NMEBNKDJMJF;

		public float JJLFDADEFKI;

		public float CHFHFDAMPEH;

		public readonly float[] NFHEGPGPMMF = new float[10];

		public readonly float[] CDIHFIIFBIH = new float[10];

		public readonly int[] OCIAAMCAEKB = new int[10];

		public readonly int[] EDKCGLEPAPE = new int[10];

		public readonly NCEBODMKHLJ[] MOAOKKHEJPD = new NCEBODMKHLJ[64];

		public int KAPKJODCBGP;

		public int DFECHPCBDMP;

		public void GGMBBFPLMHH()
		{
			CCKEABGMHLM = 0f;
			MMNJMLOIMLA = 0f;
			EIOOPGFIEMP = null;
			HPEKMNEPCBH = false;
			OFAKLHPBOEC = 0f;
			JENPFBCPOOE = 0;
			FGAIBMIPPEG = false;
			CIELGAHLNKA = 0;
			DCLMANMNKMM = false;
			FPMMDCHINFM = -1;
			PPEHPPFMLJC = -1;
			EHNGCGBKDIF = null;
			NMEBNKDJMJF = 0f;
			JJLFDADEFKI = 0f;
			CHFHFDAMPEH = -999f;
			KAPKJODCBGP = 0;
			DFECHPCBDMP = 0;
			for (int i = 0; i < NFHEGPGPMMF.Length; i++)
			{
				NFHEGPGPMMF[i] = 0f;
				CDIHFIIFBIH[i] = -999f;
				OCIAAMCAEKB[i] = -1;
				EDKCGLEPAPE[i] = -1;
			}
		}
	}

	public static bool JEKKLONAJKK = true;

	public static bool MIJLNDCMDDK = true;

	private const int JDIOJMMECHL = 64;

	private const int IHBJGNBADNH = 24;

	private static readonly (JIMIJNOKMLJ cause, JIMIJNOKMLJ effect, float windowSec)[] EMEHOOLLKAK = new (JIMIJNOKMLJ, JIMIJNOKMLJ, float)[2]
	{
		(JIMIJNOKMLJ.BackCast, JIMIJNOKMLJ.TurnSegKilled, 0.5f),
		(JIMIJNOKMLJ.SelfHealStorm, JIMIJNOKMLJ.GoalNoProgress, 3f)
	};

	private static FHAFHCCEFLF[] CAIAEMAKAFN;

	private static int ELEEKEKMPCD;

	private static int CGIFCCOPKJM;

	private static readonly int[] AHHILJBHNPB = new int[10];

	private static readonly Dictionary<uint, HOCGIDBDJPJ> ECEBKMBFGDC = new Dictionary<uint, HOCGIDBDJPJ>();

	private static readonly Stack<HOCGIDBDJPJ> BIDAOKJLHHC = new Stack<HOCGIDBDJPJ>();

	private static float MIJEILLPPOE;

	[CompilerGenerated]
	private static int IPPEFBEFCNH__BackingField;

	private const float IBKFPENLEFL = 0.1f;

	public static int IAFJDOGNNLM
	{
		[CompilerGenerated]
		get
		{
			return IPPEFBEFCNH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IPPEFBEFCNH__BackingField = value;
		}
	}

	public static int IEIHADPNHLI => CGIFCCOPKJM;

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LKGDKKPPGDB(NOIBENINIII AGFOOEIJDHF, byte BJMBBLPHKNO)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
			hOCGIDBDJPJ.HPEKMNEPCBH = false;
			JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.GoalClosed, 0f, 0f, 0f, 0f, (BJMBBLPHKNO == 1) ? "reached" : "stop");
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void KCNLEMCCGNL(NOIBENINIII AGFOOEIJDHF, byte IKFIGPANENK, float FPNDPJKLOFN, float IGGJIGCDGHA, float DCABMLJKDCO)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
			hOCGIDBDJPJ.DCLMANMNKMM = true;
			hOCGIDBDJPJ.BDJECAOIHOI = Time.time;
			hOCGIDBDJPJ.FJNALNAKOOF = DCABMLJKDCO;
			hOCGIDBDJPJ.CPGHDBAEENP = FPNDPJKLOFN;
			hOCGIDBDJPJ.CPENAGNJKIO = IKFIGPANENK;
			JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.TurnSegOpen, FPNDPJKLOFN, IGGJIGCDGHA, (int)IKFIGPANENK);
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void MMAPDHADLMJ(NOIBENINIII AGFOOEIJDHF, string GEGHENLENEF, float BCOOEJIGOLE = 0f, float CMHONNMBBJL = 0f)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF))
		{
			return;
		}
		float time = Time.time;
		HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
		bool flag = hOCGIDBDJPJ.EIOOPGFIEMP != GEGHENLENEF;
		if (flag)
		{
			hOCGIDBDJPJ.NMEBNKDJMJF = time;
		}
		if (flag || time - hOCGIDBDJPJ.JJLFDADEFKI > 3f)
		{
			hOCGIDBDJPJ.JJLFDADEFKI = time;
			JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.Phase, flag ? 0f : (time - hOCGIDBDJPJ.NMEBNKDJMJF), BCOOEJIGOLE, CMHONNMBBJL, 0f, GEGHENLENEF);
		}
		hOCGIDBDJPJ.EIOOPGFIEMP = GEGHENLENEF;
		if (GEGHENLENEF == "desync")
		{
			hOCGIDBDJPJ.CHFHFDAMPEH = time;
		}
		if (hOCGIDBDJPJ.HPEKMNEPCBH)
		{
			switch (GEGHENLENEF)
			{
			case "pending":
			case "repath":
			case "desync":
				if (time - hOCGIDBDJPJ.OFAKLHPBOEC > 2f)
				{
					if (hOCGIDBDJPJ.JENPFBCPOOE >= 12)
					{
						NHIKCDCJCNO(AGFOOEIJDHF, hOCGIDBDJPJ, JIMIJNOKMLJ.MoveStutter, 0, hOCGIDBDJPJ.JENPFBCPOOE, 2f, 0f, OPKKALDAPKN: true);
					}
					else
					{
						hOCGIDBDJPJ.EDKCGLEPAPE[9] = -1;
					}
					hOCGIDBDJPJ.OFAKLHPBOEC = time;
					hOCGIDBDJPJ.JENPFBCPOOE = 0;
				}
				hOCGIDBDJPJ.JENPFBCPOOE++;
				break;
			}
		}
		if (GEGHENLENEF == "idle" || GEGHENLENEF == "action")
		{
			hOCGIDBDJPJ.CCKEABGMHLM = 0f;
			hOCGIDBDJPJ.EDKCGLEPAPE[0] = -1;
			hOCGIDBDJPJ.JENPFBCPOOE = 0;
			hOCGIDBDJPJ.EDKCGLEPAPE[9] = -1;
		}
		FCENNKPLLCJ(time);
	}

	public static string MDBJCHFKAGE(in FHAFHCCEFLF NECKPKCEBJM)
	{
		string text = ((NECKPKCEBJM.MGBPFJAHFIL != null) ? (" bt=" + NECKPKCEBJM.MGBPFJAHFIL) : string.Empty);
		string text2 = (NECKPKCEBJM.NAIBPFKMOML ? (" ↳后果:根因=" + HEAKDELLBPK(NECKPKCEBJM.IKCLLIGIJEG) + "@f=" + NECKPKCEBJM.HELCLCPAPBL) : string.Empty);
		string text3 = ((NECKPKCEBJM.NLKDKEAEHGB > 0) ? $"(持续{NECKPKCEBJM.LHJFJJAMNIH - NECKPKCEBJM.FJGEBJEBPJG:F0}s,{NECKPKCEBJM.NLKDKEAEHGB + 1}报)" : string.Empty);
		return NECKPKCEBJM.BJHIGAPDGBP switch
		{
			JIMIJNOKMLJ.PoseNoMove => $"[契约C1]{text3} uid={NECKPKCEBJM.EEKPIJAHOFK} 有姿势无位移: 实测{NECKPKCEBJM.HMKELAPNNAA:F2}m/s 期望{NECKPKCEBJM.GBPGEHDFIKP:F2} desire={NECKPKCEBJM.ILACJHFCJNM:F2} | " + ((NECKPKCEBJM.MPGDGALNHOB == 4) ? "位移提交被desync循环跳过(与C1b同根因,查模拟与权威位置漂移)" : ((NECKPKCEBJM.MPGDGALNHOB == 1) ? "desire≈0→路径层(路径未就绪/已进停距)" : ((NECKPKCEBJM.MPGDGALNHOB == 3) ? "期望速度≈0→属性层(查MoveSpeedScale/属性断链)" : "期望正常但没走动→落位/根运动层"))) + text + text2, 
			JIMIJNOKMLJ.HeartbeatLost => $"[契约C1b]{text3} uid={NECKPKCEBJM.EEKPIJAHOFK} 位移心跳断流{NECKPKCEBJM.HMKELAPNNAA:F1}s: 卡在相位[{NECKPKCEBJM.PIIJPHIAIMF}] | 权威循环未进drive=寻路层异常(desync循环/网格丢失/路径挂起)" + text + text2, 
			JIMIJNOKMLJ.TurnSegKilled => string.Format("[契约C4] uid={0} 转身段被杀{1}: step={2:F0}° 实转{3:F1}° 存活{4:F2}s | 杀手={5}——段中被切状态,查该BT节点为何打断转身", NECKPKCEBJM.EEKPIJAHOFK, (NECKPKCEBJM.MPGDGALNHOB == 1) ? "(秒杀)" : "", NECKPKCEBJM.HMKELAPNNAA, NECKPKCEBJM.GBPGEHDFIKP, NECKPKCEBJM.ILACJHFCJNM, NECKPKCEBJM.PIIJPHIAIMF ?? "待归因") + text + text2, 
			JIMIJNOKMLJ.TurnSegIdleSpin => $"[契约C4s] uid={NECKPKCEBJM.EEKPIJAHOFK} 转身段空转: step={NECKPKCEBJM.HMKELAPNNAA:F0}° 实转仅{NECKPKCEBJM.GBPGEHDFIKP:F1}° 存活{NECKPKCEBJM.ILACJHFCJNM:F2}s | 段播满但根旋转≈0→资产该参数区空转/根运动未消费(非BT问题)" + text + text2, 
			JIMIJNOKMLJ.OnEndLate => $"[契约C7] uid={NECKPKCEBJM.EEKPIJAHOFK} 回调迟到: clip={NECKPKCEBJM.PIIJPHIAIMF} len={NECKPKCEBJM.HMKELAPNNAA:F2}s 拖到{NECKPKCEBJM.GBPGEHDFIKP:F2}s才由兜底派发 | 迟到窗口内等此回调的逻辑全部卡住,查该clip速度/层权重" + text + text2, 
			JIMIJNOKMLJ.ZombieSlot => $"[契约C7z] uid={NECKPKCEBJM.EEKPIJAHOFK} 僵尸动画槽: clip={NECKPKCEBJM.PIIJPHIAIMF} len<=0 回调挂起{NECKPKCEBJM.HMKELAPNNAA:F1}s | Play声明死路(空mixer/零长clip),兜底巡检对len<=0失守——回调永不派发" + text + text2, 
			JIMIJNOKMLJ.GoalNoProgress => $"[契约C8] uid={NECKPKCEBJM.EEKPIJAHOFK} goal无进度: 初始{NECKPKCEBJM.HMKELAPNNAA:F1}m 现余{NECKPKCEBJM.GBPGEHDFIKP:F1}m 自愈{NECKPKCEBJM.ILACJHFCJNM:F0}次 | " + ((NECKPKCEBJM.MPGDGALNHOB == 1) ? "desire≈0→路径层" : ((NECKPKCEBJM.MPGDGALNHOB == 2) ? "desire>0但simVel≈0→模拟未推进(网格/邻居几何)" : "在动但没进度→路径绕远/目标点抖动")) + text + text2, 
			JIMIJNOKMLJ.SelfHealStorm => string.Format("[契约C8h] uid={0} 寻路自愈风暴: 同一goal已自愈{1:F0}次({2}) | 自愈在掩盖真问题——查这只怪为何反复走不到", NECKPKCEBJM.EEKPIJAHOFK, NECKPKCEBJM.HMKELAPNNAA, (NECKPKCEBJM.MPGDGALNHOB == 1) ? "repath" : "reassign") + text + text2, 
			JIMIJNOKMLJ.BackCast => $"[契约C15] uid={NECKPKCEBJM.EEKPIJAHOFK} 背身施放: skillId={NECKPKCEBJM.HMKELAPNNAA:F0} 与目标夹角{NECKPKCEBJM.GBPGEHDFIKP:F0}° | 技能没等转身直接出手→查该BT技能节点 facing_skill 是否被配成 false" + text + text2, 
			JIMIJNOKMLJ.MoveStutter => $"[契约C17]{text3} uid={NECKPKCEBJM.EEKPIJAHOFK} 移动停顿抖动: {NECKPKCEBJM.GBPGEHDFIKP:F0}s窗内{NECKPKCEBJM.HMKELAPNNAA:F0}帧未提交位移 | 现场Phase行看停顿相位构成——pending为主=换腿算路顿挫,desync为主=模拟与权威位置脱节" + text + text2, 
			_ => $"[契约?] uid={NECKPKCEBJM.EEKPIJAHOFK} id={NECKPKCEBJM.BJHIGAPDGBP} v=({NECKPKCEBJM.HMKELAPNNAA:F1},{NECKPKCEBJM.GBPGEHDFIKP:F1},{NECKPKCEBJM.ILACJHFCJNM:F1})" + text + text2, 
		};
	}

	private static string KOADJKPOLMM(in NCEBODMKHLJ ILCDDLDDHCM)
	{
		string text = ((ILCDDLDDHCM.MGBPFJAHFIL != null) ? (" [" + ILCDDLDDHCM.MGBPFJAHFIL + "]") : string.Empty);
		string text2 = "f=" + ILCDDLDDHCM.JBKOCGAADFA + text + " ";
		return ILCDDLDDHCM.NLCEOGLCJCH switch
		{
			DHBPGPGLMKH.FsmSwitch => text2 + "fsm " + ILCDDLDDHCM.NHJEFBEGKPH + "->" + ILCDDLDDHCM.GJANHEBIMCI, 
			DHBPGPGLMKH.SkillCast => text2 + "施放 skill=" + (uint)ILCDDLDDHCM.PHEDDMOBEBD + " ok=" + ((ILCDDLDDHCM.DKLDMOIJKBG > 0f) ? 1 : 0) + ((ILCDDLDDHCM.CDMEHKGLCEE > 0f) ? (" dYaw=" + ILCDDLDDHCM.BFGJOGCONKD.ToString("F0") + "°" + ((Mathf.Abs(ILCDDLDDHCM.BFGJOGCONKD) > 90f) ? "(背身)" : "")) : ""), 
			DHBPGPGLMKH.TurnSegOpen => text2 + "转身开段 step=" + ILCDDLDDHCM.PHEDDMOBEBD.ToString("F0") + "° timer=" + ILCDDLDDHCM.DKLDMOIJKBG.ToString("F2") + "s", 
			DHBPGPGLMKH.TurnSegEnd => text2 + ((ILCDDLDDHCM.PHEDDMOBEBD > 0f) ? "转身收段(自然)" : "转身收段(被杀)") + " 净转=" + ILCDDLDDHCM.DKLDMOIJKBG.ToString("F1") + "° 存活=" + ILCDDLDDHCM.BFGJOGCONKD.ToString("F2") + "s", 
			DHBPGPGLMKH.Goal => text2 + "下移动目标 dist=" + ILCDDLDDHCM.PHEDDMOBEBD.ToString("F1") + "m", 
			DHBPGPGLMKH.GoalClosed => text2 + "移动结案(" + ILCDDLDDHCM.NHJEFBEGKPH + ")", 
			DHBPGPGLMKH.Phase => text2 + ((ILCDDLDDHCM.PHEDDMOBEBD > 0f) ? ("相位" + ILCDDLDDHCM.NHJEFBEGKPH + "持续中" + ILCDDLDDHCM.PHEDDMOBEBD.ToString("F1") + "s") : ("相位→" + ILCDDLDDHCM.NHJEFBEGKPH)) + ((ILCDDLDDHCM.DKLDMOIJKBG > 0f) ? (" 脱节=" + ILCDDLDDHCM.DKLDMOIJKBG.ToString("F2") + "m") : "") + ((Mathf.Abs(ILCDDLDDHCM.BFGJOGCONKD) > 0.01f) ? (" 垂直分量=" + ILCDDLDDHCM.BFGJOGCONKD.ToString("F2") + "m") : ""), 
			DHBPGPGLMKH.Drive => text2 + "位移 nav=" + ILCDDLDDHCM.PHEDDMOBEBD.ToString("F1") + " desire=" + ILCDDLDDHCM.DKLDMOIJKBG.ToString("F1") + " remain=" + ILCDDLDDHCM.BFGJOGCONKD.ToString("F1") + " 实测=" + ILCDDLDDHCM.CDMEHKGLCEE.ToString("F2") + ((ILCDDLDDHCM.NHJEFBEGKPH != null) ? (" 路径=" + ILCDDLDDHCM.NHJEFBEGKPH + "(目标不可达,顶在可达域边界)") : ""), 
			DHBPGPGLMKH.SelfHeal => text2 + ((ILCDDLDDHCM.PHEDDMOBEBD == 1f) ? "寻路自愈(repath)" : "寻路自愈(reassign)"), 
			DHBPGPGLMKH.FallbackEnd => text2 + "回调兜底派发 clip=" + ILCDDLDDHCM.NHJEFBEGKPH + " 路径=" + (int)ILCDDLDDHCM.PHEDDMOBEBD, 
			DHBPGPGLMKH.Zombie => text2 + "僵尸槽 clip=" + ILCDDLDDHCM.NHJEFBEGKPH, 
			_ => text2 + ILCDDLDDHCM.NLCEOGLCJCH, 
		};
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void PFIKELOJODO(NOIBENINIII AGFOOEIJDHF, float BNGMCPJOAFE)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
			hOCGIDBDJPJ.HPEKMNEPCBH = true;
			hOCGIDBDJPJ.FGAIBMIPPEG = false;
			hOCGIDBDJPJ.JBDLDCBPIIL = Time.time;
			hOCGIDBDJPJ.AACGFLDNDAI = BNGMCPJOAFE;
			hOCGIDBDJPJ.CIELGAHLNKA = 0;
			JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.Goal, BNGMCPJOAFE);
		}
	}

	private static bool KEKMGHHKDDM(NOIBENINIII AGFOOEIJDHF)
	{
		if (JEKKLONAJKK && AGFOOEIJDHF != null)
		{
			return AGFOOEIJDHF.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity;
		}
		return false;
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void ECAOAFDHAIP(NOIBENINIII AGFOOEIJDHF, string LPGLJLFKGKP, int MOOIAKONNFG, float DOKPCFIJHEH)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF) && !(DOKPCFIJHEH < 2f))
		{
			HOCGIDBDJPJ cEDKGFHDMNH = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
			int num = KEOEILEBBKO(AGFOOEIJDHF, cEDKGFHDMNH, JIMIJNOKMLJ.ZombieSlot, 0, DOKPCFIJHEH, MOOIAKONNFG, 0f, OPKKALDAPKN: false);
			if (num >= 0 && CAIAEMAKAFN != null)
			{
				CAIAEMAKAFN[num].PIIJPHIAIMF = LPGLJLFKGKP;
				JLPOBHFBLLF(cEDKGFHDMNH, DHBPGPGLMKH.Zombie, MOOIAKONNFG, DOKPCFIJHEH, 0f, 0f, LPGLJLFKGKP);
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void EIECLDMOBPD(NOIBENINIII AGFOOEIJDHF, string CKNFLAKJNKG, string PKHOMOMJEAN)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
			JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.FsmSwitch, 0f, 0f, 0f, 0f, CKNFLAKJNKG, PKHOMOMJEAN);
			if (hOCGIDBDJPJ.FPMMDCHINFM >= 0 && Time.frameCount - hOCGIDBDJPJ.PPEHPPFMLJC <= 1 && CAIAEMAKAFN != null)
			{
				CAIAEMAKAFN[hOCGIDBDJPJ.FPMMDCHINFM].PIIJPHIAIMF = CKNFLAKJNKG + "->" + PKHOMOMJEAN;
				hOCGIDBDJPJ.FPMMDCHINFM = -1;
				IAFJDOGNNLM++;
			}
			FCENNKPLLCJ(Time.time);
		}
	}

	private static int KNPGCFJLKPC(uint FJLPDJOIEAI, HOCGIDBDJPJ CEDKGFHDMNH, NOIBENINIII AGFOOEIJDHF, JIMIJNOKMLJ IHCHOJFOAAJ, byte MOOIAKONNFG, float JCAIHGAEPDD, float GFJLEDIDCNG, float AOFBMHNMJHP, string BCOOEJIGOLE, bool OPKKALDAPKN)
	{
		if (CAIAEMAKAFN == null)
		{
			CAIAEMAKAFN = new FHAFHCCEFLF[512];
		}
		int eLEEKEKMPCD = ELEEKEKMPCD;
		CAIAEMAKAFN[eLEEKEKMPCD] = new FHAFHCCEFLF
		{
			JBKOCGAADFA = Time.frameCount,
			FJGEBJEBPJG = Time.time,
			EEKPIJAHOFK = FJLPDJOIEAI,
			BJHIGAPDGBP = IHCHOJFOAAJ,
			MPGDGALNHOB = MOOIAKONNFG,
			HMKELAPNNAA = JCAIHGAEPDD,
			GBPGEHDFIKP = GFJLEDIDCNG,
			ILACJHFCJNM = AOFBMHNMJHP,
			MGBPFJAHFIL = DKMCCFDAGOM.DBPIDFDOAOI,
			PIIJPHIAIMF = BCOOEJIGOLE
		};
		if (CEDKGFHDMNH != null)
		{
			CAIAEMAKAFN[eLEEKEKMPCD].PPGDKONNEKJ = IDGAKBNIAMP(CEDKGFHDMNH);
			CAIAEMAKAFN[eLEEKEKMPCD].AKFBPHIKGDJ = DCICDNDIHCJ(CEDKGFHDMNH, AGFOOEIJDHF);
			for (int i = 0; i < EMEHOOLLKAK.Length; i++)
			{
				(JIMIJNOKMLJ, JIMIJNOKMLJ, float) tuple = EMEHOOLLKAK[i];
				if (tuple.Item2 == IHCHOJFOAAJ && Time.time - CEDKGFHDMNH.CDIHFIIFBIH[(uint)tuple.Item1] <= tuple.Item3)
				{
					CAIAEMAKAFN[eLEEKEKMPCD].NAIBPFKMOML = true;
					CAIAEMAKAFN[eLEEKEKMPCD].IKCLLIGIJEG = tuple.Item1;
					CAIAEMAKAFN[eLEEKEKMPCD].HELCLCPAPBL = CEDKGFHDMNH.OCIAAMCAEKB[(uint)tuple.Item1];
					break;
				}
			}
			CEDKGFHDMNH.CDIHFIIFBIH[(uint)IHCHOJFOAAJ] = Time.time;
			CEDKGFHDMNH.OCIAAMCAEKB[(uint)IHCHOJFOAAJ] = Time.frameCount;
		}
		ELEEKEKMPCD = (ELEEKEKMPCD + 1) % CAIAEMAKAFN.Length;
		CGIFCCOPKJM++;
		AHHILJBHNPB[(uint)IHCHOJFOAAJ]++;
		IAFJDOGNNLM++;
		if (!CAIAEMAKAFN[eLEEKEKMPCD].NAIBPFKMOML && (!OPKKALDAPKN || MIJLNDCMDDK))
		{
			UnityEngine.Debug.LogWarning(MDBJCHFKAGE(in CAIAEMAKAFN[eLEEKEKMPCD]));
		}
		return eLEEKEKMPCD;
	}

	private static HOCGIDBDJPJ HHFFBGJAHIH(uint FJLPDJOIEAI)
	{
		if (!ECEBKMBFGDC.TryGetValue(FJLPDJOIEAI, out var value))
		{
			value = ((BIDAOKJLHHC.Count > 0) ? BIDAOKJLHHC.Pop() : new HOCGIDBDJPJ());
			value.GGMBBFPLMHH();
			ECEBKMBFGDC.set_Item(FJLPDJOIEAI, value);
		}
		return value;
	}

	private static void JLPOBHFBLLF(HOCGIDBDJPJ CEDKGFHDMNH, DHBPGPGLMKH PAPJDGEPNMB, float ACCGGGPIHAM = 0f, float FMDHHEJLPML = 0f, float EPCMFJADIGC = 0f, float GLMFLEDLPEK = 0f, string CHAHKBPGMPI = null, string MIJLBKFOIMN = null)
	{
		int kAPKJODCBGP = CEDKGFHDMNH.KAPKJODCBGP;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].JBKOCGAADFA = Time.frameCount;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].NLCEOGLCJCH = PAPJDGEPNMB;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].PHEDDMOBEBD = ACCGGGPIHAM;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].DKLDMOIJKBG = FMDHHEJLPML;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].BFGJOGCONKD = EPCMFJADIGC;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].CDMEHKGLCEE = GLMFLEDLPEK;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].NHJEFBEGKPH = CHAHKBPGMPI;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].GJANHEBIMCI = MIJLBKFOIMN;
		CEDKGFHDMNH.MOAOKKHEJPD[kAPKJODCBGP].MGBPFJAHFIL = DKMCCFDAGOM.DBPIDFDOAOI;
		CEDKGFHDMNH.KAPKJODCBGP = (kAPKJODCBGP + 1) % 64;
		if (CEDKGFHDMNH.DFECHPCBDMP < 64)
		{
			CEDKGFHDMNH.DFECHPCBDMP++;
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void MLNJOFPFEOM(NOIBENINIII AGFOOEIJDHF, float MAGNEFCPJJC, float MFGNPKGDPGC, float JKFKHFBLMMI, float JENINBJEJBA, float OAFLBHNHBCL, float FAONJDCJNGO, bool BBBHHFHPGEK, bool HHDAJADNEMG, int PNOBDELEFLA = 0)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF))
		{
			return;
		}
		float time = Time.time;
		HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
		hOCGIDBDJPJ.MMNJMLOIMLA = time;
		hOCGIDBDJPJ.EIOOPGFIEMP = "drive";
		hOCGIDBDJPJ.EDKCGLEPAPE[1] = -1;
		JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.Drive, MAGNEFCPJJC, MFGNPKGDPGC, JENINBJEJBA, FAONJDCJNGO, PNOBDELEFLA switch
		{
			2 => "invalid", 
			1 => "partial", 
			_ => null, 
		});
		if ((BBBHHFHPGEK | HHDAJADNEMG) && MAGNEFCPJJC >= 0f && !float.IsInfinity(JENINBJEJBA) && time - hOCGIDBDJPJ.JBDLDCBPIIL >= 1.5f && FAONJDCJNGO < Mathf.Max(0.2f, MAGNEFCPJJC * 0.3f))
		{
			if (hOCGIDBDJPJ.CCKEABGMHLM <= 0f)
			{
				hOCGIDBDJPJ.CCKEABGMHLM = time;
			}
			else if (time - hOCGIDBDJPJ.CCKEABGMHLM >= 0.5f)
			{
				byte mOOIAKONNFG = (byte)((time - hOCGIDBDJPJ.CHFHFDAMPEH < 1f) ? 4 : ((MFGNPKGDPGC < 0.1f) ? 1 : ((MAGNEFCPJJC < 0.05f) ? 3 : 2)));
				NHIKCDCJCNO(AGFOOEIJDHF, hOCGIDBDJPJ, JIMIJNOKMLJ.PoseNoMove, mOOIAKONNFG, FAONJDCJNGO, MAGNEFCPJJC, MFGNPKGDPGC, OPKKALDAPKN: true);
			}
		}
		else
		{
			hOCGIDBDJPJ.CCKEABGMHLM = 0f;
			hOCGIDBDJPJ.EDKCGLEPAPE[0] = -1;
		}
		hOCGIDBDJPJ.LCJGGAEFMJB = JENINBJEJBA;
		if (hOCGIDBDJPJ.HPEKMNEPCBH && !hOCGIDBDJPJ.FGAIBMIPPEG && !float.IsInfinity(JENINBJEJBA) && time - hOCGIDBDJPJ.JBDLDCBPIIL >= 3f)
		{
			float num = Mathf.Max(0.5f, hOCGIDBDJPJ.AACGFLDNDAI * 0.1f);
			if (hOCGIDBDJPJ.AACGFLDNDAI - JENINBJEJBA < num)
			{
				hOCGIDBDJPJ.FGAIBMIPPEG = true;
				byte mOOIAKONNFG2 = (byte)((MFGNPKGDPGC < 0.1f) ? 1 : ((JKFKHFBLMMI < 0.05f) ? 2 : 3));
				KEOEILEBBKO(AGFOOEIJDHF, hOCGIDBDJPJ, JIMIJNOKMLJ.GoalNoProgress, mOOIAKONNFG2, hOCGIDBDJPJ.AACGFLDNDAI, JENINBJEJBA, (int)hOCGIDBDJPJ.CIELGAHLNKA, OPKKALDAPKN: true);
			}
		}
		FCENNKPLLCJ(time);
	}

	private static int KEOEILEBBKO(NOIBENINIII AGFOOEIJDHF, HOCGIDBDJPJ CEDKGFHDMNH, JIMIJNOKMLJ IHCHOJFOAAJ, byte MOOIAKONNFG, float JCAIHGAEPDD, float GFJLEDIDCNG, float AOFBMHNMJHP, bool OPKKALDAPKN)
	{
		float time = Time.time;
		if (time < CEDKGFHDMNH.NFHEGPGPMMF[(uint)IHCHOJFOAAJ])
		{
			return -1;
		}
		CEDKGFHDMNH.NFHEGPGPMMF[(uint)IHCHOJFOAAJ] = time + 5f;
		return KNPGCFJLKPC(AGFOOEIJDHF.DECAHODEMEC, CEDKGFHDMNH, AGFOOEIJDHF, IHCHOJFOAAJ, MOOIAKONNFG, JCAIHGAEPDD, GFJLEDIDCNG, AOFBMHNMJHP, null, OPKKALDAPKN);
	}

	private static string[] IDGAKBNIAMP(HOCGIDBDJPJ CEDKGFHDMNH)
	{
		int num = Mathf.Min(CEDKGFHDMNH.DFECHPCBDMP, 24);
		if (num == 0)
		{
			return null;
		}
		string[] array = new string[num];
		int num2 = (CEDKGFHDMNH.KAPKJODCBGP - num + 64) % 64;
		for (int i = 0; i < num; i++)
		{
			array[i] = KOADJKPOLMM(in CEDKGFHDMNH.MOAOKKHEJPD[(num2 + i) % 64]);
		}
		return array;
	}

	public static int PAOIEOCAOPC(JIMIJNOKMLJ IHCHOJFOAAJ)
	{
		return AHHILJBHNPB[(uint)IHCHOJFOAAJ];
	}

	public static void AOKHNOKFMIC(List<FHAFHCCEFLF> EJAPKFKLGAL)
	{
		EJAPKFKLGAL.Clear();
		if (CAIAEMAKAFN != null)
		{
			int num = Mathf.Min(CGIFCCOPKJM, CAIAEMAKAFN.Length);
			int num2 = ((CGIFCCOPKJM > CAIAEMAKAFN.Length) ? ELEEKEKMPCD : 0);
			for (int i = 0; i < num; i++)
			{
				EJAPKFKLGAL.Add(CAIAEMAKAFN[(num2 + i) % CAIAEMAKAFN.Length]);
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void NGCLIJEAPMM(NOIBENINIII AGFOOEIJDHF, byte IKFIGPANENK, bool EMKEKBECIGD, float DCABMLJKDCO)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF))
		{
			return;
		}
		HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
		if (hOCGIDBDJPJ.DCLMANMNKMM)
		{
			hOCGIDBDJPJ.DCLMANMNKMM = false;
			float num = Time.time - hOCGIDBDJPJ.BDJECAOIHOI;
			float num2 = Mathf.DeltaAngle(hOCGIDBDJPJ.FJNALNAKOOF, DCABMLJKDCO);
			JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.TurnSegEnd, EMKEKBECIGD ? 1f : 0f, num2, num);
			if (!EMKEKBECIGD)
			{
				byte mOOIAKONNFG = (byte)((num < 0.3f) ? 1 : 2);
				int fPMMDCHINFM = KEOEILEBBKO(AGFOOEIJDHF, hOCGIDBDJPJ, JIMIJNOKMLJ.TurnSegKilled, mOOIAKONNFG, hOCGIDBDJPJ.CPGHDBAEENP, num2, num, OPKKALDAPKN: false);
				hOCGIDBDJPJ.FPMMDCHINFM = fPMMDCHINFM;
				hOCGIDBDJPJ.PPEHPPFMLJC = Time.frameCount;
			}
			else if (Mathf.Abs(num2) < 5f && Mathf.Abs(hOCGIDBDJPJ.CPGHDBAEENP) >= 5f)
			{
				KEOEILEBBKO(AGFOOEIJDHF, hOCGIDBDJPJ, JIMIJNOKMLJ.TurnSegIdleSpin, hOCGIDBDJPJ.CPENAGNJKIO, hOCGIDBDJPJ.CPGHDBAEENP, num2, num, OPKKALDAPKN: true);
			}
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void MHCDDKLAIAI(NOIBENINIII AGFOOEIJDHF, string GDEHMIIDNPP)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC).EHNGCGBKDIF = GDEHMIIDNPP;
		}
	}

	private static void NHIKCDCJCNO(NOIBENINIII AGFOOEIJDHF, HOCGIDBDJPJ CEDKGFHDMNH, JIMIJNOKMLJ IHCHOJFOAAJ, byte MOOIAKONNFG, float JCAIHGAEPDD, float GFJLEDIDCNG, float AOFBMHNMJHP, bool OPKKALDAPKN)
	{
		uint num = AGFOOEIJDHF.DECAHODEMEC;
		int num2 = CEDKGFHDMNH.EDKCGLEPAPE[(uint)IHCHOJFOAAJ];
		if (num2 >= 0 && CAIAEMAKAFN != null && CAIAEMAKAFN[num2].EEKPIJAHOFK == num && CAIAEMAKAFN[num2].BJHIGAPDGBP == IHCHOJFOAAJ)
		{
			CAIAEMAKAFN[num2].NLKDKEAEHGB++;
			CAIAEMAKAFN[num2].LHJFJJAMNIH = Time.time;
			CAIAEMAKAFN[num2].MPGDGALNHOB = MOOIAKONNFG;
			CAIAEMAKAFN[num2].HMKELAPNNAA = JCAIHGAEPDD;
			CAIAEMAKAFN[num2].GBPGEHDFIKP = GFJLEDIDCNG;
			CAIAEMAKAFN[num2].ILACJHFCJNM = AOFBMHNMJHP;
			IAFJDOGNNLM++;
		}
		else
		{
			CEDKGFHDMNH.EDKCGLEPAPE[(uint)IHCHOJFOAAJ] = KEOEILEBBKO(AGFOOEIJDHF, CEDKGFHDMNH, IHCHOJFOAAJ, MOOIAKONNFG, JCAIHGAEPDD, GFJLEDIDCNG, AOFBMHNMJHP, OPKKALDAPKN);
		}
	}

	public static string HEAKDELLBPK(JIMIJNOKMLJ IHCHOJFOAAJ)
	{
		return IHCHOJFOAAJ switch
		{
			JIMIJNOKMLJ.PoseNoMove => "C1 有姿势无位移", 
			JIMIJNOKMLJ.HeartbeatLost => "C1b 心跳断流", 
			JIMIJNOKMLJ.TurnSegKilled => "C4 转身段被杀", 
			JIMIJNOKMLJ.TurnSegIdleSpin => "C4s 转身段空转", 
			JIMIJNOKMLJ.OnEndLate => "C7 回调迟到", 
			JIMIJNOKMLJ.ZombieSlot => "C7z 僵尸动画槽", 
			JIMIJNOKMLJ.GoalNoProgress => "C8 goal无进度", 
			JIMIJNOKMLJ.SelfHealStorm => "C8h 自愈风暴", 
			JIMIJNOKMLJ.BackCast => "C15 背身施放", 
			JIMIJNOKMLJ.MoveStutter => "C17 移动停顿抖动", 
			_ => IHCHOJFOAAJ.ToString(), 
		};
	}

	public static string LKNIBPKEADG(JIMIJNOKMLJ IHCHOJFOAAJ)
	{
		return IHCHOJFOAAJ switch
		{
			JIMIJNOKMLJ.PoseNoMove => "下一步: 看现场desire——≈0查路径层;正常则查根运动/落位(开文件沉钩看animVel)", 
			JIMIJNOKMLJ.HeartbeatLost => "下一步: 看卡住的相位——desync查网格与权威位置漂移;pending查寻路请求量", 
			JIMIJNOKMLJ.TurnSegKilled => "下一步: 现场里找杀手fsm迁移前的BT节点动作(施放/移动指令)——为何不等转身完", 
			JIMIJNOKMLJ.TurnSegIdleSpin => "下一步: 该怪Rotate动画在此步进角区无产出——找动画同学看mixer槽位/根旋转", 
			JIMIJNOKMLJ.OnEndLate => "下一步: 查该clip当时速度与层权重(现场FallbackEnd行);等此回调的业务在迟到窗内都卡过", 
			JIMIJNOKMLJ.ZombieSlot => "下一步: 该clip配置是空mixer/零长——修资产引用;业务侧勿给len=0的槽挂回调", 
			JIMIJNOKMLJ.GoalNoProgress => "下一步: 按分叉走路径/挤压线;自愈次数>0说明系统在兜,别被'偶尔能走'骗过", 
			JIMIJNOKMLJ.SelfHealStorm => "下一步: 这只怪的goal反复失败被自愈掩盖——蹲它的现场看每轮失败相位", 
			JIMIJNOKMLJ.BackCast => "下一步: 体检窗A4扫该树facing_skill清单→与策划确认该技能是否该等面向", 
			JIMIJNOKMLJ.MoveStutter => "下一步: 对照小体型怪同场景的C17基线——只大怪超标=换腿pending顿挫(候选修复:SetPath同步喂腿);两者都超=既有重算节奏问题", 
			_ => "", 
		};
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void ECOGHNJCCMA(NOIBENINIII AGFOOEIJDHF, byte KAAFGNGLFGL)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			HOCGIDBDJPJ hOCGIDBDJPJ = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
			hOCGIDBDJPJ.CIELGAHLNKA++;
			JLPOBHFBLLF(hOCGIDBDJPJ, DHBPGPGLMKH.SelfHeal, (int)KAAFGNGLFGL);
			if (hOCGIDBDJPJ.CIELGAHLNKA == 2)
			{
				KEOEILEBBKO(AGFOOEIJDHF, hOCGIDBDJPJ, JIMIJNOKMLJ.SelfHealStorm, KAAFGNGLFGL, (int)hOCGIDBDJPJ.CIELGAHLNKA, hOCGIDBDJPJ.AACGFLDNDAI, hOCGIDBDJPJ.LCJGGAEFMJB, OPKKALDAPKN: true);
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void NECJAODEDGG(NOIBENINIII AGFOOEIJDHF, string LPGLJLFKGKP, int MOOIAKONNFG, float MCDAKDBJJPP, float DOKPCFIJHEH, byte LJOKKHADJFE, bool IDEMLDOOOBJ)
	{
		if (!KEKMGHHKDDM(AGFOOEIJDHF))
		{
			return;
		}
		HOCGIDBDJPJ cEDKGFHDMNH = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
		if (IDEMLDOOOBJ)
		{
			JLPOBHFBLLF(cEDKGFHDMNH, DHBPGPGLMKH.FallbackEnd, (int)LJOKKHADJFE, MCDAKDBJJPP, DOKPCFIJHEH, MOOIAKONNFG, LPGLJLFKGKP);
		}
		if (IDEMLDOOOBJ && LJOKKHADJFE == 3)
		{
			int num = KEOEILEBBKO(AGFOOEIJDHF, cEDKGFHDMNH, JIMIJNOKMLJ.OnEndLate, LJOKKHADJFE, MCDAKDBJJPP, DOKPCFIJHEH, MOOIAKONNFG, OPKKALDAPKN: false);
			if (num >= 0 && CAIAEMAKAFN != null)
			{
				CAIAEMAKAFN[num].PIIJPHIAIMF = LPGLJLFKGKP;
			}
		}
	}

	private static void FCENNKPLLCJ(float NPCCFMGCDCI)
	{
		if (NPCCFMGCDCI - MIJEILLPPOE < 0.5f)
		{
			return;
		}
		MIJEILLPPOE = NPCCFMGCDCI;
		foreach (KeyValuePair<uint, HOCGIDBDJPJ> item in ECEBKMBFGDC)
		{
			HOCGIDBDJPJ value = item.Value;
			if (!value.HPEKMNEPCBH || value.MMNJMLOIMLA <= 0f)
			{
				continue;
			}
			float num = NPCCFMGCDCI - Mathf.Max(value.MMNJMLOIMLA, value.JBDLDCBPIIL);
			if (!(num > 1.5f) || value.EIOOPGFIEMP == null || !(value.EIOOPGFIEMP != "drive") || !(value.EIOOPGFIEMP != "idle") || !(value.EIOOPGFIEMP != "action"))
			{
				continue;
			}
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(item.Key);
			if (nOIBENINIII != null)
			{
				AGHPFPLIHLN eFNIKCHMADF = nOIBENINIII.EFNIKCHMADF;
				if ((eFNIKCHMADF == null || !eFNIKCHMADF.LADOMFNPHAO) && nOIBENINIII.IICLBAHAHAP)
				{
					int num2 = value.EDKCGLEPAPE[1];
					if (num2 >= 0 && CAIAEMAKAFN != null && CAIAEMAKAFN[num2].EEKPIJAHOFK == item.Key && CAIAEMAKAFN[num2].BJHIGAPDGBP == JIMIJNOKMLJ.HeartbeatLost)
					{
						CAIAEMAKAFN[num2].NLKDKEAEHGB++;
						CAIAEMAKAFN[num2].LHJFJJAMNIH = NPCCFMGCDCI;
						CAIAEMAKAFN[num2].HMKELAPNNAA = num;
						IAFJDOGNNLM++;
					}
					else if (NPCCFMGCDCI >= value.NFHEGPGPMMF[1])
					{
						value.NFHEGPGPMMF[1] = NPCCFMGCDCI + 5f;
						int num3 = KNPGCFJLKPC(item.Key, value, nOIBENINIII, JIMIJNOKMLJ.HeartbeatLost, 0, num, 0f, 0f, value.EIOOPGFIEMP, OPKKALDAPKN: true);
						value.EDKCGLEPAPE[1] = num3;
					}
					continue;
				}
			}
			value.HPEKMNEPCBH = false;
			value.EDKCGLEPAPE[1] = -1;
		}
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void IBDGBJFHJJL(NOIBENINIII AGFOOEIJDHF, uint CMIJCFHPPEM, bool JDJIODCJCFL, float LJHGFNLKFAC, bool DKBBKNGKPNN)
	{
		if (KEKMGHHKDDM(AGFOOEIJDHF))
		{
			HOCGIDBDJPJ cEDKGFHDMNH = HHFFBGJAHIH(AGFOOEIJDHF.DECAHODEMEC);
			JLPOBHFBLLF(cEDKGFHDMNH, DHBPGPGLMKH.SkillCast, CMIJCFHPPEM, JDJIODCJCFL ? 1f : 0f, LJHGFNLKFAC, DKBBKNGKPNN ? 1f : 0f);
			if (JDJIODCJCFL && DKBBKNGKPNN && !(Mathf.Abs(LJHGFNLKFAC) <= 90f))
			{
				KEOEILEBBKO(AGFOOEIJDHF, cEDKGFHDMNH, JIMIJNOKMLJ.BackCast, 0, CMIJCFHPPEM, LJHGFNLKFAC, 0f, OPKKALDAPKN: false);
			}
		}
	}

	private static string DCICDNDIHCJ(HOCGIDBDJPJ CEDKGFHDMNH, NOIBENINIII AGFOOEIJDHF)
	{
		string text = "tree=" + (CEDKGFHDMNH.EHNGCGBKDIF ?? AGFOOEIJDHF?.LCJGEJKPIFD?.AKFBPHIKGDJ?.NNCMGOEMLFN ?? "?");
		if (AGFOOEIJDHF == null)
		{
			return text;
		}
		string text2 = AGFOOEIJDHF.DIMLPEDMIBI?.KCIBLBOIOAI?.NDDPDDMLFPG();
		string text3 = AGFOOEIJDHF.FLOFFJEJKGL?.LPPLJCOBIOE();
		return text + ((text2 != null) ? (" " + text2) : string.Empty) + ((text3 != null) ? (" " + text3) : string.Empty) + " rotScale=" + (AGFOOEIJDHF.JOHAFKBDFPB?.HPHKPDEPOGL ?? (-1f)).ToString("F0");
	}

	public static void NIJCKENBIHJ()
	{
		CAIAEMAKAFN = null;
		ELEEKEKMPCD = 0;
		CGIFCCOPKJM = 0;
		for (int i = 0; i < AHHILJBHNPB.Length; i++)
		{
			AHHILJBHNPB[i] = 0;
		}
		foreach (KeyValuePair<uint, HOCGIDBDJPJ> item in ECEBKMBFGDC)
		{
			item.Value.GGMBBFPLMHH();
			BIDAOKJLHHC.Push(item.Value);
		}
		ECEBKMBFGDC.Clear();
		IAFJDOGNNLM++;
	}
}
