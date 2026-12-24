namespace GCloud.Dolphin
{
	public interface DolphinDateInterface
	{
		string GetUpdateTempPath();

		string GetUpdateSourceSavePath();

		string GetUserDateString();

		string GetCurrentSourceVersion();

		string GetCurrentProgramVersion();

		string GetUpdateApolloPath();
	}
}
