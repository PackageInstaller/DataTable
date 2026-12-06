using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class BCDGAKOBGFC : NNOCOMOKKFG
{
	public class DBPLNHBLCKI
	{
		[CompilerGenerated]
		private Text KCFHGOJABHK__BackingField;

		[CompilerGenerated]
		private Color IBFLOMGKNPH__BackingField;

		[CompilerGenerated]
		private string GNNGBEENMDO__BackingField;

		[CompilerGenerated]
		private uint IBIEMFMBKJH__BackingField;

		[CompilerGenerated]
		private int IGKHEDNNCBB__BackingField;

		private int MCFGODDHHCM = -1;

		public Text ODABMLGKIBL
		{
			[CompilerGenerated]
			get
			{
				return KCFHGOJABHK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KCFHGOJABHK__BackingField = value;
			}
		}

		public Color OPNPMIHKEOM
		{
			[CompilerGenerated]
			get
			{
				return IBFLOMGKNPH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IBFLOMGKNPH__BackingField = value;
			}
		}

		public string JFCLHFDBIJO
		{
			[CompilerGenerated]
			get
			{
				return GNNGBEENMDO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GNNGBEENMDO__BackingField = value;
			}
		}

		public uint GLDDCEIOKHB
		{
			[CompilerGenerated]
			get
			{
				return IBIEMFMBKJH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IBIEMFMBKJH__BackingField = value;
			}
		}

		public int DNLAAEOFKLP
		{
			[CompilerGenerated]
			get
			{
				return IGKHEDNNCBB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				IGKHEDNNCBB__BackingField = value;
			}
		}

		public void CPMCBPFCNGL(int PAPJDGEPNMB)
		{
			MCFGODDHHCM = PAPJDGEPNMB;
		}

		public void OBJBIFEMCJJ()
		{
			if (ODABMLGKIBL != null)
			{
				ODABMLGKIBL.color = OPNPMIHKEOM;
				ODABMLGKIBL.text = JFCLHFDBIJO;
			}
			MCFGODDHHCM = -1;
		}

		public int MLAKGGOKLHP()
		{
			if (MCFGODDHHCM == -1)
			{
				MCFGODDHHCM = DNLAAEOFKLP;
			}
			else
			{
				MCFGODDHHCM++;
				int length = Enum.GetValues(typeof(DMKMMCGGAKC)).Length;
				MCFGODDHHCM %= length;
			}
			return MCFGODDHHCM;
		}

		public void PNEEPLALPDA(Color DEMILDDLMBN)
		{
			ODABMLGKIBL.color = DEMILDDLMBN;
		}

		public void KEIDHCGAIND(Text EFAOABPGIJN, uint IHCHOJFOAAJ, int PAPJDGEPNMB)
		{
			ODABMLGKIBL = EFAOABPGIJN;
			OPNPMIHKEOM = EFAOABPGIJN.color;
			JFCLHFDBIJO = EFAOABPGIJN.text;
			GLDDCEIOKHB = IHCHOJFOAAJ;
			DNLAAEOFKLP = PAPJDGEPNMB;
			MCFGODDHHCM = -1;
		}
	}

	private const int HPGOCGJNPOO = 2;

	private const int CHIMKLHAPDG = 1;

	private Dictionary<int, int> PGALEAMPBPD = new Dictionary<int, int>();

	private Dictionary<(int, int), List<DBPLNHBLCKI>> PCEPDELDFNH = new Dictionary<(int, int), List<DBPLNHBLCKI>>();

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (LanguageDataManager.Instance.MNKEFIKDDBH.ANOKDAJGJND && DKMPBDOFJNA.PGLIFEADPLM is KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF)
		{
			int nHKPCEKHMKG = mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG;
			(int, int) key = (nHKPCEKHMKG, (int)mCCHHLJGDBF.HFAKLOGEFPC);
			if (PCEPDELDFNH.TryGetValue(key, out var _))
			{
				PCEPDELDFNH.Remove(key);
				PGALEAMPBPD.Remove(nHKPCEKHMKG);
			}
		}
	}

	public override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1302u, KKADMKOOHBG);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
	}

	private void HNLLDMMJFJK()
	{
		if (!GFInput.GetMouseButtonDown(1))
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF == null)
		{
			return;
		}
		(int, int) key = (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG, (int)mCCHHLJGDBF.HFAKLOGEFPC);
		if (!PCEPDELDFNH.TryGetValue(key, out var value))
		{
			return;
		}
		Vector2 pLBJLNMMDCI = GFInput.mousePosition;
		bool flag = false;
		foreach (DBPLNHBLCKI item in value)
		{
			if (GMMIFCPKJCN(item.ODABMLGKIBL, pLBJLNMMDCI))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		int nHKPCEKHMKG = mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG;
		if (PGALEAMPBPD.TryGetValue(nHKPCEKHMKG, out var value2))
		{
			value2++;
			int length = Enum.GetValues(typeof(DMKMMCGGAKC)).Length;
			value2 %= length;
			PGALEAMPBPD.set_Item(nHKPCEKHMKG, value2);
		}
		else
		{
			PGALEAMPBPD.Add(nHKPCEKHMKG, value2);
		}
		foreach (DBPLNHBLCKI item2 in value)
		{
			FDDDMKGCIAL(item2, value2);
		}
	}

	private void KKADMKOOHBG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!LanguageDataManager.Instance.MNKEFIKDDBH.ANOKDAJGJND || !(DKMPBDOFJNA.PGLIFEADPLM is KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF))
		{
			return;
		}
		Text[] array = mCCHHLJGDBF?.MLLNNPOCEDM.GetComponentsInChildren<Text>();
		if (array == null || array.Length == 0)
		{
			return;
		}
		List<DBPLNHBLCKI> list = new List<DBPLNHBLCKI>();
		Text[] array2 = array;
		foreach (Text text in array2)
		{
			string text2 = text.text;
			if (EPEEGIMGFBL(text2, out var IHCHOJFOAAJ, out var PAPJDGEPNMB))
			{
				DBPLNHBLCKI dBPLNHBLCKI = new DBPLNHBLCKI();
				dBPLNHBLCKI.KEIDHCGAIND(text, IHCHOJFOAAJ, PAPJDGEPNMB);
				if (LanguageDataManager.Instance.MNKEFIKDDBH.DNDMNLIOGPB)
				{
					FDDDMKGCIAL(dBPLNHBLCKI, PAPJDGEPNMB);
				}
				list.Add(dBPLNHBLCKI);
			}
		}
		int nHKPCEKHMKG = mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG;
		int item = (int)mCCHHLJGDBF.HFAKLOGEFPC;
		if (!PCEPDELDFNH.TryGetValue((nHKPCEKHMKG, item), out var _))
		{
			PCEPDELDFNH.Add((nHKPCEKHMKG, item), list);
		}
		if (PGALEAMPBPD.TryGetValue(nHKPCEKHMKG, out var _))
		{
			PGALEAMPBPD.set_Item(nHKPCEKHMKG, (int)LanguageDataManager.Instance.CMAOMFOLKAJ);
		}
		else
		{
			PGALEAMPBPD.Add(nHKPCEKHMKG, (int)LanguageDataManager.Instance.CMAOMFOLKAJ);
		}
	}

	private bool EPEEGIMGFBL(string EFAOABPGIJN, out uint IHCHOJFOAAJ, out int PAPJDGEPNMB)
	{
		return LanguageDataManager.Instance.NPCNIIDMFAP(EFAOABPGIJN, out IHCHOJFOAAJ, out PAPJDGEPNMB);
	}

	private List<DBPLNHBLCKI> PICBDJOMJGK(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BBMNEBPFMPL, Vector2 LNMFNLBLCLF)
	{
		List<DBPLNHBLCKI> list = null;
		Text[] array = BBMNEBPFMPL?.MLLNNPOCEDM.GetComponentsInChildren<Text>();
		if (array == null || array.Length == 0)
		{
			return list;
		}
		Text[] array2 = array;
		foreach (Text text in array2)
		{
			if (!GMMIFCPKJCN(text, LNMFNLBLCLF))
			{
				continue;
			}
			string text2 = text.text;
			if (EPEEGIMGFBL(text2, out var IHCHOJFOAAJ, out var PAPJDGEPNMB))
			{
				if (list == null)
				{
					list = new List<DBPLNHBLCKI>();
				}
				DBPLNHBLCKI dBPLNHBLCKI = new DBPLNHBLCKI();
				dBPLNHBLCKI.KEIDHCGAIND(text, IHCHOJFOAAJ, PAPJDGEPNMB);
				list.Add(dBPLNHBLCKI);
			}
		}
		return list;
	}

	private bool GMMIFCPKJCN(Text EFAOABPGIJN, Vector2 PLBJLNMMDCI)
	{
		if (EFAOABPGIJN == null)
		{
			return false;
		}
		RectTransform rectTransform = EFAOABPGIJN.rectTransform;
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			array[i] = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA.WorldToScreenPoint(array[i]);
		}
		float num = Mathf.Min(array[0].x, array[1].x, array[2].x, array[3].x);
		float num2 = Mathf.Max(array[0].x, array[1].x, array[2].x, array[3].x);
		float num3 = Mathf.Min(array[0].y, array[1].y, array[2].y, array[3].y);
		float num4 = Mathf.Max(array[0].y, array[1].y, array[2].y, array[3].y);
		return new Rect(num, num3, num2 - num, num4 - num3).Contains(PLBJLNMMDCI);
	}

	private void ONLLPMJGMDL(DBPLNHBLCKI COPCLCKLBDG)
	{
		COPCLCKLBDG.ODABMLGKIBL.text = LanguageDataManager.Instance.IHCIAHJPEBD(COPCLCKLBDG.GLDDCEIOKHB, COPCLCKLBDG.MLAKGGOKLHP());
	}

	private void CGPPEBIJADK()
	{
		if (!GFInput.GetMouseButtonDown(2))
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF == null)
		{
			return;
		}
		(int, int) key = (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG, (int)mCCHHLJGDBF.HFAKLOGEFPC);
		if (!PCEPDELDFNH.TryGetValue(key, out var value))
		{
			return;
		}
		Vector2 vector = GFInput.mousePosition;
		bool flag = false;
		foreach (DBPLNHBLCKI item in value)
		{
			if (GMMIFCPKJCN(item.ODABMLGKIBL, vector))
			{
				ONLLPMJGMDL(item);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		List<DBPLNHBLCKI> list = PICBDJOMJGK(mCCHHLJGDBF, vector);
		if (list == null)
		{
			return;
		}
		foreach (DBPLNHBLCKI item2 in list)
		{
			ONLLPMJGMDL(item2);
		}
		value.AddRange(list);
	}

	public void IBCPGJKHAOP()
	{
		if (!LanguageDataManager.Instance.MNKEFIKDDBH.ANOKDAJGJND)
		{
			return;
		}
		foreach (DMKMMCGGAKC value in Enum.GetValues(typeof(DMKMMCGGAKC)))
		{
			ACMOKHKAGFD(value);
		}
		try
		{
			LanguageDataManager.Instance.CBICPKBFANN();
			LanguageDataManager.Instance.JNEIBKGFGOC();
		}
		catch (Exception)
		{
		}
	}

	private void FDDDMKGCIAL(DBPLNHBLCKI COPCLCKLBDG, int PAPJDGEPNMB)
	{
		COPCLCKLBDG.ODABMLGKIBL.text = LanguageDataManager.Instance.IHCIAHJPEBD(COPCLCKLBDG.GLDDCEIOKHB, PAPJDGEPNMB);
		COPCLCKLBDG.CPMCBPFCNGL(PAPJDGEPNMB);
	}

	protected override void OONPKLNIDAK()
	{
		PCEPDELDFNH.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1302u, KKADMKOOHBG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		if (LanguageDataManager.Instance.MNKEFIKDDBH.ANOKDAJGJND)
		{
			CGPPEBIJADK();
			HNLLDMMJFJK();
		}
	}

	private void ACMOKHKAGFD(DMKMMCGGAKC PAPJDGEPNMB)
	{
		string text = "Enus";
		switch (PAPJDGEPNMB)
		{
		case DMKMMCGGAKC.CN:
			text = "Cn";
			break;
		case DMKMMCGGAKC.JA_JP:
			text = "Jajp";
			break;
		case DMKMMCGGAKC.KO_KR:
			text = "Kokr";
			break;
		case DMKMMCGGAKC.EN_US:
			text = "Enus";
			break;
		case DMKMMCGGAKC.ZH_TC:
			text = "Zhtc";
			break;
		case DMKMMCGGAKC.FR_FR:
			text = "Frfr";
			break;
		case DMKMMCGGAKC.DE_DE:
			text = "Dede";
			break;
		case DMKMMCGGAKC.ES_ES:
			text = "Eses";
			break;
		case DMKMMCGGAKC.PT_PT:
			text = "Ptpt";
			break;
		case DMKMMCGGAKC.TH_TH:
			text = "Thth";
			break;
		}
		string text2 = "LangPackageTable" + text + "BuiltinData";
		string text3 = FFHMEDHDOCG.DDEILPGDLMM();
		if (File.Exists(text3 + text2 + ".bytes"))
		{
			return;
		}
		TextAsset textAsset = Resources.Load<TextAsset>("Table/" + text2);
		if (!(textAsset == null))
		{
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(FFHMEDHDOCG.DDEILPGDLMM());
			}
			File.WriteAllBytes(FFHMEDHDOCG.DDEILPGDLMM() + text2 + ".bytes", textAsset.bytes);
		}
	}
}
