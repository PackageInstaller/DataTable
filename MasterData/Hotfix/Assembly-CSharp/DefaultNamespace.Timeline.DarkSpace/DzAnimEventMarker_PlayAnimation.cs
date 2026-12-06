using System.ComponentModel;
using LogEngine;
using UnityEngine;

namespace DefaultNamespace.Timeline.DarkSpace;

[DisplayName("暗区事件/播放角色动作")]
public class DzAnimEventMarker_PlayAnimation : DzAnimEventMarkerBase
{
	[JDIMOFDFJIA]
	public string Des = "";

	public EMNADILLNLD ParamType;

	public string ParamValueName;

	public int ParamValue;

	[Header("开始时间(0-1百分比)Type=AnimName有效")]
	public float StartTime;

	public override PCIOJFICACJ EventType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		LoggerHelper.Info("[DZ_AnimEvent] 播放角色动作.[{ParamValueName}]");
		if (CDJLGOEDNMD is FMKCEJCOOJM fMKCEJCOOJM && CDJLGOEDNMD is GLOGNFICKPJ gLOGNFICKPJ)
		{
			gLOGNFICKPJ.GMBACJEEACH<BDMBBEEBBJP>("OwnerAbsDarkUnit")?.MOMHFPHDGEO?.BHMFPGBDHBB();
			DMPJIOODMKO dMPJIOODMKO = fMKCEJCOOJM.IEDPHCGHNPO;
			switch (ParamType)
			{
			case EMNADILLNLD.Trigger:
				dMPJIOODMKO.CIAEDPEJOJI(ParamValueName);
				break;
			case EMNADILLNLD.Bool:
				dMPJIOODMKO.HOFNHGOGACB(ParamValueName, ParamValue == 0);
				break;
			case EMNADILLNLD.Int:
				dMPJIOODMKO.AJCJJBBPHFH(ParamValueName, ParamValue);
				break;
			case EMNADILLNLD.Float:
				dMPJIOODMKO.MGHDDJJGMBG(ParamValueName, (float)ParamValue * 0.001f);
				break;
			case EMNADILLNLD.AnimName:
				dMPJIOODMKO.CFHEFPABOGO(ParamValueName, 0, StartTime);
				break;
			}
		}
	}
}
