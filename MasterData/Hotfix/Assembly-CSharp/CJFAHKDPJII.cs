using System;
using System.Collections.Generic;
using GF.DarKov.ECS;
using Google.Protobuf.Collections;
using UnityEngine;

public class CJFAHKDPJII : KIKJAOJAJON
{
	private readonly Dictionary<uint, DarKovSkillTimelineExportData> BOKAAFGMLIE = new Dictionary<uint, DarKovSkillTimelineExportData>(16);

	public CJFAHKDPJII IMEHFOJFKKB => DMAIBPDOCDD.PFHNHIIOKBJ.DGNOIAMIIEE<CJFAHKDPJII>();

	public override bool CCMOBHOJGFE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool OALLDBIMHFK(uint JEOKPCNNIPI, out DarKovSkillTimelineExportData FHPFEEENPGG)
	{
		FHPFEEENPGG = null;
		if (JEOKPCNNIPI == 0)
		{
			return false;
		}
		if (BOKAAFGMLIE.TryGetValue(JEOKPCNNIPI, out FHPFEEENPGG) && FHPFEEENPGG != null)
		{
			return true;
		}
		if (!MFHCFEANHGJ(JEOKPCNNIPI, out FHPFEEENPGG))
		{
			return false;
		}
		BOKAAFGMLIE.set_Item(JEOKPCNNIPI, FHPFEEENPGG);
		return true;
	}

	private static DarKovPlayableAssetExportData JLJKJBEHJIB(uint EMLAKINIGDA, Type EGMLJPAGJED, int KKBBBMICOFN, int CMPIMHOJOOC)
	{
		if (EMLAKINIGDA == 0)
		{
			return null;
		}
		BDCFPKIHEMP dataById = LKPKEOCIFAI.COCDNHINKNH.GetDataById(EMLAKINIGDA, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		return new DarKovPlayableAssetExportData
		{
			ClipId = EMLAKINIGDA,
			ClipName = EGMLJPAGJED.Name,
			TaskType = EGMLJPAGJED.AssemblyQualifiedName,
			AssetJson = dataById.OKGDADKEBFL,
			TrackOrder = KKBBBMICOFN,
			ClipOrder = CMPIMHOJOOC,
			StartTime = (float)dataById.OLFFCCHBKAN / 1000f,
			Duration = (float)dataById.FHGFCABIMMN / 1000f,
			UpdateInterval = (float)dataById.PPOFNKALPOG / 1000f,
			UpdateType = (EOOBCALLNAF)dataById.ILHJJCKDBCP,
			Parameter = dataById.OKGDADKEBFL
		};
	}

	public override void LPGHBBNLIFA()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		}
	}

	private static void BJLJGLFJPMO(DarKovSkillTimelineExportData DOMLBIENDCL, uint EMLAKINIGDA, Type EGMLJPAGJED, ref int KKBBBMICOFN)
	{
		DarKovPlayableAssetExportData darKovPlayableAssetExportData = JLJKJBEHJIB(EMLAKINIGDA, EGMLJPAGJED, KKBBBMICOFN, 0);
		if (darKovPlayableAssetExportData != null)
		{
			DarKovTrackExportData darKovTrackExportData = new DarKovTrackExportData
			{
				TrackName = EGMLJPAGJED.Name,
				TrackType = EGMLJPAGJED.AssemblyQualifiedName,
				TrackOrder = KKBBBMICOFN,
				Duration = darKovPlayableAssetExportData.StartTime + darKovPlayableAssetExportData.Duration
			};
			darKovTrackExportData.ClipDatas.Add(darKovPlayableAssetExportData);
			DOMLBIENDCL.Tracks.Add(darKovTrackExportData);
			DOMLBIENDCL.Duration = Mathf.Max(DOMLBIENDCL.Duration, darKovTrackExportData.Duration);
			KKBBBMICOFN++;
		}
	}

	private static void PLLFFBLICCH(DarKovSkillTimelineExportData DOMLBIENDCL, RepeatedField<uint> LBDAOPKNFDH, Type EGMLJPAGJED, ref int KKBBBMICOFN)
	{
		if (LBDAOPKNFDH == null || LBDAOPKNFDH.Count == 0)
		{
			return;
		}
		DarKovTrackExportData darKovTrackExportData = new DarKovTrackExportData
		{
			TrackName = EGMLJPAGJED.Name,
			TrackType = EGMLJPAGJED.AssemblyQualifiedName,
			TrackOrder = KKBBBMICOFN
		};
		int num = 0;
		for (int i = 0; i < LBDAOPKNFDH.Count; i++)
		{
			DarKovPlayableAssetExportData darKovPlayableAssetExportData = JLJKJBEHJIB(LBDAOPKNFDH[i], EGMLJPAGJED, KKBBBMICOFN, num);
			if (darKovPlayableAssetExportData != null)
			{
				darKovTrackExportData.ClipDatas.Add(darKovPlayableAssetExportData);
				darKovTrackExportData.Duration = Mathf.Max(darKovTrackExportData.Duration, darKovPlayableAssetExportData.StartTime + darKovPlayableAssetExportData.Duration);
				num++;
			}
		}
		if (darKovTrackExportData.ClipDatas.Count != 0)
		{
			DOMLBIENDCL.Tracks.Add(darKovTrackExportData);
			DOMLBIENDCL.Duration = Mathf.Max(DOMLBIENDCL.Duration, darKovTrackExportData.Duration);
			KKBBBMICOFN++;
		}
	}

	private static RepeatedField<uint> FECJIHLHEME(object AEIHLNILLBN, string FEDMEPKKFNC)
	{
		if (AEIHLNILLBN == null || string.IsNullOrEmpty(FEDMEPKKFNC))
		{
			return null;
		}
		return AEIHLNILLBN.GetType().GetProperty(FEDMEPKKFNC)?.GetValue(AEIHLNILLBN) as RepeatedField<uint>;
	}

	public override void NIJCKENBIHJ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		}
	}

	private bool MFHCFEANHGJ(uint JEOKPCNNIPI, out DarKovSkillTimelineExportData FHPFEEENPGG)
	{
		FHPFEEENPGG = null;
		HBNHCFBIGGB dataById = LKPKEOCIFAI.IJBBDGBCLGG.GetDataById(JEOKPCNNIPI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		DarKovSkillTimelineExportData darKovSkillTimelineExportData = new DarKovSkillTimelineExportData
		{
			TimelineName = JEOKPCNNIPI.ToString()
		};
		int KKBBBMICOFN = 0;
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.KMJFHKHIHJC, typeof(DarKovSkillResultTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.HEPGMMDJNHA, typeof(DarKovSkillSummonTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.BHHDFGNPJGE, typeof(DarKovSkillGridTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.IGANCIMPHNK, typeof(DarKovSkillAreaTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.GDNPKMOPONL, typeof(DarKovSkillSwitchSkillTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.BBKMMEEINHE, typeof(DarKovSkillMoveTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.MBCCGBJCCKM, typeof(DarKovSkillEntityAniTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.OJBADDCFKGM, typeof(DarKovSkillEffectTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.PFMGBJIDGNE, typeof(DarKovSkillAudioTask), ref KKBBBMICOFN);
		PLLFFBLICCH(darKovSkillTimelineExportData, dataById.JDBICMFCDPD, typeof(DarKovSkillWarningTask), ref KKBBBMICOFN);
		darKovSkillTimelineExportData.HasReadyClip = dataById.CNINDKBJHPK != 0;
		BJLJGLFJPMO(darKovSkillTimelineExportData, dataById.CNINDKBJHPK, typeof(DarKovSkillWindUpTask), ref KKBBBMICOFN);
		darKovSkillTimelineExportData.HasStiffnessClip = dataById.INADFAEMJIC != 0;
		BJLJGLFJPMO(darKovSkillTimelineExportData, dataById.INADFAEMJIC, typeof(DarKovSkillWindDownTask), ref KKBBBMICOFN);
		FHPFEEENPGG = darKovSkillTimelineExportData;
		return true;
	}
}
