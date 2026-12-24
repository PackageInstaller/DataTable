namespace VGame.Model.SDK
{
	public class ReportSDKModule : SDKModuleBase
	{
		private static string sOAID = "";

		public override string ModuleName => "Report";

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
			((ITDataMaster)(ITDataMaster.Instance)).SetRouterAddress((((byte)(1))) != 0, (string)("https://hc.tdm.qq.com:8013/tdm/v2/route"));
			((ITDataMaster)(ITDataMaster.Instance)).Initialize((string)("714456880"), (string)(""), (((byte)(1))) != 0);
			((ITDataMaster)(ITDataMaster.Instance)).SetLogLevel((TLogPriority)(1));
			((ReportSDKModule)(this)).InitGPM();
		}

		public override void Dispose()
		{
			((SDKModuleBase)(this)).Dispose();
		}

		public void EnableDeviceInfo(bool enable)
		{
			((ITDataMaster)(ITDataMaster.Instance)).EnableDeviceInfo(((enable ? ((byte)1) : ((byte)0))) != 0);
		}

		public void InitGPM()
		{
			((ReportSDKModule)(this)).EnableDeviceInfo((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((ITDataMaster)(ITDataMaster.Instance)).EnableReport((((byte)(1))) != 0);
			GPMAgent.InitContext((string)("714456880"), (((byte)(1))) != 0, (ExprUtility.Add((2018297415), (-2018297411))));
		}

		public void SetGPMOpenId(string openId)
		{
			GPMAgent.SetOpenId((string)(openId));
		}

		public void MarkLevelLoad(string scemeName)
		{
			GPMAgent.MarkLevelLoad((string)(scemeName));
		}

		public void MarkLevelLoadCompleted()
		{
			GPMAgent.MarkLevelLoadCompleted();
		}

		public void MarkLevelFin()
		{
			GPMAgent.MarkLevelFin();
		}

		public void BeginLevelTag(string tag)
		{
			GPMAgent.BeginTag((string)(tag));
		}

		public void EndLevelTag()
		{
			GPMAgent.EndTag();
		}

		public void SetReportValue(string catgory, string key, string value)
		{
			GPMAgent.PostValueS((string)(catgory), (string)(key), (string)(value), ((uint)(0)));
		}

		public void SetReportValue(string catgory, string key, int value)
		{
			GPMAgent.PostValueI((string)(catgory), (string)(key), (value), ((uint)ExprUtility.Multiply((-1691519837), (0))));
		}

		public void SetReportValue(string catgory, string key, float value)
		{
			GPMAgent.PostValueF((string)(catgory), (string)(key), (value), ((uint)(0)));
		}

		public void UpdateGameInfo(string key, string value)
		{
			GPMAgent.UpdateGameInfo((string)(key), (string)(value));
		}

		public void TGPADeviceBind(Dictionary<string, string> dict)
		{
			GPMAgent.UpdateGameInfo((string)("DeviceBind"), (Dictionary<string, string>)(dict));
		}

		public void TGPAUpdateGameFPS(float value)
		{
			TGPAHelper.UpdateGameFps((value));
		}

		public void SetTGPAReportSceneInfo(TGPASceneID seceneId)
		{
			GPMAgent.UpdateGameInfo((GameDataKey)(4), ((int)seceneId));
		}

		public void SetTGPATargetFPSInfo(float value)
		{
			GPMAgent.UpdateGameInfo((GameDataKey)(7), ((int)value));
		}

		public void SetTGPAMainVersion(string version)
		{
			GPMAgent.UpdateGameInfo((GameDataKey)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(version));
		}

		public void SetTGPASubVersion(string version)
		{
			GPMAgent.UpdateGameInfo((GameDataKey)(2), (string)(version));
		}

		public void SetTGPAQuality(int value)
		{
			GPMAgent.UpdateGameInfo((GameDataKey)(8), (value));
		}

		public void SetTGPAResolution(int value)
		{
			GPMAgent.UpdateGameInfo((GameDataKey)(ExprUtility.Add((-201418147), (201418157))), (value));
		}

		public void SetTGPAOpenId(string openId)
		{
			GPMAgent.UpdateGameInfo((string)("OpenID"), (string)(openId));
		}

		public string GetTGPAXID()
		{
			int num = 0;
			object obj = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				string text2;
				switch (num)
				{
				case 2:
					obj3 = obj;
					text2 = "null";
					goto IL_0056;
				default:
					text = TGPAHelper.GetDataFromTGPA((string)("XID"), (string)(""));
					obj3 = "[TGPA] GetXID result: ";
					text2 = text;
					if (text2 == null)
					{
						obj2 = text2;
						obj = obj3;
						num = 2;
						break;
					}
					goto IL_0056;
				case 1:
					{
						Log.Warning((string)(ZString.Concat((string)(obj), (string)(obj2))));
						return text;
					}
					IL_0056:
					obj2 = text2;
					obj = obj3;
					num = 1;
					break;
				}
			}
		}

		public static string GetOAID()
		{
			switch (0)
			{
			default:
			{
				string text = TGPAHelper.GetDataFromTGPA((string)("OAID"), (string)(""));
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				return null;
			}
			}
		}

		private bool IsValidXID(string xid)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return xid.Length == 64;
				}
				num = (string.IsNullOrEmpty(xid) ? 1 : 0);
			}
		}
	}
}
