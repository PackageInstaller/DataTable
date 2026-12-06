using System.Collections.Generic;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public class DebugDarKovUnitTransformTrace : DarKovMonoDebugBase<DebugDarKovUnitTransformTrace>
{
	private const string BJHCINKIEBB = "单位位移旋转追踪";

	private const string BGCAJALOKGA = "单位位移旋转追踪/过滤";

	public bool EnableTrace;

	public bool TraceRotation = true;

	public bool TracePosition;

	public bool IncludeStackTrace = true;

	public GAOIAFMJJNA FilterEntityType = GAOIAFMJJNA.EnemyEntity;

	public uint FilterDepotId;

	public uint FilterConfigId;

	public uint FilterInstanceId;

	private static string LOBBEKICANH(NOIBENINIII AGFOOEIJDHF)
	{
		EDHFCOHKPGO lCJGEJKPIFD = AGFOOEIJDHF.LCJGEJKPIFD;
		return $"type={AGFOOEIJDHF.EOOGFICNNAN} instanceId={AGFOOEIJDHF.DECAHODEMEC} depotId={lCJGEJKPIFD?.IEDJHPLNIML?.ALHBKKJKIEO ?? 0} cfgId={lCJGEJKPIFD?.GIBDKHGPEMH ?? 0}";
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.状态与动作;
	}

	private void GIEHAHKHJFN()
	{
		HashSet<NOIBENINIII> FCCLKAPJDNH = new HashSet<NOIBENINIII>();
		DMAIBPDOCDD.DDIEJIKCEEN?.CNLPBBCAOFO(FilterEntityType, ref FCCLKAPJDNH);
		int num = 0;
		foreach (NOIBENINIII item in FCCLKAPJDNH)
		{
			if (item != null && IFFPPDILBLP(item))
			{
				LoggerHelper.Info($"[单位追踪] 匹配 {LOBBEKICANH(item)} angle={item.COAJIAIFHLN.DHGMFPJDFNG:F2} pos={item.COAJIAIFHLN.NNIKPDKALCI}");
				num++;
			}
		}
		LoggerHelper.Info($"[单位追踪] 搜索完成，匹配 {num} 个（类型={FilterEntityType} depotId={FilterDepotId} cfgId={FilterConfigId}）。");
	}

	private void EGIPPINICBN(string GNNNDOEBKNB)
	{
		if (IncludeStackTrace)
		{
			LoggerHelper.Info("[单位追踪] " + GNNNDOEBKNB + "\n" + StackTraceUtility.ExtractStackTrace());
		}
		else
		{
			LoggerHelper.Info("[单位追踪] " + GNNNDOEBKNB);
		}
	}

	public static void MEKFHLAFJKH(NOIBENINIII AGFOOEIJDHF, float DHGMFPJDFNG, IDPCGPNFNAE MOOIAKONNFG)
	{
		DebugDarKovUnitTransformTrace debugDarKovUnitTransformTrace = DarKovMonoDebugBase<DebugDarKovUnitTransformTrace>.IMEHFOJFKKB;
		if (!(debugDarKovUnitTransformTrace == null) && debugDarKovUnitTransformTrace.EnableTrace && debugDarKovUnitTransformTrace.TraceRotation && debugDarKovUnitTransformTrace.IFFPPDILBLP(AGFOOEIJDHF))
		{
			debugDarKovUnitTransformTrace.EGIPPINICBN($"SetAngle layer={MOOIAKONNFG} angle={DHGMFPJDFNG:F2} | {LOBBEKICANH(AGFOOEIJDHF)}");
		}
	}

	public static void GJHPKAPHJFJ(NOIBENINIII AGFOOEIJDHF, fixV3 HIBJHKBGELE, IDPCGPNFNAE MOOIAKONNFG)
	{
		DebugDarKovUnitTransformTrace debugDarKovUnitTransformTrace = DarKovMonoDebugBase<DebugDarKovUnitTransformTrace>.IMEHFOJFKKB;
		if (!(debugDarKovUnitTransformTrace == null) && debugDarKovUnitTransformTrace.EnableTrace && debugDarKovUnitTransformTrace.TracePosition && debugDarKovUnitTransformTrace.IFFPPDILBLP(AGFOOEIJDHF))
		{
			debugDarKovUnitTransformTrace.EGIPPINICBN($"SetPoint layer={MOOIAKONNFG} pos=({fix64.KPIDMNAKHIJ(HIBJHKBGELE.x):F2},{fix64.KPIDMNAKHIJ(HIBJHKBGELE.y):F2},{fix64.KPIDMNAKHIJ(HIBJHKBGELE.z):F2}) | {LOBBEKICANH(AGFOOEIJDHF)}");
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "单位位移旋转追踪";
	}

	private bool IFFPPDILBLP(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF == null || AGFOOEIJDHF.EOOGFICNNAN != FilterEntityType)
		{
			return false;
		}
		if (FilterInstanceId != 0 && AGFOOEIJDHF.DECAHODEMEC != FilterInstanceId)
		{
			return false;
		}
		EDHFCOHKPGO lCJGEJKPIFD = AGFOOEIJDHF.LCJGEJKPIFD;
		if (FilterDepotId != 0 && (lCJGEJKPIFD?.IEDJHPLNIML?.ALHBKKJKIEO ?? 0) != FilterDepotId)
		{
			return false;
		}
		if (FilterConfigId != 0 && (lCJGEJKPIFD?.GIBDKHGPEMH ?? 0) != FilterConfigId)
		{
			return false;
		}
		return true;
	}
}
