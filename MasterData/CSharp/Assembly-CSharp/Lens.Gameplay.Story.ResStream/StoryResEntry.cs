using System;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public abstract class StoryResEntry
{
	public bool isResident;

	public ResWindowRecord[] windows;

	public string sourcePath;

	public bool isMobile;

	public bool isUnderBPlus;

	public long ownerId;

	public bool isStripped;

	public long uid;

	public OverrideRestoreData overrides;

	public abstract ResCategory Category { get; }
}
