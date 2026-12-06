using System;
using UnityEngine;

public class BallisticFollowSource : MonoBehaviour
{
	[Flags]
	public enum IPPKNFGLEIH
	{
		None = 0,
		Strategy = 1,
		Standard = 2,
		Performance = 4
	}

	public IPPKNFGLEIH CameraMode = IPPKNFGLEIH.Strategy | IPPKNFGLEIH.Standard | IPPKNFGLEIH.Performance;

	public void GDPICEHMKKJ(Vector3 IEELGIJIDAL, int CMIJCFHPPEM)
	{
		switch (DOIAAKIFOEE.HGIFCJABNKJ)
		{
		case JEDDCELOEPH.JEEDBIGHHOM.Performance:
			if ((CameraMode & IPPKNFGLEIH.Performance) == 0)
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Standard:
			if ((CameraMode & IPPKNFGLEIH.Standard) == 0)
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Strategy:
			if ((CameraMode & IPPKNFGLEIH.Strategy) == 0)
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Auto:
			return;
		}
		if (Vector3.Distance(transform.position, IEELGIJIDAL) > 1.8f)
		{
			new DNJBEJGCEKM(221041u, transform, IEELGIJIDAL) { ["SkillID"] = CMIJCFHPPEM }.LOICCCNFFCA();
		}
	}
}
