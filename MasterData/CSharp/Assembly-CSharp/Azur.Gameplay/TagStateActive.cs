using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay;

public class TagStateActive : ITagFsm, IClass
{
	private bool m_needCancel;

	private bool m_needWait;

	public ITagState tagState { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnEnter()
	{
		tagState.AddOwnedTags();
		m_needCancel = tagState.stateData.canBeCanceledByTags.Count > 0;
		m_needWait = tagState.stateData.waitTags.Count > 0;
		if (m_needCancel || m_needWait)
		{
			tagState.tagContainer.onAddTag += OnAdd;
		}
	}

	protected void OnAdd(GameplayTag tag)
	{
		if (m_needCancel && tagState.ContainsCanBeCanceled(tag))
		{
			tagState.Deactive(EStateEndType.Cancelled);
		}
		else if (m_needWait && tagState.ContainsWait(tag))
		{
			tagState.Deactive(EStateEndType.ToWait);
			tagState.InternalActive();
		}
	}

	public void OnLeave()
	{
		if (m_needCancel || m_needWait)
		{
			tagState.tagContainer.onAddTag -= OnAdd;
		}
	}

	public void OnReset()
	{
		m_needCancel = false;
		m_needWait = false;
	}
}
