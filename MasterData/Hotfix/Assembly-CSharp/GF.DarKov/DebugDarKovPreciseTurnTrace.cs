using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public class DebugDarKovPreciseTurnTrace : DarKovMonoDebugBase<DebugDarKovPreciseTurnTrace>
{
	private const string BJHCINKIEBB = "精准转身追踪";

	private const string DOENADAGKKO = "[PreciseTurnTrace]";

	public uint TargetInstanceId;

	public bool TraceActionStateChange = true;

	public bool TraceAnimation = true;

	private bool CPCANGEJKKC;

	public bool MasterAimSample;

	private bool FOJEMLDCGAN
	{
		get
		{
			return ILPLBPGGMIP.JEKKLONAJKK;
		}
		set
		{
			ILPLBPGGMIP.JEKKLONAJKK = value;
		}
	}

	private bool DGOCOGGFFLP
	{
		get
		{
			return IGBPNDDFDLM.FOHKFBFIOBH.JJFGGHEFGDM;
		}
		set
		{
			IGBPNDDFDLM.FOHKFBFIOBH.JJFGGHEFGDM = value;
		}
	}

	private string JICMOABABIC
	{
		get
		{
			if (TargetInstanceId == 0)
			{
				return "(未锁定单怪)";
			}
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(TargetInstanceId);
			if (nOIBENINIII == null)
			{
				return "目标不存在/已回收";
			}
			COAILNHLMOA aAPDEIGHAPB = nOIBENINIII.AAPDEIGHAPB;
			if (aAPDEIGHAPB == null)
			{
				return "无精准转组件(非AI实体)";
			}
			return "段进行中=" + aAPDEIGHAPB.PMKEJAGAGAG + "  停滞=" + aAPDEIGHAPB.OJICPHLICCN;
		}
	}

	private void OnDisable()
	{
		if (CPCANGEJKKC)
		{
			EMDJFLDAHPB();
		}
		ILPLBPGGMIP.JEKKLONAJKK = false;
		IGBPNDDFDLM.FOHKFBFIOBH.JJFGGHEFGDM = false;
	}

	private void EPGDACNKCHE()
	{
		if (CPCANGEJKKC)
		{
			EMDJFLDAHPB();
		}
		if (TraceActionStateChange)
		{
			NNPGLAJLNAD.BANDJKMBLEH = (Action<NOIBENINIII, string, bool>)Delegate.Combine(NNPGLAJLNAD.BANDJKMBLEH, new Action<NOIBENINIII, string, bool>(KENMMEBPEIK));
		}
		if (TraceAnimation)
		{
			NNPGLAJLNAD.NBFAOJMMLIO = (Action<NOIBENINIII, string, string, int>)Delegate.Combine(NNPGLAJLNAD.NBFAOJMMLIO, new Action<NOIBENINIII, string, string, int>(PKEGBEANBAC));
			KOGLJBPFAHL.FILIEDPEIFD = (Action<NOIBENINIII, string, string, int, bool>)Delegate.Combine(KOGLJBPFAHL.FILIEDPEIFD, new Action<NOIBENINIII, string, string, int, bool>(OIIBAIMNAGJ));
		}
		CPCANGEJKKC = true;
		LoggerHelper.Info("[PreciseTurnTrace] 开始追踪 uid=" + TargetInstanceId + "(0=全部) 动作启停=" + TraceActionStateChange.ToString() + " 动画=" + TraceAnimation.ToString());
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.状态与动作;
	}

	private void PKEGBEANBAC(NOIBENINIII DKCCIKDMMLJ, string FPGBGDIPLOG, string EFGBOBEHCGC, int DBCJOJGIAGB)
	{
		if (DKCCIKDMMLJ != null && DKCCIKDMMLJ.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity && KLEEAFEGJKD(DKCCIKDMMLJ.DECAHODEMEC))
		{
			LoggerHelper.Info("[PreciseTurnTrace][Anim] uid=" + DKCCIKDMMLJ.DECAHODEMEC + " 播放 " + EFGBOBEHCGC + " 层" + DBCJOJGIAGB + " ← " + FPGBGDIPLOG);
		}
	}

	private void KENMMEBPEIK(NOIBENINIII DKCCIKDMMLJ, string FPGBGDIPLOG, bool LKDOPCMKDKB)
	{
		if (DKCCIKDMMLJ != null && DKCCIKDMMLJ.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity && KLEEAFEGJKD(DKCCIKDMMLJ.DECAHODEMEC))
		{
			LoggerHelper.Info("[PreciseTurnTrace][FSM] uid=" + DKCCIKDMMLJ.DECAHODEMEC + " " + (LKDOPCMKDKB ? "启动 " : "停止 ") + FPGBGDIPLOG);
		}
	}

	private void OIIBAIMNAGJ(NOIBENINIII DKCCIKDMMLJ, string FPGBGDIPLOG, string EFGBOBEHCGC, int DBCJOJGIAGB, bool KHJGNCFHDKG)
	{
		if (DKCCIKDMMLJ != null && DKCCIKDMMLJ.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity && KLEEAFEGJKD(DKCCIKDMMLJ.DECAHODEMEC))
		{
			LoggerHelper.Info("[PreciseTurnTrace][Anim] uid=" + DKCCIKDMMLJ.DECAHODEMEC + " 结束 " + EFGBOBEHCGC + " 层" + DBCJOJGIAGB + " 完成=" + KHJGNCFHDKG.ToString() + " ← " + FPGBGDIPLOG);
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "精准转身追踪";
	}

	private void NOCEAAOEAOP()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			LoggerHelper.Info("[PreciseTurnTrace] 主控不存在,无法锁定");
			return;
		}
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		HashSet<NOIBENINIII> FCCLKAPJDNH = new HashSet<NOIBENINIII>();
		DMAIBPDOCDD.DDIEJIKCEEN?.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref FCCLKAPJDNH);
		NOIBENINIII nOIBENINIII2 = null;
		float num = float.MaxValue;
		foreach (NOIBENINIII item in FCCLKAPJDNH)
		{
			if (item != null && (item.EFNIKCHMADF == null || !item.EFNIKCHMADF.LADOMFNPHAO))
			{
				float sqrMagnitude = (item.COAJIAIFHLN.NNIKPDKALCI - vector).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					nOIBENINIII2 = item;
				}
			}
		}
		if (nOIBENINIII2 == null)
		{
			LoggerHelper.Info("[PreciseTurnTrace] 场上没有存活敌人");
			return;
		}
		TargetInstanceId = nOIBENINIII2.DECAHODEMEC;
		LoggerHelper.Info("[PreciseTurnTrace] 已锁定 uid=" + TargetInstanceId + " cfgId=" + (nOIBENINIII2.LCJGEJKPIFD?.GIBDKHGPEMH ?? 0) + " 距离=" + Mathf.Sqrt(num).ToString("F1") + "m");
	}

	private void EMDJFLDAHPB()
	{
		NNPGLAJLNAD.BANDJKMBLEH = (Action<NOIBENINIII, string, bool>)Delegate.Remove(NNPGLAJLNAD.BANDJKMBLEH, new Action<NOIBENINIII, string, bool>(KENMMEBPEIK));
		NNPGLAJLNAD.NBFAOJMMLIO = (Action<NOIBENINIII, string, string, int>)Delegate.Remove(NNPGLAJLNAD.NBFAOJMMLIO, new Action<NOIBENINIII, string, string, int>(PKEGBEANBAC));
		KOGLJBPFAHL.FILIEDPEIFD = (Action<NOIBENINIII, string, string, int, bool>)Delegate.Remove(KOGLJBPFAHL.FILIEDPEIFD, new Action<NOIBENINIII, string, string, int, bool>(OIIBAIMNAGJ));
		CPCANGEJKKC = false;
		LoggerHelper.Info("[PreciseTurnTrace] 停止追踪");
	}

	private bool KLEEAFEGJKD(uint FJLPDJOIEAI)
	{
		if (TargetInstanceId != 0)
		{
			return FJLPDJOIEAI == TargetInstanceId;
		}
		return true;
	}
}
