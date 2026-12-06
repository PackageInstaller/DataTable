using System.ComponentModel;
using LogEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/瞄准暂停恢复")]
public class DzAnimEventMarket_AimStopResume : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "瞄准暂停恢复";

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		LoggerHelper.Info("[DZ_AnimEvent] 瞄准暂停恢复");
		if (CDJLGOEDNMD is GLOGNFICKPJ gLOGNFICKPJ && gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit") != null)
		{
			gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit")?.MCMNCLPAAAJ.ODDOABGGOLI();
		}
	}
}
