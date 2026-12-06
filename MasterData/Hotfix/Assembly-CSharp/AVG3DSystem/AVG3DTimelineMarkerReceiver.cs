using System;
using AVG3D.Common;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

public class AVG3DTimelineMarkerReceiver : MonoBehaviour, INotificationReceiver
{
	protected AVG3DEngine KABEFJGNOMD;

	public void OnNotify(Playable FPCBBCBABEO, INotification BOAMMIIAFCI, object LBAGFFMFJLC)
	{
		try
		{
			if (BOAMMIIAFCI is AVG3DTimelineMarker aVG3DTimelineMarker)
			{
				EANCBNDDOBC eANCBNDDOBC = new EANCBNDDOBC(new AVG3DCommand_Text
				{
					avgContentId = aVG3DTimelineMarker.AvgContentId,
					text = aVG3DTimelineMarker.AvgContentId.ToString(),
					speakerName = aVG3DTimelineMarker.SpeakerName,
					voiceId = aVG3DTimelineMarker.VoiceId,
					femaleVoiceId = aVG3DTimelineMarker.FemaleVoiceId
				});
				eANCBNDDOBC.NHBGBMMLOGE = AVG3DUguiManager.LAKABAJICPP.Timeline;
				KABEFJGNOMD.HFHHKHIGFJG.LHBFPKGGNHA(eANCBNDDOBC);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DTimelineMarker, this, BOAMMIIAFCI);
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("AVG 3D timeline marker ERROR!");
			LoggerHelper.Except(ex);
		}
	}

	public void PFAGAHAAGBC(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
	}

	public AVG3DTimelineMarkerReceiver()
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
