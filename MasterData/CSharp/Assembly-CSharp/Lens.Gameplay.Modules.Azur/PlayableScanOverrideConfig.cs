using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class PlayableScanOverrideConfig
{
	public bool banScan;

	public bool scanHudOverride;

	public string scanIconOverride;

	public int scanEleTypeOverride;

	public EPlayableParamOverrideMode screenTipMode;

	public int screenTipReplaceCfgId;

	private bool ShowScreenTipId => screenTipMode != EPlayableParamOverrideMode.Default;

	public bool IsDefault
	{
		get
		{
			if (!banScan && !scanHudOverride)
			{
				return !ShowScreenTipId;
			}
			return false;
		}
	}

	public bool NeedHudOverride
	{
		get
		{
			if (!IsDefault)
			{
				if (scanEleTypeOverride <= 0)
				{
					return !string.IsNullOrEmpty(scanIconOverride);
				}
				return true;
			}
			return false;
		}
	}
}
