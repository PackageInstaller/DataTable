using UnityEngine;

namespace Azur.Gameplay.World.ScreenUI;

public class ScreenUIDefine
{
	public enum EHideType
	{
		Common,
		Time
	}

	public enum ERefreshType
	{
		Add,
		Override,
		Longer,
		Shorter
	}

	public enum EScreenUIType
	{
		PositionTip,
		HeadTip
	}

	public enum EScreenUISource
	{
		[InspectorName("扫描")]
		Scan,
		[InspectorName("挑战引导")]
		ChallengeIcon,
		[InspectorName("挑战失败引导")]
		ChallengeFail,
		[InspectorName("交互")]
		Interact
	}

	public const float DefaultDuration = 9999999f;
}
