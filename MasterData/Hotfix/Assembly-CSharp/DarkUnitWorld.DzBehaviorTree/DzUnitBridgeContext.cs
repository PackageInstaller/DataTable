using System.Collections.Generic;
using System.Diagnostics;
using DarkSpace;
using LogEngine;
using UnityEngine;

namespace DarkUnitWorld.DzBehaviorTree;

public class DzUnitBridgeContext : FMABEJIKOKB
{
	private Dictionary<string, float> timeDict = new Dictionary<string, float>(4);

	public void ExecuteAnimatorEvent(string triggerName)
	{
		GIHKAGKCKEL.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.TriggerMonsterAnimator, KBCCFPEPHBO.MEKONCAOKFG(Animator.StringToHash(triggerName))));
	}

	public void SetTimeWaitCondition(string tag, float cd)
	{
		if (string.IsNullOrEmpty(tag))
		{
			LoggerHelper.Error($"设置等待Cd = {cd} 时 tag is Empty");
		}
		else if (!timeDict.ContainsKey(tag))
		{
			timeDict.Add(tag, cd + Time.timeSinceLevelLoad);
		}
		else
		{
			timeDict.set_Item(tag, cd + Time.timeSinceLevelLoad);
		}
	}

	public bool HasInCustomWait(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return false;
		}
		if (!timeDict.TryGetValue(tag, out var value))
		{
			return false;
		}
		return Time.timeSinceLevelLoad < value;
	}

	public void ExecuteMoveAniState(DZMonsterMoveAniState state)
	{
		GIHKAGKCKEL.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.IntMonsterAnimator, KBCCFPEPHBO.MEKONCAOKFG(Animator.StringToHash("DzIdleStatus")), KBCCFPEPHBO.MEKONCAOKFG(0)));
		GIHKAGKCKEL.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.IntMonsterAnimator, KBCCFPEPHBO.MEKONCAOKFG(Animator.StringToHash("DzMoveStatus")), KBCCFPEPHBO.MEKONCAOKFG((int)state)));
	}

	public void ExecuteIdleAniState(DZMonsterIdleAniState state)
	{
		GIHKAGKCKEL.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.IntMonsterAnimator, KBCCFPEPHBO.MEKONCAOKFG(Animator.StringToHash("DzIdleStatus")), KBCCFPEPHBO.MEKONCAOKFG((int)state)));
		GIHKAGKCKEL.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.IntMonsterAnimator, KBCCFPEPHBO.MEKONCAOKFG(Animator.StringToHash("DzMoveStatus")), KBCCFPEPHBO.MEKONCAOKFG(0)));
	}

	public bool IsNearCover()
	{
		if (GIHKAGKCKEL == null)
		{
			return false;
		}
		NCNLJOAEJGK nCNLJOAEJGK = GIHKAGKCKEL.COAJIAIFHLN.FHLDLJFHCML;
		if (nCNLJOAEJGK == null)
		{
			return false;
		}
		return BIDGIOIJAIL.GEDCAIGAGCM(DMAIBPDOCDD.JOFCDBFLMNO.NLFNBAOCONH, DMAIBPDOCDD.JOFCDBFLMNO.BONJLMMGMMJ, nCNLJOAEJGK, GIHKAGKCKEL.COAJIAIFHLN.NLNIOFKGBOH.DABFGEAIMIC());
	}

	public bool IsInAlertState()
	{
		if (GIHKAGKCKEL == null)
		{
			return false;
		}
		return DMAIBPDOCDD.DGPBMBGGENB.NAILPGLBENA?.OOHGMFEFKBB() ?? false;
	}

	public bool IsIndividualAlertState()
	{
		if (GIHKAGKCKEL == null)
		{
			return false;
		}
		return GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Alert);
	}

	public bool IsPatrolMonster()
	{
		if (GIHKAGKCKEL == null)
		{
			return false;
		}
		CCPAMCMKACC cCPAMCMKACC = GIHKAGKCKEL.EOOGFICNNAN;
		if (cCPAMCMKACC == CCPAMCMKACC.Monster)
		{
			if (!GIHKAGKCKEL.BEFNDFPBKPC.HMMGGHBHHGC)
			{
				return GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Follow);
			}
			return true;
		}
		return false;
	}

	public bool IsInSeekState()
	{
		if (GIHKAGKCKEL == null)
		{
			return false;
		}
		if (!GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Stare))
		{
			return GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Trigger);
		}
		return true;
	}

	public bool IsAffectedBySoundField()
	{
		if (GIHKAGKCKEL == null || GIHKAGKCKEL.ACBMGDBDNKP == null)
		{
			return false;
		}
		return GIHKAGKCKEL.ACBMGDBDNKP.FLJPMDLEHPA;
	}

	public string GetDisplayStr()
	{
		return $"id = {GIHKAGKCKEL.JIKEGFMPGMP}";
	}

	[Conditional("DEBUG_MODEL")]
	public void PrintBehaviorLog(string log)
	{
	}

	public override void Init()
	{
	}

	public override void Destroy()
	{
	}

	public DzUnitBridgeContext(BDMBBEEBBJP owner)
		: base(owner)
	{
	}
}
