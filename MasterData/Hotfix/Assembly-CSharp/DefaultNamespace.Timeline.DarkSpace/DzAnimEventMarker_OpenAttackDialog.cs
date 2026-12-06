using System.ComponentModel;
using LogEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/打开[846]UI")]
public class DzAnimEventMarker_OpenAttackDialog : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "打开468UI";

	public override PCIOJFICACJ EventType => PCIOJFICACJ.DzShowUI;

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		LoggerHelper.Info("[DZ_AnimEvent] 打开攻击界面");
		DMAIBPDOCDD.NODFGGCKOLL.JKGNNLFAEIJ();
	}
}
