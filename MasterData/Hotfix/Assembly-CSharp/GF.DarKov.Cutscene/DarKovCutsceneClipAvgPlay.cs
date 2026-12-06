using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[CustomStyle("DarKovCutscene_AvgPlay")]
[MenuCategory("新暗区演出系统")]
[DisplayName("流程-播放剧情")]
public sealed class DarKovCutsceneClipAvgPlay : DarKovCutsceneFlowClipBase
{
	public uint avgId;

	public bool holdTimeline;

	public override string TaskKey => "Avg.Play";

	public override FPHHMNIFGGA UpdateType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string DisplayTitle
	{
		get
		{
			if (avgId != 0)
			{
				return "剧情:" + avgId;
			}
			return "播放剧情";
		}
	}

	public override bool PFOKMMGMFHF(DarKovCutsceneCastEntry CPKFOMPAIPO, out string MOCNOCHBIGD)
	{
		if (avgId == 0)
		{
			MOCNOCHBIGD = "剧情编号为 0,该不定长片段没有可等待的对象";
			return false;
		}
		MOCNOCHBIGD = string.Empty;
		return true;
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		avgId = BLBAOLKJKLI.avgId;
		holdTimeline = BLBAOLKJKLI.holdTimeline;
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.avgId = avgId;
		BLBAOLKJKLI.holdTimeline = holdTimeline;
	}
}
