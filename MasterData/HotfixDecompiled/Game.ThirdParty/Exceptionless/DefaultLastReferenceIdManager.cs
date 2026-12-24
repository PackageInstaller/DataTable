namespace Exceptionless
{
	internal class DefaultLastReferenceIdManager : ILastReferenceIdManager
	{
		private string _lastReferenceId;

		public string GetLast()
		{
			return _lastReferenceId;
		}

		public void ClearLast()
		{
			_lastReferenceId = null;
		}

		public void SetLast(string eventId)
		{
			_lastReferenceId = eventId;
		}
	}
}
