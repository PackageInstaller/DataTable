using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillTimelineData : SkillBehaviorData
{
	[Flags]
	public enum ESkillTimelineTag
	{
		None = 0,
		[InspectorName("格挡")]
		Block = 1,
		[InspectorName("奇波技能")]
		KiboSkill = 2,
		[InspectorName("角色入场技")]
		CharacterEnterSkill = 4
	}

	[Flags]
	public enum EHide2DUIFlag
	{
		None = 0,
		Enabled = 1,
		BattleResource = 2,
		StoryDialogue = 4,
		BossHp = 8,
		BattleFeedback = 0x10,
		CameraCullingMask = 0x20
	}

	[Flags]
	public enum EHideUnitFlag
	{
		None = 0,
		[InspectorName("英雄")]
		Hero = 1,
		[InspectorName("宠物")]
		Pet = 2,
		[InspectorName("坐骑")]
		Mount = 4
	}

	public ESkillTimelineTag tags;

	public string timelinePath;

	public string leftTimelinePath;

	public string rightTimelinePath;

	public bool fitTimelineBySide;

	public int curveTime;

	public MyCurve curve;

	public bool needFollow;

	public bool enableInLookAt;

	public ETimelineBindType timelineBindType;

	public bool CanCancelCamera;

	public int CancelCameraFrame;

	public bool forceHighestPriority;

	public int hide2DUIFlags;

	public int hideUnitFlags;

	public override Type runtimeType => typeof(SkillTimelineBehavior);

	public override Type runtimeRemoteType => typeof(RemoteSkillTimelineBehavior);

	public override bool runOnRemote => true;
}
