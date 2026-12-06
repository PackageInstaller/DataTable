using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class IGFFDCCPLPI
{
	private MJFKAMLINCE HFGFEOFOJDP;

	private GBIGMCDLEOB PKCPIEJFKPD;

	[CompilerGenerated]
	private (CGHOKNGIOAE, uint, uint) NFGNOMHOPEO__BackingField;

	private List<Tuple<string, string, int>> KAODBFHKGPK;

	private List<Tuple<string, string, int>> GPIJIJOKALK;

	public uint JIHMJKMMILL => HFGFEOFOJDP.BJHIGAPDGBP;

	public uint NIGNAOPNOIE => HFGFEOFOJDP.BJHCINKIEBB;

	public IPPPIHHGELF OOKEJGOGFFC => HFGFEOFOJDP.OOKEJGOGFFC;

	public bool DGFNHEKFACP => HFGFEOFOJDP.DGFNHEKFACP;

	public string FJFJHNBDGDA => HFGFEOFOJDP.FJFJHNBDGDA;

	public string FOBAMNDJMAL => HFGFEOFOJDP.BFLKPIDPGFC;

	public string ODABMLGKIBL => JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.ODABMLGKIBL);

	public string MOLMKCBPIAH => HFGFEOFOJDP.MOLMKCBPIAH.EFBNCCHMFCE;

	public bool BNFCFLKDEGN => HFGFEOFOJDP.BNFCFLKDEGN;

	public double MHNLELMDLHI => HFGFEOFOJDP.MHNLELMDLHI;

	public bool MAFCOOCCNNC => HFGFEOFOJDP.MAFCOOCCNNC == 1;

	public string KBILJHPKPBB => HFGFEOFOJDP.BEEFKANKCAF;

	public bool PMDKHFALEEJ => HFGFEOFOJDP.PMDKHFALEEJ;

	public MapField<uint, uint> ABJNGLFKMGK => HFGFEOFOJDP.ABJNGLFKMGK;

	public uint BNCPPBLJPDE => HFGFEOFOJDP.BNCPPBLJPDE;

	public BDEHHFNHLIO GPKFJNBHPEA => (BDEHHFNHLIO)HFGFEOFOJDP.GPKFJNBHPEA;

	public uint AEBGIGLHENM => HFGFEOFOJDP.AEBGIGLHENM;

	public uint KGFHPBMADND => HFGFEOFOJDP.KGFHPBMADND;

	public uint KLGIHLOCBBM => HFGFEOFOJDP.EHPOCIAKOKH;

	public bool BNOMCGGPBKG => HFGFEOFOJDP.BNOMCGGPBKG;

	public KeyCode IBFEHGPDKJI => (KeyCode)HFGFEOFOJDP.DEFLDLGEJPI;

	public bool DDIJHOMJGFG => HFGFEOFOJDP.DDIJHOMJGFG;

	public uint PBKAEAIGMIM => HFGFEOFOJDP.PBKAEAIGMIM;

	public uint IEGMBBIOBEE => HFGFEOFOJDP.IEGMBBIOBEE;

	public List<string> NNOACEICOJM => HFGFEOFOJDP.JPIBOGGPEGP.Split(FOLNGIKNDAM.DLOCGCPIOLD).ToList();

	public string GJMAMLHBFCK => HFGFEOFOJDP.OFGNFFHEDMM;

	public string GOLPBGMJNNC => JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.KEFEAENICCH);

	public uint ALPFFDCPDON => HFGFEOFOJDP.HIJKKAEFEIB;

	public int HOBPOADFJMG
	{
		get
		{
			string[] array = HFGFEOFOJDP.JINKPGKGOIF.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length != 3)
			{
				return 2;
			}
			return int.Parse(array[0]);
		}
	}

	public Vector2 LMJOECIGCGG
	{
		get
		{
			string[] array = HFGFEOFOJDP.JINKPGKGOIF.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length != 3)
			{
				return Vector2.zero;
			}
			return new Vector2(float.Parse(array[1]), float.Parse(array[2]));
		}
	}

	public uint[] LHGMLNPNEJD => HFGFEOFOJDP.GJPFHCOIAPJ.ToArray();

	public uint BMIIGAFHLBN
	{
		get
		{
			if (OOKEJGOGFFC == IPPPIHHGELF.Tile)
			{
				return uint.Parse(HFGFEOFOJDP.DLMGKJEOPEP);
			}
			return 0u;
		}
	}

	public int FENKHJDMABL
	{
		get
		{
			if (OOKEJGOGFFC == IPPPIHHGELF.ChangeSubStage)
			{
				int.TryParse(HFGFEOFOJDP.DLMGKJEOPEP, out var result);
				return result;
			}
			return 0;
		}
	}

	public (CGHOKNGIOAE, uint, uint) EHBDABNPBDM
	{
		[CompilerGenerated]
		get
		{
			return NFGNOMHOPEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFGNOMHOPEO__BackingField = value;
		}
	}

	public List<Tuple<string, string, int>> PPICOOIDGEP
	{
		get
		{
			if (KAODBFHKGPK != null)
			{
				return KAODBFHKGPK;
			}
			if (string.IsNullOrEmpty(HFGFEOFOJDP.DLMGKJEOPEP))
			{
				return null;
			}
			KAODBFHKGPK = new List<Tuple<string, string, int>>();
			string[] array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					string[] array2 = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
					if (array2.Length != 3)
					{
						LoggerHelper.Error("引导高亮格式错误!!!");
						continue;
					}
					string item = array2[0];
					string item2 = array2[1];
					int item3 = int.Parse(array2[2]);
					Tuple<string, string, int> item4 = new Tuple<string, string, int>(item, item2, item3);
					KAODBFHKGPK.Add(item4);
				}
			}
			return KAODBFHKGPK;
		}
	}

	public List<Tuple<string, string, int>> PALABCEGIKP
	{
		get
		{
			if (GPIJIJOKALK != null)
			{
				return GPIJIJOKALK;
			}
			if (string.IsNullOrEmpty(HFGFEOFOJDP.DLMGKJEOPEP))
			{
				return null;
			}
			GPIJIJOKALK = new List<Tuple<string, string, int>>();
			string[] array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			foreach (string text in array)
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string[] array2 = text.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				if (array2.Length != 2)
				{
					LoggerHelper.Error("引导高亮格式错误!!!");
					continue;
				}
				string item = array2[0];
				string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				string[] array4 = array3[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				string item2 = array4[0];
				int item3 = int.Parse(array4[1]);
				Tuple<string, string, int> item4 = new Tuple<string, string, int>(item, item2, item3);
				GPIJIJOKALK.Add(item4);
				if (array3.Length <= 1)
				{
					continue;
				}
				for (int j = 1; j < array3.Length; j++)
				{
					string[] array5 = array3[j].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
					string item5 = array5[0];
					int result = 1;
					if (!int.TryParse(array5[1], out result))
					{
						result = 1;
					}
					Tuple<string, string, int> item6 = new Tuple<string, string, int>("", item5, result);
					GPIJIJOKALK.Add(item6);
				}
			}
			return GPIJIJOKALK;
		}
	}

	public List<KeyValuePair<string, int>> KNDPEKIAGEO
	{
		get
		{
			if (string.IsNullOrEmpty(HFGFEOFOJDP.DLMGKJEOPEP))
			{
				return null;
			}
			if (OOKEJGOGFFC != IPPPIHHGELF.Ui && OOKEJGOGFFC != IPPPIHHGELF.UiArea)
			{
				return null;
			}
			List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
			string[] array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.HEIKJELHJEF);
			if (HFGFEOFOJDP.DLMGKJEOPEP.Contains(";"))
			{
				array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			}
			string[] array2 = array[0].Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array3.Length == 2)
				{
					list.Add(new KeyValuePair<string, int>(array3[0], int.Parse(array3[1])));
				}
				else
				{
					LoggerHelper.Error("引导ClickAreaPosition格式错误");
				}
			}
			return list;
		}
	}

	public uint MEMPOFNAOKJ => PKCPIEJFKPD.MEMPOFNAOKJ;

	public RepeatedField<uint> KBOHHHCGPCA => PKCPIEJFKPD.KBOHHHCGPCA;

	private void HACBININJEN()
	{
		switch (OOKEJGOGFFC)
		{
		case IPPPIHHGELF.Tile:
		{
			(CGHOKNGIOAE, uint, uint) iMBDBDFDNLH = (CGHOKNGIOAE.None, 0u, 0u);
			string[] array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			for (int i = 0; i < array.Length; i++)
			{
				if (uint.TryParse(array[i], out var result))
				{
					switch (i)
					{
					case 0:
						iMBDBDFDNLH.Item1 = (CGHOKNGIOAE)result;
						break;
					case 1:
						iMBDBDFDNLH.Item2 = result;
						break;
					case 2:
						iMBDBDFDNLH.Item3 = result;
						break;
					}
				}
			}
			if (iMBDBDFDNLH.Item1 == CGHOKNGIOAE.SkillSelectGridConfirm || iMBDBDFDNLH.Item1 == CGHOKNGIOAE.EmbattleSelectNoneRole)
			{
				if (array.Length != 2)
				{
					throw new Exception($"ClickAreaPosition字段解析错误!  参数个数不是[两个]    ClickType:{OOKEJGOGFFC}     {this}    分隔符:逗号(,)");
				}
			}
			else if (array.Length != 3)
			{
				throw new Exception($"ClickAreaPosition字段解析错误!  参数个数不是[三个]   ClickType:{OOKEJGOGFFC}     {this}    分隔符:逗号(,)");
			}
			EHBDABNPBDM = iMBDBDFDNLH;
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		case IPPPIHHGELF.None:
		case IPPPIHHGELF.Ui:
		case IPPPIHHGELF.Character:
		case IPPPIHHGELF.UiArea:
		case IPPPIHHGELF.PicGuide:
		case IPPPIHHGELF.Highlight:
		case IPPPIHHGELF.Drag:
		case IPPPIHHGELF.Slide:
		case IPPPIHHGELF.ModelHighlight:
		case IPPPIHHGELF.AutoNextPage:
			break;
		}
	}

	private void AIOMDOMHEIP()
	{
		try
		{
			HACBININJEN();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[Tutorial - Battle] {arg}");
			LoggerHelper.Error($"[Tutorial - Battle] PageParam解析错误! GroupId:{NIGNAOPNOIE}   PageId:{JIHMJKMMILL} ClickType:{OOKEJGOGFFC}");
		}
	}

	public IGFFDCCPLPI(MJFKAMLINCE DMLAAAJAFLL)
	{
		HFGFEOFOJDP = DMLAAAJAFLL;
		PKCPIEJFKPD = LKPKEOCIFAI.CFLGKPAAOHC.GetDataById(DMLAAAJAFLL.NLNIODAMACF);
		AIOMDOMHEIP();
	}

	public override string ToString()
	{
		return $"GroupId: {NIGNAOPNOIE}    PageId: {JIHMJKMMILL}     FrameCount: {Time.frameCount}";
	}
}
