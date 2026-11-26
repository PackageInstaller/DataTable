using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public readonly struct ChallengeViewData
{
	public readonly ChallengeOperateHandle Handle;

	public readonly IReadOnlyList<ChallengeItem> Items;

	public readonly Action OnReset;

	public readonly Action OnRestart;

	public readonly string RetryTitleKey;

	public readonly string RetryContentKey;

	public readonly bool ShowResetKeyP;

	internal ChallengeViewData(ChallengeOperateHandle handle, ChallengeContext context)
	{
		Handle = handle;
		Items = context?.Items ?? Array.Empty<ChallengeItem>();
		OnReset = ((context != null && context.ResetAction != null) ? new Action(((ChallengeOperateHandle)handle).InvokeReset) : null);
		OnRestart = ((context != null && context.RestartAction != null) ? new Action(((ChallengeOperateHandle)handle).InvokeRestart) : null);
		RetryTitleKey = context?.Targets.RetryTitleKey;
		RetryContentKey = context?.Targets.RetryContentKey;
		ShowResetKeyP = context?.showResetKeyP ?? false;
	}
}
