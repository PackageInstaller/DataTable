using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Barrack.TimelineTool.BarrackTimelineCamera;

[RequireComponent(typeof(PlayableDirector))]
public class BarrackTimelineBehaviour : MonoBehaviour, INotificationReceiver
{
	public void OnNotify(Playable FPCBBCBABEO, INotification BOAMMIIAFCI, object LBAGFFMFJLC)
	{
		try
		{
			if (!BarrackHelper.JPDJAOLLJPE.IGCOOBEOBAN())
			{
				return;
			}
			if (BOAMMIIAFCI is BarrackTimelineInteractCameraStartMaker)
			{
				if (!(BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO == BBBNMHJHDJO.Interact.ToString()))
				{
					BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.Interact);
					BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.LBFNKLGHBHD();
				}
			}
			else if (BOAMMIIAFCI is BarrackTimelineInteractCameraEndMaker)
			{
				if (!(BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO == BBBNMHJHDJO.LookAt.ToString()))
				{
					BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO: true, 0u, DGDBIPPOGCN: false);
				}
			}
			else
			{
				_ = BOAMMIIAFCI is BarrackTimelineResetIdleMaker;
			}
		}
		catch (Exception exception)
		{
			Debug.LogError("军营timeline出错了");
			Debug.LogException(exception);
		}
	}

	public BarrackTimelineBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
