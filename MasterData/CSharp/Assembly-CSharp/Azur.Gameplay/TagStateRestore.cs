using Lens.Framework;

namespace Azur.Gameplay;

public class TagStateRestore : ITagFsm, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public ITagState tagState { get; set; }

	public void OnReset()
	{
	}

	public void OnEnter()
	{
	}

	public void OnLeave()
	{
	}
}
