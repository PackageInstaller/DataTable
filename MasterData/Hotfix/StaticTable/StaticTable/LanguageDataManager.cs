using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

namespace StaticTable;

public class LanguageDataManager
{
	public class GOCBFPPFENN
	{
		public const string MHFEIDAKBID = "   ";

		public bool JIAKGHDBDDL;

		public bool FICGJGDOAKM;

		public bool GEGKHPGJLMF;

		public bool ANOKDAJGJND;

		public bool DNDMNLIOGPB;
	}

	private static LanguageDataManager JJFDHIDMMLK;

	private StcTableDataMap<CFACJFNCIHP> GGAMPFNBLCH;

	private StcTableDataMap<CFACJFNCIHP> FFGEHCOLECJ;

	private Dictionary<DMKMMCGGAKC, StcTableDataMap<CFACJFNCIHP>> CHKJPCLINBG;

	private Dictionary<DMKMMCGGAKC, StcTableDataMap<CFACJFNCIHP>> EFMOPIHLOMJ;

	[CompilerGenerated]
	private DMKMMCGGAKC AHMIPIGJLHO__BackingField;

	[CompilerGenerated]
	private bool GFHLOHCLIGD__BackingField;

	public readonly GOCBFPPFENN MNKEFIKDDBH = new GOCBFPPFENN();

	public const string JJJNJDNLBDF = "I18NId:";

	public static LanguageDataManager Instance
	{
		get
		{
			if (JJFDHIDMMLK == null)
			{
				JJFDHIDMMLK = new LanguageDataManager();
			}
			return JJFDHIDMMLK;
		}
	}

	public DMKMMCGGAKC CMAOMFOLKAJ
	{
		[CompilerGenerated]
		get
		{
			return AHMIPIGJLHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHMIPIGJLHO__BackingField = value;
		}
	}

	public bool MEJKGBBLFAK
	{
		[CompilerGenerated]
		get
		{
			return GFHLOHCLIGD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GFHLOHCLIGD__BackingField = value;
		}
	}

	public void IGACELKPMAH(DMKMMCGGAKC GGJODPLAGIM)
	{
		switch (GGJODPLAGIM)
		{
		case DMKMMCGGAKC.CN:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableCnBuiltinData");
			break;
		case DMKMMCGGAKC.JA_JP:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableJajpBuiltinData");
			break;
		case DMKMMCGGAKC.KO_KR:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableKokrBuiltinData");
			break;
		case DMKMMCGGAKC.EN_US:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableEnusBuiltinData");
			break;
		case DMKMMCGGAKC.ZH_TC:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableZhtcBuiltinData");
			break;
		case DMKMMCGGAKC.FR_FR:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableFrfrBuiltinData");
			break;
		case DMKMMCGGAKC.DE_DE:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableDedeBuiltinData");
			break;
		case DMKMMCGGAKC.ES_ES:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableEsesBuiltinData");
			break;
		case DMKMMCGGAKC.PT_PT:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTablePtptBuiltinData");
			break;
		case DMKMMCGGAKC.TH_TH:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableThthBuiltinData");
			break;
		case DMKMMCGGAKC.VT_VI:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out FFGEHCOLECJ, "LangPackageTableVtviBuiltinData");
			break;
		}
	}

	public string IHCIAHJPEBD(uint IHCHOJFOAAJ, int LHJPBLBEJKK)
	{
		return BGHJCGPABKM(IHCHOJFOAAJ, (DMKMMCGGAKC)LHJPBLBEJKK);
	}

	public void JNEIBKGFGOC()
	{
		if (CHKJPCLINBG == null)
		{
			CHKJPCLINBG = new Dictionary<DMKMMCGGAKC, StcTableDataMap<CFACJFNCIHP>>();
		}
		foreach (DMKMMCGGAKC value in Enum.GetValues(typeof(DMKMMCGGAKC)))
		{
			StcTableDataMap<CFACJFNCIHP> PGBOJOIBNEE = null;
			switch (value)
			{
			case DMKMMCGGAKC.CN:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableCnData");
				break;
			case DMKMMCGGAKC.JA_JP:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableJajpData");
				break;
			case DMKMMCGGAKC.KO_KR:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableKokrData");
				break;
			case DMKMMCGGAKC.EN_US:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableEnusData");
				break;
			case DMKMMCGGAKC.ZH_TC:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableZhtcData");
				break;
			case DMKMMCGGAKC.FR_FR:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableFrfrData");
				break;
			case DMKMMCGGAKC.DE_DE:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableDedeData");
				break;
			case DMKMMCGGAKC.ES_ES:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableEsesData");
				break;
			case DMKMMCGGAKC.PT_PT:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTablePtptData");
				break;
			case DMKMMCGGAKC.TH_TH:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableThthData");
				break;
			case DMKMMCGGAKC.VT_VI:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableVtViData");
				break;
			}
			if (CHKJPCLINBG.ContainsKey(value))
			{
				CHKJPCLINBG.set_Item(value, PGBOJOIBNEE);
			}
			else
			{
				CHKJPCLINBG.Add(value, PGBOJOIBNEE);
			}
		}
	}

	public void CBICPKBFANN()
	{
		if (EFMOPIHLOMJ == null)
		{
			EFMOPIHLOMJ = new Dictionary<DMKMMCGGAKC, StcTableDataMap<CFACJFNCIHP>>();
		}
		foreach (DMKMMCGGAKC value in Enum.GetValues(typeof(DMKMMCGGAKC)))
		{
			StcTableDataMap<CFACJFNCIHP> PGBOJOIBNEE = null;
			switch (value)
			{
			case DMKMMCGGAKC.CN:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableCnBuiltinData");
				break;
			case DMKMMCGGAKC.JA_JP:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableJajpBuiltinData");
				break;
			case DMKMMCGGAKC.KO_KR:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableKokrBuiltinData");
				break;
			case DMKMMCGGAKC.EN_US:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableEnusBuiltinData");
				break;
			case DMKMMCGGAKC.ZH_TC:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableZhtcBuiltinData");
				break;
			case DMKMMCGGAKC.FR_FR:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableFrfrBuiltinData");
				break;
			case DMKMMCGGAKC.DE_DE:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableDedeBuiltinData");
				break;
			case DMKMMCGGAKC.ES_ES:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableEsesBuiltinData");
				break;
			case DMKMMCGGAKC.PT_PT:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTablePtptBuiltinData");
				break;
			case DMKMMCGGAKC.TH_TH:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableThthBuiltinData");
				break;
			case DMKMMCGGAKC.VT_VI:
				LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out PGBOJOIBNEE, "LangPackageTableVtviBuiltinData");
				break;
			}
			if (EFMOPIHLOMJ.ContainsKey(value))
			{
				EFMOPIHLOMJ.set_Item(value, PGBOJOIBNEE);
			}
			else
			{
				EFMOPIHLOMJ.Add(value, PGBOJOIBNEE);
			}
		}
	}

	private string DBIEINMIGLO(uint IHCHOJFOAAJ)
	{
		return string.Format("{0}{1}", "I18NId:", IHCHOJFOAAJ);
	}

	public string GetLanguageStringContent(long id)
	{
		if (MNKEFIKDDBH.ANOKDAJGJND)
		{
			return DBIEINMIGLO((uint)id);
		}
		StcTableDataMap<CFACJFNCIHP> stcTableDataMap = null;
		stcTableDataMap = ((id <= 1000) ? FFGEHCOLECJ : GGAMPFNBLCH);
		if (stcTableDataMap == null)
		{
			return $"LanguageStringID:{id},语言表未初始化";
		}
		CFACJFNCIHP dataById = stcTableDataMap.GetDataById(id);
		if (dataById == null)
		{
			return $"ID:{id} 的语言不存在";
		}
		string text = dataById.NGKDJOAJPGD;
		if (MNKEFIKDDBH.JIAKGHDBDDL)
		{
			return ACIECFNPBJD.NKABGDJGNBC(text);
		}
		if (MNKEFIKDDBH.FICGJGDOAKM)
		{
			return $"i18n:{id} ";
		}
		if (MNKEFIKDDBH.GEGKHPGJLMF && string.IsNullOrEmpty(text))
		{
			return $"i18n:{id} ";
		}
		return text;
	}

	private string BGHJCGPABKM(long IHCHOJFOAAJ, DMKMMCGGAKC PAPJDGEPNMB)
	{
		StcTableDataMap<CFACJFNCIHP> value = null;
		if (IHCHOJFOAAJ <= 1000)
		{
			EFMOPIHLOMJ.TryGetValue(PAPJDGEPNMB, out value);
		}
		else
		{
			CHKJPCLINBG.TryGetValue(PAPJDGEPNMB, out value);
		}
		if (value == null)
		{
			return $"LanguageStringID:{IHCHOJFOAAJ},语言表未初始化";
		}
		CFACJFNCIHP dataById = value.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return $"ID:{IHCHOJFOAAJ} 的语言不存在";
		}
		return dataById.NGKDJOAJPGD;
	}

	public void GCOIBHGFMOC()
	{
		GGAMPFNBLCH?.Release();
		CHKJPCLINBG?.Clear();
		CHKJPCLINBG = null;
		EFMOPIHLOMJ?.Clear();
		EFMOPIHLOMJ = null;
	}

	public bool NPCNIIDMFAP(string EFBNCCHMFCE, out uint BJHIGAPDGBP, out int PAPJDGEPNMB)
	{
		PAPJDGEPNMB = (int)CMAOMFOLKAJ;
		if (EFBNCCHMFCE.Length < "I18NId:".Length)
		{
			BJHIGAPDGBP = 0u;
			return false;
		}
		if (!uint.TryParse(EFBNCCHMFCE.Substring(7), out BJHIGAPDGBP))
		{
			BJHIGAPDGBP = 0u;
			return false;
		}
		return true;
	}

	public string DOBKABMOGAG(DMKMMCGGAKC LJOFMCLKPKA)
	{
		switch (LJOFMCLKPKA)
		{
		case DMKMMCGGAKC.CN:
			return "CN";
		case DMKMMCGGAKC.JA_JP:
			return "JP";
		case DMKMMCGGAKC.KO_KR:
			return "KR";
		case DMKMMCGGAKC.EN_US:
			return "US";
		case DMKMMCGGAKC.ZH_TC:
			return "ZH";
		case DMKMMCGGAKC.FR_FR:
			return "FR";
		case DMKMMCGGAKC.DE_DE:
			return "DE";
		case DMKMMCGGAKC.ES_ES:
			return "ES";
		case DMKMMCGGAKC.PT_PT:
			return "PT";
		case DMKMMCGGAKC.TH_TH:
			return "TH";
		case DMKMMCGGAKC.VT_VI:
			return "VT";
		default:
			LoggerHelper.Error($"没有处理对应语种: {LJOFMCLKPKA}");
			return "US";
		}
	}

	public void GOKENNHLHMN(DMKMMCGGAKC GGJODPLAGIM)
	{
		CMAOMFOLKAJ = GGJODPLAGIM;
		switch (CMAOMFOLKAJ)
		{
		case DMKMMCGGAKC.CN:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableCnData");
			break;
		case DMKMMCGGAKC.JA_JP:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableJajpData");
			break;
		case DMKMMCGGAKC.KO_KR:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableKokrData");
			break;
		case DMKMMCGGAKC.EN_US:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableEnusData");
			break;
		case DMKMMCGGAKC.ZH_TC:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableZhtcData");
			break;
		case DMKMMCGGAKC.FR_FR:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableFrfrData");
			break;
		case DMKMMCGGAKC.DE_DE:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableDedeData");
			break;
		case DMKMMCGGAKC.ES_ES:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableEsesData");
			break;
		case DMKMMCGGAKC.PT_PT:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTablePtptData");
			break;
		case DMKMMCGGAKC.TH_TH:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableThthData");
			break;
		case DMKMMCGGAKC.VT_VI:
			LPHFNACMGDH.AMFNHGBDHJH<AFJAADIPEHP, CFACJFNCIHP>(out GGAMPFNBLCH, "LangPackageTableVtviData");
			break;
		}
	}
}
