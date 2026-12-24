namespace GCloud
{
	public class GCloudDNS : ApolloObject
	{
		public static readonly GCloudDNS Instance = new GCloudDNS();

		public event LocalDNSNotify OnLocalDNSEvent;

		private GCloudDNS()
		{
		}

		public int LocalDNS(int proto, int version, string domain)
		{
			return gcloud_dns_localdns(ObjectId, proto, version, domain);
		}

		private void OnLocalDNSNotify(byte[] info)
		{
			if (info == null)
			{
				return;
			}
			GCloudDNSResult gCloudDNSResult = new GCloudDNSResult();
			if (gCloudDNSResult.Decode(info) && OnLocalDNSEvent != null)
			{
				if (gCloudDNSResult.Retcode == 0 && gCloudDNSResult.IPNum > 0)
				{
					string[] iplist = gCloudDNSResult.IPList.Split(';');
					OnLocalDNSEvent(gCloudDNSResult.Sequence, gCloudDNSResult.Retcode, gCloudDNSResult.Domain, iplist);
				}
				else
				{
					OnLocalDNSEvent(gCloudDNSResult.Sequence, gCloudDNSResult.Retcode, gCloudDNSResult.Domain, null);
				}
			}
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_dns_localdns(ulong objId, int proto, int version, [MarshalAs(UnmanagedType.LPStr)] string domain);
	}
}
