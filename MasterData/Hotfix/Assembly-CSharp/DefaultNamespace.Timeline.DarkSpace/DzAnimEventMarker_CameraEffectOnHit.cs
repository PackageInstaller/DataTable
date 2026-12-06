using System.ComponentModel;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/镜头特效P_ScreenStop")]
public class DzAnimEventMarker_CameraEffectOnHit : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "播放镜头特效P_ScreenStop";

	public override PCIOJFICACJ EventType
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		LoggerHelper.Info("[DZ_AnimEvent] 播放镜头特效-受击. ");
		Singleton<MessageSystemEx>.Instance.SendMessage(1110015u, null);
	}
}
