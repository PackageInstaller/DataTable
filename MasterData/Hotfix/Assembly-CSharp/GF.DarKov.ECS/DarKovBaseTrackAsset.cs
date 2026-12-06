using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF.DarKov.ECS;

[TrackClipType(typeof(DarKovPlayableAssetBase))]
[MenuCategory("鸭科夫技能系统")]
[DisplayName("鸭科夫技能轨道")]
public class DarKovBaseTrackAsset : TrackAsset, global::ALBHEBFHEEB<DarKovTrackExportData>
{
	public DarKovTrackExportData BICILOIBHDL()
	{
		DarKovTrackExportData darKovTrackExportData = new DarKovTrackExportData
		{
			TrackName = name,
			TrackType = GetType().AssemblyQualifiedName
		};
		int num = 0;
		foreach (TimelineClip clip in GetClips())
		{
			if (!(clip.asset is DarKovPlayableAssetBase darKovPlayableAssetBase))
			{
				num++;
				continue;
			}
			JPDGANNHLAE(clip, darKovPlayableAssetBase);
			DarKovPlayableAssetExportData darKovPlayableAssetExportData = darKovPlayableAssetBase.BICILOIBHDL();
			darKovPlayableAssetExportData.ClipOrder = num;
			darKovTrackExportData.ClipDatas.Add(darKovPlayableAssetExportData);
			darKovTrackExportData.Duration = Mathf.Max(darKovTrackExportData.Duration, darKovPlayableAssetExportData.StartTime + darKovPlayableAssetExportData.Duration);
			num++;
		}
		return darKovTrackExportData;
	}

	public string EDFBLOPAMPE(bool IFFPFECOJEP = true)
	{
		return KEJMNNMOGLO.EDFBLOPAMPE(timelineAsset, IFFPFECOJEP);
	}

	private static void JPDGANNHLAE(TimelineClip LPGLJLFKGKP, DarKovPlayableAssetBase MEADDOELAFA)
	{
		LPGLJLFKGKP.displayName = MEADDOELAFA.ClipName;
		MEADDOELAFA.StartTime = (float)LPGLJLFKGKP.start;
		MEADDOELAFA.Duration = (float)LPGLJLFKGKP.duration;
	}

	public DarKovSkillTimelineExportData KAGGDEPCGHD()
	{
		return KEJMNNMOGLO.IONCLBIBHGH(timelineAsset);
	}

	protected override void OnCreateClip(TimelineClip LPGLJLFKGKP)
	{
		base.OnCreateClip(LPGLJLFKGKP);
		DarKovPlayableAssetBase darKovPlayableAssetBase = LPGLJLFKGKP.asset as DarKovPlayableAssetBase;
		if (darKovPlayableAssetBase != null)
		{
			JPDGANNHLAE(LPGLJLFKGKP, darKovPlayableAssetBase);
		}
	}

	public string LIIFHNDIJAB(bool IFFPFECOJEP = true)
	{
		return JsonUtility.ToJson(BICILOIBHDL(), IFFPFECOJEP);
	}

	protected sealed override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject LLJMDMEOLKJ, TimelineClip LPGLJLFKGKP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: ldloc 127 (out-of-bounds)*/;
		/*Error near IL_0006: Read out of bounds.*/;
	}
}
