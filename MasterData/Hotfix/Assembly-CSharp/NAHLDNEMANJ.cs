using System.Collections.Generic;
using Google.Protobuf.Collections;
using LogEngine;

public static class NAHLDNEMANJ
{
	private static readonly Dictionary<IEEKFKMFEJA, CCENJFGPPDD> CMGAKOHBMLA;

	public static bool ANGINIGMNGN(uint EPOAGFLNOKO)
	{
		BLKGMNAIGJP dataById = LKPKEOCIFAI.PIHNBJEMNBL.GetDataById(EPOAGFLNOKO, ignoreEmpty: true);
		if (dataById == null)
		{
			LoggerHelper.Error($"[Tutorial - System] 规则配置不存在!  ruleId:{EPOAGFLNOKO}");
			return false;
		}
		if (!CMGAKOHBMLA.TryGetValue((IEEKFKMFEJA)dataById.PAPJDGEPNMB, out var value))
		{
			LoggerHelper.Error($"[Tutorial - System] 未实现的规则类型!  ruleId:{EPOAGFLNOKO}  type:{dataById.PAPJDGEPNMB}");
			return false;
		}
		return value.BKOOEELFODE(dataById);
	}

	public static bool AHAMAFFNNPC(RepeatedField<uint> BHMCIDPPGKJ)
	{
		if (BHMCIDPPGKJ == null || BHMCIDPPGKJ.Count == 0)
		{
			return true;
		}
		foreach (uint item in BHMCIDPPGKJ)
		{
			if (item != 0 && !ANGINIGMNGN(item))
			{
				return false;
			}
		}
		return true;
	}

	private static void HBADCEFODGB(CCENJFGPPDD PBDLEPADONJ)
	{
		if (CMGAKOHBMLA.ContainsKey(PBDLEPADONJ.GCBBDIGCJME))
		{
			LoggerHelper.Error($"[Tutorial - System] SystemTutorialRuleChecker 重复注册规则类型: {PBDLEPADONJ.GCBBDIGCJME}  {PBDLEPADONJ.GetType()}");
		}
		else
		{
			CMGAKOHBMLA.Add(PBDLEPADONJ.GCBBDIGCJME, PBDLEPADONJ);
		}
	}

	static NAHLDNEMANJ()
	{
		CMGAKOHBMLA = new Dictionary<IEEKFKMFEJA, CCENJFGPPDD>();
		HBADCEFODGB(new AAHCAGDNHBI());
		HBADCEFODGB(new OFJKGPBPAPD());
		HBADCEFODGB(new PLBHMNIOJFD());
	}

	public static bool IHNNCPLEABJ(RepeatedField<uint> BHMCIDPPGKJ)
	{
		if (BHMCIDPPGKJ == null || BHMCIDPPGKJ.Count == 0)
		{
			return false;
		}
		foreach (uint item in BHMCIDPPGKJ)
		{
			if (item != 0 && ANGINIGMNGN(item))
			{
				return true;
			}
		}
		return false;
	}
}
