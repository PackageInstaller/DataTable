using System.Collections.Generic;
using CriTimeline.Atom;
using GF.DarKov.ECS;
using UnityEngine;
using UnityEngine.Timeline;

public static class KEJMNNMOGLO
{
	public const int BPKHBCDEJBO = 2;

	public const int ENOMPHFOFIE = 1;

	public const int DAIHALNALKM = 2;

	public static DarKovSkillTimelineExportData IONCLBIBHGH(TimelineAsset FMDMOPMBGMK)
	{
		DarKovSkillTimelineExportData darKovSkillTimelineExportData = new DarKovSkillTimelineExportData();
		if (FMDMOPMBGMK == null)
		{
			return darKovSkillTimelineExportData;
		}
		darKovSkillTimelineExportData.TimelineName = FMDMOPMBGMK.name;
		darKovSkillTimelineExportData.Duration = Mathf.Max((float)FMDMOPMBGMK.duration, 0f);
		darKovSkillTimelineExportData.MaxTimelineDuration = CJPCMJHBJDB.CBMJGHKNCOJ(FMDMOPMBGMK);
		int KKBBBMICOFN = 0;
		foreach (TrackAsset rootTrack in FMDMOPMBGMK.GetRootTracks())
		{
			IFHBFHDFODA(rootTrack, darKovSkillTimelineExportData, ref KKBBBMICOFN);
		}
		return darKovSkillTimelineExportData;
	}

	private static DarKovSkillTimelineExportData LPHHDJBEAIJ(DarKovSkillTimelineExportData FHPFEEENPGG)
	{
		if (FHPFEEENPGG == null)
		{
			return new DarKovSkillTimelineExportData();
		}
		FHPFEEENPGG.ExportVersion = Mathf.Max(FHPFEEENPGG.ExportVersion, 2);
		if (FHPFEEENPGG.MaxTimelineDuration <= 0f)
		{
			FHPFEEENPGG.MaxTimelineDuration = 999f;
		}
		if (FHPFEEENPGG.Tracks == null)
		{
			FHPFEEENPGG.Tracks = new List<DarKovTrackExportData>();
			return FHPFEEENPGG;
		}
		for (int i = 0; i < FHPFEEENPGG.Tracks.Count; i++)
		{
			FHPFEEENPGG.Tracks.set_Item(i, KJLIDPJODKP(FHPFEEENPGG.Tracks.get_Item(i)));
		}
		return FHPFEEENPGG;
	}

	public static DarKovSkillTimelineExportData IGKGCKBGDDN(string AKKPAEKCAOB)
	{
		if (string.IsNullOrWhiteSpace(AKKPAEKCAOB))
		{
			return new DarKovSkillTimelineExportData();
		}
		return IGKGCKBGDDN(JsonUtility.FromJson<DarKovSkillTimelineExportData>(AKKPAEKCAOB) ?? new DarKovSkillTimelineExportData());
	}

	public static string EDFBLOPAMPE(TimelineAsset FMDMOPMBGMK, bool IFFPFECOJEP = true)
	{
		return JsonUtility.ToJson(IONCLBIBHGH(FMDMOPMBGMK), IFFPFECOJEP);
	}

	private static string NEJIIJKLBEB(DarKovPlayableAssetExportData MOGDKBJDGPO)
	{
		string text = DarKovPlayableAssetBase.ONHDCDFANLH(MOGDKBJDGPO.AssetType);
		if (string.IsNullOrWhiteSpace(text))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovSkill] 旧版 Clip 数据迁移失败，无法根据 AssetType 推断 TaskType，AssetType={0}", MOGDKBJDGPO.AssetType);
		}
		return text;
	}

	public static DarKovSkillTimelineExportData IGKGCKBGDDN(DarKovSkillTimelineExportData FHPFEEENPGG)
	{
		return LPHHDJBEAIJ(FHPFEEENPGG);
	}

	public static GKAIIDMNPMN BNOJDDMHICB(string NABBEEONPHD)
	{
		if (string.IsNullOrWhiteSpace(NABBEEONPHD))
		{
			return null;
		}
		DarKovPlayableAssetExportData darKovPlayableAssetExportData = JsonUtility.FromJson<DarKovPlayableAssetExportData>(NABBEEONPHD);
		if (darKovPlayableAssetExportData != null)
		{
			return DarKovPlayableAssetBase.GGFDHAODLFJ(IGKGCKBGDDN(darKovPlayableAssetExportData));
		}
		return null;
	}

	private static DarKovTrackExportData KJLIDPJODKP(DarKovTrackExportData GKMEIICPEMB)
	{
		if (GKMEIICPEMB == null)
		{
			return new DarKovTrackExportData();
		}
		GKMEIICPEMB.ExportVersion = Mathf.Max(GKMEIICPEMB.ExportVersion, 1);
		if (GKMEIICPEMB.ClipDatas == null)
		{
			GKMEIICPEMB.ClipDatas = new List<DarKovPlayableAssetExportData>();
			return GKMEIICPEMB;
		}
		for (int i = 0; i < GKMEIICPEMB.ClipDatas.Count; i++)
		{
			GKMEIICPEMB.ClipDatas.set_Item(i, OAIDJHDGNKI(GKMEIICPEMB.ClipDatas.get_Item(i)));
		}
		return GKMEIICPEMB;
	}

	public static DarKovPlayableAssetExportData IGKGCKBGDDN(DarKovPlayableAssetExportData MOGDKBJDGPO)
	{
		return OAIDJHDGNKI(MOGDKBJDGPO);
	}

	public static DarKovSkillTimelineExportData LJANFIJEILO(string AKKPAEKCAOB)
	{
		return IGKGCKBGDDN(AKKPAEKCAOB);
	}

	private static DarKovPlayableAssetExportData OAIDJHDGNKI(DarKovPlayableAssetExportData MOGDKBJDGPO)
	{
		if (MOGDKBJDGPO == null)
		{
			return null;
		}
		if (MOGDKBJDGPO.ExportVersion < 2)
		{
			MOGDKBJDGPO.TaskType = NEJIIJKLBEB(MOGDKBJDGPO);
			MOGDKBJDGPO.ExportVersion = 2;
		}
		else if (string.IsNullOrWhiteSpace(MOGDKBJDGPO.TaskType))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovSkill] Clip 导出数据缺少 TaskType，AssetType={0}", MOGDKBJDGPO.AssetType);
		}
		return MOGDKBJDGPO;
	}

	private static void IFHBFHDFODA(TrackAsset IHHBGAMECID, DarKovSkillTimelineExportData FHPFEEENPGG, ref int KKBBBMICOFN)
	{
		if (IHHBGAMECID == null)
		{
			return;
		}
		if (IHHBGAMECID is DarKovBaseTrackAsset darKovBaseTrackAsset)
		{
			DarKovTrackExportData darKovTrackExportData = darKovBaseTrackAsset.BICILOIBHDL();
			darKovTrackExportData.TrackOrder = KKBBBMICOFN;
			foreach (DarKovPlayableAssetExportData clipData in darKovTrackExportData.ClipDatas)
			{
				clipData.TrackOrder = KKBBBMICOFN;
			}
			FHPFEEENPGG.Tracks.Add(darKovTrackExportData);
			FHPFEEENPGG.Duration = Mathf.Max(FHPFEEENPGG.Duration, darKovTrackExportData.Duration);
		}
		else if (IHHBGAMECID is CriAtomTriggerTrack nAKHEGFMEOI)
		{
			DarKovTrackExportData darKovTrackExportData2 = DPMBJHPIEHC(nAKHEGFMEOI);
			darKovTrackExportData2.TrackOrder = KKBBBMICOFN;
			foreach (DarKovPlayableAssetExportData clipData2 in darKovTrackExportData2.ClipDatas)
			{
				clipData2.TrackOrder = KKBBBMICOFN;
			}
			FHPFEEENPGG.Tracks.Add(darKovTrackExportData2);
			FHPFEEENPGG.Duration = Mathf.Max(FHPFEEENPGG.Duration, darKovTrackExportData2.Duration);
		}
		KKBBBMICOFN++;
		foreach (TrackAsset childTrack in IHHBGAMECID.GetChildTracks())
		{
			IFHBFHDFODA(childTrack, FHPFEEENPGG, ref KKBBBMICOFN);
		}
	}

	private static DarKovTrackExportData DPMBJHPIEHC(CriAtomTriggerTrack NAKHEGFMEOI)
	{
		DarKovTrackExportData darKovTrackExportData = new DarKovTrackExportData
		{
			TrackName = NAKHEGFMEOI.name,
			TrackType = NAKHEGFMEOI.GetType().AssemblyQualifiedName
		};
		int num = 0;
		foreach (TimelineClip clip in NAKHEGFMEOI.GetClips())
		{
			if (!(clip.asset is CriAtomTriggerAsset criAtomTriggerAsset))
			{
				num++;
				continue;
			}
			DarKovPlayableAssetExportData darKovPlayableAssetExportData = new DarKovPlayableAssetExportData
			{
				ClipName = (string.IsNullOrEmpty(clip.displayName) ? "播放技能音效" : clip.displayName),
				AssetType = criAtomTriggerAsset.GetType().AssemblyQualifiedName,
				TaskType = typeof(DarKovSkillAudioTask).AssemblyQualifiedName,
				AssetJson = JsonUtility.ToJson(criAtomTriggerAsset),
				ClipOrder = num,
				StartTime = (float)clip.start,
				Duration = (float)clip.duration,
				UpdateType = EOOBCALLNAF.Clip,
				Parameter = criAtomTriggerAsset.NDOOMPLEEBK()
			};
			darKovTrackExportData.ClipDatas.Add(darKovPlayableAssetExportData);
			darKovTrackExportData.Duration = Mathf.Max(darKovTrackExportData.Duration, darKovPlayableAssetExportData.StartTime + darKovPlayableAssetExportData.Duration);
			num++;
		}
		return darKovTrackExportData;
	}
}
