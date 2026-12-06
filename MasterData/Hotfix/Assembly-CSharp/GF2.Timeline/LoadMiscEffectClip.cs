using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Timeline;

public class LoadMiscEffectClip : PlayableAsset, ITimelineClipAsset
{
	[Header("特效设置")]
	public int MiscId;

	public List<GameObject> LoadEffectEntityList;

	[NonSerialized]
	public int CurrentMiscId;

	[Header("特效绑定设置")]
	[Tooltip("与 MiscellaneousPartsLoader 中 PartEntry 的「特效挂载标识」对应，用于定位特效挂载到哪个预制体上")]
	public string EffectMountKey;

	public PIMILFHPNJI ModelType;

	public Vector3 positionOffset;

	public Vector3 rotationOffset;

	public Vector3 scaleOffset = Vector3.one;

	public List<string> EffectTrackNameList;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public void NHDGEAMENKG(int GBIBGBLNKHN)
	{
		CurrentMiscId = GBIBGBLNKHN;
	}

	internal List<GameObject> LDNIBLDFKCJ()
	{
		if (CurrentMiscId == 0 || CurrentMiscId != MiscId)
		{
			return null;
		}
		return LoadEffectEntityList;
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<NLPHEMJEDEN> scriptPlayable = ScriptPlayable<NLPHEMJEDEN>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().HOCCDCHHJCA = this;
		return scriptPlayable;
	}
}
