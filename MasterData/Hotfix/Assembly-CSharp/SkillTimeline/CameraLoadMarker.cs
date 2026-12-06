using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
[CustomStyle("SignalEmitter")]
[JDLGJJPAOKN(typeof(CameraLoadTrack))]
public class CameraLoadMarker : SkillMarkerBase
{
	public int CameraId;

	public float AutoModeImpulseGain = 1f;

	public string CustomAutoCamera = string.Empty;

	public bool IsTopPriority;

	public bool IsBattleObjectSkill;

	[Tooltip("技能镜头目标是否包含子技能目标")]
	public bool IncludeSubSkillTargets;

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		return new BPOCCHKAECN(this);
	}
}
