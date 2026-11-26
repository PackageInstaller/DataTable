using Lens.Framework;

namespace Lens.Gameplay.UI;

public class NestCoopSiteInfo : IClass
{
	public uint siteId;

	public uint siteLevel;

	public NestCoopSiteStatus status;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		siteId = 0u;
		siteLevel = 0u;
		status = NestCoopSiteStatus.None;
	}
}
