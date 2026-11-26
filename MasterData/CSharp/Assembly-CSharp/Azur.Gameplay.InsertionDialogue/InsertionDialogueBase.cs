using System;
using Lens.Framework;

namespace Azur.Gameplay.InsertionDialogue;

public abstract class InsertionDialogueBase : IInsertionDialogue, IDisposable, IClass
{
	public abstract EDialogueModule module { get; }

	public abstract EDialogueSource source { get; }

	public abstract EDialogueState state { get; }

	public abstract bool AllowParallel { get; }

	public Action<IInsertionDialogue> onPlayStopped { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void Initialize(InsertionDialogueArgBase args, Action<IInsertionDialogue> playStopCb);

	public abstract void AddParallel(InsertionDialogueArgBase args);

	public abstract bool IsSameDialogue(InsertionDialogueArgBase args);

	public abstract void Stop();

	public abstract void StopImmediately();

	public abstract void Play();

	public virtual void OnStopPending()
	{
	}

	public abstract void OnReset();

	public void Dispose()
	{
		ClassManager.Free(this);
	}

	public override string ToString()
	{
		return $"InsertionDialogue:{GetType()},module:{module},source:{source},curState:{state}";
	}
}
