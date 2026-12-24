namespace GCloud.TGPA
{
	public class TGPANetworkHelper
	{
		public static string GetClientIp(LocalIPType iPType)
		{
			return TGPAHelper.GetDataFromTGPA("ClientIP", iPType.ToString());
		}

		public static int CheckRouterIsSupported()
		{
			int result = -1;
			try
			{
				result = int.Parse(TGPAHelper.GetDataFromTGPA("RouterSupport", ""));
			}
			catch (FormatException)
			{
			}
			return result;
		}

		public static void FreshRouterIpTuples(List<RouterAccIpTuple> accTupleList)
		{
			TGPAHelper.UpdateGameInfo("FreshIpTuples", ConvertIpTuples2Json(accTupleList));
		}

		public static void ReleaseRouterIpTuples()
		{
			TGPAHelper.UpdateGameInfo("ReleaseIpTuples", "");
		}

		public static void UpdateGameLatency(float latency)
		{
			TGPAHelper.UpdateGameLatency(latency);
		}

		public static void FreshLatencyInMatchForRouter(string data)
		{
			TGPAHelper.UpdateGameInfo("FreshLatencyInMatch", data);
		}

		public static void ReportAllLatencyInMatch(string data)
		{
			TGPAHelper.UpdateGameInfo("ReportAllLatencyInMatch", data);
		}

		private static string ConvertIpTuples2Json(List<RouterAccIpTuple> accTupleList)
		{
			string text = "";
			for (int i = 0; i < accTupleList.Count; i++)
			{
				text += $"{{\"server_ip\":\"{accTupleList[i].serverIp}\",\"server_port\":{accTupleList[i].serverPort},\"client_ip\":\"{accTupleList[i].clientIp}\",\"client_port\":{accTupleList[i].clientPort},\"protocol\":{(int)accTupleList[i].protocol},\"mode\":0}},";
			}
			return $"{{\"tuples\":[{text.TrimEnd(',')}]}}";
		}
	}
}
