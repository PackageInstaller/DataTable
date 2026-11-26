using System;
using Lens.Framework;

namespace Azur.Gameplay.InsertionDialogue;

public abstract class InsertionDialogueArgBase : IClass, IDisposable
{
	public virtual EDialogueModule module { get; set; }

	public virtual EDialogueSource source { get; set; }

	public abstract bool isValid { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Free()
	{
		ClassManager.Free(this);
	}

	public virtual void Dispose()
	{
		Free();
	}

	public abstract void OnReset();

	public override string ToString()
	{
		return $"InsertionDialogueArg:{GetType()},module:{module},source:{source}";
	}
}
