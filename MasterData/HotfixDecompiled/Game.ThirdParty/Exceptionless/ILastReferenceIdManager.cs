namespace Exceptionless
{
	public interface ILastReferenceIdManager
	{
		string GetLast();

		void ClearLast();

		void SetLast(string eventId);
	}
}
