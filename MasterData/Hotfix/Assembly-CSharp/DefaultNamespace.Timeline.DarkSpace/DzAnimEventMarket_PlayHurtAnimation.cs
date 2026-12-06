using System.ComponentModel;
using LogEngine;
using UnityEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/播放受击动作")]
public class DzAnimEventMarket_PlayHurtAnimation : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "播放受击动作";

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		LoggerHelper.Info("[DZ_AnimEvent] 播放手机动作");
		if (CDJLGOEDNMD is GLOGNFICKPJ gLOGNFICKPJ)
		{
			BDMBBEEBBJP bDMBBEEBBJP = gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("TargetAbsDarkUnit");
			if (bDMBBEEBBJP != null)
			{
				Transform transform = null;
				BDMBBEEBBJP bDMBBEEBBJP2 = gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit");
				transform = ((bDMBBEEBBJP2 != null) ? bDMBBEEBBJP2.DIMLPEDMIBI.FMFKPIGFEJD : bDMBBEEBBJP.DIMLPEDMIBI.FMFKPIGFEJD);
				bDMBBEEBBJP.DIMLPEDMIBI.GDILGDJLAPC?.IADKACKLPGM(transform);
			}
		}
	}
}
