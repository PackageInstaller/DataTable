namespace GCloud.HttpDns
{
	public class HttpDnsService : IHttpDnsService
	{
		void IHttpDnsService.Init(string appId, bool debug, int timeout)
		{
			HttpDns.Init(appId, debug, timeout);
		}

		bool IHttpDnsService.SetOpenId(string openId)
		{
			return HttpDns.SetOpenId(openId);
		}

		string IHttpDnsService.GetAddrByName(string domain)
		{
			return HttpDns.GetAddrByName(domain);
		}

		string IHttpDnsService.GetAddrByNameInChannel(string domain, string netChannel)
		{
			return HttpDns.GetAddrByNameInChannel(domain, netChannel);
		}

		int IHttpDnsService.SetRecursiveToken(string token)
		{
			return HttpDns.SetRecursiveToken(token);
		}

		string IHttpDnsService.GetAddrByNameRecursive(string domain)
		{
			return HttpDns.GetAddrByNameRecursive(domain);
		}
	}
}
