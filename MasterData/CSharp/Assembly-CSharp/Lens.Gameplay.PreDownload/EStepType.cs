namespace Lens.Gameplay.PreDownload;

public enum EStepType
{
	None = -1,
	CheckStatus,
	Downloading,
	DownloadComplete,
	DownloadFailed,
	DownloadStopped
}
