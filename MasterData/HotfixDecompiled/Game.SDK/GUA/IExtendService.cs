namespace GUA
{
	public interface IExtendService
	{
		event OnResultHandler<GUAExtendResult> ExtendRetEvents;

		string Invoke(string channel, string extendMethodName, string paramsJson = "{}");
	}
}
