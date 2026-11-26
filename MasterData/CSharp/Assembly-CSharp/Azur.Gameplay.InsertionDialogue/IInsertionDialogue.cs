using System;

namespace Azur.Gameplay.InsertionDialogue;

public interface IInsertionDialogue : IDisposable
{
	EDialogueModule module { get; }

	EDialogueSource source { get; }

	EDialogueState state { get; }

	bool AllowParallel { get; }

	void Initialize(InsertionDialogueArgBase args, Action<IInsertionDialogue> playStopCb);

	void Play();

	void AddParallel(InsertionDialogueArgBase args);

	void OnStopPending();

	bool IsSameDialogue(InsertionDialogueArgBase args);

	void Stop();

	void StopImmediately();
}
