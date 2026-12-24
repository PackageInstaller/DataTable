namespace GCloud.MSDK
{
	public class RetArgsWrapper
	{
		private readonly int methodId;

		private readonly string retJson;

		public int MethodId => methodId;

		public string RetJson => retJson;

		public RetArgsWrapper(int _methodId, string _retJson)
		{
			methodId = _methodId;
			retJson = _retJson;
		}
	}
}
