using System.Collections.Generic;
using GF.DarKov;

public class EGNPCLBGOLB : DMEOEJHJLLG
{
	private StateData NEJFMIMMPOM;

	private List<TransitionData> DDFDNPNKPHO => NEJFMIMMPOM.transitions;

	public EGNPCLBGOLB(StateData DMLAAAJAFLL)
		: base(DMLAAAJAFLL.stateName, DMLAAAJAFLL.fatherName, DMLAAAJAFLL.defSubName)
	{
		NEJFMIMMPOM = DMLAAAJAFLL;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		TransitionData transitionData = null;
		foreach (TransitionData item in DDFDNPNKPHO)
		{
			bool flag = true;
			foreach (ConditionData condition in item.conditions)
			{
				flag &= JMPFMEIHELG.JPGGJIDOMLD(condition);
			}
			if (flag)
			{
				transitionData = item;
				break;
			}
		}
		if (transitionData != null)
		{
			OBOONDNMPED(transitionData.toState);
		}
	}

	public bool BGGCJEBKGLB(string PKHOMOMJEAN, string DKCCNFHJBNO)
	{
		foreach (TransitionData item in DDFDNPNKPHO)
		{
			if (item.toState != PKHOMOMJEAN)
			{
				continue;
			}
			bool flag = true;
			foreach (ConditionData condition in item.conditions)
			{
				flag = ((!(condition.parameter == DKCCNFHJBNO)) ? (flag & JMPFMEIHELG.JPGGJIDOMLD(condition)) : (flag & (condition.mode == AnimatorConditionMode.If)));
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}
}
