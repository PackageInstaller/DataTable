namespace GCloud
{
	public interface IOneTraceService
	{
		string GetTraceId();

		string CreateContext(string parentContext, string privateType);

		void SpanStart(string context, string name, string caller, string callee);

		void SpanFlush(string context, string key, string value);

		void SpanFinish(string context, string errCode, string errMsg);
	}
}
