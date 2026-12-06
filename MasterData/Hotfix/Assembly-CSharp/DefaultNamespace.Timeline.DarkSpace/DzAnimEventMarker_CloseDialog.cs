using System.ComponentModel;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/关闭")]
public class DzAnimEventMarker_CloseDialog : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "根据Type关闭UI";

	[Header("关闭UI")]
	public int UIType;

	public override PCIOJFICACJ EventType
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		LoggerHelper.Info("[DZ_AnimEvent] 关闭UI. Type:[{UIType}]");
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(UIType);
	}
}
