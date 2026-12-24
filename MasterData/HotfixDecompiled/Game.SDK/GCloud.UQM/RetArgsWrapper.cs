namespace GCloud.UQM
{
	public class RetArgsWrapper
	{
		private readonly int methodId;

		private readonly int crashType;

		private readonly int logUploadResult;

		public int MethodId => methodId;

		public int CrashType => crashType;

		public int LogUploadResult => logUploadResult;

		public RetArgsWrapper(int _methodId, int _crashType, int _logUploadResult)
		{
			methodId = _methodId;
			crashType = _crashType;
			logUploadResult = _logUploadResult;
		}
	}
}
