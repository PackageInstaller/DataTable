using System.ComponentModel;
using LogEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/转向目标")]
public class DzAnimEventMarker_TowradEnemy : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "转向目标";

	public override PCIOJFICACJ EventType => PCIOJFICACJ.DzTowardEnemy;

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		if (CDJLGOEDNMD is GLOGNFICKPJ gLOGNFICKPJ)
		{
			BDMBBEEBBJP bDMBBEEBBJP = gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit");
			BDMBBEEBBJP bDMBBEEBBJP2 = gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("TargetAbsDarkUnit");
			if (bDMBBEEBBJP != null && bDMBBEEBBJP2 != null)
			{
				LoggerHelper.Info("[DZ_AnimEvent] 转向目标.");
			}
		}
	}
}
