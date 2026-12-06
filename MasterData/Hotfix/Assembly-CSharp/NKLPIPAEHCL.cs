using System.Collections.Generic;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class NKLPIPAEHCL
{
	private NGMJHIMHDBK HFGFEOFOJDP;

	private OBDMFLALOEH PKCPIEJFKPD;

	public uint JIHMJKMMILL => HFGFEOFOJDP.BJHIGAPDGBP;

	public uint NIGNAOPNOIE => HFGFEOFOJDP.BJHCINKIEBB;

	public NBMNIIABCEE OOKEJGOGFFC => HFGFEOFOJDP.OOKEJGOGFFC;

	public uint JBALMEAODIK => HFGFEOFOJDP.JBALMEAODIK;

	public bool HIPAIGGNBMC => HFGFEOFOJDP.PLMFPJBLGCE;

	public bool DGFNHEKFACP => HFGFEOFOJDP.DGFNHEKFACP;

	public string FJFJHNBDGDA => HFGFEOFOJDP.FJFJHNBDGDA;

	public string FOBAMNDJMAL => HFGFEOFOJDP.FOBAMNDJMAL;

	public string MOLMKCBPIAH => JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.LOFOELMBDBM);

	public string ODABMLGKIBL => JPKBLHJDOAI.MEKONCAOKFG(HFGFEOFOJDP.ODABMLGKIBL);

	public AOHIDBHLLJC JKAHAIIIGFM => HFGFEOFOJDP.AKKGGLHGDMD;

	public uint NOEIMFAHLLL => HFGFEOFOJDP.IPEKKFGLHPN;

	public long LAGALMLBGML => HFGFEOFOJDP.JJGOPPGODEL;

	public bool BNFCFLKDEGN => HFGFEOFOJDP.BNFCFLKDEGN;

	public double MHNLELMDLHI => HFGFEOFOJDP.MHNLELMDLHI;

	public bool MAFCOOCCNNC => HFGFEOFOJDP.MAFCOOCCNNC == 1;

	public uint MEMPOFNAOKJ => PKCPIEJFKPD.MEMPOFNAOKJ;

	public RepeatedField<uint> KBOHHHCGPCA => PKCPIEJFKPD.KBOHHHCGPCA;

	public RepeatedField<uint> EHHLFNNMBJB => PKCPIEJFKPD.EHHLFNNMBJB;

	public uint BDJPGEOPJPG => HFGFEOFOJDP.KJBDFBNCGHO;

	public uint GLMNLGDJLGO => HFGFEOFOJDP.NACIJHEKJAI;

	public uint KKGLEBGLMLO => HFGFEOFOJDP.HJKPCMBFLKK;

	public string AEMIODFJKKJ => HFGFEOFOJDP.AEMIODFJKKJ;

	public bool DDIJHOMJGFG => HFGFEOFOJDP.DDIJHOMJGFG;

	public uint PBKAEAIGMIM => HFGFEOFOJDP.PBKAEAIGMIM;

	public float IEGMBBIOBEE
	{
		get
		{
			if (HFGFEOFOJDP.IEGMBBIOBEE == 0)
			{
				return 1f;
			}
			return (float)HFGFEOFOJDP.IEGMBBIOBEE / 100f;
		}
	}

	public string PGIPFILMOCE => HFGFEOFOJDP.JPKPOAGEEJN;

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

	public MapField<uint, uint> ABJNGLFKMGK
	{
		get
		{
			if (HFGFEOFOJDP.ABJNGLFKMGK == null || HFGFEOFOJDP.ABJNGLFKMGK.Count == 0)
			{
				return null;
			}
			return HFGFEOFOJDP.ABJNGLFKMGK;
		}
	}

	public RepeatedField<string> BKANHANNJLH => HFGFEOFOJDP.KAIAKJOHBDB;

	public List<KeyValuePair<string, int>> KNDPEKIAGEO
	{
		get
		{
			if (string.IsNullOrEmpty(HFGFEOFOJDP.DLMGKJEOPEP))
			{
				return null;
			}
			if (OOKEJGOGFFC != NBMNIIABCEE.ClickUi && OOKEJGOGFFC != NBMNIIABCEE.ClickUiArea && OOKEJGOGFFC != NBMNIIABCEE.ClickUiHighlight)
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
					string key = array3[0].Replace("[Platform]", GameRoot.Instance.AdapterPlatform.ToString());
					list.Add(new KeyValuePair<string, int>(key, int.Parse(array3[1])));
				}
				else
				{
					LoggerHelper.Error($"[Tutorial - System] PageId: {JIHMJKMMILL} 引导ClickAreaPosition格式错误 {HFGFEOFOJDP.DLMGKJEOPEP}");
				}
			}
			return list;
		}
	}

	public MapField<string, string> DELEFPEPFFN => HFGFEOFOJDP.DELEFPEPFFN;

	public Vector2 PKJOPHPHNEA
	{
		get
		{
			string[] array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			if (array.Length == 4)
			{
				return CICBDNJLIBA.BIBGCPJCHAE(array[1]);
			}
			return Vector2.zero;
		}
	}

	public Vector2 LMDOHKGMNMA
	{
		get
		{
			string[] array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			if (array.Length == 4)
			{
				return CICBDNJLIBA.BIBGCPJCHAE(array[2]);
			}
			return Vector2.zero;
		}
	}

	public Vector2 AONPIDCOKIG
	{
		get
		{
			string[] array = HFGFEOFOJDP.DLMGKJEOPEP.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			if (array.Length == 4)
			{
				return CICBDNJLIBA.BIBGCPJCHAE(array[3]);
			}
			return Vector2.zero;
		}
	}

	public string AHIABEJBMFA => HFGFEOFOJDP.AHIABEJBMFA;

	public NKLPIPAEHCL(NGMJHIMHDBK DMLAAAJAFLL)
	{
		HFGFEOFOJDP = DMLAAAJAFLL;
		PKCPIEJFKPD = LKPKEOCIFAI.HNBLPIIEGGP.GetDataById(DMLAAAJAFLL.BJHCINKIEBB);
	}

	public override string ToString()
	{
		return $"GroupId: {NIGNAOPNOIE}    PageId: {JIHMJKMMILL}     ClickActionType: {JKAHAIIIGFM}    FrameCount: {Time.frameCount}";
	}
}
