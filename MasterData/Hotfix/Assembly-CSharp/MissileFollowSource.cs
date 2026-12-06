using System;
using UnityEngine;

public class MissileFollowSource : MonoBehaviour
{
	[Flags]
	public enum GKIABJGEHGG
	{
		None = 0,
		Strategy = 1,
		Standard = 2,
		Performance = 4
	}

	public GKIABJGEHGG CameraMode = GKIABJGEHGG.Strategy | GKIABJGEHGG.Standard | GKIABJGEHGG.Performance;

	public void GDPICEHMKKJ(Vector3 IEELGIJIDAL, int CMIJCFHPPEM)
	{
		switch (DOIAAKIFOEE.HGIFCJABNKJ)
		{
		case JEDDCELOEPH.JEEDBIGHHOM.Performance:
			if (!CameraMode.BEBNEFOFODJ(GKIABJGEHGG.Performance))
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Standard:
			if (!CameraMode.BEBNEFOFODJ(GKIABJGEHGG.Standard))
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Strategy:
			if (!CameraMode.BEBNEFOFODJ(GKIABJGEHGG.Strategy))
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Auto:
			return;
		}
		new DNJBEJGCEKM(621u, transform).LOICCCNFFCA();
	}

	public void FFHLNBFFPPI()
	{
		switch (DOIAAKIFOEE.HGIFCJABNKJ)
		{
		case JEDDCELOEPH.JEEDBIGHHOM.Performance:
			if (!CameraMode.BEBNEFOFODJ(GKIABJGEHGG.Performance))
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Standard:
			if (!CameraMode.BEBNEFOFODJ(GKIABJGEHGG.Standard))
			{
				return;
			}
			break;
		case JEDDCELOEPH.JEEDBIGHHOM.Strategy:
			if (!CameraMode.BEBNEFOFODJ(GKIABJGEHGG.Strategy))
			{
				return;
			}
			break;
		}
		new DNJBEJGCEKM(221046u, transform).LOICCCNFFCA();
	}
}
