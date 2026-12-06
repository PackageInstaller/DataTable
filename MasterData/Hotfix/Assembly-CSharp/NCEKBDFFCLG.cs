using System;
using UnityEngine;

public static class NCEKBDFFCLG
{
	private static NOJHACCONIO FMFPGDGHPIK(EHHLLMDBJGB CLJAGNNBCDP)
	{
		NOJHACCONIO nOJHACCONIO = LLIEDGEAIKA.LNLJGJNIHLM(CLJAGNNBCDP.AHHEGJHDLCE);
		if (CLJAGNNBCDP.BIICAMDJPOP && (CLJAGNNBCDP.AHHEGJHDLCE == OFPAGOCENBP.Blocking || CLJAGNNBCDP.AHHEGJHDLCE == OFPAGOCENBP.Cinematic))
		{
			nOJHACCONIO |= LLIEDGEAIKA.OOLMAFMOHCH;
		}
		return nOJHACCONIO;
	}

	private static bool MMHGALAIOOA(DIBNAMHNDIH CMNDEBBHFHG, EHHLLMDBJGB CLJAGNNBCDP, int JFDBEBMJNEE, string IMJEPJKHLDA, CFJNEFGKILH OCNLNDDDMFI, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (CLJAGNNBCDP == null)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Step", "步骤为空。请删掉这一行或补齐步骤内容。");
			return false;
		}
		bool result = true;
		if (string.IsNullOrEmpty(CLJAGNNBCDP.BJHIGAPDGBP))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Id", "步骤标识为空。请给这一步填一个标识,便于定位与调试。");
			result = false;
		}
		if (CLJAGNNBCDP.GAFMKEAFHLD == null || string.IsNullOrEmpty(CLJAGNNBCDP.GAFMKEAFHLD.NLCEOGLCJCH))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "AdvanceOn", "没有配置推进条件,这一步永远不会结束。请填一个推进条件,只想立即翻页就填 Immediate。");
			result = false;
		}
		else if (!JPGGJIDOMLD(CLJAGNNBCDP.GAFMKEAFHLD, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "AdvanceOn", IMJEPJKHLDA, OCNLNDDDMFI, HHFNBNJIJJB))
		{
			result = false;
		}
		if (CLJAGNNBCDP.NHDDADJCDKL != null)
		{
			for (int i = 0; i < CLJAGNNBCDP.NHDDADJCDKL.Length; i++)
			{
				if (!FJGABLCPEFM(CLJAGNNBCDP.NHDDADJCDKL[i], CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, IMJEPJKHLDA, OCNLNDDDMFI, HHFNBNJIJJB))
				{
					result = false;
				}
			}
		}
		if (CLJAGNNBCDP.FHGIFFCLNHN < 0f)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "TimeoutSeconds", "超时秒数是负数。请填 0 表示不限,或填一个正数。");
			result = false;
		}
		if (!DAIPCGBDMMN(CMNDEBBHFHG, CLJAGNNBCDP, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB))
		{
			result = false;
		}
		if (!OCKHAHNPOCC(CMNDEBBHFHG, CLJAGNNBCDP, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB))
		{
			result = false;
		}
		return result;
	}

	private static bool BIOFCKCFPDI(LECJFHMHIPM FEEFMPNHIOM)
	{
		if (FEEFMPNHIOM >= LECJFHMHIPM.MoveStick)
		{
			return (int)FEEFMPNHIOM < JLJOHKJLELI.LHNLMDGKFEL;
		}
		return false;
	}

	private static bool DEAFKKDBEDP(BCOHFDBCDEI IPOOHDCBDBG, string MOFINOEMDNB, int JFDBEBMJNEE, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (!(IPOOHDCBDBG.JJJJFNFNCAI is KNHMBLKFIJM kNHMBLKFIJM))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Resource", "资源表现参数类型不对。请用 GuideCueArgs.Resource 构造参数。");
			return false;
		}
		bool flag = kNHMBLKFIJM.HFFEDMOKFMB != null && kNHMBLKFIJM.HFFEDMOKFMB.Length != 0;
		bool flag2 = kNHMBLKFIJM.FAGBCCJCFDE != null && kNHMBLKFIJM.FAGBCCJCFDE.Length != 0;
		if (!flag && !flag2)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Resource", "资源表现既没有出现行也没有消失组,这一条什么都不做。请至少配一侧。");
			return false;
		}
		int num = 0;
		while (flag && num < kNHMBLKFIJM.HFFEDMOKFMB.Length)
		{
			GIIIJJKFICF gIIIJJKFICF = kNHMBLKFIJM.HFFEDMOKFMB[num];
			if (gIIIJJKFICF == null || string.IsNullOrEmpty(gIIIJJKFICF.LPKNPCOLKDJ))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Resource", "第 " + (num + 1) + " 条出现资源没有填资源路径。请在 es_tutorial_resource 的 path 列补上。");
				return false;
			}
			if (gIIIJJKFICF.HPJHGCMDJAB == IOLJDCILMLN.Anchor && string.IsNullOrEmpty(gIIIJJKFICF.MDLNJHNCODL))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Resource", "第 " + (num + 1) + " 条出现资源的锚点挂点没有填锚点 id。请按 anchor:锚点id 填写。");
				return false;
			}
			if (gIIIJJKFICF.HPJHGCMDJAB == IOLJDCILMLN.UiPath && string.IsNullOrEmpty(gIIIJJKFICF.LNICIIFNKFK))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Resource", "第 " + (num + 1) + " 条出现资源的界面路径为空。请填一条相对全局界面根的节点名链。");
				return false;
			}
			num++;
		}
		return true;
	}

	private static bool KMEBKBIMJLI(DEJDBPAIABM MGECHKNIMJO, string MOFINOEMDNB, int JFDBEBMJNEE, string JGKAHBPHPFO, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (!(MGECHKNIMJO.JJJJFNFNCAI is JMNOHAABADC { HPJHGCMDJAB: var dHOGPBPMDNP } jMNOHAABADC))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面出现条件没有填参数。请用 GuideCondArgs.UiVisiblePath 填界面路径,或用 GuideCondArgs.UiVisibleHud 填 HUD 元素键,否则这一步永远不会满足。");
			return false;
		}
		switch (dHOGPBPMDNP)
		{
		case DHOGPBPMDNP.HudElement:
			if (!BIOFCKCFPDI(jMNOHAABADC.ICHMKKEHLEI))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面出现条件填了一个不存在的 HUD 元素键。请从 EGuideHudElement 里挑一个已在 HUD 清单登记的元素,元素键与高亮的 HighlightHud 用的是同一份清单。");
				return false;
			}
			break;
		case DHOGPBPMDNP.NodePath:
			if (string.IsNullOrEmpty(jMNOHAABADC.GMAFDLPAJJE))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面出现条件的界面路径为空。请填一条相对全局界面根的节点名链,形如“组节点名/面板节点名/.../目标节点名”,层级名照运行时 Hierarchy 抄即可,写法与高亮的 HighlightPath 完全一致。");
				return false;
			}
			break;
		default:
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面出现条件既没有填界面路径也没有填 HUD 元素键,等于没有指定要等哪个界面。请用 GuideCondArgs.UiVisiblePath 填界面路径,要等的是 HUD 上的按钮就改用 GuideCondArgs.UiVisibleHud。");
			return false;
		}
		return true;
	}

	private static bool KGKAOENJENF(DEJDBPAIABM MGECHKNIMJO, string MOFINOEMDNB, int JFDBEBMJNEE, string JGKAHBPHPFO, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (!(MGECHKNIMJO.JJJJFNFNCAI is LMCMKCECEBO lMCMKCECEBO))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务推进条件没有填参数。请用 GuideCondArgs.BizKick 填上与业务约定的推进标识,否则这一步永远不会满足。");
			return false;
		}
		if (string.IsNullOrEmpty(lMCMKCECEBO.OMLJOLDNBOE))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务推进条件的推进标识为空。请填一个全局唯一的标识(建议用“流程标识.步骤标识”),业务侧用同一个标识调 DarKovGuideEventHub.NotifyGuideKick 才能推进这一步。");
			return false;
		}
		return true;
	}

	private static NOJHACCONIO JMACBNLMLBG(DEJDBPAIABM MGECHKNIMJO)
	{
		if (MGECHKNIMJO == null)
		{
			return NOJHACCONIO.None;
		}
		if (MGECHKNIMJO.NLCEOGLCJCH == "AnyOf")
		{
			if (MGECHKNIMJO.JJJJFNFNCAI is FGKEMELMIHF fGKEMELMIHF)
			{
				return JMACBNLMLBG(fGKEMELMIHF.AMIMBJODCHH) | JMACBNLMLBG(fGKEMELMIHF.FKHICHLCKIP);
			}
			return NOJHACCONIO.None;
		}
		if (MGECHKNIMJO.NLCEOGLCJCH == "RegionEnter")
		{
			return NOJHACCONIO.Move;
		}
		if (MGECHKNIMJO.NLCEOGLCJCH == "VolumeTrigger")
		{
			return NOJHACCONIO.Move;
		}
		if (MGECHKNIMJO.NLCEOGLCJCH != "BizEvent")
		{
			return NOJHACCONIO.None;
		}
		if (!(MGECHKNIMJO.JJJJFNFNCAI is PCPJFPHINOD { CGIENHDBKFE: var lJGMKDNDGDC }))
		{
			return NOJHACCONIO.None;
		}
		switch (lJGMKDNDGDC)
		{
		case LJGMKDNDGDC.MoveDistance:
			return NOJHACCONIO.Move;
		case LJGMKDNDGDC.SprintEnter:
			return NOJHACCONIO.Move | NOJHACCONIO.RunAndRoll;
		case LJGMKDNDGDC.RollTriggered:
			return NOJHACCONIO.RunAndRoll;
		case LJGMKDNDGDC.EnemyHit:
		case LJGMKDNDGDC.EnemyKilled:
		case LJGMKDNDGDC.ThrowableHit:
			return NOJHACCONIO.Attack;
		default:
			return NOJHACCONIO.None;
		}
	}

	private static bool OPMJHGNNMAC(DEJDBPAIABM MGECHKNIMJO)
	{
		if (!LMMAJIHKCJA(MGECHKNIMJO, "BizEvent") && !LMMAJIHKCJA(MGECHKNIMJO, "BizKick") && !LMMAJIHKCJA(MGECHKNIMJO, "UiVisible") && !LMMAJIHKCJA(MGECHKNIMJO, "VolumeTrigger") && !LMMAJIHKCJA(MGECHKNIMJO, "UiClick"))
		{
			return LMMAJIHKCJA(MGECHKNIMJO, "UiDrag");
		}
		return true;
	}

	private static bool GJHODBKNIOH(BCOHFDBCDEI IPOOHDCBDBG, string MOFINOEMDNB, int JFDBEBMJNEE, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (IPOOHDCBDBG.JJJJFNFNCAI is IGDMFPHJDNP { KKGEHCPMFDC: var mGAIGMMGKLA } iGDMFPHJDNP)
		{
			if (mGAIGMMGKLA.FHIOGJLKMNK || iGDMFPHJDNP.GGIGKOANHFD)
			{
				return true;
			}
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.CameraFocus", "镜头聚焦的目标没有填全,也没有填兜底坐标。锚点目标要填锚点标识,实体目标要填实体标识,或补一个世界坐标作为兜底。");
			return false;
		}
		if (!(IPOOHDCBDBG.JJJJFNFNCAI is FENKJAFELLH fENKJAFELLH))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.CameraFocus", "镜头聚焦参数类型不对。请用 GuideCueArgs.CameraAnchor 或 GuideCueArgs.CameraPosition / CameraEntity / CameraPlayer 构造参数。");
			return false;
		}
		if (string.IsNullOrEmpty(fENKJAFELLH.MDLNJHNCODL) && !fENKJAFELLH.GGIGKOANHFD)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.CameraFocus", "镜头聚焦既没有填锚点标识也没有填兜底坐标。请填一个已登记的锚点标识,或补一个世界坐标作为兜底。");
			return false;
		}
		return true;
	}

	private static bool LCCOELNCOIC(BCOHFDBCDEI IPOOHDCBDBG, string MOFINOEMDNB, int JFDBEBMJNEE, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (!(IPOOHDCBDBG.JJJJFNFNCAI is DJCCKCFLIDA dJCCKCFLIDA))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Highlight", "挖洞高亮参数类型不对。请用 GuideCueArgs.HighlightScreen/HighlightWorld/HighlightAnchor/HighlightUi 构造参数。");
			return false;
		}
		switch (dJCCKCFLIDA.KKGEHCPMFDC)
		{
		case AGJEFPGJLMF.Anchor:
			if (string.IsNullOrEmpty(dJCCKCFLIDA.MDLNJHNCODL))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Highlight", "锚点形态的高亮没有填锚点标识。请填一个已在锚点表登记的标识。");
				return false;
			}
			break;
		case AGJEFPGJLMF.UiRect:
			if (dJCCKCFLIDA.EPOKLGPEIFO == null)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Highlight", "界面节点形态的高亮没有指定节点。请传入要高亮的 RectTransform,拿不到运行期对象就改用 GuideCueArgs.HighlightHud(HUD 元素键)或 HighlightPath(界面路径)。");
				return false;
			}
			break;
		case AGJEFPGJLMF.HudElement:
			if (!BIOFCKCFPDI(dJCCKCFLIDA.ICHMKKEHLEI))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Highlight", "HUD 元素形态的高亮填了一个不存在的元素键。请从 EGuideHudElement 里挑一个已在 HUD 清单登记的元素。");
				return false;
			}
			break;
		case AGJEFPGJLMF.NodePath:
			if (string.IsNullOrEmpty(dJCCKCFLIDA.GMAFDLPAJJE))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Highlight", "界面路径形态的高亮没有填路径。请填一条相对全局界面根的节点名链,形如“组节点名/面板节点名/.../目标节点名”,层级名照运行时 Hierarchy 抄即可。");
				return false;
			}
			break;
		case AGJEFPGJLMF.ScreenRect:
			if (dJCCKCFLIDA.AFEKPKCJJGM.width <= 0f || dJCCKCFLIDA.AFEKPKCJJGM.height <= 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Highlight", "屏幕矩形形态的高亮宽高不合法。请填大于零的宽高。");
				return false;
			}
			break;
		case AGJEFPGJLMF.World:
			if (dJCCKCFLIDA.OCIPEFDNGOB.x <= 0f || dJCCKCFLIDA.OCIPEFDNGOB.y <= 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Highlight", "世界坐标形态的高亮没有填洞口尺寸。请填大于零的宽高。");
				return false;
			}
			break;
		}
		return true;
	}

	private static bool OLFEHFKECMA(DEJDBPAIABM MGECHKNIMJO, string MOFINOEMDNB, int JFDBEBMJNEE, string JGKAHBPHPFO, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (!(MGECHKNIMJO.JJJJFNFNCAI is JMAAMHALDJN { HPJHGCMDJAB: var dHOGPBPMDNP } jMAAMHALDJN))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面点击条件没有填参数。请用 GuideCondArgs.UiClickPath 填界面路径,或用 GuideCondArgs.UiClickHud 填 HUD 元素键,否则这一步永远不会满足。");
			return false;
		}
		switch (dHOGPBPMDNP)
		{
		case DHOGPBPMDNP.HudElement:
			if (!BIOFCKCFPDI(jMAAMHALDJN.ICHMKKEHLEI))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面点击条件填了一个不存在的 HUD 元素键。请从 EGuideHudElement 里挑一个已在 HUD 清单登记的元素。");
				return false;
			}
			break;
		case DHOGPBPMDNP.NodePath:
			if (string.IsNullOrEmpty(jMAAMHALDJN.GMAFDLPAJJE))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面点击条件的界面路径为空。请填一条相对全局界面根的节点名链,写法与高亮的 HighlightPath 完全一致。");
				return false;
			}
			break;
		default:
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面点击条件既没有填界面路径也没有填 HUD 元素键,等于没有指定要点哪个按钮。请用 GuideCondArgs.UiClickPath 或 UiClickHud 指定目标。");
			return false;
		}
		return true;
	}

	private static bool LMMAJIHKCJA(DEJDBPAIABM MGECHKNIMJO, string PAPJDGEPNMB)
	{
		if (MGECHKNIMJO == null)
		{
			return false;
		}
		if (MGECHKNIMJO.NLCEOGLCJCH == PAPJDGEPNMB)
		{
			return true;
		}
		FGKEMELMIHF fGKEMELMIHF = ((MGECHKNIMJO.NLCEOGLCJCH == "AnyOf") ? (MGECHKNIMJO.JJJJFNFNCAI as FGKEMELMIHF) : null);
		if (fGKEMELMIHF != null)
		{
			if (!LMMAJIHKCJA(fGKEMELMIHF.AMIMBJODCHH, PAPJDGEPNMB))
			{
				return LMMAJIHKCJA(fGKEMELMIHF.FKHICHLCKIP, PAPJDGEPNMB);
			}
			return true;
		}
		return false;
	}

	private static bool KLAIKCNHEKK(AMGPMBCLBIO[] LJPPCHPGGJF, string NKBLLIDEIHL, DIBNAMHNDIH CMNDEBBHFHG, int JFDBEBMJNEE, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (LJPPCHPGGJF == null)
		{
			return true;
		}
		for (int i = 0; i < LJPPCHPGGJF.Length; i++)
		{
			AMGPMBCLBIO aMGPMBCLBIO = LJPPCHPGGJF[i];
			if (aMGPMBCLBIO == AMGPMBCLBIO.None || aMGPMBCLBIO == AMGPMBCLBIO.Count || !Enum.IsDefined(typeof(AMGPMBCLBIO), aMGPMBCLBIO))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Keys", "按键管控的" + NKBLLIDEIHL + "里第 " + (i + 1) + " 个键不是有效的功能热键。请从 EInputKey 里挑一个真实存在的功能键,None 与 Count 都不是可管控的键。");
				return false;
			}
		}
		return true;
	}

	private static bool KJIECNIEOMP(DEJDBPAIABM MGECHKNIMJO, string MOFINOEMDNB, int JFDBEBMJNEE, string JGKAHBPHPFO, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (!(MGECHKNIMJO.JJJJFNFNCAI is IGECDEKODIN iGECDEKODIN))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面拖拽条件没有填参数。请用 GuideCondArgs.UiDrag 填上起点节点路径与终点,否则这一步永远不会满足。");
			return false;
		}
		if (string.IsNullOrEmpty(iGECDEKODIN.FHAPACPHMLB))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面拖拽条件的起点路径为空。请填一条相对全局界面根的节点名链,写法与高亮的 HighlightPath 完全一致。");
			return false;
		}
		if (!iGECDEKODIN.CBEEGPPJJMG && string.IsNullOrEmpty(iGECDEKODIN.OGMNENKPKHA))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面拖拽条件既没有填终点节点路径也没有填终点屏幕坐标,等于没有指定拖到哪里。请用 GuideCondArgs.UiDrag 的节点终点或屏幕终点重载指定终点。");
			return false;
		}
		if (iGECDEKODIN.PCAFIBMKILI && iGECDEKODIN.GJAGFNAKIOD < 0f)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "界面拖拽条件的落点容差是负数。请填 0 或正数像素,不声明即用框架默认容差。");
			return false;
		}
		return true;
	}

	private static bool HHIMEPCHJHO(DEJDBPAIABM MGECHKNIMJO, string MOFINOEMDNB, int JFDBEBMJNEE, string JGKAHBPHPFO, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (!(MGECHKNIMJO.JJJJFNFNCAI is PCPJFPHINOD pCPJFPHINOD))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务事件条件没有填参数。请用 GuideCondArgs.BizEvent / BizEventCount / BizEventValue 填上要等待的业务事件,否则这一步永远不会满足。");
			return false;
		}
		if (pCPJFPHINOD.CGIENHDBKFE == LJGMKDNDGDC.None)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务事件条件没有指定等待哪个事件。请在 GuideCondArgs.BizEvent 里填一个具体的业务事件种类,例如拾取道具填 ItemAcquired。");
			return false;
		}
		if (pCPJFPHINOD.IFFPPDILBLP == JIKBCDLHFHG.Count && pCPJFPHINOD.MNNAJCJBGPO <= 0)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务事件条件的次数不是正数。计数口径请填一个大于 0 的次数,只等一次就填 1。");
			return false;
		}
		if (pCPJFPHINOD.IFFPPDILBLP == JIKBCDLHFHG.ValueSum && pCPJFPHINOD.GILDJGNCGDG <= 0f)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务事件条件的累计目标不是正数。累计口径请填一个大于 0 的目标值,例如累计移动 30 米就填 30。");
			return false;
		}
		if (pCPJFPHINOD.IFFPPDILBLP == JIKBCDLHFHG.ValueAtLeast && pCPJFPHINOD.GILDJGNCGDG <= 0f)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务事件条件的数值门槛不是正数。业务发出的数值都不是负数,门槛填 0 等于第一条事件就算达标,这一步会在玩家还没做到之前就被推过去。请填一个大于 0 的门槛值。");
			return false;
		}
		if (pCPJFPHINOD.IFFPPDILBLP == JIKBCDLHFHG.DeltaAtLeast && pCPJFPHINOD.GILDJGNCGDG <= 0f)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "业务事件条件的变化量门槛不是正数。门槛填 0 等于任何一次非负变化都算达标,这一步会在玩家还没做到之前就被推过去。请填一个大于 0 的变化量门槛。");
			return false;
		}
		return true;
	}

	private static bool DAIPCGBDMMN(DIBNAMHNDIH CMNDEBBHFHG, EHHLLMDBJGB CLJAGNNBCDP, int JFDBEBMJNEE, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		NAGHLKCCBNL nAGHLKCCBNL = CLJAGNNBCDP.FIEDCPEEAPO;
		if (nAGHLKCCBNL == null)
		{
			return true;
		}
		bool flag = nAGHLKCCBNL.LBPAALODFBP != null && nAGHLKCCBNL.LBPAALODFBP.Length != 0;
		if (nAGHLKCCBNL.ACICCCDGLIF && !flag)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Keys", "这一步声明了按键管控却一个键都没填,等于什么都没管。请填上要禁的键(黑名单)、要放行的键(白名单)或「+键名」放行项,本步不需要管控就把这条声明整条删掉。");
			return false;
		}
		bool flag2 = KLAIKCNHEKK(nAGHLKCCBNL.GKJPMNAEEOP, "黑名单", CMNDEBBHFHG, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB);
		if (!KLAIKCNHEKK(nAGHLKCCBNL.HGPDMFGKHNC, "白名单", CMNDEBBHFHG, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB))
		{
			flag2 = false;
		}
		if (!KLAIKCNHEKK(nAGHLKCCBNL.LBPAALODFBP, "放行清单", CMNDEBBHFHG, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB))
		{
			flag2 = false;
		}
		bool flag3 = nAGHLKCCBNL.GKJPMNAEEOP != null && nAGHLKCCBNL.GKJPMNAEEOP.Length != 0;
		bool flag4 = nAGHLKCCBNL.DGKDPGBGEJL || (nAGHLKCCBNL.HGPDMFGKHNC != null && nAGHLKCCBNL.HGPDMFGKHNC.Length != 0);
		if (flag2 & flag3 & flag4)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Keys", "这一步同时声明了白名单与黑名单,生效口径是先只放行白名单里的键、再从中扣掉黑名单里的键。两侧写了同一个键时该键仍是禁的;只想禁几个键就别写白名单。");
		}
		if (flag2 & flag & flag4)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Keys", "这一步同时声明了白名单与「+键名」放行,放行只在黑名单模式生效,白名单模式下未点名即禁,放行项会被忽略。");
		}
		return flag2;
	}

	public static bool DPDOMOFBFAB(DIBNAMHNDIH CKDEHPPKOEB, string IMJEPJKHLDA, CFJNEFGKILH OCNLNDDDMFI, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (CKDEHPPKOEB == null)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, "(空)", -1, "流程", "装配结果为空。请确认装配器已产出流程描述。");
			return false;
		}
		bool result = true;
		if (string.IsNullOrEmpty(CKDEHPPKOEB.BJHIGAPDGBP))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, "(空)", -1, "Id", "流程标识为空。请给这条引导填一个唯一的流程标识。");
			result = false;
		}
		if (CKDEHPPKOEB.FHGIFFCLNHN < 0f)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CKDEHPPKOEB.BJHIGAPDGBP, -1, "TimeoutSeconds", "流程总超时是负数。请填 0 表示用全局默认硬顶,或填一个正数。");
			result = false;
		}
		if (CKDEHPPKOEB.LPNBFJLIONC == null || CKDEHPPKOEB.LPNBFJLIONC.Length == 0)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CKDEHPPKOEB.BJHIGAPDGBP, -1, "Steps", "流程一步都没有。请至少配置一个步骤,否则这条引导启动后会立刻结束。");
			return false;
		}
		for (int i = 0; i < CKDEHPPKOEB.LPNBFJLIONC.Length; i++)
		{
			if (!MMHGALAIOOA(CKDEHPPKOEB, CKDEHPPKOEB.LPNBFJLIONC[i], i, IMJEPJKHLDA, OCNLNDDDMFI, HHFNBNJIJJB))
			{
				result = false;
			}
		}
		if (CKDEHPPKOEB.NEHMDLHLKEL != null && !JPGGJIDOMLD(CKDEHPPKOEB.NEHMDLHLKEL, CKDEHPPKOEB.BJHIGAPDGBP, -1, "StartOn", IMJEPJKHLDA, OCNLNDDDMFI, HHFNBNJIJJB))
		{
			result = false;
		}
		if (CKDEHPPKOEB.GMOBJJFDKBF != null)
		{
			for (int j = 0; j < CKDEHPPKOEB.GMOBJJFDKBF.Length; j++)
			{
				if (!JPGGJIDOMLD(CKDEHPPKOEB.GMOBJJFDKBF[j], CKDEHPPKOEB.BJHIGAPDGBP, -1, "AbortOn", IMJEPJKHLDA, OCNLNDDDMFI, HHFNBNJIJJB))
				{
					result = false;
				}
			}
		}
		return result;
	}

	private static bool FJGABLCPEFM(BCOHFDBCDEI IPOOHDCBDBG, string MOFINOEMDNB, int JFDBEBMJNEE, string IMJEPJKHLDA, CFJNEFGKILH OCNLNDDDMFI, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (IPOOHDCBDBG == null || string.IsNullOrEmpty(IPOOHDCBDBG.NLCEOGLCJCH))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue", "表现类型为空。请填一个已注册的表现类型,例如 Text。");
			return false;
		}
		if (OCNLNDDDMFI != null && !OCNLNDDDMFI.EAEMLIJHKGK(IPOOHDCBDBG.NLCEOGLCJCH))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue", "表现类型 " + IPOOHDCBDBG.NLCEOGLCJCH + " 没有注册。请确认类型名拼写正确,或让程序把这种表现注册进引导注册表。");
			return false;
		}
		switch (IPOOHDCBDBG.NLCEOGLCJCH)
		{
		case "Text":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is NMGHKCGJHOH nMGHKCGJHOH))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Text", "文本页参数类型不对。请用 GuideCueArgs.Text 构造参数。");
				return false;
			}
			if (nMGHKCGJHOH.MOMEFAKPFBL <= 0 && string.IsNullOrEmpty(nMGHKCGJHOH.BMNDAMFPHHE))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Text", "文本页既没有填文案表主键也没有填正文,这一步会显示成空白。请填一个有效的文案表主键或直接填正文。");
				return false;
			}
			if (nMGHKCGJHOH.LDFPBKEOBLJ < 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Text", "文本自动收起秒数是负数。填 0 表示随本步收,或填一个正数秒数。");
				return false;
			}
			break;
		case "Album":
		{
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is KLODAIDCOGJ kLODAIDCOGJ))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Album", "图册页参数类型不对。请用 GuideCueArgs.Album 构造参数。");
				return false;
			}
			if (kLODAIDCOGJ.NAOOIJHOLAF == null || kLODAIDCOGJ.NAOOIJHOLAF.Length == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Album", "图册页一张图都没有。请至少填一张图片资源路径。");
				return false;
			}
			for (int i = 0; i < kLODAIDCOGJ.NAOOIJHOLAF.Length; i++)
			{
				GJPJLHKCKFK gJPJLHKCKFK = kLODAIDCOGJ.NAOOIJHOLAF[i];
				if (gJPJLHKCKFK == null || string.IsNullOrEmpty(gJPJLHKCKFK.EDILFLBBNEL))
				{
					HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Album", "图册第 " + (i + 1) + " 页没有图片路径。请填 Assets/ 起的全路径,或相对 UI 资源根(Assets/_UI/)的路径。");
					return false;
				}
			}
			break;
		}
		case "CameraFocus":
			return GJHODBKNIOH(IPOOHDCBDBG, MOFINOEMDNB, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB);
		case "Highlight":
			return LCCOELNCOIC(IPOOHDCBDBG, MOFINOEMDNB, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB);
		case "CameraRestore":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is NMOIABPGLEK))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.CameraRestore", "镜头还原参数类型不对。请用 GuideCueArgs.CameraRestore 构造参数。");
				return false;
			}
			break;
		case "Resource":
			return DEAFKKDBEDP(IPOOHDCBDBG, MOFINOEMDNB, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB);
		case "Toast":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is CEGEECEJBAA cEGEECEJBAA))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Toast", "气泡轻提示参数类型不对。请用 GuideCueArgs.Toast 构造参数。");
				return false;
			}
			if (cEGEECEJBAA.MOMEFAKPFBL <= 0 && string.IsNullOrEmpty(cEGEECEJBAA.BMNDAMFPHHE))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Toast", "气泡轻提示既没有填文案表主键也没有填正文,这一步会飘一个空气泡。请填一个有效的文案表主键或直接填正文。");
				return false;
			}
			break;
		case "Audio":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is HHBGEIENECM hHBGEIENECM))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Audio", "音频表现参数类型不对。请用 GuideCueArgs.Audio 构造参数。");
				return false;
			}
			if (hHBGEIENECM.KGFHPBMADND == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Audio", "音频表现没有填音频编号。请填一个通用音频表里的正数主键。");
				return false;
			}
			break;
		case "KeyHint":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is FHOAAHIMEKL fHOAAHIMEKL))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.KeyHint", "按键提示参数类型不对。请用 GuideCueArgs.KeyHint 构造参数。");
				return false;
			}
			if (fHOAAHIMEKL.CLJOAHODPHN == null || fHOAAHIMEKL.CLJOAHODPHN.Count == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.KeyHint", "按键提示一个 token 都没有,这一步会显示成空行。请至少填一个按键或图标 token。");
				return false;
			}
			break;
		case "WorldPath":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is NMABCGEHAMH nMABCGEHAMH))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.WorldPath", "路径线参数类型不对。请用 GuideCueArgs.WorldPath 构造参数。");
				return false;
			}
			if (nMABCGEHAMH.IJKEAFKNBND == null || nMABCGEHAMH.IJKEAFKNBND.Length < 2)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.WorldPath", "路径线的点列不足两个点,连不成线。请至少填两个世界坐标点。");
				return false;
			}
			break;
		case "MoveStick":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is IFIENEKGPMG iFIENEKGPMG) || float.IsNaN(iFIENEKGPMG.IONGNCKDGBP) || float.IsInfinity(iFIENEKGPMG.IONGNCKDGBP))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.MoveStick", "摇杆提示需要有效角度。请用 GuideCueArgs.MoveStick 构造参数,0 向上,90 向左,-90 向右。");
				return false;
			}
			break;
		case "DragHint":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is GGPDMFGMOMK gGPDMFGMOMK))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.DragHint", "拖拽提示参数类型不对。请用 GuideCueArgs.DragHint 构造参数。");
				return false;
			}
			if (string.IsNullOrEmpty(gGPDMFGMOMK.HNACIJOABPH) || string.IsNullOrEmpty(gGPDMFGMOMK.JDAAEGFCDOH))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.DragHint", "拖拽提示的起点或终点路径为空,手指没有补间两端。请把两条界面节点路径都填上。");
				return false;
			}
			break;
		case "Cutscene":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is BEIOHIOPCBC bEIOHIOPCBC))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Cutscene", "演出参数类型不对。请用 GuideCueArgs.Cutscene 构造参数。");
				return false;
			}
			if (bEIOHIOPCBC.BBMEMCDLKCO == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Cutscene", "演出编号是 0,这一步什么都不会播。请填一个演出编号。");
				return false;
			}
			break;
		case "Avg":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is PFBEDMMIKKK pFBEDMMIKKK))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Avg", "剧情参数类型不对。请用 GuideCueArgs.Avg 构造参数。");
				return false;
			}
			if (pFBEDMMIKKK.DMHCKOJOPNN == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.Avg", "剧情编号是 0,这一步什么都不会播。请填一个 AVG 剧情编号。");
				return false;
			}
			break;
		case "StageEnd":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is OEPNKNHIHAI))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.StageEnd", "结束关卡参数类型不对。请用 GuideCueArgs.StageEnd 构造参数。");
				return false;
			}
			break;
		case "UiBlock":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is BHCBAICCGJP bHCBAICCGJP))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.UiBlock", "界面点击拦截参数类型不对。请用 GuideCueArgs.UiBlock 构造参数。");
				return false;
			}
			if (bHCBAICCGJP.EJIDJMDIPOL == null || bHCBAICCGJP.EJIDJMDIPOL.Length == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.UiBlock", "界面点击拦截一条路径都没有,这一步什么都不会拦。请至少填一条界面节点路径。");
				return false;
			}
			break;
		case "ActorMove":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is BIPGGHKPDIL bIPGGHKPDIL))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.ActorMove", "角色移动参数类型不对。请用 GuideCueArgs.ActorMove 构造参数。");
				return false;
			}
			if (bIPGGHKPDIL.EGGNJHAPOBA < 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.ActorMove", "角色移动的时限是负数。填 0 表示用默认时限,或填一个正数秒数。");
				return false;
			}
			break;
		case "ActorTurn":
			if (!(IPOOHDCBDBG.JJJJFNFNCAI is LINFIIEGEFD lINFIIEGEFD))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.ActorTurn", "角色转身参数类型不对。请用 GuideCueArgs.ActorTurn 构造参数。");
				return false;
			}
			if (!lINFIIEGEFD.HDLGFNKFKNA && Mathf.Abs(lINFIIEGEFD.GIPPKKLFPLN) < 0.001f)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, "Cue.ActorTurn", "角色转身的角度是 0,这一步什么都不会发生。请填一个非零的相对角度,或改用面向世界点模式。");
				return false;
			}
			break;
		}
		return true;
	}

	private static bool CBOONBJEONB(EHHLLMDBJGB CLJAGNNBCDP)
	{
		if (CLJAGNNBCDP.AHHEGJHDLCE == OFPAGOCENBP.None && !CLJAGNNBCDP.KJFLGFCJDBO && !CLJAGNNBCDP.BIICAMDJPOP)
		{
			if (CLJAGNNBCDP.FIEDCPEEAPO != null)
			{
				return !CLJAGNNBCDP.FIEDCPEEAPO.ACICCCDGLIF;
			}
			return false;
		}
		return true;
	}

	private static bool JPGGJIDOMLD(DEJDBPAIABM MGECHKNIMJO, string MOFINOEMDNB, int JFDBEBMJNEE, string JGKAHBPHPFO, string IMJEPJKHLDA, CFJNEFGKILH OCNLNDDDMFI, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (MGECHKNIMJO == null || string.IsNullOrEmpty(MGECHKNIMJO.NLCEOGLCJCH))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "条件类型为空。请填一个已注册的条件类型。");
			return false;
		}
		if (OCNLNDDDMFI != null && !OCNLNDDDMFI.FGAJJNGJPBP(MGECHKNIMJO.NLCEOGLCJCH))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "条件类型 " + MGECHKNIMJO.NLCEOGLCJCH + " 没有注册。请确认类型名拼写正确,或让程序把这种条件注册进引导注册表。");
			return false;
		}
		switch (MGECHKNIMJO.NLCEOGLCJCH)
		{
		case "RegionEnter":
			if (!(MGECHKNIMJO.JJJJFNFNCAI is CAOLPDOEHKF cAOLPDOEHKF))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "区域条件没有填参数。请用 GuideCondArgs.Region 填上区域中心锚点与半径,否则这一步永远不会满足。");
				return false;
			}
			if (string.IsNullOrEmpty(cAOLPDOEHKF.MDLNJHNCODL))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "区域条件的中心锚点为空。请填一个已登记的锚点标识作为区域中心。");
				return false;
			}
			if (cAOLPDOEHKF.EAEOCKOMKAO <= 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "区域条件的半径不是正数。请填一个大于 0 的半径,单位是米。");
				return false;
			}
			break;
		case "EntityStateChanged":
			if (!(MGECHKNIMJO.JJJJFNFNCAI is DNLBNPLNKME))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "实体状态条件没有填参数。请用 GuideCondArgs.State 填上要等待的目标状态。");
				return false;
			}
			break;
		case "Immediate":
		{
			PFKMGMCEJDE pFKMGMCEJDE = MGECHKNIMJO.JJJJFNFNCAI as PFKMGMCEJDE;
			if (MGECHKNIMJO.JJJJFNFNCAI != null && pFKMGMCEJDE == null)
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "即时条件的参数类型不对。要延迟就用 GuideCondArgs.Delay 构造参数,要立刻满足就不填参数。");
				return false;
			}
			break;
		}
		case "BizEvent":
			return HHIMEPCHJHO(MGECHKNIMJO, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, IMJEPJKHLDA, HHFNBNJIJJB);
		case "BizKick":
			return KGKAOENJENF(MGECHKNIMJO, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, IMJEPJKHLDA, HHFNBNJIJJB);
		case "UiVisible":
			return KMEBKBIMJLI(MGECHKNIMJO, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, IMJEPJKHLDA, HHFNBNJIJJB);
		case "VolumeTrigger":
			if (!(MGECHKNIMJO.JJJJFNFNCAI is NKDAFKBLDFO { NKADKGAMLLJ: not 0u }))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "体积触发器条件没有填触发器编号。请用 GuideCondArgs.VolumeTrigger 填上要等待的触发器 id,编号要与关卡里摆的体积触发器一致,否则这一步永远不会满足。");
				return false;
			}
			break;
		case "UiClick":
			return OLFEHFKECMA(MGECHKNIMJO, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, IMJEPJKHLDA, HHFNBNJIJJB);
		case "UiDrag":
			return KJIECNIEOMP(MGECHKNIMJO, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, IMJEPJKHLDA, HHFNBNJIJJB);
		case "AnyOf":
		{
			if (!(MGECHKNIMJO.JJJJFNFNCAI is FGKEMELMIHF { AMIMBJODCHH: not null, FKHICHLCKIP: not null } fGKEMELMIHF))
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO, "任一满足条件要有两条子条件。请用 GuideCondArgs.AnyOf 把两条条件的类型与参数都填上。");
				return false;
			}
			bool flag = JPGGJIDOMLD(fGKEMELMIHF.AMIMBJODCHH, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO + ".First", IMJEPJKHLDA, OCNLNDDDMFI, HHFNBNJIJJB);
			bool flag2 = JPGGJIDOMLD(fGKEMELMIHF.FKHICHLCKIP, MOFINOEMDNB, JFDBEBMJNEE, JGKAHBPHPFO + ".Second", IMJEPJKHLDA, OCNLNDDDMFI, HHFNBNJIJJB);
			return flag & flag2;
		}
		}
		return true;
	}

	private static string KIPLBJAPPDH(string EFAOABPGIJN, string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return LOFOELMBDBM;
		}
		return EFAOABPGIJN + "、" + LOFOELMBDBM;
	}

	private static bool FCIIMFDKLHN(DIBNAMHNDIH CMNDEBBHFHG, EHHLLMDBJGB CLJAGNNBCDP, int JFDBEBMJNEE, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		if (CLJAGNNBCDP.NHDDADJCDKL == null)
		{
			return true;
		}
		for (int i = 0; i < CLJAGNNBCDP.NHDDADJCDKL.Length; i++)
		{
			BCOHFDBCDEI bCOHFDBCDEI = CLJAGNNBCDP.NHDDADJCDKL[i];
			if (bCOHFDBCDEI != null && !(bCOHFDBCDEI.NLCEOGLCJCH != "Highlight") && bCOHFDBCDEI.JJJJFNFNCAI is DJCCKCFLIDA { AOGCIABPIKF: not false })
			{
				HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Cue.Highlight", "这一步等的是界面拖拽,却给挖洞高亮开了洞内点击放行(ClickThrough)。放行会让指针事件直接穿洞到下层,遮罩收不到事件就无法转发拖拽与判定落点,拖拽条件必然不满足。请去掉 ClickThrough,拖拽的事件转发由拖拽条件自己完成。");
				return false;
			}
		}
		return true;
	}

	private static string LCNMMBLKPCM(NOJHACCONIO DOHNFJGIJDP)
	{
		string text = string.Empty;
		if ((DOHNFJGIJDP & NOJHACCONIO.Move) != 0)
		{
			text = KIPLBJAPPDH(text, "移动");
		}
		if ((DOHNFJGIJDP & NOJHACCONIO.RunAndRoll) != 0)
		{
			text = KIPLBJAPPDH(text, "疾跑/翻滚");
		}
		if ((DOHNFJGIJDP & NOJHACCONIO.Attack) != 0)
		{
			text = KIPLBJAPPDH(text, "攻击");
		}
		if ((DOHNFJGIJDP & NOJHACCONIO.Cure) != 0)
		{
			text = KIPLBJAPPDH(text, "治疗");
		}
		return text;
	}

	private static bool OCKHAHNPOCC(DIBNAMHNDIH CMNDEBBHFHG, EHHLLMDBJGB CLJAGNNBCDP, int JFDBEBMJNEE, string IMJEPJKHLDA, ADHEICPFDLI HHFNBNJIJJB)
	{
		DEJDBPAIABM dEJDBPAIABM = CLJAGNNBCDP.GAFMKEAFHLD;
		if (dEJDBPAIABM == null || string.IsNullOrEmpty(dEJDBPAIABM.NLCEOGLCJCH))
		{
			return true;
		}
		bool result = true;
		if (OPMJHGNNMAC(dEJDBPAIABM) && CLJAGNNBCDP.FHGIFFCLNHN <= 0f && CBOONBJEONB(CLJAGNNBCDP))
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "TimeoutSeconds", "这一步接管了玩家操作,等的又是外部条件(业务通知或界面出现),却没有配步骤超时。业务事件与业务推进要业务系统主动通知才会满足,界面等待则依赖节点路径配对;只要那边没接上或路径写错,玩家被锁着又推不动这一步,只能靠逃生键脱困。请给这一步填一个正数的超时秒数作为兜底,超时默认只跳过这一步、不会让整条引导消失。");
			result = false;
		}
		NOJHACCONIO nOJHACCONIO = FMFPGDGHPIK(CLJAGNNBCDP);
		NOJHACCONIO nOJHACCONIO2 = JMACBNLMLBG(dEJDBPAIABM);
		NOJHACCONIO nOJHACCONIO3 = nOJHACCONIO & nOJHACCONIO2;
		if (nOJHACCONIO3 != NOJHACCONIO.None)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Profile", "这一步的接管档位 " + LLIEDGEAIKA.NBNOMKPAFCN(CLJAGNNBCDP.AHHEGJHDLCE) + (CLJAGNNBCDP.BIICAMDJPOP ? "(含时停)" : string.Empty) + " 禁掉了「" + LCNMMBLKPCM(nOJHACCONIO3) + "」,而推进条件要的正是这件事,必然卡死。请把档位降到不禁这项能力的档,或者换一个推进条件。");
			result = false;
		}
		if (LMMAJIHKCJA(dEJDBPAIABM, "UiClick") && CLJAGNNBCDP.AHHEGJHDLCE != OFPAGOCENBP.Blocking)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Profile", "这一步等的是界面点击,但接管档位不是全禁+光标档。只有全禁档会申请光标,光标不可见时点击门会拦下全部点击,这一步必然点不动。请把接管档位配成全禁+光标档。");
			result = false;
		}
		if (LMMAJIHKCJA(dEJDBPAIABM, "UiDrag") && CLJAGNNBCDP.AHHEGJHDLCE != OFPAGOCENBP.Blocking)
		{
			HHFNBNJIJJB.KEOEILEBBKO(IMJEPJKHLDA, CMNDEBBHFHG.BJHIGAPDGBP, JFDBEBMJNEE, "Profile", "这一步等的是界面拖拽,但接管档位不是全禁+光标档。拖拽判定要遮罩先吃下指针事件再转发给起点,非全禁档遮罩不吞事件,这一步必然拖不动。请把接管档位配成全禁+光标档。");
			result = false;
		}
		if (LMMAJIHKCJA(dEJDBPAIABM, "UiDrag") && !FCIIMFDKLHN(CMNDEBBHFHG, CLJAGNNBCDP, JFDBEBMJNEE, IMJEPJKHLDA, HHFNBNJIJJB))
		{
			result = false;
		}
		return result;
	}
}
