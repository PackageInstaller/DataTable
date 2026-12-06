using System.ComponentModel;
using DarkSpace;
using LogEngine;
using UnityEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/镜头移动")]
public class DzAnimEventMarker_CameraFocusLens : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "设置视距和聚焦目标";

	[Header("视距")]
	public float Lens;

	[Header("目标,0=不调整,1=自己 2=敌人")]
	public int Target;

	[Header("过度时间(单位秒)")]
	public float Duration = 1f;

	private const int PlayerSelf = 1;

	private const int PlayerTarget = 2;

	public override PCIOJFICACJ EventType
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		if (Target != 0 || !(Lens <= 0f))
		{
			LoggerHelper.Info($"[DZ_AnimEvent] 镜头移动. lens:[{Lens}] Target:[{Target}]");
			DMAIBPDOCDD.OAENGIFIFHA.OPHOAJDFPLO(new DzCameraSettingData
			{
				Follow = JOIDHDMLHHC(CDJLGOEDNMD),
				Distance = Lens
			});
		}
	}

	private Transform JOIDHDMLHHC(PDGBPOHCJPD CDJLGOEDNMD)
	{
		if (!(CDJLGOEDNMD is GLOGNFICKPJ gLOGNFICKPJ))
		{
			return null;
		}
		if (Target == 1)
		{
			return gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit")?.DIMLPEDMIBI.FMFKPIGFEJD.transform;
		}
		if (Target == 2)
		{
			return gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("TargetAbsDarkUnit")?.DIMLPEDMIBI.FMFKPIGFEJD.transform;
		}
		return null;
	}
}
