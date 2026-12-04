using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class SeasonRankItemData : IRecycle
{
	public static bool bPlayAudio;

	public bool bRankGroup;

	public LadderTier tbLTier;

	public void OnDestroy()
	{
	}

	public void OnGet()
	{
		bRankGroup = false;
		tbLTier = null;
	}

	public void OnRelease()
	{
		bRankGroup = false;
		tbLTier = null;
	}
}
