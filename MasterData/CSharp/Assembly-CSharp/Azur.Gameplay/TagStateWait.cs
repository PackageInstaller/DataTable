using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay;

public class TagStateWait : ITagFsm, IClass
{
	public ITagState tagState { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnEnter()
	{
		tagState.tagContainer.onRemoveTag += OnRemove;
	}

	protected void OnRemove(GameplayTag tag)
	{
		if (tagState.ContainsWait(tag) && !tagState.CheckWaitTags())
		{
			DelayActive(0.5f).Forget();
		}
	}

	private async UniTask DelayActive(float wait)
	{
		await UniTask.Delay((int)(wait * 1000f));
		tagState.InternalActive();
	}

	public void OnLeave()
	{
		tagState.tagContainer.onRemoveTag -= OnRemove;
	}

	public void OnReset()
	{
	}
}
