using System.ComponentModel;
using DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/瞄准暂停恢复")]
public class DzSlgPerformControlMaker : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "暗区开枪结束控制";

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		if (CDJLGOEDNMD is GLOGNFICKPJ gLOGNFICKPJ)
		{
			gLOGNFICKPJ.BFOHLINEAHC();
		}
	}
}
