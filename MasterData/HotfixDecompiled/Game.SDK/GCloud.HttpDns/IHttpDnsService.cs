namespace GCloud.HttpDns
{
	public interface IHttpDnsService
	{
		void Init(string appId, bool debug, int timeout);

		bool SetOpenId(string openId);

		string GetAddrByName(string domain);

		string GetAddrByNameInChannel(string domain, string netChannel);

		int SetRecursiveToken(string token);

		string GetAddrByNameRecursive(string domain);
	}
}
