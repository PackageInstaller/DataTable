using Lens.Framework;

namespace Lens.Gameplay.UI;

public class SystemUnlockInfo : IClass
{
	public uint systemId;

	public uint status;

	public string reason;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		systemId = 0u;
		status = 0u;
		reason = null;
	}
}
