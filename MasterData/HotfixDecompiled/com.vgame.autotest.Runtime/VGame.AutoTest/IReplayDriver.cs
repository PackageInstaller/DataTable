namespace VGame.AutoTest
{
	internal interface IReplayDriver
	{
		float RetryWindowSeconds { get; }

		float PeekAheadSeconds { get; }

		bool NeedsScene(RecordedEvent evt, out bool alreadyFailed);

		void BeginSceneWait(RecordedEvent evt);

		void SkipCurrentEvent(string reason, string warning);

		void ResumePlaying();

		void DeferNextAttempt();

		bool TryStartChatDrain(RecordedEvent evt);

		bool TryNudgeDialogue(RecordedEvent evt);

		bool CanProbeAhead();

		bool TryProbeAhead();

		bool TryPauseForInspection(RecordedEvent evt);

		bool IsUiInputLocked();

		void NoteUiLockWait(RecordedEvent evt);
	}
}
