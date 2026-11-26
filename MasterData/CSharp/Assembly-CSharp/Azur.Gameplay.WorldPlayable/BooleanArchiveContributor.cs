using System;

namespace Azur.Gameplay.WorldPlayable;

public class BooleanArchiveContributor : ArchiveContributorBase<BooleanArchiveInfo>
{
	public Func<bool> GetBoolValueFunc { get; set; }

	public Action<bool> SetBoolValueFunc { get; set; }

	protected override void OnApplyArchive(BooleanArchiveInfo info)
	{
		if (info != null && SetBoolValueFunc != null)
		{
			SetBoolValueFunc(info.flag);
		}
	}

	protected override bool OnRecordArchive(BooleanArchiveInfo info)
	{
		if (GetBoolValueFunc != null)
		{
			info.flag = GetBoolValueFunc();
			return true;
		}
		return false;
	}

	public override void OnReset()
	{
		GetBoolValueFunc = null;
		SetBoolValueFunc = null;
		base.OnReset();
	}
}
