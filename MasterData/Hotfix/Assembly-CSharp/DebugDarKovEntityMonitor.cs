using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovEntityMonitor : DarKovMonoDebugBase
{
	private const string NNOABMEPPBB = "目标选择";

	public uint targetInstanceId;

	public string monitorStatus = "未监控";

	private NOIBENINIII DOELOLPEPAN;

	private bool MEPGIEGBNOI;

	private const string NGHHBEKGBID = "实时状态";

	public string entityType = "-";

	public string entityIds = "-";

	public string enemyInfo = "-";

	public string entityState = "-";

	public string fsmState = "-";

	public string perceptionTarget = "-";

	private const string NHCFJDGAJCP = "行为层(Action)";

	[Multiline(6)]
	public string playingActions = "-";

	private const string IEKIAGIKBKG = "动画层(Animancer)";

	public string baseLayerInfo = "-";

	public string upperLayerInfo = "-";

	public string armLayerInfo = "-";

	private const string GNOCECDEKKO = "射击状态(ShootComp)";

	public string shootFireState = "-";

	public string shootTacAimState = "-";

	private const string OHGJBAIIGMD = "黑板关键值(Blackboard)";

	public string bbShootHold = "-";

	public string bbTacFire = "-";

	public string bbReload = "-";

	public string bbOther = "-";

	private const string LBFPFMDFLIM = "事件日志";

	public int maxLogCount = 50;

	[Multiline(20)]
	public string eventLog = "";

	private readonly List<string> LNGKJNCCHPM = new List<string>();

	private const string BMHNMOLFECJ = "详细日志(含状态快照)";

	public int maxDetailedLogCount = 300;

	public string detailedLogStatus = "0 / 300";

	public string lastExportPath = "-";

	private readonly List<string> CGPNNEKHLKO = new List<string>(300);

	private readonly StringBuilder OLGPPDJJPGN = new StringBuilder(512);

	private void HOGBBHIIABA(bool PBCPLAOCKAP)
	{
		NAGNGPDDKAC($"[射击-开火状态] ChangeFireState={PBCPLAOCKAP}", MJCKAFAFJCH: true);
	}

	private void EAALHIINFLK()
	{
		LNGKJNCCHPM.Clear();
		CGPNNEKHLKO.Clear();
		eventLog = "";
		detailedLogStatus = $"0 / {maxDetailedLogCount}";
	}

	private void DJOBKJJMOKJ(bool JGKHNFNFFLD)
	{
		NAGNGPDDKAC($"[射击-瞄准] IsAim={JGKHNFNFFLD}", MJCKAFAFJCH: true);
	}

	private void OnDestroy()
	{
		EFPJKJCANDF();
	}

	private void IMILAFEGNOG()
	{
		KOGLJBPFAHL kOGLJBPFAHL = DOELOLPEPAN.DIMLPEDMIBI?.NNGDJJABHDA;
		if (kOGLJBPFAHL == null)
		{
			baseLayerInfo = (upperLayerInfo = (armLayerInfo = "-"));
			return;
		}
		baseLayerInfo = string.Format("weight={0:F2}  clip={1}", kOGLJBPFAHL.GFLIIJJKJKH(0), kOGLJBPFAHL.IMDILDAHFMA(0) ?? "(无)");
		upperLayerInfo = string.Format("weight={0:F2}  clip={1}", kOGLJBPFAHL.GFLIIJJKJKH(1), kOGLJBPFAHL.IMDILDAHFMA(1) ?? "(无)");
		armLayerInfo = string.Format("weight={0:F2}  clip={1}", kOGLJBPFAHL.GFLIIJJKJKH(2), kOGLJBPFAHL.IMDILDAHFMA(2) ?? "(无)");
	}

	private void OJGMDLHFADC()
	{
		CGPNNEKHLKO.Clear();
		detailedLogStatus = $"0 / {maxDetailedLogCount}";
	}

	private void NACCHOJOKMP(CCHFMCOLAPB FEEFMPNHIOM)
	{
		MLDPBOHJMLB mLDPBOHJMLB = FEEFMPNHIOM as MLDPBOHJMLB;
		NAGNGPDDKAC($"[受击-伤害] intensity={mLDPBOHJMLB?.NGBEBINKNPA} dir={mLDPBOHJMLB?.NLNIOFKGBOH}", MJCKAFAFJCH: true);
	}

	private void FNJNJDJAMLP(bool GJALMEEPINC)
	{
		NAGNGPDDKAC($"[射击-开火] firstFire={GJALMEEPINC}");
	}

	private void FILIEDPEIFD(NOIBENINIII DKCCIKDMMLJ, string FPGBGDIPLOG, string EFGBOBEHCGC, int DBCJOJGIAGB, bool KHJGNCFHDKG)
	{
		if (MEPGIEGBNOI && DOELOLPEPAN != null && DKCCIKDMMLJ == DOELOLPEPAN)
		{
			NAGNGPDDKAC(string.Format("[动画结束] {0} clip={1} L={2} {3}", FPGBGDIPLOG, EFGBOBEHCGC, DBCJOJGIAGB, KHJGNCFHDKG ? "completed" : "interrupted"), MJCKAFAFJCH: true);
		}
	}

	private void LJGJPGFHCEL(string FEJNILNCPEL, string BHPNAHLMIHE)
	{
		NAGNGPDDKAC("[状态机切换] " + FEJNILNCPEL + " -> " + BHPNAHLMIHE, MJCKAFAFJCH: true);
	}

	private void BJEGMKCELOA(NOIBENINIII DKCCIKDMMLJ, string FPGBGDIPLOG, bool LKDOPCMKDKB)
	{
		if (MEPGIEGBNOI && DOELOLPEPAN != null && DKCCIKDMMLJ == DOELOLPEPAN)
		{
			NAGNGPDDKAC(LKDOPCMKDKB ? ("[行为-启动] " + FPGBGDIPLOG) : ("[行为-停止] " + FPGBGDIPLOG), MJCKAFAFJCH: true);
		}
	}

	private void GGOEFEDMPDH()
	{
		EFPJKJCANDF();
		if (!HEODGCFIIHL.JLJOLABANJN(targetInstanceId, out DOELOLPEPAN, out var PGJKIKKCAPJ))
		{
			monitorStatus = PGJKIKKCAPJ;
			return;
		}
		GPCAGFELKIJ();
		MEPGIEGBNOI = true;
		monitorStatus = $"监控中 [{DOELOLPEPAN.EOOGFICNNAN}] Uid={DOELOLPEPAN.EJNJEKKMDMC} Inst={DOELOLPEPAN.DECAHODEMEC}";
		entityType = DOELOLPEPAN.EOOGFICNNAN.ToString();
		entityIds = $"Uid={DOELOLPEPAN.EJNJEKKMDMC}  InstanceId={DOELOLPEPAN.DECAHODEMEC}";
		if (DOELOLPEPAN.LCJGEJKPIFD != null)
		{
			enemyInfo = $"EnemyId={DOELOLPEPAN.LCJGEJKPIFD.JMMBCAFFMFE}  ConfigId={DOELOLPEPAN.LCJGEJKPIFD.GIBDKHGPEMH}";
		}
		else
		{
			enemyInfo = "非怪物实体";
		}
		CGPNNEKHLKO.Clear();
		NAGNGPDDKAC("[Monitor] Start", MJCKAFAFJCH: true);
	}

	private void ENKAMEOKKKL()
	{
		NNPGLAJLNAD.NBFAOJMMLIO = (Action<NOIBENINIII, string, string, int>)Delegate.Remove(NNPGLAJLNAD.NBFAOJMMLIO, new Action<NOIBENINIII, string, string, int>(NBFAOJMMLIO));
		NNPGLAJLNAD.BANDJKMBLEH = (Action<NOIBENINIII, string, bool>)Delegate.Remove(NNPGLAJLNAD.BANDJKMBLEH, new Action<NOIBENINIII, string, bool>(BJEGMKCELOA));
		KOGLJBPFAHL.FINHBOFMBKJ = (Action<NOIBENINIII, int, float, float>)Delegate.Remove(KOGLJBPFAHL.FINHBOFMBKJ, new Action<NOIBENINIII, int, float, float>(FINHBOFMBKJ));
		KOGLJBPFAHL.FILIEDPEIFD = (Action<NOIBENINIII, string, string, int, bool>)Delegate.Remove(KOGLJBPFAHL.FILIEDPEIFD, new Action<NOIBENINIII, string, string, int, bool>(FILIEDPEIFD));
		if (DOELOLPEPAN.ENGDCHEGLNE != null)
		{
			DOELOLPEPAN.ENGDCHEGLNE.IJCINCPBPOP.MODICEEOPPK(FNJNJDJAMLP);
			DOELOLPEPAN.ENGDCHEGLNE.EDCJNMPLOFG.MODICEEOPPK(DJOBKJJMOKJ);
			DOELOLPEPAN.ENGDCHEGLNE.NLMEFONGDNL.MODICEEOPPK(EHKPBGIDHFG);
			DOELOLPEPAN.ENGDCHEGLNE.KPCFOMDPIJO.MODICEEOPPK(HOGBBHIIABA);
		}
		if (DOELOLPEPAN.EDOGJFBNOGG != null)
		{
			DOELOLPEPAN.EDOGJFBNOGG.MODICEEOPPK(GDNJENJKMKP.Damage, NACCHOJOKMP);
			DOELOLPEPAN.EDOGJFBNOGG.MODICEEOPPK(GDNJENJKMKP.KnockUp, CJIGGAMALEO);
			DOELOLPEPAN.EDOGJFBNOGG.MODICEEOPPK(GDNJENJKMKP.Repel, NPKOBCAKEHA);
		}
		if (DOELOLPEPAN.LJLGPNJMHOH != null)
		{
			DOELOLPEPAN.LJLGPNJMHOH.JHAKFNILBNO.MODICEEOPPK(NBIOJMJGKEP);
		}
		NDEGJAFACDJ(PEGKPGKABMP: false);
	}

	public override string NFOHNMBCPAM()
	{
		return "实体状态监控";
	}

	private void NECABNPFNCM()
	{
		FPLOPKOCIAO eNGDCHEGLNE = DOELOLPEPAN.ENGDCHEGLNE;
		if (eNGDCHEGLNE == null)
		{
			shootFireState = "-";
			shootTacAimState = "-";
		}
		else
		{
			shootFireState = $"IsKeepFiring={eNGDCHEGLNE.DCIAANEDMHN}  CanFire={eNGDCHEGLNE.EFIKNIMGMJN}";
			shootTacAimState = $"IsAim={eNGDCHEGLNE.LMAEKFMJLKA}  AimProcess={eNGDCHEGLNE.DBKAGANIMBE:F2}";
		}
	}

	private void NOJMLKBKIIO()
	{
		if (CGPNNEKHLKO.Count == 0)
		{
			lastExportPath = "无日志可导出";
			return;
		}
		string text = DateTime.Now.ToString("yyyyMMdd_HHmmss");
		string text2 = ((DOELOLPEPAN != null) ? $"Inst{DOELOLPEPAN.DECAHODEMEC}" : "NoEntity");
		string path = "EntityMonitor_" + text2 + "_" + text + ".txt";
		string text3 = Path.Combine(Application.persistentDataPath, "MonitorLogs");
		if (!Directory.Exists(text3))
		{
			Directory.CreateDirectory(text3);
		}
		string text4 = Path.Combine(text3, path);
		OLGPPDJJPGN.Clear();
		OLGPPDJJPGN.AppendLine("========== DarKov Entity Monitor — 详细日志 ==========");
		OLGPPDJJPGN.AppendLine($"导出时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
		OLGPPDJJPGN.AppendLine("实体: " + entityIds + "  " + enemyInfo);
		OLGPPDJJPGN.AppendLine($"条目数: {CGPNNEKHLKO.Count}");
		OLGPPDJJPGN.AppendLine("=====================================================");
		OLGPPDJJPGN.AppendLine();
		foreach (string item in CGPNNEKHLKO)
		{
			OLGPPDJJPGN.AppendLine(item);
		}
		OLGPPDJJPGN.AppendLine();
		OLGPPDJJPGN.AppendLine("==================== 导出结束 =======================");
		File.WriteAllText(text4, OLGPPDJJPGN.ToString(), Encoding.UTF8);
		lastExportPath = text4;
		Debug.Log("[EntityMonitor] 详细日志已导出: " + text4);
		Application.OpenURL("file:///" + text4.Replace("\\", "/"));
	}

	private void CJIGGAMALEO(CCHFMCOLAPB FEEFMPNHIOM)
	{
		NAGNGPDDKAC($"[受击-击飞] speed={(FEEFMPNHIOM as CNKLDCAFJMN)?.JENMMJFKBCO}", MJCKAFAFJCH: true);
	}

	private void FLLMONOIHHD()
	{
		if (targetInstanceId != 0)
		{
			GGOEFEDMPDH();
		}
	}

	private void NBIOJMJGKEP(MECPMNFJJNA JOCLPKEJGPM, MECPMNFJJNA MBDGOKCACLG)
	{
		NAGNGPDDKAC($"[生命状态] {JOCLPKEJGPM}", MJCKAFAFJCH: true);
	}

	private void NDEGJAFACDJ(bool PEGKPGKABMP)
	{
		List<LPNPEIINLJM> list = null;
		if (DOELOLPEPAN.HPMHAMDGPII?.FAAHPBHDGBB is MJFLLNHJKED mJFLLNHJKED)
		{
			list = mJFLLNHJKED.JLFONNACCLH;
		}
		else if (DOELOLPEPAN.HPMHAMDGPII?.FAAHPBHDGBB is FCFNHEEFPGL fCFNHEEFPGL)
		{
			list = fCFNHEEFPGL.JLFONNACCLH;
		}
		if (list == null)
		{
			return;
		}
		foreach (LPNPEIINLJM item in list)
		{
			if (PEGKPGKABMP)
			{
				item.DNDBKIGAABC = (Action<string, string>)Delegate.Combine(item.DNDBKIGAABC, new Action<string, string>(LJGJPGFHCEL));
			}
			else
			{
				item.DNDBKIGAABC = (Action<string, string>)Delegate.Remove(item.DNDBKIGAABC, new Action<string, string>(LJGJPGFHCEL));
			}
		}
	}

	private void MFAMBOOMANH()
	{
		IKGIAKKDHIC iKGIAKKDHIC = DOELOLPEPAN.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC == null)
		{
			bbShootHold = "-";
			bbTacFire = "-";
			bbReload = "-";
			bbOther = "-";
		}
		else
		{
			bbShootHold = string.Format("ShootHold={0}  ", iKGIAKKDHIC.HMJGALHBBFB("ShootHold"));
			bbTacFire = string.Format("FireBool={0}", iKGIAKKDHIC.HMJGALHBBFB("FireBool"));
			bbReload = string.Format("Reload={0}  ", iKGIAKKDHIC.HMJGALHBBFB("Reload")) + $"ReloadAction.Playing={iKGIAKKDHIC.HMJGALHBBFB<PEIDPBNKGCL>()}";
			bbOther = string.Format("Throwing={0}  ", iKGIAKKDHIC.HMJGALHBBFB("Throwing")) + string.Format("RunHold={0}", iKGIAKKDHIC.HMJGALHBBFB("RunHold"));
		}
	}

	private void NAGNGPDDKAC(string IHIJNGMLPPK, bool MJCKAFAFJCH = false)
	{
		string text = $"[{Time.frameCount}|{Time.time:F2}] {IHIJNGMLPPK}";
		LNGKJNCCHPM.Add(text);
		if (LNGKJNCCHPM.Count > maxLogCount)
		{
			LNGKJNCCHPM.RemoveAt(0);
		}
		OLGPPDJJPGN.Clear();
		for (int num = LNGKJNCCHPM.Count - 1; num >= 0; num--)
		{
			OLGPPDJJPGN.AppendLine(LNGKJNCCHPM.get_Item(num));
		}
		eventLog = OLGPPDJJPGN.ToString();
		if (MJCKAFAFJCH && MEPGIEGBNOI && DOELOLPEPAN != null)
		{
			string item = text + "\n" + NLKMFLKODFM();
			CGPNNEKHLKO.Add(item);
		}
		else
		{
			CGPNNEKHLKO.Add(text);
		}
		if (CGPNNEKHLKO.Count > maxDetailedLogCount)
		{
			CGPNNEKHLKO.RemoveAt(0);
		}
		detailedLogStatus = $"{CGPNNEKHLKO.Count} / {maxDetailedLogCount}";
	}

	private void GPCAGFELKIJ()
	{
		if (DOELOLPEPAN.ENGDCHEGLNE != null)
		{
			DOELOLPEPAN.ENGDCHEGLNE.IJCINCPBPOP.BKLNOBHICGJ(FNJNJDJAMLP);
			DOELOLPEPAN.ENGDCHEGLNE.EDCJNMPLOFG.BKLNOBHICGJ(DJOBKJJMOKJ);
			DOELOLPEPAN.ENGDCHEGLNE.NLMEFONGDNL.BKLNOBHICGJ(EHKPBGIDHFG);
			DOELOLPEPAN.ENGDCHEGLNE.KPCFOMDPIJO.BKLNOBHICGJ(HOGBBHIIABA);
		}
		if (DOELOLPEPAN.EDOGJFBNOGG != null)
		{
			DOELOLPEPAN.EDOGJFBNOGG.BKLNOBHICGJ(GDNJENJKMKP.Damage, NACCHOJOKMP);
			DOELOLPEPAN.EDOGJFBNOGG.BKLNOBHICGJ(GDNJENJKMKP.KnockUp, CJIGGAMALEO);
			DOELOLPEPAN.EDOGJFBNOGG.BKLNOBHICGJ(GDNJENJKMKP.Repel, NPKOBCAKEHA);
		}
		if (DOELOLPEPAN.LJLGPNJMHOH != null)
		{
			DOELOLPEPAN.LJLGPNJMHOH.JHAKFNILBNO.BKLNOBHICGJ(NBIOJMJGKEP);
		}
		NDEGJAFACDJ(PEGKPGKABMP: true);
		NNPGLAJLNAD.NBFAOJMMLIO = (Action<NOIBENINIII, string, string, int>)Delegate.Combine(NNPGLAJLNAD.NBFAOJMMLIO, new Action<NOIBENINIII, string, string, int>(NBFAOJMMLIO));
		NNPGLAJLNAD.BANDJKMBLEH = (Action<NOIBENINIII, string, bool>)Delegate.Combine(NNPGLAJLNAD.BANDJKMBLEH, new Action<NOIBENINIII, string, bool>(BJEGMKCELOA));
		KOGLJBPFAHL.FINHBOFMBKJ = (Action<NOIBENINIII, int, float, float>)Delegate.Combine(KOGLJBPFAHL.FINHBOFMBKJ, new Action<NOIBENINIII, int, float, float>(FINHBOFMBKJ));
		KOGLJBPFAHL.FILIEDPEIFD = (Action<NOIBENINIII, string, string, int, bool>)Delegate.Combine(KOGLJBPFAHL.FILIEDPEIFD, new Action<NOIBENINIII, string, string, int, bool>(FILIEDPEIFD));
	}

	private void EHKPBGIDHFG(NOIBENINIII IEELGIJIDAL, bool DFOHHLDOJHC, bool JAEMMAMECAP, bool LHONLGLADFD)
	{
		string text = ((IEELGIJIDAL != null) ? IEELGIJIDAL.DECAHODEMEC.ToString() : "null");
		NAGNGPDDKAC($"[射击-命中] targetInst={text} crit={DFOHHLDOJHC} kill={JAEMMAMECAP} penetrate={LHONLGLADFD}");
	}

	private void NPKOBCAKEHA(CCHFMCOLAPB FEEFMPNHIOM)
	{
		NAGNGPDDKAC("[受击-击退]", MJCKAFAFJCH: true);
	}

	private string NLKMFLKODFM()
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.AppendLine("    ┌── 状态快照 ──");
		JGEFLPEOMLG jGEFLPEOMLG = DOELOLPEPAN.HPMHAMDGPII?.FLFNHADCIIH;
		List<NNPGLAJLNAD> list = null;
		if (jGEFLPEOMLG is FGOPJLPJNBF fGOPJLPJNBF)
		{
			list = fGOPJLPJNBF.BEACCMAEOLE;
		}
		else if (jGEFLPEOMLG is GOFFJCGCKJD gOFFJCGCKJD)
		{
			list = gOFFJCGCKJD.BEACCMAEOLE;
		}
		stringBuilder.Append("    │ Actions: ");
		if (list != null)
		{
			bool flag = false;
			foreach (NNPGLAJLNAD item in list)
			{
				if (item.DEKFDKHELHK)
				{
					if (flag)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(item.GetType().Name);
					flag = true;
				}
			}
			if (!flag)
			{
				stringBuilder.Append("(无)");
			}
		}
		else
		{
			stringBuilder.Append("-");
		}
		stringBuilder.AppendLine();
		FPLOPKOCIAO eNGDCHEGLNE = DOELOLPEPAN.ENGDCHEGLNE;
		if (eNGDCHEGLNE != null)
		{
			stringBuilder.AppendLine($"    │ ShootComp: IsKeepFiring={eNGDCHEGLNE.DCIAANEDMHN}  CanFire={eNGDCHEGLNE.EFIKNIMGMJN}  IsAim={eNGDCHEGLNE.LMAEKFMJLKA}");
		}
		IKGIAKKDHIC iKGIAKKDHIC = DOELOLPEPAN.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC != null)
		{
			stringBuilder.AppendLine(string.Format("    │ BB: ShootHold={0}  ", iKGIAKKDHIC.HMJGALHBBFB("ShootHold")) + string.Format("FireBool={0}", iKGIAKKDHIC.HMJGALHBBFB("FireBool")));
			stringBuilder.AppendLine(string.Format("    │ BB: Reload={0}  ", iKGIAKKDHIC.HMJGALHBBFB("Reload")) + $"ReloadAction.Playing={iKGIAKKDHIC.HMJGALHBBFB<PEIDPBNKGCL>()}  " + string.Format("Throwing={0}  ", iKGIAKKDHIC.HMJGALHBBFB("Throwing")) + string.Format("RunHold={0}", iKGIAKKDHIC.HMJGALHBBFB("RunHold")));
		}
		List<LPNPEIINLJM> list2 = null;
		if (DOELOLPEPAN.HPMHAMDGPII?.FAAHPBHDGBB is MJFLLNHJKED mJFLLNHJKED)
		{
			list2 = mJFLLNHJKED.JLFONNACCLH;
		}
		else if (DOELOLPEPAN.HPMHAMDGPII?.FAAHPBHDGBB is FCFNHEEFPGL fCFNHEEFPGL)
		{
			list2 = fCFNHEEFPGL.JLFONNACCLH;
		}
		string text = ((list2 != null && list2.Count > 0) ? (list2.get_Item(0).IGECLPDNNLG ?? "-") : "-");
		stringBuilder.AppendLine("    │ FSM: " + text);
		KOGLJBPFAHL kOGLJBPFAHL = DOELOLPEPAN.DIMLPEDMIBI?.NNGDJJABHDA;
		if (kOGLJBPFAHL != null)
		{
			stringBuilder.AppendLine($"    │ Layers: B={kOGLJBPFAHL.GFLIIJJKJKH(0):F2} " + $"U={kOGLJBPFAHL.GFLIIJJKJKH(1):F2} " + $"A={kOGLJBPFAHL.GFLIIJJKJKH(2):F2}");
		}
		stringBuilder.Append("    └────────────");
		return stringBuilder.ToString();
	}

	private void FINHBOFMBKJ(NOIBENINIII DKCCIKDMMLJ, int DBCJOJGIAGB, float IOAANEAFHGG, float MBBDJOCMEHA)
	{
		if (MEPGIEGBNOI && DOELOLPEPAN != null && DKCCIKDMMLJ == DOELOLPEPAN)
		{
			NAGNGPDDKAC($"[动画层] L{DBCJOJGIAGB} {IOAANEAFHGG:F2}→{MBBDJOCMEHA:F2}", MJCKAFAFJCH: true);
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.状态与动作;
	}

	private void NBFAOJMMLIO(NOIBENINIII DKCCIKDMMLJ, string FPGBGDIPLOG, string EFGBOBEHCGC, int DBCJOJGIAGB)
	{
		if (MEPGIEGBNOI && DOELOLPEPAN != null && DKCCIKDMMLJ == DOELOLPEPAN)
		{
			NAGNGPDDKAC($"[动画播放] {FPGBGDIPLOG} clip={EFGBOBEHCGC} layer={DBCJOJGIAGB}");
		}
	}

	private void EFPJKJCANDF()
	{
		if (MEPGIEGBNOI && DOELOLPEPAN != null)
		{
			ENKAMEOKKKL();
			NAGNGPDDKAC("[Monitor] Stop");
		}
		MEPGIEGBNOI = false;
		DOELOLPEPAN = null;
		monitorStatus = "未监控";
	}

	private void Update()
	{
		if (!MEPGIEGBNOI || DOELOLPEPAN == null)
		{
			return;
		}
		List<LPNPEIINLJM> list = null;
		if (DOELOLPEPAN.HPMHAMDGPII?.FAAHPBHDGBB is MJFLLNHJKED mJFLLNHJKED)
		{
			list = mJFLLNHJKED.JLFONNACCLH;
		}
		else if (DOELOLPEPAN.HPMHAMDGPII?.FAAHPBHDGBB is FCFNHEEFPGL fCFNHEEFPGL)
		{
			list = fCFNHEEFPGL.JLFONNACCLH;
		}
		fsmState = ((list != null && list.Count > 0) ? (list.get_Item(0).IGECLPDNNLG ?? "-") : "-");
		if (DOELOLPEPAN.EFNIKCHMADF != null)
		{
			if (DOELOLPEPAN.EFNIKCHMADF.LADOMFNPHAO)
			{
				entityState = "Dead";
			}
			else if (DOELOLPEPAN.EFNIKCHMADF.ADDGHOKHADA)
			{
				entityState = "Dying";
			}
			else
			{
				entityState = "Alive";
			}
		}
		else
		{
			entityState = "-";
		}
		EFNJNPDBIBH eFNJNPDBIBH = DOELOLPEPAN.BLLNJPPEOKF?.FFEMOGKDGLP();
		if (eFNJNPDBIBH != null)
		{
			string text = (eFNJNPDBIBH.EADIPKHCNFB.HasValue ? eFNJNPDBIBH.EADIPKHCNFB.Value.ToString() : "无");
			perceptionTarget = "CurrentTarget=" + text;
		}
		else
		{
			perceptionTarget = "无BT/无感知";
		}
		MFDLKJGMGHB();
		IMILAFEGNOG();
		NECABNPFNCM();
		MFAMBOOMANH();
	}

	private void GJNHGAMLJGH(bool LJGHNNPAGKI)
	{
		NAGNGPDDKAC($"[射击-据枪] TacState={LJGHNNPAGKI}", MJCKAFAFJCH: true);
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		return HEODGCFIIHL.IGKDFJBJCOP(GAOIAFMJJNA.EnemyEntity);
	}

	private void MFDLKJGMGHB()
	{
		JGEFLPEOMLG jGEFLPEOMLG = DOELOLPEPAN.HPMHAMDGPII?.FLFNHADCIIH;
		List<NNPGLAJLNAD> list = null;
		if (jGEFLPEOMLG is FGOPJLPJNBF fGOPJLPJNBF)
		{
			list = fGOPJLPJNBF.BEACCMAEOLE;
		}
		else if (jGEFLPEOMLG is GOFFJCGCKJD gOFFJCGCKJD)
		{
			list = gOFFJCGCKJD.BEACCMAEOLE;
		}
		if (list == null)
		{
			playingActions = "-";
			return;
		}
		OLGPPDJJPGN.Clear();
		foreach (NNPGLAJLNAD item in list)
		{
			if (item.DEKFDKHELHK)
			{
				OLGPPDJJPGN.AppendLine("  > " + item.GetType().Name);
			}
		}
		playingActions = ((OLGPPDJJPGN.Length > 0) ? OLGPPDJJPGN.ToString() : "(无)");
	}
}
