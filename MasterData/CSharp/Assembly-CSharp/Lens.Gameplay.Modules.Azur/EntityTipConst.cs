using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EntityTipConst
{
	public enum EShowSource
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

	public enum EHideReason
	{
		Common,
		EntityHide
	}

	public struct EntityTipData
	{
		public EntityHandle handle;

		public bool show;

		public int cfgId;
	}

	public const string ShowSource = "ShowSource";

	public const string Duration = "Duration";

	public const string OverrideId = "OverrideId";

	public const float DefaultDuration = 9999999f;

	public const float DefaultScanDuration = 3f;

	public const string Visible = "Visible";

	public const string HideReason = "HideReason";
}
