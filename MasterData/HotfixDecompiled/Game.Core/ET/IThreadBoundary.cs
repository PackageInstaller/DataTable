namespace ET
{
	public interface IThreadBoundary
	{
		bool IsWorkerThreadActive { get; }

		bool DefersPresentation { get; }

		long LogicTickIndex { get; }

		bool TryEnqueuePresentationEvent(Action replay, bool reliable);

		bool TryEnqueuePresentationCommand(in PresentationCommand command, bool reliable);

		bool TryPublishGlobal<T>(T battleEvent);

		bool TryPublishGlobal(Type eventType, object battleEvent);
	}
}
