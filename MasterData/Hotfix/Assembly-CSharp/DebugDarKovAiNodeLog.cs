using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class DebugDarKovAiNodeLog : DarKovMonoDebugBase<DebugDarKovAiNodeLog>
{
	private const string HJGDKDMAOOG = "AI/采集与筛选";

	private const string CICLLKLJJOD = "AI/怪物日志页签";

	private const string HIHIBMLOCGO = "AI/日志明细";

	private const string ENJGBDBGANB = "AI/BT核心分类";

	private const string JJKCCAOIPAL = "AI/性能";

	private const string HFHDPIDKBFI = "DebugDarKovAiNodeLog.EnableAiLog";

	private const float IPKHMGECCIP = 420f;

	public bool enableAiLog;

	public bool alsoToConsole = true;

	public bool pauseRefresh;

	public uint enemyIdFilter;

	public int maxMonsterPages = 64;

	[JDIMOFDFJIA]
	public string perMonsterCapacity = 1000 + " 条";

	[JDIMOFDFJIA]
	public string captureStatus = "未启用";

	public bool coreLogSwitch = true;

	public bool coreLogUtilityScore = true;

	public bool coreLogNodeResult;

	public bool coreLogTick;

	public List<string> typeFilter = new List<string>();

	public bool perfEnabled = true;

	public int perfIntervalMs = 30000;

	private readonly ONDKGBNKJLO GEEMGODAHIG = new ONDKGBNKJLO();

	private readonly JIMEJFOMINN CFDLMPGGLKI = new JIMEJFOMINN(MMIEBNJJKLJ.IMEHFOJFKKB);

	private readonly List<OFJDAIFPGKK> NKDOGPEDDLI = new List<OFJDAIFPGKK>();

	private string OMBMPPFLJLO = string.Empty;

	private bool ECKLHHJHMFO;

	private Vector2 MNDPILDECED;

	private Vector2 KEGIHFCJCBB;

	private GUIStyle AMGHKKENHAK;

	private GUIStyle BEHKICKGNKH;

	private GUIStyle FPELLDBMNIH;

	private bool NMKEGABINLK;

	private void JGPEKJCBBCN()
	{
		COOLCLKCIHO.IMEHFOJFKKB.AELNCDPLDII();
		OMBMPPFLJLO = string.Empty;
		BICPADGGMOC();
	}

	private void FHONFHKKELH()
	{
		CEJFFOIOEOF.OJADKFDGFAI();
	}

	private static IEnumerable<string> KHBHANLLANE()
	{
		return from type in typeof(NAKBLNOMEFH).Assembly.GetTypes()
			where !type.IsAbstract && type.IsSubclassOf(typeof(NAKBLNOMEFH))
			select type.Name into name
			orderby name
			select name;
	}

	private void KEBILAJFAKG()
	{
		enemyIdFilter = 0u;
		MGOHOKIHECP();
	}

	private void BMGHBPFHPMO()
	{
		if (enemyIdFilter == 0)
		{
			return;
		}
		COOLCLKCIHO iMEHFOJFKKB = COOLCLKCIHO.IMEHFOJFKKB;
		List<OFJDAIFPGKK> list = iMEHFOJFKKB.LJIJMBIOMKA(enemyIdFilter);
		if (list.Count == 0)
		{
			return;
		}
		try
		{
			string text = CFDLMPGGLKI.LOOIPEAKDJC(enemyIdFilter, list, iMEHFOJFKKB);
			Application.OpenURL("file:///" + text.Replace('\\', '/'));
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] EnemyId 日志导出失败：" + ex.Message);
		}
	}

	private void MGOHOKIHECP()
	{
		COOLCLKCIHO.IMEHFOJFKKB.PBEMKELKKPM(enemyIdFilter);
		BICPADGGMOC();
		HAEKOOIDLMH();
	}

	private void Update()
	{
		BICPADGGMOC();
		if (!pauseRefresh)
		{
			HAEKOOIDLMH();
		}
		int num = 0;
		if (GEEMGODAHIG.ENOAAPCJDNH && COOLCLKCIHO.IMEHFOJFKKB.ACLLHBGNOFA(GEEMGODAHIG.FNDBMKBNELO, out var CBJNHMPKKCN))
		{
			num = CBJNHMPKKCN.PLOJGEPEHHL;
		}
		captureStatus = (COOLCLKCIHO.IMEHFOJFKKB.CJKJGHJFENA ? "采集中" : "已停止并保留") + "；怪物页=" + NKDOGPEDDLI.Count + "；当前页=" + num + "/" + 1000;
	}

	private void FJKPEKLBECJ()
	{
		COOLCLKCIHO iMEHFOJFKKB = COOLCLKCIHO.IMEHFOJFKKB;
		perMonsterCapacity = 1000 + " 条";
		iMEHFOJFKKB.DBAPLGLNCIC = alsoToConsole;
		iMEHFOJFKKB.JOHNJFFNPKI = Mathf.Clamp(maxMonsterPages, 1, 256);
		HIIGJCANFIE.FKJALPEMAHL = false;
		PCLKIPPKHDH.OIONPMGFGGK = 16;
	}

	private void KPICFDAOKIL()
	{
		if (enableAiLog)
		{
			COOLCLKCIHO.IMEHFOJFKKB.MFCHBHCAILI();
		}
		else
		{
			COOLCLKCIHO.IMEHFOJFKKB.OIJIKNDDDPM();
		}
		FJKPEKLBECJ();
	}

	private static IEnumerable<uint> MGINHKCGLLB()
	{
		return COOLCLKCIHO.IMEHFOJFKKB.MGINHKCGLLB();
	}

	private void OnDestroy()
	{
		AGBBGNGLFEF();
		COOLCLKCIHO.IMEHFOJFKKB.OIJIKNDDDPM();
	}

	private static void JJCDHDOMABN(string ODKPJDPIGOE)
	{
		COOLCLKCIHO.IMEHFOJFKKB.CFAGEAGKLIM(0u, BHOCEFCGHKB.System, CIMGEFIEKLF.Runtime, "BT_PERF", ODKPJDPIGOE);
	}

	private string HCKIMNJKBJN(bool LNMPNOJOAPK)
	{
		if (!GEEMGODAHIG.ENOAAPCJDNH)
		{
			return "尚无怪物日志。启用 AI 日志后，命中筛选的怪物会自动建立独立页签。";
		}
		COOLCLKCIHO iMEHFOJFKKB = COOLCLKCIHO.IMEHFOJFKKB;
		MFKHBIPFIKJ jJHIEGJDPCP = GEEMGODAHIG.FNDBMKBNELO;
		if (!iMEHFOJFKKB.ACLLHBGNOFA(jJHIEGJDPCP, out var CBJNHMPKKCN))
		{
			return string.Empty;
		}
		return MMIEBNJJKLJ.IMEHFOJFKKB.KMNGABNNAEK(CBJNHMPKKCN, iMEHFOJFKKB.AOKHNOKFMIC(jJHIEGJDPCP), LNMPNOJOAPK);
	}

	private void AGOFCJJACPA()
	{
		PlayerPrefs.SetInt("DebugDarKovAiNodeLog.EnableAiLog", enableAiLog ? 1 : 0);
		PlayerPrefs.Save();
		KPICFDAOKIL();
	}

	private void KPEOMHHNFJK()
	{
		ODNKNAJMBKP();
		BICPADGGMOC();
		MNDPILDECED = GUILayout.BeginScrollView(MNDPILDECED, true, false, GUILayout.Height(42f));
		GUILayout.BeginHorizontal();
		for (int i = 0; i < NKDOGPEDDLI.Count; i++)
		{
			OFJDAIFPGKK oFJDAIFPGKK = NKDOGPEDDLI.get_Item(i);
			bool flag = !ECKLHHJHMFO && GEEMGODAHIG.ENOAAPCJDNH && GEEMGODAHIG.FNDBMKBNELO.Equals(oFJDAIFPGKK.OMLJOLDNBOE);
			string text = ((oFJDAIFPGKK.BFNMHCFDELN == IHJNDLNKEPK.Active) ? " 采集中" : " 已冻结");
			string text2 = (oFJDAIFPGKK.HAGICACOPEF ? " 覆盖" : string.Empty);
			if (GUILayout.Button(oFJDAIFPGKK.CEDBFDHEFNM + "  " + oFJDAIFPGKK.PLOJGEPEHHL + "/" + 1000 + text + text2, flag ? BEHKICKGNKH : FPELLDBMNIH, GUILayout.MinWidth(210f)))
			{
				GEEMGODAHIG.MLOGMAKDOEA(oFJDAIFPGKK.OMLJOLDNBOE, NKDOGPEDDLI);
				ECKLHHJHMFO = false;
				HAEKOOIDLMH();
			}
		}
		if (COOLCLKCIHO.IMEHFOJFKKB.GDANOPMKBNL > 0 && GUILayout.Button("系统  " + COOLCLKCIHO.IMEHFOJFKKB.GDANOPMKBNL + "/" + 1000, ECKLHHJHMFO ? BEHKICKGNKH : FPELLDBMNIH, GUILayout.MinWidth(120f)))
		{
			ECKLHHJHMFO = true;
			HAEKOOIDLMH();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndScrollView();
	}

	private void ODNKNAJMBKP()
	{
		if (AMGHKKENHAK == null)
		{
			AMGHKKENHAK = new GUIStyle(GUI.skin.textArea)
			{
				wordWrap = false,
				richText = false,
				fontSize = 11
			};
			BEHKICKGNKH = new GUIStyle(GUI.skin.button)
			{
				fontStyle = FontStyle.Bold
			};
			FPELLDBMNIH = new GUIStyle(GUI.skin.button);
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "AI分层日志";
	}

	private void HAEKOOIDLMH()
	{
		if (ECKLHHJHMFO)
		{
			List<NEBHGIIIPAJ> list = COOLCLKCIHO.IMEHFOJFKKB.GEJBOBMHDCP();
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.AppendLine("# AI 系统日志（不属于任何怪物，不参与怪物导出）");
			for (int num = list.Count - 1; num >= 0; num--)
			{
				stringBuilder.AppendLine(MMIEBNJJKLJ.IMEHFOJFKKB.MDBJCHFKAGE(list.get_Item(num)));
			}
			OMBMPPFLJLO = stringBuilder.ToString();
		}
		else
		{
			OMBMPPFLJLO = HCKIMNJKBJN(LNMPNOJOAPK: true);
		}
	}

	private void Start()
	{
		enableAiLog = PlayerPrefs.GetInt("DebugDarKovAiNodeLog.EnableAiLog", 0) != 0;
		POLCGMBONNO();
		MGOHOKIHECP();
		FJKPEKLBECJ();
		BAKHGLFCIBN();
		KPICFDAOKIL();
		OLHFGIDKPGO();
	}

	private void PPNLKDDDMCO()
	{
		if (!GEEMGODAHIG.ENOAAPCJDNH || ECKLHHJHMFO)
		{
			return;
		}
		COOLCLKCIHO iMEHFOJFKKB = COOLCLKCIHO.IMEHFOJFKKB;
		MFKHBIPFIKJ jJHIEGJDPCP = GEEMGODAHIG.FNDBMKBNELO;
		if (!iMEHFOJFKKB.ACLLHBGNOFA(jJHIEGJDPCP, out var CBJNHMPKKCN))
		{
			return;
		}
		try
		{
			string text = CFDLMPGGLKI.GIEEHAKHJHP(CBJNHMPKKCN, iMEHFOJFKKB.AOKHNOKFMIC(jJHIEGJDPCP));
			Application.OpenURL("file:///" + text.Replace('\\', '/'));
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 导出当前怪物日志失败：" + ex.Message);
		}
	}

	private void LGMHKAFOJPO()
	{
		ODNKNAJMBKP();
		KEGIHFCJCBB = GUILayout.BeginScrollView(KEGIHFCJCBB, GUILayout.Height(420f), GUILayout.ExpandWidth(expand: true));
		GUILayout.TextArea(OMBMPPFLJLO ?? string.Empty, AMGHKKENHAK, GUILayout.ExpandHeight(expand: true), GUILayout.ExpandWidth(expand: true));
		GUILayout.EndScrollView();
	}

	private void POLCGMBONNO()
	{
		HIIGJCANFIE.CENOPHIDDNH(typeFilter);
	}

	private void AGBBGNGLFEF()
	{
		if (NMKEGABINLK)
		{
			CEJFFOIOEOF.FGGGGDBLECM = (Action<string>)Delegate.Remove(CEJFFOIOEOF.FGGGGDBLECM, new Action<string>(JJCDHDOMABN));
			NMKEGABINLK = false;
		}
	}

	private void BAKHGLFCIBN()
	{
		PCLKIPPKHDH.LNMFCNBBOBK = coreLogSwitch;
		PCLKIPPKHDH.IAICJIJCONL = coreLogUtilityScore;
		PCLKIPPKHDH.LJPNCIELAMM = coreLogNodeResult;
		PCLKIPPKHDH.PJDDHAFCOJG = coreLogTick;
	}

	private void BICPADGGMOC()
	{
		NKDOGPEDDLI.Clear();
		NKDOGPEDDLI.AddRange(COOLCLKCIHO.IMEHFOJFKKB.BJIGCMLDCEA());
		GEEMGODAHIG.JEHMKBCOFCE(NKDOGPEDDLI);
		if (NKDOGPEDDLI.Count == 0 && COOLCLKCIHO.IMEHFOJFKKB.GDANOPMKBNL > 0)
		{
			ECKLHHJHMFO = true;
		}
	}

	private void FKAPDEAFOCH()
	{
		if (GEEMGODAHIG.ENOAAPCJDNH && !ECKLHHJHMFO)
		{
			GUIUtility.systemCopyBuffer = HCKIMNJKBJN(LNMPNOJOAPK: true);
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Invalid branch target*/;
	}

	private void OLHFGIDKPGO()
	{
		CEJFFOIOEOF.HOLINPNMPGD = Mathf.Max(1000, perfIntervalMs);
		if (perfEnabled && !NMKEGABINLK)
		{
			CEJFFOIOEOF.FGGGGDBLECM = (Action<string>)Delegate.Combine(CEJFFOIOEOF.FGGGGDBLECM, new Action<string>(JJCDHDOMABN));
			NMKEGABINLK = true;
		}
		else if (!perfEnabled)
		{
			AGBBGNGLFEF();
		}
	}
}
