using System;

namespace IQIGame.Onigao.GamePlay;

public enum EStoryNodeType
{
	Normal = 0,
	Option = 1,
	End = 2,
	Timeline = 3,
	RemoveSpeaker = 6,
	Effect = 7,
	CenterContents = 8,
	Speaker = 9,
	Bgm = 10,
	Video = 11,
	BackgroundAction = 12,
	Scene = 13,
	TimelineContents = 14,
	IconWithDesc = 15,
	TimelineEnd = 16,
	Audio = 17,
	[Obsolete("已废弃")]
	CameraInit = 18,
	BlockNext = 19,
	NpcAnimationIdleState = 20,
	StopAudio = 21,
	StopSkip = 22,
	Max = 23
}
