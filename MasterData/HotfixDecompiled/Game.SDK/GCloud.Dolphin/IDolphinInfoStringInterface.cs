namespace GCloud.Dolphin
{
	public interface IDolphinInfoStringInterface
	{
		string GetUpdateInfoString(IIPSMobileVersionCallBack.VERSIONSTAGE curVersionStage, UpdateType updatetype, ref bool isDownloading);
	}
}
