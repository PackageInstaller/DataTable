using System;
using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public sealed class DebugDarKovPreload : DarKovMonoDebugBase<DebugDarKovPreload>
{
	[Serializable]
	public struct PoolDetailRow
	{
		public string Policy;

		public int Total;

		public int Use;

		public float IdleSec;

		public bool NeverSpawned;

		public string Path;
	}

	private const string PMEPJGILLEG = "三任务状态";

	private const string NKKODPOGMBK = "预载账目";

	private const string BGKBDPGLKIM = "池观测";

	private const string LNPFAEMEHHK = "池观测/池明细";

	private const string HEEHJNMDELJ = "操作";

	private const string FDLOBCOFLMI = "未在暗区局内";

	private const int LOJGGAGIAIF = 56;

	public bool EnableAutoRefresh;

	[JDIMOFDFJIA]
	private string LNIHDGLLEHF = "未在暗区局内";

	[JDIMOFDFJIA]
	private string PHPFMAHCDGF = "未在暗区局内";

	[JDIMOFDFJIA]
	private string EMEPAMFDIKN = "(未刷新)";

	[JDIMOFDFJIA]
	private readonly List<PoolDetailRow> FKCKCEBEONJ = new List<PoolDetailRow>();

	private readonly List<GGANFELAHIP> DLLEFEGOHFA = new List<GGANFELAHIP>();

	private readonly List<string> ODLCKPBJHJA = new List<string>();

	private float GBIJGDIPBEG;

	private static readonly StringBuilder OLGPPDJJPGN = new StringBuilder(1024);

	private static readonly Comparison<GGANFELAHIP> EIOFEHPFAPA = FFLGOKHLMJP;

	private static void BBPBDHMEAOK(string MHCLLDKNEPE, int NEOLMGECBGI, int KJINGCOFNIN, int GDOMFAOOJPD, int NAAOGGCNDAD)
	{
		if (MHCLLDKNEPE != null)
		{
			OLGPPDJJPGN.AppendFormat("组 {0}: 池={1}  实例={2}  在用={3}  从未Spawn={4}\n", MHCLLDKNEPE, NEOLMGECBGI, KJINGCOFNIN, GDOMFAOOJPD, NAAOGGCNDAD);
		}
	}

	private static NJEKICIHNIN CKBMAKPBIIB()
	{
		return (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as JDLIKLIDHNC)?.AHPGGMFIFNM;
	}

	private void HEFACGKNKJM()
	{
		CPJBEGADIPP();
		OLGPPDJJPGN.Length = 0;
		OLGPPDJJPGN.AppendLine("== 三任务状态 ==");
		OLGPPDJJPGN.AppendLine(LNIHDGLLEHF);
		OLGPPDJJPGN.AppendLine("== 预载账目 ==");
		OLGPPDJJPGN.AppendLine(PHPFMAHCDGF);
		OLGPPDJJPGN.AppendLine("== 池分组统计 ==");
		OLGPPDJJPGN.AppendLine(EMEPAMFDIKN);
		OLGPPDJJPGN.AppendLine("== 池明细(策略|总数|在用|闲置秒|从未Spawn|完整路径) ==");
		foreach (GGANFELAHIP item in DLLEFEGOHFA)
		{
			float num = ((item.FINFFHINGIE > 0f) ? (Time.realtimeSinceStartup - item.FINFFHINGIE) : (-1f));
			OLGPPDJJPGN.AppendFormat("{0} | {1} | {2} | {3:F1} | {4} | {5}\n", HIEHGGOBGGJ(item.IGIDACAHJMJ), item.IMFMKLGPHBM, item.MNMOLEJFLEP, num, (item.DELPBENOOPJ <= 0f) ? "是" : "否", item.BELCOBHJFPH);
		}
	}

	private static string NAJLDHALIBC(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE) || LJOKKHADJFE.Length <= 56)
		{
			return LJOKKHADJFE;
		}
		return "…" + LJOKKHADJFE.Substring(LJOKKHADJFE.Length - 56);
	}

	private void HNLJCALHKPO()
	{
		NJEKICIHNIN nJEKICIHNIN = CKBMAKPBIIB();
		if (nJEKICIHNIN == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("未在暗区局内");
			return;
		}
		int num = nJEKICIHNIN.NGCGPNNEHJA();
		PDOCNHDPILG.DLPJCGHFIBL($"已清空黑名单 {num} 条");
		CPJBEGADIPP();
	}

	private void CPJBEGADIPP()
	{
		LDCGCMMNIMI();
		GEJCDLBCAGK();
	}

	private static string HIEHGGOBGGJ(MKKAIGKJIDE AKPCOGEBAEI)
	{
		if (AKPCOGEBAEI == null)
		{
			return "(无策略)";
		}
		string text = AKPCOGEBAEI.GetType().Name;
		if (!text.StartsWith("DarKovPoolPolicy"))
		{
			return text;
		}
		return text.Substring("DarKovPoolPolicy".Length);
	}

	private static string FEEAIKHELBE(DCHHBEAFFFB DCNCKLOKFJM)
	{
		return DCNCKLOKFJM switch
		{
			DCHHBEAFFFB.InFlight => "InFlight(进行中)", 
			DCHHBEAFFFB.Done => "Done(完成)", 
			_ => "None(未发起)", 
		};
	}

	private void LDCGCMMNIMI()
	{
		NJEKICIHNIN nJEKICIHNIN = CKBMAKPBIIB();
		if (nJEKICIHNIN == null)
		{
			LNIHDGLLEHF = "未在暗区局内";
			PHPFMAHCDGF = "未在暗区局内";
			return;
		}
		BJEFLEMKPCF HFEMJJCELEG = default;
		nJEKICIHNIN.AKPEIMDHBOJ(ref HFEMJJCELEG);
		nJEKICIHNIN.PIDFMONPPEA(ODLCKPBJHJA);
		OLGPPDJJPGN.Length = 0;
		JKHJBLPNDCH("玩家", HFEMJJCELEG.AFCIKGHEFKC);
		JKHJBLPNDCH("子弹", HFEMJJCELEG.HGCEGHMADBN);
		JKHJBLPNDCH("怪物", HFEMJJCELEG.KIJOFPLEKJP);
		LNIHDGLLEHF = OLGPPDJJPGN.ToString();
		OLGPPDJJPGN.Length = 0;
		OLGPPDJJPGN.AppendFormat("队列长度={0}\n", HFEMJJCELEG.JKHKMDEPPEN);
		OLGPPDJJPGN.AppendFormat("在途: 已发起={0}  排队中={1}\n", HFEMJJCELEG.ACFFPPEOJHM, HFEMJJCELEG.CNECFBGICBN);
		OLGPPDJJPGN.AppendFormat("消费预算档={0}条/帧 ({1})\n", HFEMJJCELEG.COJNNPHECAB, HFEMJJCELEG.PHIELACJCGM ? "loading抢排空档" : "常态档");
		OLGPPDJJPGN.AppendFormat("黑名单条数={0}", HFEMJJCELEG.JKBNGDLLLCF);
		foreach (string item in ODLCKPBJHJA)
		{
			OLGPPDJJPGN.Append('\n').Append("  ").Append(NAJLDHALIBC(item));
		}
		PHPFMAHCDGF = OLGPPDJJPGN.ToString();
	}

	private static string NGGNHPKMLOB(OALGMBHIEJB MOCNOCHBIGD)
	{
		return MOCNOCHBIGD switch
		{
			OALGMBHIEJB.Satisfied => "达标", 
			OALGMBHIEJB.SatisfiedWithFail => "失败剔除后达标", 
			OALGMBHIEJB.SoftTimeout => "软超时放行", 
			OALGMBHIEJB.Empty => "无条目直接完成", 
			_ => "-", 
		};
	}

	private static int FFLGOKHLMJP(GGANFELAHIP ACCGGGPIHAM, GGANFELAHIP FMDHHEJLPML)
	{
		int num = string.CompareOrdinal(HIEHGGOBGGJ(ACCGGGPIHAM.IGIDACAHJMJ), HIEHGGOBGGJ(FMDHHEJLPML.IGIDACAHJMJ));
		if (num == 0)
		{
			return string.CompareOrdinal(ACCGGGPIHAM.BELCOBHJFPH, FMDHHEJLPML.BELCOBHJFPH);
		}
		return num;
	}

	private static void JKHJBLPNDCH(string NKBLLIDEIHL, BKOHFBGDIGK CBJNHMPKKCN)
	{
		OLGPPDJJPGN.Append(NKBLLIDEIHL).Append(": ").Append(FEEAIKHELBE(CBJNHMPKKCN.BFNMHCFDELN));
		if (CBJNHMPKKCN.BFNMHCFDELN == DCHHBEAFFFB.None)
		{
			OLGPPDJJPGN.Append('\n');
			return;
		}
		OLGPPDJJPGN.AppendFormat("  条目={0}", CBJNHMPKKCN.CGGFJALHEJP);
		if (CBJNHMPKKCN.BFNMHCFDELN == DCHHBEAFFFB.InFlight)
		{
			OLGPPDJJPGN.AppendFormat("  已进行={0:F1}s\n", Time.realtimeSinceStartup - CBJNHMPKKCN.OLFFCCHBKAN);
		}
		else
		{
			OLGPPDJJPGN.AppendFormat("  耗时={0:F2}s  原因={1}\n", Mathf.Max(0f, CBJNHMPKKCN.CJJADMAPAMC - CBJNHMPKKCN.OLFFCCHBKAN), NGGNHPKMLOB(CBJNHMPKKCN.MAAHNFPPCKM));
		}
	}

	private void Update()
	{
		if (EnableAutoRefresh)
		{
			GBIJGDIPBEG += Time.unscaledDeltaTime;
			if (GBIJGDIPBEG >= 1f)
			{
				GBIJGDIPBEG = 0f;
				CPJBEGADIPP();
			}
		}
	}

	private void GEJCDLBCAGK()
	{
		CBCLCGLIMIH cBCLCGLIMIH = DMAIBPDOCDD.JPOHKHIBACO;
		if (cBCLCGLIMIH == null)
		{
			EMEPAMFDIKN = "池管理器未创建";
			FKCKCEBEONJ.Clear();
			return;
		}
		cBCLCGLIMIH.MKAFMGOINBI(DLLEFEGOHFA);
		DLLEFEGOHFA.Sort(EIOFEHPFAPA);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		FKCKCEBEONJ.Clear();
		OLGPPDJJPGN.Length = 0;
		string text = null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		foreach (GGANFELAHIP item in DLLEFEGOHFA)
		{
			string text2 = HIEHGGOBGGJ(item.IGIDACAHJMJ);
			if (text != text2)
			{
				BBPBDHMEAOK(text, num, num2, num3, num4);
				text = text2;
				num = 0;
				num2 = 0;
				num3 = 0;
				num4 = 0;
			}
			bool flag = item.DELPBENOOPJ <= 0f;
			num++;
			num2 += item.IMFMKLGPHBM;
			num3 += item.MNMOLEJFLEP;
			num5++;
			num6 += item.IMFMKLGPHBM;
			num7 += item.MNMOLEJFLEP;
			if (flag)
			{
				num4++;
				num8++;
			}
			FKCKCEBEONJ.Add(new PoolDetailRow
			{
				Policy = text2,
				Total = item.IMFMKLGPHBM,
				Use = item.MNMOLEJFLEP,
				IdleSec = ((item.FINFFHINGIE > 0f) ? (realtimeSinceStartup - item.FINFFHINGIE) : (-1f)),
				NeverSpawned = flag,
				Path = NAJLDHALIBC(item.BELCOBHJFPH)
			});
		}
		BBPBDHMEAOK(text, num, num2, num3, num4);
		OLGPPDJJPGN.AppendFormat("合计: 池={0}  实例={1}  在用={2}  从未Spawn={3}", num5, num6, num7, num8);
		EMEPAMFDIKN = ((num5 > 0) ? OLGPPDJJPGN.ToString() : "(无池)");
	}

	private void PIJKDHGJPIA()
	{
		CBCLCGLIMIH cBCLCGLIMIH = DMAIBPDOCDD.JPOHKHIBACO;
		if (cBCLCGLIMIH == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("池管理器未创建");
			return;
		}
		int num = cBCLCGLIMIH.NOEMGKGCGOF();
		PDOCNHDPILG.DLPJCGHFIBL($"闲置池巡检:释放 {num} 个池");
		CPJBEGADIPP();
	}

	public override string NFOHNMBCPAM()
	{
		return "预载观测";
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.加载与性能;
	}
}
