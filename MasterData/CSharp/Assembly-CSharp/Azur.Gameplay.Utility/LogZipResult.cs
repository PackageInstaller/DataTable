namespace Azur.Gameplay.Utility;

public readonly struct LogZipResult
{
	public readonly bool Success;

	public readonly string ZipPath;

	public readonly long ZipSize;

	public readonly int FileCount;

	public readonly string Error;

	private LogZipResult(bool success, string zipPath, long zipSize, int fileCount, string error)
	{
		Success = success;
		ZipPath = zipPath;
		ZipSize = zipSize;
		FileCount = fileCount;
		Error = error;
	}

	public static LogZipResult Ok(string zipPath, long zipSize, int fileCount)
	{
		return new LogZipResult(success: true, zipPath, zipSize, fileCount, string.Empty);
	}

	public static LogZipResult Fail(string error, string zipPath = null, long zipSize = 0L)
	{
		return new LogZipResult(success: false, zipPath, zipSize, 0, error);
	}

	public override string ToString()
	{
		if (!Success)
		{
			return "LogZipResult(failed, error=" + Error + ")";
		}
		return $"LogZipResult(success, path={ZipPath}, size={ZipSize}, files={FileCount})";
	}
}
