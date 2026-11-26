using Lens.Framework;

namespace Azur.Gameplay;

public class TagStateInactive : ITagFsm, IClass
{
	public ITagState tagState { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnEnter()
	{
		tagState.RemoveOwnedTags();
	}

	public void OnLeave()
	{
	}

	public void OnReset()
	{
	}
}
