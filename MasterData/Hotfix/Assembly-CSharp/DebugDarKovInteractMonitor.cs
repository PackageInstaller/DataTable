using System;
using System.Runtime.CompilerServices;
using System.Text;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovInteractMonitor : DarKovMonoDebugBase
{
	[CompilerGenerated]
	private sealed class FHDMLGNHKMP
	{
		public DebugDarKovInteractMonitor _003C_003E4__this;

		public string indent;

		public FHDMLGNHKMP()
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

	[CompilerGenerated]
	private sealed class CFFFCKJPEDJ
	{
		public bool any;

		public FHDMLGNHKMP CS_0024_003C_003E8__locals1;

		public CFFFCKJPEDJ()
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

		internal void POLGKGFFIOK(JFKCECHCMMP leaf)
		{
			any = true;
			CS_0024_003C_003E8__locals1._003C_003E4__this.OLGPPDJJPGN.AppendLine(CS_0024_003C_003E8__locals1.indent + "> " + leaf.GetType().Name);
		}
	}

	[CompilerGenerated]
	private sealed class LAIAHIIFIDK
	{
		public bool any;

		public DebugDarKovInteractMonitor _003C_003E4__this;

		public string indent;

		internal void FDPPLGKBAFL(GFPKAOMCCAD result)
		{
			if (result != null)
			{
				any = true;
				_003C_003E4__this.OLGPPDJJPGN.AppendLine(indent + "> " + result.GetType().Name);
			}
		}

		public LAIAHIIFIDK()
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

	private const string NNOABMEPPBB = "目标选择";

	public uint targetInstanceId;

	public string monitorStatus = "未监控";

	private NOIBENINIII DOELOLPEPAN;

	private bool MEPGIEGBNOI;

	private const string AIBFFOBHEHB = "基本信息";

	public string entityIds = "-";

	public string curStateId = "-";

	public uint nextSteate;

	private const string ABCFPDFFEMN = "InteractStateInfo (状态字段)";

	[Multiline(18)]
	public string stateInfoText = "-";

	private const string HIHIBMLOCGO = "交互详情 (Condition / Result)";

	[Multiline(6)]
	public string pickInfoText = "-";

	[Multiline(6)]
	public string autoInfoText = "-";

	[Multiline(6)]
	public string attackInfoText = "-";

	[Multiline(6)]
	public string performInfoText = "-";

	private const string DDOEICDMDPD = "EsIobjResult 测试";

	public AJHJLCHJLHH testResultType = AJHJLCHJLHH.PlayEmoji;

	public string testResultParameter = "0";

	[Multiline(3)]
	public string resultTestStatus = "未执行";

	private GFPKAOMCCAD GKJONHMBEND;

	private const string KFDOEDEKIDK = "范围绘制 (Gizmos)";

	public bool drawGizmos = true;

	public bool drawPickRange = true;

	public bool drawAttackCollision = true;

	public bool drawAutoRange = true;

	private readonly StringBuilder OLGPPDJJPGN = new StringBuilder(1024);

	private string NLINCJHJGAF => EPADIDPPIDB(testResultType);

	private static string EPADIDPPIDB(AJHJLCHJLHH PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case AJHJLCHJLHH.SwitchState:
			return "stateId (uint)";
		case AJHJLCHJLHH.CastSkill:
			return "skillId (uint)";
		case AJHJLCHJLHH.PlayFx:
		case AJHJLCHJLHH.PlayLoadingfx:
			return "effectId (uint)";
		case AJHJLCHJLHH.PlayEmoji:
			return "emojiId (uint)";
		case AJHJLCHJLHH.SpreadAlert:
			return "range(cm),alertValue，例如 500,100";
		default:
			return "无直接参数；若有需要，将从目标交互物 CtrlContext 补充";
		}
	}

	private void FLLMONOIHHD()
	{
		if (targetInstanceId != 0)
		{
			GGOEFEDMPDH();
		}
	}

	private string LFJDOOHMENO(FHKMCLOJIBG CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			return "InteractStateInfo == null";
		}
		OLGPPDJJPGN.Clear();
		OLGPPDJJPGN.AppendLine($"StateId          = {CBJNHMPKKCN.OLDDFFCJHHO}");
		OLGPPDJJPGN.AppendLine($"ActivePick       = {CBJNHMPKKCN.MBPPEJKHOEG}");
		OLGPPDJJPGN.AppendLine($"ActiveAuto       = {CBJNHMPKKCN.PHFOFABHLKD}");
		OLGPPDJJPGN.AppendLine($"ActiveAttack     = {CBJNHMPKKCN.KELBPMLGAHE}");
		OLGPPDJJPGN.AppendLine($"ActiveBlockMove  = {CBJNHMPKKCN.CMIGHBDAHFC}");
		OLGPPDJJPGN.AppendLine($"ActiveBlockBullet= {CBJNHMPKKCN.ELDNGDADCKP}");
		OLGPPDJJPGN.AppendLine($"ShowFinish       = {CBJNHMPKKCN.CFHCDPHLFGL}");
		OLGPPDJJPGN.AppendLine($"IsPerformState   = {CBJNHMPKKCN.MLNKHKJHKGG}");
		OLGPPDJJPGN.AppendLine($"Offset           = {CBJNHMPKKCN.ADFJIOPPCGK}");
		OLGPPDJJPGN.AppendLine("AniTag           = " + (string.IsNullOrEmpty(CBJNHMPKKCN.MDPDHMDKFDF) ? "(空)" : CBJNHMPKKCN.MDPDHMDKFDF));
		OLGPPDJJPGN.AppendLine($"Timeline         = {CBJNHMPKKCN.DFIBHFFIEDF}");
		OLGPPDJJPGN.AppendLine("PickInfo         = " + ((CBJNHMPKKCN.GGEJCJKPBNP != null) ? "有" : "null"));
		OLGPPDJJPGN.AppendLine("AutoInfo         = " + ((CBJNHMPKKCN.DDIALIBMIKC != null) ? "有" : "null"));
		OLGPPDJJPGN.AppendLine("AttackInfo       = " + ((CBJNHMPKKCN.PMELBFHPIOP != null) ? "有" : "null"));
		OLGPPDJJPGN.AppendLine("PerformInfo      = " + ((CBJNHMPKKCN.NKBKBBJICLL != null) ? "有" : "null"));
		return OLGPPDJJPGN.ToString();
	}

	private void HJLLIIDJOKF(GNJOLCEGFNA EDPAADEAPJP, string EMFNIKDGKHG)
	{
		LAIAHIIFIDK CS_0024_003C_003E8__locals9 = new LAIAHIIFIDK();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.indent = EMFNIKDGKHG;
		if (EDPAADEAPJP == null)
		{
			OLGPPDJJPGN.AppendLine(CS_0024_003C_003E8__locals9.indent + "(无)");
			return;
		}
		CS_0024_003C_003E8__locals9.any = false;
		EDPAADEAPJP.PAPBEMBLBMO((GFPKAOMCCAD result) =>
		{
			if (result != null)
			{
				CS_0024_003C_003E8__locals9.any = true;
				CS_0024_003C_003E8__locals9._003C_003E4__this.OLGPPDJJPGN.AppendLine(CS_0024_003C_003E8__locals9.indent + "> " + result.GetType().Name);
			}
		});
		if (!CS_0024_003C_003E8__locals9.any)
		{
			OLGPPDJJPGN.AppendLine(CS_0024_003C_003E8__locals9.indent + "(空集合)");
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "交互物状态监控";
	}

	private string KDLBNIFFMBH(string LCHEENAAGGA, MELNGAHFKKB CBJNHMPKKCN, bool ECACABAAFDJ)
	{
		OLGPPDJJPGN.Clear();
		OLGPPDJJPGN.AppendLine($"[{LCHEENAAGGA}] Active={ECACABAAFDJ}");
		if (CBJNHMPKKCN == null)
		{
			OLGPPDJJPGN.AppendLine("  (无配置)");
			return OLGPPDJJPGN.ToString();
		}
		OLGPPDJJPGN.AppendLine("  Condition:");
		PBIEJKLGJKN(CBJNHMPKKCN.DFDGMMHKHGI, "    ");
		OLGPPDJJPGN.AppendLine("  Result:");
		HJLLIIDJOKF(CBJNHMPKKCN.KMJFHKHIHJC, "    ");
		return OLGPPDJJPGN.ToString();
	}

	private void HAKCCDFPACF(BNLDIHEGMIB AJBCCPILJJM, Color DEMILDDLMBN)
	{
		if (AJBCCPILJJM == null)
		{
			return;
		}
		Gizmos.color = DEMILDDLMBN;
		if (AJBCCPILJJM == null)
		{
			return;
		}
		if (!(AJBCCPILJJM is FPHGDKJCODL fPHGDKJCODL))
		{
			if (!(AJBCCPILJJM is KBKAGNHHHOB kBKAGNHHHOB))
			{
				if (AJBCCPILJJM is GNINIAJECAG gNINIAJECAG)
				{
					GNINIAJECAG gNINIAJECAG2 = gNINIAJECAG;
					Gizmos.DrawWireSphere(gNINIAJECAG2.LLNFIDOBHCG, gNINIAJECAG2.JACBPAFOIKJ);
					Gizmos.DrawWireSphere(gNINIAJECAG2.LLNFIDOBHCG, gNINIAJECAG2.EFBOPPNEMKD);
				}
			}
			else
			{
				KBKAGNHHHOB kBKAGNHHHOB2 = kBKAGNHHHOB;
				Matrix4x4 matrix = Gizmos.matrix;
				Gizmos.matrix = Matrix4x4.TRS(kBKAGNHHHOB2.LLNFIDOBHCG, kBKAGNHHHOB2.MBBACMGANGM, Vector3.one);
				Gizmos.DrawWireCube(Vector3.zero, kBKAGNHHHOB2.KBMNHHOBIIA);
				Gizmos.matrix = matrix;
			}
		}
		else
		{
			FPHGDKJCODL fPHGDKJCODL2 = fPHGDKJCODL;
			Gizmos.DrawWireSphere(fPHGDKJCODL2.LLNFIDOBHCG, fPHGDKJCODL2.IOGPPMLPBDE);
		}
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		return HEODGCFIIHL.IGKDFJBJCOP(new GAOIAFMJJNA[1] { GAOIAFMJJNA.InterationEntity }, false);
	}

	private void EFPJKJCANDF()
	{
		CNPLFLKMHBL(CDCDNPHKEJC: false);
		MEPGIEGBNOI = false;
		DOELOLPEPAN = null;
		monitorStatus = "未监控";
	}

	private void CNPLFLKMHBL(bool CDCDNPHKEJC)
	{
		if (GKJONHMBEND == null)
		{
			if (CDCDNPHKEJC)
			{
				resultTestStatus = "当前没有运行中的 Loading / Hold Result";
			}
			return;
		}
		try
		{
			if (GKJONHMBEND is NHHAGHNIONO)
			{
				GKJONHMBEND.NAOHDGDPMEK(DOELOLPEPAN);
			}
			else if (GKJONHMBEND is JEFCGIHHNED)
			{
				GKJONHMBEND.FIGBNJFFPAI(DOELOLPEPAN, DOELOLPEPAN);
			}
			if (CDCDNPHKEJC)
			{
				resultTestStatus = "已停止 Loading / Hold Result";
			}
		}
		catch (Exception ex)
		{
			resultTestStatus = "停止 Result 失败: " + ex.Message;
			Debug.LogException(ex);
		}
		finally
		{
			GKJONHMBEND = null;
		}
	}

	private void MEOIEGKHEOI(Color DEMILDDLMBN)
	{
		IOGEODDMGCJ nIDNEAJCGIG = DOELOLPEPAN.NIDNEAJCGIG;
		if (nIDNEAJCGIG == null || !nIDNEAJCGIG.LHMBJEGNMBN)
		{
			return;
		}
		EMNMIEHMDCH eMNMIEHMDCH = DOELOLPEPAN.COAJIAIFHLN;
		if (eMNMIEHMDCH != null)
		{
			Gizmos.color = DEMILDDLMBN;
			Matrix4x4 matrix = Gizmos.matrix;
			Gizmos.matrix = Matrix4x4.TRS(eMNMIEHMDCH.NNIKPDKALCI, eMNMIEHMDCH.GKNDENADGJN, Vector3.one);
			GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = nIDNEAJCGIG.HJOOGFPJGEP;
			switch (iCBOBKCDFBF.NLCEOGLCJCH)
			{
			case JJHIGFGHGMP.Cube:
				Gizmos.DrawWireCube(iCBOBKCDFBF.LLNFIDOBHCG, iCBOBKCDFBF.OCIPEFDNGOB);
				break;
			case JJHIGFGHGMP.Sphere:
				Gizmos.DrawWireSphere(iCBOBKCDFBF.LLNFIDOBHCG, nIDNEAJCGIG.EAEOCKOMKAO);
				break;
			default:
				Gizmos.DrawWireSphere(iCBOBKCDFBF.LLNFIDOBHCG, nIDNEAJCGIG.EAEOCKOMKAO);
				break;
			}
			Gizmos.matrix = matrix;
		}
	}

	public void GOONJPFGFKL()
	{
		if (DOELOLPEPAN != null && nextSteate != 0)
		{
			DOELOLPEPAN.KOLPLDHJBPC?.LPPAJJGAGKC(nextSteate);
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
		MEPGIEGBNOI = true;
		monitorStatus = $"监控中 [{DOELOLPEPAN.EOOGFICNNAN}] Uid={DOELOLPEPAN.EJNJEKKMDMC} Inst={DOELOLPEPAN.DECAHODEMEC}";
		entityIds = $"Uid={DOELOLPEPAN.EJNJEKKMDMC}  InstanceId={DOELOLPEPAN.DECAHODEMEC}";
		BJKJLDGBGOL();
	}

	private void PBIEJKLGJKN(JFKCECHCMMP FJPEDDJOIPP, string EMFNIKDGKHG)
	{
		FHDMLGNHKMP fHDMLGNHKMP = new FHDMLGNHKMP();
		fHDMLGNHKMP._003C_003E4__this = this;
		fHDMLGNHKMP.indent = EMFNIKDGKHG;
		if (FJPEDDJOIPP == null)
		{
			OLGPPDJJPGN.AppendLine(fHDMLGNHKMP.indent + "(无)");
		}
		else if (FJPEDDJOIPP is AGIDMJMDBGA aGIDMJMDBGA)
		{
			CFFFCKJPEDJ CS_0024_003C_003E8__locals7 = new CFFFCKJPEDJ();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = fHDMLGNHKMP;
			CS_0024_003C_003E8__locals7.any = false;
			aGIDMJMDBGA.LMFDIBCAOKH((JFKCECHCMMP leaf) =>
			{
				CS_0024_003C_003E8__locals7.any = true;
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1._003C_003E4__this.OLGPPDJJPGN.AppendLine(CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.indent + "> " + leaf.GetType().Name);
			});
			if (!CS_0024_003C_003E8__locals7.any)
			{
				OLGPPDJJPGN.AppendLine(CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.indent + "(" + aGIDMJMDBGA.GetType().Name + " 无子条件)");
			}
		}
		else
		{
			OLGPPDJJPGN.AppendLine(fHDMLGNHKMP.indent + "> " + FJPEDDJOIPP.GetType().Name);
		}
	}

	private void FMBMJPDIPLF()
	{
		if (!MEPGIEGBNOI || DOELOLPEPAN == null)
		{
			resultTestStatus = "请先选择交互物并开始监控";
			return;
		}
		CNPLFLKMHBL(CDCDNPHKEJC: false);
		string text = $"{(int)testResultType}:{testResultParameter}";
		GFPKAOMCCAD gFPKAOMCCAD = KOGHHNJMGHO.EEKLDNNEKOI((int)testResultType, text.Split(':'));
		if (gFPKAOMCCAD == null)
		{
			resultTestStatus = "错误";
			return;
		}
		try
		{
			switch (testResultType)
			{
			case AJHJLCHJLHH.SpreadAlert:
				gFPKAOMCCAD.ILKCLGKALGL(DOELOLPEPAN);
				break;
			case AJHJLCHJLHH.PlayLoadingfx:
				gFPKAOMCCAD.CHGIPHLADKD(DOELOLPEPAN);
				GKJONHMBEND = gFPKAOMCCAD;
				break;
			case AJHJLCHJLHH.PlayNpcfx:
				gFPKAOMCCAD.HLJJBFMFKNL(DOELOLPEPAN, DOELOLPEPAN);
				GKJONHMBEND = gFPKAOMCCAD;
				break;
			case AJHJLCHJLHH.PlayCs:
				(gFPKAOMCCAD as FHJMOLMPODB).IEPPECHLFCD(testResultParameter);
				gFPKAOMCCAD.CGOLMBEAJIA(DOELOLPEPAN);
				GKJONHMBEND = gFPKAOMCCAD;
				break;
			default:
				gFPKAOMCCAD.CGOLMBEAJIA(DOELOLPEPAN);
				break;
			}
			resultTestStatus = $"已执行 {testResultType} ({gFPKAOMCCAD.GetType().Name})";
		}
		catch (Exception ex)
		{
			resultTestStatus = $"执行 {testResultType} 失败: {ex.Message}";
			Debug.LogException(ex);
		}
	}

	private void BJKJLDGBGOL()
	{
		if (MEPGIEGBNOI && DOELOLPEPAN != null)
		{
			OKPEDDNDDDK kOLPLDHJBPC = DOELOLPEPAN.KOLPLDHJBPC;
			if (kOLPLDHJBPC == null)
			{
				stateInfoText = "该实体无 InteractCtrlComp";
				return;
			}
			FHKMCLOJIBG fHKMCLOJIBG = kOLPLDHJBPC.LJLEALOFAFO;
			curStateId = ((fHKMCLOJIBG != null) ? fHKMCLOJIBG.OLDDFFCJHHO.ToString() : "-");
			stateInfoText = LFJDOOHMENO(fHKMCLOJIBG);
			pickInfoText = KDLBNIFFMBH("Pick", fHKMCLOJIBG?.GGEJCJKPBNP, fHKMCLOJIBG?.MBPPEJKHOEG ?? false);
			autoInfoText = KDLBNIFFMBH("Auto", fHKMCLOJIBG?.DDIALIBMIKC, fHKMCLOJIBG?.PHFOFABHLKD ?? false);
			attackInfoText = KDLBNIFFMBH("Attack", fHKMCLOJIBG?.PMELBFHPIOP, fHKMCLOJIBG?.KELBPMLGAHE ?? false);
			performInfoText = KDLBNIFFMBH("Perform", fHKMCLOJIBG?.NKBKBBJICLL, fHKMCLOJIBG?.MLNKHKJHKGG ?? false);
		}
	}

	private void NIFIBOLFGNH()
	{
		CNPLFLKMHBL(CDCDNPHKEJC: true);
	}

	private BNLDIHEGMIB NFMJCBLJMGL()
	{
		try
		{
			return DOELOLPEPAN.HFPBLLKMPLC?.FJABCJPEOOM();
		}
		catch
		{
			return null;
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private BNLDIHEGMIB PIDBHAJFFHM()
	{
		try
		{
			FHKMCLOJIBG fHKMCLOJIBG = DOELOLPEPAN.KOLPLDHJBPC?.LJLEALOFAFO;
			if (fHKMCLOJIBG == null || !fHKMCLOJIBG.PHFOFABHLKD)
			{
				return null;
			}
			return DOELOLPEPAN.CAOAEDFGECI?.FJABCJPEOOM();
		}
		catch
		{
			return null;
		}
	}

	private void OnDrawGizmos()
	{
		if (drawGizmos && MEPGIEGBNOI && DOELOLPEPAN != null)
		{
			if (drawPickRange)
			{
				BNLDIHEGMIB aJBCCPILJJM = NFMJCBLJMGL();
				HAKCCDFPACF(aJBCCPILJJM, Color.red);
			}
			if (drawAutoRange)
			{
				BNLDIHEGMIB aJBCCPILJJM2 = PIDBHAJFFHM();
				HAKCCDFPACF(aJBCCPILJJM2, Color.blue);
			}
			if (drawAttackCollision)
			{
				MEOIEGKHEOI(Color.yellow);
			}
		}
	}

	private void OnDestroy()
	{
		EFPJKJCANDF();
	}

	private void Update()
	{
		if (MEPGIEGBNOI && DOELOLPEPAN != null)
		{
			BJKJLDGBGOL();
		}
	}
}
