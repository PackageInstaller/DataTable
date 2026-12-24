namespace TDM
{
	public interface ITDataMasterObserver
	{
		void OnFileNotify(int srcID, string eventName, string fileName, int result);
	}
}
