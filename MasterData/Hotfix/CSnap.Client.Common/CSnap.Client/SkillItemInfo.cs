using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class SkillItemInfo : IRecycle
{
	public bool isLock;

	public AbilityInformation skillItemBase;

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		skillItemBase = null;
	}

	public void OnDestroy()
	{
	}
}
