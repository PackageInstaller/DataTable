using System;
using System.Collections.Generic;
using UnityEngine;

public class DebugDarKovPoiTool : DarKovMonoDebugBase<DebugDarKovPoiTool>
{
	[Serializable]
	public class PoiPanelItem
	{
		[HideInInspector]
		public string title;

		public uint poiId;

		public string poiType;

		public string state;

		public string trigger;

		public PoiPanelItem()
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

	[Serializable]
	public class PoiEventPanelItem
	{
		[HideInInspector]
		public string title;

		public int frame;

		public string type;

		public uint poiId;

		public string poiType;

		public string detail;

		public PoiEventPanelItem()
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

	private const float PDGOMNEMIDF = 0.2f;

	private const float NNDCMMCCCGH = 0.02f;

	private const string OHJOHNIKEMF = "兴趣点状态";

	private const string EECBBJOOFAC = "事件历史";

	private const string DMCNGCNADIC = "手动操作";

	public bool AutoRefresh = true;

	public float RefreshInterval = 0.2f;

	[JDIMOFDFJIA]
	public int PoiCount;

	[JDIMOFDFJIA]
	public List<PoiPanelItem> PoiItems = new List<PoiPanelItem>(16);

	[JDIMOFDFJIA]
	public int EventCount;

	[JDIMOFDFJIA]
	public List<PoiEventPanelItem> EventItems = new List<PoiEventPanelItem>(32);

	[JDIMOFDFJIA]
	public string LastResult = "-";

	public uint OperatePoiId;

	public bool SettlementSuccess = true;

	[Tooltip("-1=未开始, 0=开始 1=完成 2=倒计时开始 3=失败 其余自定义")]
	public int ServerStateValue;

	private readonly List<LBENCNPNIDG> JDALBIKBDAM = new List<LBENCNPNIDG>(16);

	private readonly List<ALHMONMNEPG> NFCKMAPMCHE = new List<ALHMONMNEPG>(32);

	private float LPPPAEJFEJG;

	private void LHONFLALCOG()
	{
		MLBHDMOHEEO mLBHDMOHEEO = DMAIBPDOCDD.HCMDFLJMPGE;
		if (mLBHDMOHEEO == null)
		{
			HFKJNBPPCPO("DarKovPoiManager 未就绪", BDNEIAJJCCF: true);
			return;
		}
		mLBHDMOHEEO.AJKIIGCCJKG(OperatePoiId, SettlementSuccess);
		LPPPAEJFEJG = 0f;
		CPJBEGADIPP();
		HFKJNBPPCPO($"已调用 CompletePOI(poiId={OperatePoiId}, success={SettlementSuccess})", BDNEIAJJCCF: false);
	}

	private void CPJBEGADIPP()
	{
		MLBHDMOHEEO mLBHDMOHEEO = DMAIBPDOCDD.HCMDFLJMPGE;
		if (mLBHDMOHEEO == null)
		{
			PoiCount = 0;
			EventCount = 0;
			PoiItems.Clear();
			EventItems.Clear();
			HFKJNBPPCPO("DarKovPoiManager 未就绪", BDNEIAJJCCF: true);
		}
		else
		{
			KILCEGPIOKA(mLBHDMOHEEO);
			PODOMFGFIEB(mLBHDMOHEEO);
		}
	}

	private void KILCEGPIOKA(MLBHDMOHEEO AOOFHNOFACE)
	{
		AOOFHNOFACE.GBGNJENCBEI(JDALBIKBDAM);
		PoiItems.Clear();
		PoiCount = JDALBIKBDAM.Count;
		for (int i = 0; i < JDALBIKBDAM.Count; i++)
		{
			LBENCNPNIDG lBENCNPNIDG = JDALBIKBDAM.get_Item(i);
			string trigger = (lBENCNPNIDG.HEIOGCPNANM ? $"交互物触发(depotId={lBENCNPNIDG.BHCAFDBINDE})" : "默认激活");
			PoiItems.Add(new PoiPanelItem
			{
				title = $"[{i + 1}] Poi={lBENCNPNIDG.NIBPOOJFOBN} {lBENCNPNIDG.AFDBKGDCPFL}({(int)lBENCNPNIDG.AFDBKGDCPFL}) State={lBENCNPNIDG.BFNMHCFDELN}",
				poiId = lBENCNPNIDG.NIBPOOJFOBN,
				poiType = $"{lBENCNPNIDG.AFDBKGDCPFL}({(int)lBENCNPNIDG.AFDBKGDCPFL})",
				state = lBENCNPNIDG.BFNMHCFDELN.ToString(),
				trigger = trigger
			});
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "兴趣点查看";
	}

	private float HEBGLMOIGMP()
	{
		if (float.IsNaN(RefreshInterval) || float.IsInfinity(RefreshInterval) || RefreshInterval <= 0f)
		{
			RefreshInterval = 0.2f;
		}
		if (RefreshInterval < 0.02f)
		{
			RefreshInterval = 0.02f;
		}
		return RefreshInterval;
	}

	private void PODOMFGFIEB(MLBHDMOHEEO AOOFHNOFACE)
	{
		AOOFHNOFACE.IBCOENJGFGF(NFCKMAPMCHE);
		EventItems.Clear();
		EventCount = NFCKMAPMCHE.Count;
		for (int i = 0; i < NFCKMAPMCHE.Count; i++)
		{
			ALHMONMNEPG aLHMONMNEPG = NFCKMAPMCHE.get_Item(i);
			EventItems.Add(new PoiEventPanelItem
			{
				title = $"[{i + 1}] frame={aLHMONMNEPG.JBKOCGAADFA} {aLHMONMNEPG.NLCEOGLCJCH} Poi={aLHMONMNEPG.NIBPOOJFOBN} {aLHMONMNEPG.BJLHMOBMAMJ}",
				frame = aLHMONMNEPG.JBKOCGAADFA,
				type = $"{aLHMONMNEPG.NLCEOGLCJCH}({(int)aLHMONMNEPG.NLCEOGLCJCH})",
				poiId = aLHMONMNEPG.NIBPOOJFOBN,
				poiType = $"{aLHMONMNEPG.AFDBKGDCPFL}({(int)aLHMONMNEPG.AFDBKGDCPFL})",
				detail = aLHMONMNEPG.BJLHMOBMAMJ
			});
		}
	}

	private void Update()
	{
		if (AutoRefresh)
		{
			float num = HEBGLMOIGMP();
			if (!(Time.unscaledTime < LPPPAEJFEJG))
			{
				LPPPAEJFEJG = Time.unscaledTime + num;
				CPJBEGADIPP();
			}
		}
	}

	private void HFKJNBPPCPO(string DKMPBDOFJNA, bool BDNEIAJJCCF)
	{
		LastResult = (BDNEIAJJCCF ? ("错误: " + DKMPBDOFJNA) : DKMPBDOFJNA);
	}

	private void PHIKFJDPDHN()
	{
		MLBHDMOHEEO mLBHDMOHEEO = DMAIBPDOCDD.HCMDFLJMPGE;
		if (mLBHDMOHEEO == null)
		{
			HFKJNBPPCPO("DarKovPoiManager 未就绪", BDNEIAJJCCF: true);
			return;
		}
		mLBHDMOHEEO.OBEJPKLNMAM(OperatePoiId);
		LPPPAEJFEJG = 0f;
		CPJBEGADIPP();
		HFKJNBPPCPO($"已调用 ActivePOI(poiId={OperatePoiId})", BDNEIAJJCCF: false);
	}

	private void OAOHIFPNEOM()
	{
		MLBHDMOHEEO mLBHDMOHEEO = DMAIBPDOCDD.HCMDFLJMPGE;
		if (mLBHDMOHEEO == null)
		{
			HFKJNBPPCPO("DarKovPoiManager 未就绪", BDNEIAJJCCF: true);
			return;
		}
		mLBHDMOHEEO.IKCFPMPJHDB();
		LPPPAEJFEJG = 0f;
		CPJBEGADIPP();
		HFKJNBPPCPO("已清空事件历史", BDNEIAJJCCF: false);
	}

	private void NANNIMPGNOJ()
	{
		MLBHDMOHEEO mLBHDMOHEEO = DMAIBPDOCDD.HCMDFLJMPGE;
		if (mLBHDMOHEEO == null)
		{
			HFKJNBPPCPO("DarKovPoiManager 未就绪", BDNEIAJJCCF: true);
			return;
		}
		mLBHDMOHEEO.MHIFAJHIDED(OperatePoiId, ServerStateValue);
		LPPPAEJFEJG = 0f;
		CPJBEGADIPP();
		HFKJNBPPCPO($"已调用 ServerSyncPoiState(poiId={OperatePoiId}, state={ServerStateValue})", BDNEIAJJCCF: false);
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Invalid branch target*/;
	}
}
