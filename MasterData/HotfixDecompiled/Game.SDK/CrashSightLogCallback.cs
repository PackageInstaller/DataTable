public abstract class CrashSightLogCallback
{
	public abstract string OnSetLogPathEvent(int methodId, int crashType);

	public abstract void OnLogUploadResultEvent(int methodId, int crashType, int result);
}
