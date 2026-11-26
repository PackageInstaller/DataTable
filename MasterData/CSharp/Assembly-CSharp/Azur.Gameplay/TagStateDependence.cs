using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay;

public class TagStateDependence : ITagFsm, IClass
{
	public ITagState tagState { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnEnter()
	{
		tagState.tagContainer.onAddTag += OnAdd;
	}

	protected void OnAdd(GameplayTag tag)
	{
		if (tagState.ContainsDependence(tag) && !tagState.CheckDependenceTags())
		{
			tagState.InternalActive();
		}
	}

	public void OnLeave()
	{
		tagState.tagContainer.onAddTag -= OnAdd;
	}

	public void OnReset()
	{
	}
}
