using Gameplay.Modules.DialogueInteract.Datas;
using Lens.Framework;

namespace Gameplay.Modules.DialogueInteract;

public abstract class BaseDialogueInteract : IClass
{
	public DialogueInteractData DialogueInteractData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		DialogueInteractData = null;
	}

	public abstract bool IsCanTrigger();

	public abstract void OnExecute();

	public abstract string GetContentDesc();
}
