using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using UnityEngine;

namespace GF2.Audio.Debugger;

[DefaultExecutionOrder(-50)]
public sealed class AudioVisualizationLogSystem : MonoBehaviour
{
	public struct HLMHNDHHLJE
	{
		public int DONIJOKCEHD;

		public Vector3 MJKKFAGFKPA;

		public string EFAOABPGIJN;
	}

	public sealed class JPPBOBHPCDH
	{
		internal int DCNCKLOKFJM;

		internal DateTime JMJHACPDHCC;

		public void CIHOBLAFLGL()
		{
			if (DCNCKLOKFJM == 0)
			{
				DCNCKLOKFJM = 1;
				JMJHACPDHCC = DateTime.Now;
			}
		}

		public JPPBOBHPCDH()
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

	private readonly struct CJMMEMFBMNA(int MDLJCPCEJCM, int DMDHHKAKIGL) : IEquatable<CJMMEMFBMNA>
	{
		public readonly int MDLJCPCEJCM = MDLJCPCEJCM;

		public readonly int DMDHHKAKIGL = DMDHHKAKIGL;

		public bool Equals(CJMMEMFBMNA BPHHALPPCME)
		{
			if (MDLJCPCEJCM == BPHHALPPCME.MDLJCPCEJCM)
			{
				return DMDHHKAKIGL == BPHHALPPCME.DMDHHKAKIGL;
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is CJMMEMFBMNA bPHHALPPCME)
			{
				return Equals(bPHHALPPCME);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (MDLJCPCEJCM * 73856093) ^ (DMDHHKAKIGL * 19349663);
		}
	}

	private sealed class MGJDGKBEJNL
	{
		public readonly List<GENDPPPIGOC> FDHAKJMAHMA = new List<GENDPPPIGOC>(8);
	}

	private sealed class GGCKHOABFJP
	{
		public string EFAOABPGIJN;

		public JPPBOBHPCDH FLJLLILPOHI;

		public float PKBEPHKJPBN;

		public DateTime OIENEIDIJJJ;

		public int ECBCNGFNLMP;

		public bool DLINCLALPJI;

		public GGCKHOABFJP()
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

		public void GGMBBFPLMHH()
		{
			EFAOABPGIJN = null;
			FLJLLILPOHI = null;
			PKBEPHKJPBN = 0f;
			OIENEIDIJJJ = default;
			ECBCNGFNLMP = 0;
			DLINCLALPJI = false;
		}
	}

	private struct OJBLJJOEIDH
	{
		public string EFAOABPGIJN;

		public int CCFNJIAIHMB;

		public DateTime BKEGLBIKEPA;

		public int FFJILONBMHE;

		public bool ABNOFAKCFFC;
	}

	private sealed class JIJEABMBAGO
	{
		public int IHCHOJFOAAJ;

		public Transform NHFMCHKINND;

		public readonly List<GGCKHOABFJP> CMEGDKFJNDL = new List<GGCKHOABFJP>(8);

		public GENDPPPIGOC NLNIODAMACF;

		public Vector3 GBOFMHEFKJE;

		public bool AKJLFKDAOLK;

		public int IIMALCKKJEM;

		public bool MHFNPGBPCKJ;

		public DateTime BFDGGOGAOBD;

		public void GGMBBFPLMHH()
		{
			IHCHOJFOAAJ = 0;
			NHFMCHKINND = null;
			NLNIODAMACF = null;
			GBOFMHEFKJE = default;
			AKJLFKDAOLK = false;
			IIMALCKKJEM = 0;
			MHFNPGBPCKJ = false;
			CMEGDKFJNDL.Clear();
			BFDGGOGAOBD = DateTime.Now;
		}
	}

	private sealed class GENDPPPIGOC
	{
		[CompilerGenerated]
		private int ENKOHPAHDIL__BackingField;

		public bool MHFNPGBPCKJ;

		public readonly List<JIJEABMBAGO> FPIDHNENFLG = new List<JIJEABMBAGO>(8);

		public Vector3 BFJLIJLCNDM;

		public Vector3 FCLPEIDALNM;

		public string EHBGIHNGOPD;

		public bool AKJLFKDAOLK;

		public bool DJGMIAJGBCB;

		public int AAALOBBBBCD;

		public CJMMEMFBMNA OKCGFJOJLED;

		public bool KAKPLHFKJLD;

		public DateTime DBFJLFDGNCD;

		public int IHCHOJFOAAJ
		{
			[CompilerGenerated]
			get
			{
				return ENKOHPAHDIL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ENKOHPAHDIL__BackingField = value;
			}
		}

		internal void FNOENKPNKHI(int NECKPKCEBJM)
		{
			IHCHOJFOAAJ = NECKPKCEBJM;
			MHFNPGBPCKJ = true;
		}

		public void GGMBBFPLMHH()
		{
			IHCHOJFOAAJ = 0;
			BFJLIJLCNDM = (FCLPEIDALNM = default);
			EHBGIHNGOPD = string.Empty;
			AKJLFKDAOLK = false;
			DJGMIAJGBCB = false;
			AAALOBBBBCD = 0;
			OKCGFJOJLED = default;
			FPIDHNENFLG.Clear();
			KAKPLHFKJLD = false;
			DBFJLFDGNCD = DateTime.Now;
			MHFNPGBPCKJ = false;
		}
	}

	private static class NENKNCKIJNF<T> where T : class, new()
	{
		private static readonly Stack<T> ILNNHDBMNMF = new Stack<T>(64);

		public static void MGBABOEPEIH(T BPNAMLNEDMJ)
		{
			(BPNAMLNEDMJ as GENDPPPIGOC)?.GGMBBFPLMHH();
			(BPNAMLNEDMJ as JIJEABMBAGO)?.GGMBBFPLMHH();
			(BPNAMLNEDMJ as GGCKHOABFJP)?.GGMBBFPLMHH();
			ILNNHDBMNMF.Push(BPNAMLNEDMJ);
		}

		public static T GMBACJEEACH()
		{
			if (ILNNHDBMNMF.Count <= 0)
			{
				return new T();
			}
			return ILNNHDBMNMF.Pop();
		}
	}

	private static class EMCIMNNGADJ
	{
		private static readonly Stack<StringBuilder> ILNNHDBMNMF = new Stack<StringBuilder>(32);

		public static StringBuilder GMBACJEEACH(int LADEAMDNBOM = 256)
		{
			if (ILNNHDBMNMF.Count == 0)
			{
				return new StringBuilder(LADEAMDNBOM);
			}
			StringBuilder stringBuilder = ILNNHDBMNMF.Pop();
			stringBuilder.Clear();
			return stringBuilder;
		}

		public static void GCOIBHGFMOC(StringBuilder FMDHHEJLPML)
		{
			if (FMDHHEJLPML.Capacity > 4096)
			{
				FMDHHEJLPML.Capacity = 4096;
			}
			ILNNHDBMNMF.Push(FMDHHEJLPML);
		}
	}

	private sealed class BKBJKBDJCNJ
	{
		public readonly Dictionary<string, int> PGBOJOIBNEE = new Dictionary<string, int>(8);

		public readonly List<string> CJNEODFGAGP = new List<string>(8);

		public void NIJCKENBIHJ()
		{
			PGBOJOIBNEE.Clear();
			CJNEODFGAGP.Clear();
		}
	}

	private static class KBOPFDEKANI
	{
		private static readonly Stack<BKBJKBDJCNJ> ILNNHDBMNMF = new Stack<BKBJKBDJCNJ>(32);

		public static void GCOIBHGFMOC(BKBJKBDJCNJ GGJHPICOAOI)
		{
			GGJHPICOAOI.NIJCKENBIHJ();
			ILNNHDBMNMF.Push(GGJHPICOAOI);
		}

		public static BKBJKBDJCNJ GMBACJEEACH()
		{
			if (ILNNHDBMNMF.Count <= 0)
			{
				return new BKBJKBDJCNJ();
			}
			return ILNNHDBMNMF.Pop();
		}
	}

	[CompilerGenerated]
	private static AudioVisualizationLogSystem DHBKPJJECND__BackingField;

	[Header("距离参数（米）")]
	public float JoinDistance = 0.8f;

	public float LeaveDistance = 1.2f;

	public float MergeDistance = 0.65f;

	[Header("锚点与文本")]
	[Tooltip("（兼容字段）不再使用，仅保留以避免序列化报错")]
	[Range(0f, 1f)]
	public float AnchorLerp = 0.2f;

	[Tooltip("锚点最小移动阈值（小于此位移不触发UI更新）")]
	public float AnchorDirtyThreshold = 0.03f;

	[Tooltip("每个来源最多同时保留的未过期日志条数（超出则丢弃最早的）")]
	public int MaxLinesPerSource = 20;

	[Tooltip("单行最大字符数（截断）")]
	public int MaxCharsPerLine = 120;

	[Tooltip("网格大小（米），建议接近 JoinDistance")]
	public float GridCellSize = 1f;

	[Header("文本拼接")]
	[Tooltip("相同日志数量后缀，呈现为：<文本> + CountSuffix + N")]
	public string CountSuffix = " x";

	[Tooltip("为 true 时，无文本的组不会参与近邻查找与组合并")]
	[Header("静默参与策略 / 回收")]
	public bool IgnoreSilentInSpatial = true;

	[Tooltip("当组在此秒数内持续没有可显示文本，且所有来源都没有任何日志时，自动销毁该组；<=0 关闭回收")]
	public float SilentCullSeconds = 1f;

	[Tooltip("来源在无任何日志时的回收等待秒数；=0 立即回收；<0 关闭来源回收")]
	public float SourceSilentCullSeconds;

	private Dictionary<int, GENDPPPIGOC> NCOEGFOBNGI;

	private Dictionary<int, JIJEABMBAGO> GGLBCLEDMLO;

	private Dictionary<CJMMEMFBMNA, MGJDGKBEJNL> AIFEGFNAIOI;

	private List<int> GBBFDBNGPMC;

	private List<GENDPPPIGOC> DCGMDCEDKIA;

	private List<JIJEABMBAGO> BMFDKJKEMJC;

	private readonly List<MGJDGKBEJNL> HEJPFLFJMLJ = new List<MGJDGKBEJNL>(9);

	private static int NJOCJMGBEDL = 1;

	private static int JKFCJCLIPBI = 1;

	private static int GPEAFLAPCNK = 1;

	public static AudioVisualizationLogSystem IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	private static void HMFPJHALECA(GENDPPPIGOC JLFPBEAAJPL)
	{
		if (JLFPBEAAJPL != null && !(IMEHFOJFKKB == null) && !JLFPBEAAJPL.DJGMIAJGBCB)
		{
			JLFPBEAAJPL.DJGMIAJGBCB = true;
			IMEHFOJFKKB.GBBFDBNGPMC.Add(JLFPBEAAJPL.IHCHOJFOAAJ);
		}
	}

	private static void HMACJHMDOGG(GENDPPPIGOC JLFPBEAAJPL, JIJEABMBAGO ILNNHDBMNMF)
	{
		if (JLFPBEAAJPL == null)
		{
			ILNNHDBMNMF.NLNIODAMACF = null;
			return;
		}
		bool flag = false;
		for (int i = 0; i < JLFPBEAAJPL.FPIDHNENFLG.Count; i++)
		{
			if (JLFPBEAAJPL.FPIDHNENFLG.get_Item(i) == ILNNHDBMNMF)
			{
				int index = JLFPBEAAJPL.FPIDHNENFLG.Count - 1;
				JLFPBEAAJPL.FPIDHNENFLG.set_Item(i, JLFPBEAAJPL.FPIDHNENFLG.get_Item(index));
				JLFPBEAAJPL.FPIDHNENFLG.RemoveAt(index);
				JLFPBEAAJPL.AKJLFKDAOLK = true;
				HMFPJHALECA(JLFPBEAAJPL);
				flag = true;
				break;
			}
		}
		if (JLFPBEAAJPL.AAALOBBBBCD == ILNNHDBMNMF.IHCHOJFOAAJ)
		{
			JLFPBEAAJPL.AAALOBBBBCD = 0;
		}
		ILNNHDBMNMF.NLNIODAMACF = null;
		if (flag && JLFPBEAAJPL.FPIDHNENFLG.Count == 0)
		{
			IMEHFOJFKKB.MCIEIAKJCGG(JLFPBEAAJPL);
		}
	}

	private static void GBPODIDMGEJ(GENDPPPIGOC JLFPBEAAJPL, JIJEABMBAGO ILNNHDBMNMF)
	{
		for (int i = 0; i < JLFPBEAAJPL.FPIDHNENFLG.Count; i++)
		{
			if (JLFPBEAAJPL.FPIDHNENFLG.get_Item(i) == ILNNHDBMNMF)
			{
				return;
			}
		}
		JLFPBEAAJPL.FPIDHNENFLG.Add(ILNNHDBMNMF);
		ILNNHDBMNMF.NLNIODAMACF = JLFPBEAAJPL;
		JLFPBEAAJPL.AKJLFKDAOLK = true;
		HMFPJHALECA(JLFPBEAAJPL);
		if (JLFPBEAAJPL.AAALOBBBBCD == 0 && ILNNHDBMNMF.NHFMCHKINND != null)
		{
			JLFPBEAAJPL.AAALOBBBBCD = ILNNHDBMNMF.IHCHOJFOAAJ;
		}
	}

	private void EKAGMPJPGGO(GENDPPPIGOC JLFPBEAAJPL, CJMMEMFBMNA LJGKFADENMI)
	{
		if (AIFEGFNAIOI.TryGetValue(JLFPBEAAJPL.OKCGFJOJLED, out var value))
		{
			List<GENDPPPIGOC> fDHAKJMAHMA = value.FDHAKJMAHMA;
			for (int i = 0; i < fDHAKJMAHMA.Count; i++)
			{
				if (fDHAKJMAHMA.get_Item(i) == JLFPBEAAJPL)
				{
					int index = fDHAKJMAHMA.Count - 1;
					fDHAKJMAHMA.set_Item(i, fDHAKJMAHMA.get_Item(index));
					fDHAKJMAHMA.RemoveAt(index);
					break;
				}
			}
		}
		EELJMFOEBHK(LJGKFADENMI).FDHAKJMAHMA.Add(JLFPBEAAJPL);
		JLFPBEAAJPL.OKCGFJOJLED = LJGKFADENMI;
	}

	private void MCIEIAKJCGG(GENDPPPIGOC JLFPBEAAJPL)
	{
		if (JLFPBEAAJPL == null || !JLFPBEAAJPL.MHFNPGBPCKJ)
		{
			return;
		}
		if (AIFEGFNAIOI.TryGetValue(JLFPBEAAJPL.OKCGFJOJLED, out var value))
		{
			List<GENDPPPIGOC> fDHAKJMAHMA = value.FDHAKJMAHMA;
			for (int i = 0; i < fDHAKJMAHMA.Count; i++)
			{
				if (fDHAKJMAHMA.get_Item(i) == JLFPBEAAJPL)
				{
					int index = fDHAKJMAHMA.Count - 1;
					fDHAKJMAHMA.set_Item(i, fDHAKJMAHMA.get_Item(index));
					fDHAKJMAHMA.RemoveAt(index);
					break;
				}
			}
		}
		NCOEGFOBNGI.Remove(JLFPBEAAJPL.IHCHOJFOAAJ);
		NENKNCKIJNF<GENDPPPIGOC>.MGBABOEPEIH(JLFPBEAAJPL);
	}

	private static JIJEABMBAGO BKFHOIGMHIH(GENDPPPIGOC JLFPBEAAJPL, int JCHOMONDHAK)
	{
		if (JCHOMONDHAK == 0)
		{
			return null;
		}
		for (int i = 0; i < JLFPBEAAJPL.FPIDHNENFLG.Count; i++)
		{
			if (JLFPBEAAJPL.FPIDHNENFLG.get_Item(i).IHCHOJFOAAJ == JCHOMONDHAK)
			{
				return JLFPBEAAJPL.FPIDHNENFLG.get_Item(i);
			}
		}
		return null;
	}

	public void PJNNBOINLKD(List<HLMHNDHHLJE> KECPAHCJPGA)
	{
		if (KECPAHCJPGA == null)
		{
			return;
		}
		KECPAHCJPGA.Clear();
		for (int i = 0; i < GBBFDBNGPMC.Count; i++)
		{
			int key = GBBFDBNGPMC.get_Item(i);
			if (NCOEGFOBNGI.TryGetValue(key, out var value))
			{
				KECPAHCJPGA.Add(new HLMHNDHHLJE
				{
					DONIJOKCEHD = value.IHCHOJFOAAJ,
					MJKKFAGFKPA = value.FCLPEIDALNM,
					EFAOABPGIJN = value.EHBGIHNGOPD
				});
				value.DJGMIAJGBCB = false;
			}
		}
		GBBFDBNGPMC.Clear();
	}

	public static void GFKKCOMKIPE(Transform NHFMCHKINND)
	{
		if (NHFMCHKINND == null || IMEHFOJFKKB == null)
		{
			return;
		}
		int instanceID = NHFMCHKINND.gameObject.GetInstanceID();
		if (IMEHFOJFKKB.GGLBCLEDMLO.TryGetValue(instanceID, out var value))
		{
			if (value.NLNIODAMACF != null)
			{
				HMACJHMDOGG(value.NLNIODAMACF, value);
			}
			IMEHFOJFKKB.GGLBCLEDMLO.Remove(instanceID);
			NENKNCKIJNF<JIJEABMBAGO>.MGBABOEPEIH(value);
		}
	}

	private void OnDestroy()
	{
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
		NCOEGFOBNGI?.Clear();
		GGLBCLEDMLO?.Clear();
		AIFEGFNAIOI?.Clear();
		GBBFDBNGPMC?.Clear();
	}

	private MGJDGKBEJNL EELJMFOEBHK(CJMMEMFBMNA JJHIEGJDPCP)
	{
		if (!AIFEGFNAIOI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = new MGJDGKBEJNL();
			AIFEGFNAIOI.Add(JJHIEGJDPCP, value);
		}
		return value;
	}

	private CJMMEMFBMNA NLCAGAIONHG(Vector3 DDBNFLMJGFC)
	{
		float num = 1f / Mathf.Max(0.0001f, GridCellSize);
		int mDLJCPCEJCM = Mathf.FloorToInt(DDBNFLMJGFC.x * num);
		int dMDHHKAKIGL = Mathf.FloorToInt(DDBNFLMJGFC.z * num);
		return new CJMMEMFBMNA(mDLJCPCEJCM, dMDHHKAKIGL);
	}

	private void Update()
	{
		DateTime now = DateTime.Now;
		BMFDKJKEMJC.Clear();
		foreach (KeyValuePair<int, JIJEABMBAGO> item in GGLBCLEDMLO)
		{
			BMFDKJKEMJC.Add(item.Value);
		}
		for (int i = 0; i < BMFDKJKEMJC.Count; i++)
		{
			JIJEABMBAGO jIJEABMBAGO = BMFDKJKEMJC.get_Item(i);
			if (jIJEABMBAGO.NHFMCHKINND == null)
			{
				if (jIJEABMBAGO.NLNIODAMACF != null)
				{
					HMACJHMDOGG(jIJEABMBAGO.NLNIODAMACF, jIJEABMBAGO);
				}
				GGLBCLEDMLO.Remove(jIJEABMBAGO.IHCHOJFOAAJ);
				NENKNCKIJNF<JIJEABMBAGO>.MGBABOEPEIH(jIJEABMBAGO);
			}
		}
		BMFDKJKEMJC.Clear();
		foreach (KeyValuePair<int, JIJEABMBAGO> item2 in GGLBCLEDMLO)
		{
			BMFDKJKEMJC.Add(item2.Value);
		}
		for (int j = 0; j < BMFDKJKEMJC.Count; j++)
		{
			JIJEABMBAGO jIJEABMBAGO2 = BMFDKJKEMJC.get_Item(j);
			if (jIJEABMBAGO2.CMEGDKFJNDL.Count == 0)
			{
				continue;
			}
			int num = 0;
			for (int k = 0; k < jIJEABMBAGO2.CMEGDKFJNDL.Count; k++)
			{
				GGCKHOABFJP gGCKHOABFJP = jIJEABMBAGO2.CMEGDKFJNDL.get_Item(k);
				bool flag = true;
				JPPBOBHPCDH fLJLLILPOHI = gGCKHOABFJP.FLJLLILPOHI;
				if (fLJLLILPOHI != null)
				{
					if (fLJLLILPOHI.DCNCKLOKFJM == 1 && now >= fLJLLILPOHI.JMJHACPDHCC.AddSeconds(gGCKHOABFJP.PKBEPHKJPBN))
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					bool flag2 = fLJLLILPOHI != null && fLJLLILPOHI.DCNCKLOKFJM == 1;
					if (flag2 != gGCKHOABFJP.DLINCLALPJI)
					{
						gGCKHOABFJP.DLINCLALPJI = flag2;
						jIJEABMBAGO2.AKJLFKDAOLK = true;
						if (jIJEABMBAGO2.NLNIODAMACF != null)
						{
							jIJEABMBAGO2.NLNIODAMACF.AKJLFKDAOLK = true;
							HMFPJHALECA(jIJEABMBAGO2.NLNIODAMACF);
						}
					}
					if (num != k)
					{
						jIJEABMBAGO2.CMEGDKFJNDL.set_Item(num, gGCKHOABFJP);
					}
					num++;
				}
				else
				{
					NENKNCKIJNF<GGCKHOABFJP>.MGBABOEPEIH(gGCKHOABFJP);
				}
			}
			if (num != jIJEABMBAGO2.CMEGDKFJNDL.Count)
			{
				jIJEABMBAGO2.CMEGDKFJNDL.RemoveRange(num, jIJEABMBAGO2.CMEGDKFJNDL.Count - num);
				jIJEABMBAGO2.AKJLFKDAOLK = true;
				if (jIJEABMBAGO2.CMEGDKFJNDL.Count == 0)
				{
					jIJEABMBAGO2.BFDGGOGAOBD = now;
				}
				if (jIJEABMBAGO2.NLNIODAMACF != null)
				{
					jIJEABMBAGO2.NLNIODAMACF.AKJLFKDAOLK = true;
					HMFPJHALECA(jIJEABMBAGO2.NLNIODAMACF);
				}
			}
		}
		if (SourceSilentCullSeconds >= 0f)
		{
			for (int l = 0; l < BMFDKJKEMJC.Count; l++)
			{
				JIJEABMBAGO jIJEABMBAGO3 = BMFDKJKEMJC.get_Item(l);
				if (jIJEABMBAGO3.MHFNPGBPCKJ && !(jIJEABMBAGO3.NHFMCHKINND == null) && jIJEABMBAGO3.CMEGDKFJNDL.Count <= 0 && (!(SourceSilentCullSeconds > 0f) || !((now - jIJEABMBAGO3.BFDGGOGAOBD).TotalSeconds < (double)SourceSilentCullSeconds)))
				{
					if (jIJEABMBAGO3.NLNIODAMACF != null)
					{
						HMACJHMDOGG(jIJEABMBAGO3.NLNIODAMACF, jIJEABMBAGO3);
					}
					GGLBCLEDMLO.Remove(jIJEABMBAGO3.IHCHOJFOAAJ);
					NENKNCKIJNF<JIJEABMBAGO>.MGBABOEPEIH(jIJEABMBAGO3);
				}
			}
		}
		for (int m = 0; m < BMFDKJKEMJC.Count; m++)
		{
			JIJEABMBAGO jIJEABMBAGO4 = BMFDKJKEMJC.get_Item(m);
			if (!jIJEABMBAGO4.MHFNPGBPCKJ || jIJEABMBAGO4.NHFMCHKINND == null)
			{
				continue;
			}
			Vector3 vector = (jIJEABMBAGO4.GBOFMHEFKJE = JJEECHLHAFL(jIJEABMBAGO4.NHFMCHKINND.position));
			GENDPPPIGOC nLNIODAMACF = jIJEABMBAGO4.NLNIODAMACF;
			if (nLNIODAMACF == null)
			{
				GENDPPPIGOC gENDPPPIGOC = MJGEEEFMEJM(vector, Mathf.Max(JoinDistance, MergeDistance), MBJDOACDFBE: true);
				if (gENDPPPIGOC == null)
				{
					nLNIODAMACF = FKMOGFGLOJA(vector, jIJEABMBAGO4);
					GBPODIDMGEJ(nLNIODAMACF, jIJEABMBAGO4);
				}
				else
				{
					GBPODIDMGEJ(gENDPPPIGOC, jIJEABMBAGO4);
				}
			}
			else if (BNGNLEDKAAL(vector, nLNIODAMACF.BFJLIJLCNDM) > LeaveDistance)
			{
				float dJLFBHABHCG = Mathf.Max(JoinDistance, MergeDistance);
				GENDPPPIGOC gENDPPPIGOC2 = MJGEEEFMEJM(vector, dJLFBHABHCG, MBJDOACDFBE: true);
				if (gENDPPPIGOC2 == null)
				{
					IKMHGELJKIB(jIJEABMBAGO4, FKMOGFGLOJA(vector, jIJEABMBAGO4));
				}
				else if (gENDPPPIGOC2 != nLNIODAMACF)
				{
					IKMHGELJKIB(jIJEABMBAGO4, gENDPPPIGOC2);
				}
			}
		}
		DCGMDCEDKIA.Clear();
		foreach (KeyValuePair<int, GENDPPPIGOC> item3 in NCOEGFOBNGI)
		{
			DCGMDCEDKIA.Add(item3.Value);
		}
		for (int n = 0; n < DCGMDCEDKIA.Count; n++)
		{
			GENDPPPIGOC gENDPPPIGOC3 = DCGMDCEDKIA.get_Item(n);
			if (!gENDPPPIGOC3.MHFNPGBPCKJ || gENDPPPIGOC3.FPIDHNENFLG.Count == 0 || (IgnoreSilentInSpatial && !gENDPPPIGOC3.KAKPLHFKJLD && !gENDPPPIGOC3.AKJLFKDAOLK))
			{
				continue;
			}
			List<MGJDGKBEJNL> list = GHFDDGPEOAI(gENDPPPIGOC3.OKCGFJOJLED, MergeDistance);
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				List<GENDPPPIGOC> fDHAKJMAHMA = list.get_Item(num2).FDHAKJMAHMA;
				for (int num3 = 0; num3 < fDHAKJMAHMA.Count; num3++)
				{
					GENDPPPIGOC gENDPPPIGOC4 = fDHAKJMAHMA.get_Item(num3);
					if (gENDPPPIGOC4 != gENDPPPIGOC3 && gENDPPPIGOC4.IHCHOJFOAAJ >= gENDPPPIGOC3.IHCHOJFOAAJ && gENDPPPIGOC4.MHFNPGBPCKJ && gENDPPPIGOC4.FPIDHNENFLG.Count != 0 && (!IgnoreSilentInSpatial || gENDPPPIGOC4.KAKPLHFKJLD || gENDPPPIGOC4.AKJLFKDAOLK) && BNGNLEDKAAL(gENDPPPIGOC3.BFJLIJLCNDM, gENDPPPIGOC4.BFJLIJLCNDM) <= MergeDistance)
					{
						DDIPOEHNHJF(gENDPPPIGOC3, gENDPPPIGOC4);
					}
				}
			}
		}
		for (int num4 = 0; num4 < DCGMDCEDKIA.Count; num4++)
		{
			GENDPPPIGOC gENDPPPIGOC5 = DCGMDCEDKIA.get_Item(num4);
			if (!gENDPPPIGOC5.MHFNPGBPCKJ)
			{
				continue;
			}
			if (gENDPPPIGOC5.FPIDHNENFLG.Count == 0)
			{
				MCIEIAKJCGG(gENDPPPIGOC5);
				continue;
			}
			JIJEABMBAGO jIJEABMBAGO5 = BKFHOIGMHIH(gENDPPPIGOC5, gENDPPPIGOC5.AAALOBBBBCD);
			if (jIJEABMBAGO5 == null || jIJEABMBAGO5.NHFMCHKINND == null)
			{
				int num5 = int.MinValue;
				for (int num6 = 0; num6 < gENDPPPIGOC5.FPIDHNENFLG.Count; num6++)
				{
					JIJEABMBAGO jIJEABMBAGO6 = gENDPPPIGOC5.FPIDHNENFLG.get_Item(num6);
					if (jIJEABMBAGO6.MHFNPGBPCKJ && !(jIJEABMBAGO6.NHFMCHKINND == null) && jIJEABMBAGO6.IIMALCKKJEM > num5)
					{
						num5 = jIJEABMBAGO6.IIMALCKKJEM;
						jIJEABMBAGO5 = jIJEABMBAGO6;
					}
				}
				gENDPPPIGOC5.AAALOBBBBCD = jIJEABMBAGO5?.IHCHOJFOAAJ ?? 0;
			}
			Vector3 vector2 = gENDPPPIGOC5.BFJLIJLCNDM;
			if (jIJEABMBAGO5 != null && jIJEABMBAGO5.NHFMCHKINND != null)
			{
				vector2 = JJEECHLHAFL(jIJEABMBAGO5.NHFMCHKINND.position);
			}
			bool flag3 = BNGNLEDKAAL(vector2, gENDPPPIGOC5.FCLPEIDALNM) >= AnchorDirtyThreshold;
			gENDPPPIGOC5.BFJLIJLCNDM = vector2;
			CJMMEMFBMNA lJGKFADENMI = NLCAGAIONHG(vector2);
			if (lJGKFADENMI.MDLJCPCEJCM != gENDPPPIGOC5.OKCGFJOJLED.MDLJCPCEJCM || lJGKFADENMI.DMDHHKAKIGL != gENDPPPIGOC5.OKCGFJOJLED.DMDHHKAKIGL)
			{
				EKAGMPJPGGO(gENDPPPIGOC5, lJGKFADENMI);
				flag3 = true;
			}
			if (gENDPPPIGOC5.AKJLFKDAOLK)
			{
				AHHELDJNHAP(gENDPPPIGOC5, now);
				flag3 = true;
			}
			if (flag3)
			{
				gENDPPPIGOC5.FCLPEIDALNM = gENDPPPIGOC5.BFJLIJLCNDM;
				HMFPJHALECA(gENDPPPIGOC5);
			}
			if (!(SilentCullSeconds > 0f) || gENDPPPIGOC5.KAKPLHFKJLD)
			{
				continue;
			}
			bool flag4 = true;
			for (int num7 = 0; num7 < gENDPPPIGOC5.FPIDHNENFLG.Count; num7++)
			{
				if (gENDPPPIGOC5.FPIDHNENFLG.get_Item(num7).CMEGDKFJNDL.Count > 0)
				{
					flag4 = false;
					break;
				}
			}
			if (flag4 && (now - gENDPPPIGOC5.DBFJLFDGNCD).TotalSeconds > (double)SilentCullSeconds)
			{
				MCIEIAKJCGG(gENDPPPIGOC5);
			}
		}
	}

	private void AHHELDJNHAP(GENDPPPIGOC JLFPBEAAJPL, DateTime NPCCFMGCDCI)
	{
		Dictionary<string, OJBLJJOEIDH> dictionary = new Dictionary<string, OJBLJJOEIDH>(8);
		Dictionary<string, OJBLJJOEIDH> dictionary2 = new Dictionary<string, OJBLJJOEIDH>(8);
		for (int i = 0; i < JLFPBEAAJPL.FPIDHNENFLG.Count; i++)
		{
			JIJEABMBAGO jIJEABMBAGO = JLFPBEAAJPL.FPIDHNENFLG.get_Item(i);
			for (int j = 0; j < jIJEABMBAGO.CMEGDKFJNDL.Count; j++)
			{
				GGCKHOABFJP gGCKHOABFJP = jIJEABMBAGO.CMEGDKFJNDL.get_Item(j);
				bool dLINCLALPJI = gGCKHOABFJP.DLINCLALPJI;
				Dictionary<string, OJBLJJOEIDH> dictionary3 = (dLINCLALPJI ? dictionary2 : dictionary);
				if (!dictionary3.TryGetValue(gGCKHOABFJP.EFAOABPGIJN, out var value))
				{
					value.EFAOABPGIJN = gGCKHOABFJP.EFAOABPGIJN;
					value.CCFNJIAIHMB = 1;
					value.BKEGLBIKEPA = gGCKHOABFJP.OIENEIDIJJJ;
					value.FFJILONBMHE = gGCKHOABFJP.ECBCNGFNLMP;
					value.ABNOFAKCFFC = dLINCLALPJI;
				}
				else
				{
					value.CCFNJIAIHMB++;
				}
				dictionary3.set_Item(gGCKHOABFJP.EFAOABPGIJN, value);
			}
			jIJEABMBAGO.AKJLFKDAOLK = false;
		}
		List<OJBLJJOEIDH> list = new List<OJBLJJOEIDH>(dictionary2.Count);
		foreach (KeyValuePair<string, OJBLJJOEIDH> item in dictionary2)
		{
			list.Add(item.Value);
		}
		list.Sort((OJBLJJOEIDH a, OJBLJJOEIDH b) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000e: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
		List<OJBLJJOEIDH> list2 = new List<OJBLJJOEIDH>(dictionary.Count);
		foreach (KeyValuePair<string, OJBLJJOEIDH> item2 in dictionary)
		{
			list2.Add(item2.Value);
		}
		list2.Sort((OJBLJJOEIDH a, OJBLJJOEIDH b) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000e: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
		StringBuilder stringBuilder = EMCIMNNGADJ.GMBACJEEACH();
		for (int num = 0; num < list.Count; num++)
		{
			OJBLJJOEIDH oJBLJJOEIDH = list.get_Item(num);
			stringBuilder.Append("<color=#808080>");
			stringBuilder.Append(oJBLJJOEIDH.EFAOABPGIJN);
			if (oJBLJJOEIDH.CCFNJIAIHMB > 1)
			{
				stringBuilder.Append("<color=orange>").Append(CountSuffix).Append(oJBLJJOEIDH.CCFNJIAIHMB)
					.Append("</color>");
			}
			stringBuilder.Append("</color>");
			if (num != list.Count - 1 || list2.Count > 0)
			{
				stringBuilder.Append('\n');
			}
		}
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			OJBLJJOEIDH oJBLJJOEIDH2 = list2.get_Item(num2);
			stringBuilder.Append(oJBLJJOEIDH2.EFAOABPGIJN);
			if (oJBLJJOEIDH2.CCFNJIAIHMB > 1)
			{
				stringBuilder.Append("<color=orange>").Append(CountSuffix).Append(oJBLJJOEIDH2.CCFNJIAIHMB)
					.Append("</color>");
			}
			if (num2 != list2.Count - 1)
			{
				stringBuilder.Append('\n');
			}
		}
		JLFPBEAAJPL.EHBGIHNGOPD = stringBuilder.ToString();
		EMCIMNNGADJ.GCOIBHGFMOC(stringBuilder);
		JLFPBEAAJPL.AKJLFKDAOLK = false;
		JLFPBEAAJPL.KAKPLHFKJLD = list2.Count + list.Count > 0;
		if (JLFPBEAAJPL.KAKPLHFKJLD)
		{
			JLFPBEAAJPL.DBFJLFDGNCD = NPCCFMGCDCI;
		}
	}

	private List<MGJDGKBEJNL> GHFDDGPEOAI(CJMMEMFBMNA JJHIEGJDPCP, float KKLLNAOJDIL)
	{
		HEJPFLFJMLJ.Clear();
		float num = Mathf.Max(0.0001f, GridCellSize);
		int num2 = Mathf.Max(1, Mathf.CeilToInt(KKLLNAOJDIL / num));
		for (int i = -num2; i <= num2; i++)
		{
			for (int j = -num2; j <= num2; j++)
			{
				CJMMEMFBMNA key = new CJMMEMFBMNA(JJHIEGJDPCP.MDLJCPCEJCM + j, JJHIEGJDPCP.DMDHHKAKIGL + i);
				if (AIFEGFNAIOI.TryGetValue(key, out var value))
				{
					HEJPFLFJMLJ.Add(value);
				}
			}
		}
		return HEJPFLFJMLJ;
	}

	public void MCJFKEJFAGM(List<HLMHNDHHLJE> KECPAHCJPGA, bool IFAADDNOCHE = true)
	{
		if (KECPAHCJPGA == null)
		{
			return;
		}
		KECPAHCJPGA.Clear();
		foreach (KeyValuePair<int, GENDPPPIGOC> item in NCOEGFOBNGI)
		{
			GENDPPPIGOC value = item.Value;
			if (value.FPIDHNENFLG.Count != 0 && (!IFAADDNOCHE || value.KAKPLHFKJLD))
			{
				KECPAHCJPGA.Add(new HLMHNDHHLJE
				{
					DONIJOKCEHD = value.IHCHOJFOAAJ,
					MJKKFAGFKPA = value.BFJLIJLCNDM,
					EFAOABPGIJN = value.EHBGIHNGOPD
				});
			}
		}
	}

	public void FPIELKIGAEB(List<int> OGFBNDOECKG, bool IFAADDNOCHE = true)
	{
		if (OGFBNDOECKG == null)
		{
			return;
		}
		OGFBNDOECKG.Clear();
		foreach (KeyValuePair<int, GENDPPPIGOC> item in NCOEGFOBNGI)
		{
			GENDPPPIGOC value = item.Value;
			if (value.FPIDHNENFLG.Count != 0 && (!IFAADDNOCHE || value.KAKPLHFKJLD))
			{
				OGFBNDOECKG.Add(value.IHCHOJFOAAJ);
			}
		}
	}

	private void DDIPOEHNHJF(GENDPPPIGOC PNMOHFNFIJN, GENDPPPIGOC OLCDEOBLNGD)
	{
		if (PNMOHFNFIJN != null && OLCDEOBLNGD != null && PNMOHFNFIJN != OLCDEOBLNGD)
		{
			for (int i = 0; i < OLCDEOBLNGD.FPIDHNENFLG.Count; i++)
			{
				JIJEABMBAGO jIJEABMBAGO = OLCDEOBLNGD.FPIDHNENFLG.get_Item(i);
				jIJEABMBAGO.NLNIODAMACF = PNMOHFNFIJN;
				PNMOHFNFIJN.FPIDHNENFLG.Add(jIJEABMBAGO);
			}
			PNMOHFNFIJN.AKJLFKDAOLK = true;
			HMFPJHALECA(PNMOHFNFIJN);
			MCIEIAKJCGG(OLCDEOBLNGD);
		}
	}

	private static void IKMHGELJKIB(JIJEABMBAGO ILNNHDBMNMF, GENDPPPIGOC OGGHJNJAKPD)
	{
		GENDPPPIGOC nLNIODAMACF = ILNNHDBMNMF.NLNIODAMACF;
		if (nLNIODAMACF != OGGHJNJAKPD)
		{
			HMACJHMDOGG(nLNIODAMACF, ILNNHDBMNMF);
			GBPODIDMGEJ(OGGHJNJAKPD, ILNNHDBMNMF);
		}
	}

	public static void GMOOIANMGDI(Transform NHFMCHKINND)
	{
		if (!(NHFMCHKINND == null) && !(IMEHFOJFKKB == null))
		{
			int instanceID = NHFMCHKINND.gameObject.GetInstanceID();
			if (!IMEHFOJFKKB.GGLBCLEDMLO.TryGetValue(instanceID, out var value))
			{
				value = NENKNCKIJNF<JIJEABMBAGO>.GMBACJEEACH();
				value.IHCHOJFOAAJ = instanceID;
				value.NHFMCHKINND = NHFMCHKINND;
				value.MHFNPGBPCKJ = true;
				value.GBOFMHEFKJE = JJEECHLHAFL(NHFMCHKINND.position);
				value.IIMALCKKJEM = JKFCJCLIPBI++;
				IMEHFOJFKKB.GGLBCLEDMLO.Add(instanceID, value);
			}
			else
			{
				value.MHFNPGBPCKJ = true;
			}
		}
	}

	private static Vector3 JJEECHLHAFL(Vector3 PDHMIFOADMN)
	{
		return new Vector3(PDHMIFOADMN.x, 0f, PDHMIFOADMN.z);
	}

	public bool HJNEDLDDOJD(int DONIJOKCEHD, out Vector3 MJKKFAGFKPA)
	{
		if (NCOEGFOBNGI.TryGetValue(DONIJOKCEHD, out var value))
		{
			MJKKFAGFKPA = value.BFJLIJLCNDM;
			return true;
		}
		MJKKFAGFKPA = default;
		return false;
	}

	private GENDPPPIGOC FKMOGFGLOJA(Vector3 DDBNFLMJGFC, JIJEABMBAGO ABDELDOGCIC)
	{
		GENDPPPIGOC gENDPPPIGOC = NENKNCKIJNF<GENDPPPIGOC>.GMBACJEEACH();
		int num = NJOCJMGBEDL++;
		gENDPPPIGOC.FNOENKPNKHI(num);
		gENDPPPIGOC.BFJLIJLCNDM = (gENDPPPIGOC.FCLPEIDALNM = DDBNFLMJGFC);
		gENDPPPIGOC.EHBGIHNGOPD = string.Empty;
		gENDPPPIGOC.AKJLFKDAOLK = true;
		gENDPPPIGOC.KAKPLHFKJLD = false;
		gENDPPPIGOC.DBFJLFDGNCD = DateTime.Now;
		gENDPPPIGOC.AAALOBBBBCD = ABDELDOGCIC?.IHCHOJFOAAJ ?? 0;
		NCOEGFOBNGI.Add(num, gENDPPPIGOC);
		EELJMFOEBHK(gENDPPPIGOC.OKCGFJOJLED = NLCAGAIONHG(DDBNFLMJGFC)).FDHAKJMAHMA.Add(gENDPPPIGOC);
		HMFPJHALECA(gENDPPPIGOC);
		return gENDPPPIGOC;
	}

	public static void NAGNGPDDKAC(GameObject PJIBLJBPEAO, string EFAOABPGIJN, JPPBOBHPCDH FLJLLILPOHI, float MCGCHCENODJ = 0.5f)
	{
		if (PJIBLJBPEAO == null || IMEHFOJFKKB == null || string.IsNullOrEmpty(EFAOABPGIJN) || FLJLLILPOHI == null)
		{
			return;
		}
		int instanceID = PJIBLJBPEAO.GetInstanceID();
		if (!IMEHFOJFKKB.GGLBCLEDMLO.TryGetValue(instanceID, out var value))
		{
			GMOOIANMGDI(PJIBLJBPEAO.transform);
			IMEHFOJFKKB.GGLBCLEDMLO.TryGetValue(instanceID, out value);
			if (value == null)
			{
				return;
			}
		}
		if (EFAOABPGIJN.Length > IMEHFOJFKKB.MaxCharsPerLine)
		{
			EFAOABPGIJN = EFAOABPGIJN.Substring(0, IMEHFOJFKKB.MaxCharsPerLine);
		}
		if (value.CMEGDKFJNDL.Count >= IMEHFOJFKKB.MaxLinesPerSource)
		{
			GGCKHOABFJP bPNAMLNEDMJ = value.CMEGDKFJNDL.get_Item(0);
			value.CMEGDKFJNDL.RemoveAt(0);
			NENKNCKIJNF<GGCKHOABFJP>.MGBABOEPEIH(bPNAMLNEDMJ);
			value.AKJLFKDAOLK = true;
			if (value.NLNIODAMACF != null)
			{
				value.NLNIODAMACF.AKJLFKDAOLK = true;
				HMFPJHALECA(value.NLNIODAMACF);
			}
		}
		GGCKHOABFJP gGCKHOABFJP = NENKNCKIJNF<GGCKHOABFJP>.GMBACJEEACH();
		gGCKHOABFJP.EFAOABPGIJN = EFAOABPGIJN;
		gGCKHOABFJP.FLJLLILPOHI = FLJLLILPOHI;
		gGCKHOABFJP.PKBEPHKJPBN = Mathf.Max(0f, MCGCHCENODJ);
		gGCKHOABFJP.OIENEIDIJJJ = DateTime.Now;
		gGCKHOABFJP.ECBCNGFNLMP = Interlocked.Increment(ref GPEAFLAPCNK);
		gGCKHOABFJP.DLINCLALPJI = false;
		value.CMEGDKFJNDL.Add(gGCKHOABFJP);
		value.AKJLFKDAOLK = true;
		value.BFDGGOGAOBD = DateTime.Now;
		if (value.NLNIODAMACF != null)
		{
			value.NLNIODAMACF.AKJLFKDAOLK = true;
			HMFPJHALECA(value.NLNIODAMACF);
		}
	}

	public int NMJABIDOOPJ(bool IFAADDNOCHE = true)
	{
		int num = 0;
		foreach (KeyValuePair<int, GENDPPPIGOC> item in NCOEGFOBNGI)
		{
			GENDPPPIGOC value = item.Value;
			if (value.FPIDHNENFLG.Count != 0 && (!IFAADDNOCHE || value.KAKPLHFKJLD))
			{
				num++;
			}
		}
		return num;
	}

	private void Awake()
	{
		if (IMEHFOJFKKB != null && IMEHFOJFKKB != this)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		IMEHFOJFKKB = this;
		NCOEGFOBNGI = new Dictionary<int, GENDPPPIGOC>(256);
		GGLBCLEDMLO = new Dictionary<int, JIJEABMBAGO>(1024);
		AIFEGFNAIOI = new Dictionary<CJMMEMFBMNA, MGJDGKBEJNL>(128);
		GBBFDBNGPMC = new List<int>(128);
		DCGMDCEDKIA = new List<GENDPPPIGOC>(32);
		BMFDKJKEMJC = new List<JIJEABMBAGO>(64);
	}

	private static float BNGNLEDKAAL(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	private GENDPPPIGOC MJGEEEFMEJM(Vector3 DDBNFLMJGFC, float DJLFBHABHCG, bool MBJDOACDFBE)
	{
		CJMMEMFBMNA jJHIEGJDPCP = NLCAGAIONHG(DDBNFLMJGFC);
		List<MGJDGKBEJNL> list = GHFDDGPEOAI(jJHIEGJDPCP, DJLFBHABHCG);
		GENDPPPIGOC result = null;
		float num = DJLFBHABHCG;
		for (int i = 0; i < list.Count; i++)
		{
			List<GENDPPPIGOC> fDHAKJMAHMA = list.get_Item(i).FDHAKJMAHMA;
			for (int j = 0; j < fDHAKJMAHMA.Count; j++)
			{
				GENDPPPIGOC gENDPPPIGOC = fDHAKJMAHMA.get_Item(j);
				if (gENDPPPIGOC.FPIDHNENFLG.Count != 0 && (MBJDOACDFBE || !IgnoreSilentInSpatial || gENDPPPIGOC.KAKPLHFKJLD || gENDPPPIGOC.AKJLFKDAOLK))
				{
					float num2 = BNGNLEDKAAL(DDBNFLMJGFC, gENDPPPIGOC.BFJLIJLCNDM);
					if (num2 <= num)
					{
						num = num2;
						result = gENDPPPIGOC;
					}
				}
			}
		}
		return result;
	}
}
