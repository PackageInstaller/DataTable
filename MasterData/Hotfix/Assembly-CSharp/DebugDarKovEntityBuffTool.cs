using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovEntityBuffTool : DarKovMonoDebugBase<DebugDarKovEntityBuffTool>
{
	[Serializable]
	public class BuffPanelItem
	{
		[HideInInspector]
		public string title;

		public uint uid;

		public uint buffId;

		public string buffName;

		public string count;

		public float duration;

		public string remainingTime;

		public string progress;

		public uint sourceId;

		public string source;

		public string triggerType;

		public string triggerState;

		public string conditionExpression;

		public string conditionResult;

		public BuffPanelItem()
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

	private const float PDGOMNEMIDF = 0.1f;

	private const float NNDCMMCCCGH = 0.02f;

	private const string NNOABMEPPBB = "目标";

	private const string BNNPIGHEGDI = "Buff状态";

	private const string OBHEGJOKPEE = "添加Buff";

	public uint TargetInstanceId;

	[JDIMOFDFJIA]
	public string TargetSummary = "未选择";

	[JDIMOFDFJIA]
	public int BuffCount;

	[JDIMOFDFJIA]
	public List<BuffPanelItem> BuffItems = new List<BuffPanelItem>(16);

	public bool AutoRefresh = true;

	public float RefreshInterval = 0.1f;

	[JDIMOFDFJIA]
	public string LastResult = "-";

	public uint AddBuffId;

	public int AddBuffCount = 1;

	private NOIBENINIII GDLEOKDBOJD;

	private readonly List<HMNNDEOKFCD> OODJFNCODDB = new List<HMNNDEOKFCD>(16);

	private float LPPPAEJFEJG;

	private void FLLMONOIHHD()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out GDLEOKDBOJD, out var PGJKIKKCAPJ))
		{
			TargetSummary = "未选择";
			BuffCount = 0;
			BuffItems.Clear();
			HFKJNBPPCPO(PGJKIKKCAPJ, BDNEIAJJCCF: true);
		}
		else
		{
			TargetSummary = HEODGCFIIHL.LCIMILLLHCL(GDLEOKDBOJD);
			LPPPAEJFEJG = 0f;
			KHALDOCEODL();
		}
	}

	private void KHALDOCEODL()
	{
		if (GDLEOKDBOJD == null)
		{
			BuffCount = 0;
			BuffItems.Clear();
			HFKJNBPPCPO("未选择目标实体", BDNEIAJJCCF: true);
			return;
		}
		if (GDLEOKDBOJD.NPNJFEFMCEN == null)
		{
			BuffCount = 0;
			BuffItems.Clear();
			HFKJNBPPCPO($"目标没有 BuffComp，Inst={GDLEOKDBOJD.DECAHODEMEC}", BDNEIAJJCCF: true);
			return;
		}
		GDLEOKDBOJD.NPNJFEFMCEN.CPBNDLCFFPL(OODJFNCODDB);
		BuffItems.Clear();
		BuffCount = OODJFNCODDB.Count;
		for (int i = 0; i < OODJFNCODDB.Count; i++)
		{
			HMNNDEOKFCD hMNNDEOKFCD = OODJFNCODDB.get_Item(i);
			string text = (string.IsNullOrEmpty(hMNNDEOKFCD.OCOOAOBGNGM) ? "未知" : hMNNDEOKFCD.OCOOAOBGNGM);
			NOIBENINIII nOIBENINIII = hMNNDEOKFCD.FOGGPDJOKBP;
			string source = ((nOIBENINIII == null) ? "null" : $"Uid={nOIBENINIII.EJNJEKKMDMC}, Inst={nOIBENINIII.DECAHODEMEC}, Type={nOIBENINIII.EOOGFICNNAN}");
			BuffItems.Add(new BuffPanelItem
			{
				title = $"[{i + 1}] {text} BuffId={hMNNDEOKFCD.MCECGOJNAPA} Uid={hMNNDEOKFCD.EEKPIJAHOFK} Count={hMNNDEOKFCD.PLOJGEPEHHL}/{hMNNDEOKFCD.BLJIOGBOKNK}",
				uid = hMNNDEOKFCD.EEKPIJAHOFK,
				buffId = hMNNDEOKFCD.MCECGOJNAPA,
				buffName = text,
				count = $"{hMNNDEOKFCD.PLOJGEPEHHL}/{hMNNDEOKFCD.BLJIOGBOKNK}",
				duration = hMNNDEOKFCD.FHGFCABIMMN,
				remainingTime = hMNNDEOKFCD.ENMHDEENNML(),
				progress = $"{hMNNDEOKFCD.NAEJIDJEDKH:P1}",
				sourceId = hMNNDEOKFCD.PMFHNCIIDAG,
				source = source,
				triggerType = $"{hMNNDEOKFCD.PGLFKGMIOIB}({(int)hMNNDEOKFCD.PGLFKGMIOIB})",
				triggerState = (hMNNDEOKFCD.IHCJCGLANHC ? hMNNDEOKFCD.AOLBANAKBBG : "无触发器(立即/无)"),
				conditionExpression = (string.IsNullOrEmpty(hMNNDEOKFCD.HCLKODOEKFN) ? "无" : hMNNDEOKFCD.HCLKODOEKFN),
				conditionResult = (hMNNDEOKFCD.FGAJJNGJPBP ? (hMNNDEOKFCD.OHOMLMLBEGN() ? "通过" : "不通过") : "无条件(默认通过)")
			});
		}
		HFKJNBPPCPO($"输出完成，共 {OODJFNCODDB.Count} 个 Buff", BDNEIAJJCCF: false);
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void CNPMLGFNCGE()
	{
		if (GDLEOKDBOJD.EJNJEKKMDMC == 0)
		{
			HFKJNBPPCPO("当前服务器已开启校验，本地生成的单位无法添加buff", BDNEIAJJCCF: true);
			return;
		}
		if (GDLEOKDBOJD == null)
		{
			HFKJNBPPCPO("未选择目标实体，无法添加Buff", BDNEIAJJCCF: true);
			return;
		}
		if (GDLEOKDBOJD.NPNJFEFMCEN == null)
		{
			HFKJNBPPCPO($"目标没有 BuffComp，Inst={GDLEOKDBOJD.DECAHODEMEC}", BDNEIAJJCCF: true);
			return;
		}
		if (AddBuffId == 0 || AddBuffCount <= 0)
		{
			HFKJNBPPCPO("BuffId 或 层数非法，无法添加Buff", BDNEIAJJCCF: true);
			return;
		}
		string aJMIBANPAAJ = ((GDLEOKDBOJD.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter) ? $"4#{GDLEOKDBOJD.EJNJEKKMDMC}#AddBuff@{AddBuffId}" : $"1#AddBuff@{AddBuffId}");
		LMPEDABGEMK.EFGJEDPMABF(aJMIBANPAAJ);
		LPPPAEJFEJG = 0f;
		KHALDOCEODL();
		HFKJNBPPCPO($"已添加Buff，BuffId={AddBuffId}, Count={AddBuffCount}, Source=Entity({GDLEOKDBOJD.DECAHODEMEC})", BDNEIAJJCCF: false);
	}

	private void Update()
	{
		if (AutoRefresh && GDLEOKDBOJD != null)
		{
			float num = HEBGLMOIGMP();
			if (!(Time.unscaledTime < LPPPAEJFEJG))
			{
				LPPPAEJFEJG = Time.unscaledTime + num;
				KHALDOCEODL();
			}
		}
	}

	private float HEBGLMOIGMP()
	{
		if (float.IsNaN(RefreshInterval) || float.IsInfinity(RefreshInterval) || RefreshInterval <= 0f)
		{
			RefreshInterval = 0.1f;
		}
		if (RefreshInterval < 0.02f)
		{
			RefreshInterval = 0.02f;
		}
		return RefreshInterval;
	}

	private void HFKJNBPPCPO(string DKMPBDOFJNA, bool BDNEIAJJCCF)
	{
		LastResult = (BDNEIAJJCCF ? ("错误: " + DKMPBDOFJNA) : DKMPBDOFJNA);
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override string NFOHNMBCPAM()
	{
		return "单位Buff查看";
	}
}
