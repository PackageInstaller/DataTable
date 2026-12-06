using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-时间线长度限制")]
public class DarKovTimelineLengthAsset : DarKovPlayableAssetBase<DarKovSkillTimelineLengthTask>
{
	public const float DefaultMaxLength = 999f;

	public override string ClipName => "时间线长度限制";

	public override DarKovPlayableAssetExportData BICILOIBHDL()
	{
		DarKovPlayableAssetExportData darKovPlayableAssetExportData = base.BICILOIBHDL();
		darKovPlayableAssetExportData.UpdateType = EOOBCALLNAF.Clip;
		return darKovPlayableAssetExportData;
	}

	public override string NDOOMPLEEBK()
	{
		return "";
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		_ = 3;
		/*Error near IL_0001: stloc 3 (out-of-bounds)*/;
		if ((int)/*Error near IL_0005: Stack underflow*/ > 48)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public DarKovTimelineLengthAsset()
	{
		UpdateType = EOOBCALLNAF.Clip;
	}
}
