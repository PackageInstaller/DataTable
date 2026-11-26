using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

public abstract class PlayableArchiveInfoBase : IPlayableArchiveInfo, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract int infoVersion { get; }

	public abstract EArchiveInfoType infoType { get; }

	public int playableId { get; set; }

	public int archiveId { get; set; }

	public virtual void OnReset()
	{
		playableId = 0;
		archiveId = 0;
	}
}
