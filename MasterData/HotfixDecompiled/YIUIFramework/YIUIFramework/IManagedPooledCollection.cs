namespace YIUIFramework
{
	internal interface IManagedPooledCollection
	{
		Type ElementType { get; }

		void CancelPendingMatchFromManager();

		void ReleaseAllFromManager();

		void DisposeFromManager();
	}
}
