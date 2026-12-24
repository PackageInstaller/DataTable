namespace GCloud.Dolphin
{
	public interface QtsDolphinDateInterface : DolphinDateInterface
	{
		string GetQtsUpdateSourcePatchExtractPath();

		string GetQtsUpdateSourceDiffExtractPath();

		string GetQtsFixSourceFileJsonPath();

		string GetQtsPreDownloadPath();
	}
}
