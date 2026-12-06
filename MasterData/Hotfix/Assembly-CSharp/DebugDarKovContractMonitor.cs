using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class DebugDarKovContractMonitor : DarKovMonoDebugBase<DebugDarKovContractMonitor>
{
	public bool ShowScene = true;

	private int GGBFGJOJBCP = -1;

	private bool MNCGNCHIPPO = true;

	private readonly List<string> OIAMFHMHBLI = new List<string>();

	private readonly List<string> IKMGPNOJIIB = new List<string>();

	private readonly List<FHAFHCCEFLF> GBPJMGNPACE = new List<FHAFHCCEFLF>();

	private const int FMLNNAHPIMP = 50;

	public bool MIJHENBIIKJ
	{
		get
		{
			return LBKOMPDOMNL.JEKKLONAJKK;
		}
		set
		{
			LBKOMPDOMNL.JEKKLONAJKK = value;
		}
	}

	public bool MIJLNDCMDDK
	{
		get
		{
			return LBKOMPDOMNL.MIJLNDCMDDK;
		}
		set
		{
			LBKOMPDOMNL.MIJLNDCMDDK = value;
		}
	}

	public bool NAFOHJMMCND
	{
		get
		{
			return DKMCCFDAGOM.PFEMNEKFEBF;
		}
		set
		{
			DKMCCFDAGOM.PFEMNEKFEBF = value;
		}
	}

	private int JNMBCMFDCOD => LBKOMPDOMNL.IEIHADPNHLI;

	private List<string> FFOGOLKLHGJ
	{
		get
		{
			DBJLNBCNIAC();
			return OIAMFHMHBLI;
		}
	}

	private List<string> DFIBHFFIEDF
	{
		get
		{
			DBJLNBCNIAC();
			return IKMGPNOJIIB;
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "怪物契约对账";
	}

	private void DBJLNBCNIAC()
	{
		if (GGBFGJOJBCP == LBKOMPDOMNL.IAFJDOGNNLM && MNCGNCHIPPO == ShowScene)
		{
			return;
		}
		GGBFGJOJBCP = LBKOMPDOMNL.IAFJDOGNNLM;
		MNCGNCHIPPO = ShowScene;
		OIAMFHMHBLI.Clear();
		for (int i = 0; i < 10; i++)
		{
			int num = LBKOMPDOMNL.PAOIEOCAOPC((JIMIJNOKMLJ)i);
			if (num > 0)
			{
				OIAMFHMHBLI.Add(LBKOMPDOMNL.HEAKDELLBPK((JIMIJNOKMLJ)i) + " ×" + num);
			}
		}
		if (OIAMFHMHBLI.Count == 0)
		{
			OIAMFHMHBLI.Add("本局无违约。若怪物仍异常=不在已覆盖契约内,开[文件沉钩]深挖或用实体监控面板。");
		}
		LBKOMPDOMNL.AOKHNOKFMIC(GBPJMGNPACE);
		IKMGPNOJIIB.Clear();
		for (int j = Mathf.Max(0, GBPJMGNPACE.Count - 50); j < GBPJMGNPACE.Count; j++)
		{
			KMJAPAMDHKO(IKMGPNOJIIB, GBPJMGNPACE.get_Item(j), ShowScene);
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.状态与动作;
	}

	private void GIEEHAKHJHP()
	{
		DBJLNBCNIAC();
		StringBuilder stringBuilder = new StringBuilder(8192);
		stringBuilder.AppendLine("# 契约对账报告(怪物) " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		stringBuilder.AppendLine("# 数值全部来自运行时实测(与业务同帧同源),非配置表复述;责任层见每行竖线后结论。");
		stringBuilder.AppendLine("# │=案发前黑匣子现场(进局自动录,免复现);↳后果=已因果归并,处理根因即可。");
		stringBuilder.AppendLine();
		foreach (string item in OIAMFHMHBLI)
		{
			stringBuilder.AppendLine(item);
		}
		stringBuilder.AppendLine();
		List<string> list = new List<string>();
		for (int i = 0; i < GBPJMGNPACE.Count; i++)
		{
			KMJAPAMDHKO(list, GBPJMGNPACE.get_Item(i), MKCPLGOBMAP: true);
		}
		foreach (string item2 in list)
		{
			stringBuilder.AppendLine(item2);
		}
		string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "LocalCache", "Log"));
		Directory.CreateDirectory(fullPath);
		string text = Path.Combine(fullPath, "ContractReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
		File.WriteAllText(text, stringBuilder.ToString());
		Debug.Log("[契约对账] 报告已导出: " + text);
		Application.OpenURL("file:///" + text.Replace('\\', '/'));
	}

	private static void KMJAPAMDHKO(List<string> CMEGDKFJNDL, in FHAFHCCEFLF NECKPKCEBJM, bool MKCPLGOBMAP)
	{
		CMEGDKFJNDL.Add("f=" + NECKPKCEBJM.JBKOCGAADFA + " " + LBKOMPDOMNL.MDBJCHFKAGE(in NECKPKCEBJM));
		if (MKCPLGOBMAP && NECKPKCEBJM.PPGDKONNEKJ != null)
		{
			string[] pPGDKONNEKJ = NECKPKCEBJM.PPGDKONNEKJ;
			foreach (string text in pPGDKONNEKJ)
			{
				CMEGDKFJNDL.Add("   │ " + text);
			}
		}
		if (NECKPKCEBJM.AKFBPHIKGDJ != null)
		{
			CMEGDKFJNDL.Add("   ├ 配置: " + NECKPKCEBJM.AKFBPHIKGDJ);
		}
		CMEGDKFJNDL.Add("   └ " + LBKOMPDOMNL.LKNIBPKEADG(NECKPKCEBJM.BJHIGAPDGBP));
	}

	private void KGMHJINBNED()
	{
		LBKOMPDOMNL.NIJCKENBIHJ();
		GGBFGJOJBCP = -1;
	}
}
