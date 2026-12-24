namespace GCloud.MSDK
{
	public class MSDKMessageCenter : MonoBehaviour
	{
		private delegate string MSDKRetJsonEventHandler(int methodId, [MarshalAs(UnmanagedType.LPStr)] string jsonstr);

		private static string wakeUpLoginRet;

		private static MSDKMessageCenter instance;

		private static readonly object queueLock = new object();

		private static readonly Queue resultQueue = new Queue(10);

		public static MSDKMessageCenter Instance
		{
			get
			{
				if (instance != null)
				{
					return instance;
				}
				GameObject gameObject = new GameObject
				{
					name = "MSDKMessageCenter"
				};
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				instance = gameObject.AddComponent(typeof(MSDKMessageCenter)) as MSDKMessageCenter;
				MSDKLog.Log("MSDKMessageCenter  instance=" + instance);
				return instance;
			}
		}

		public void OnWakeLogin(string result)
		{
			MSDKLog.Log("OnWakeLogin, result= " + result);
			string[] array = result.Split(new string[1] { "@&@" }, StringSplitOptions.None);
			OnMSDKRet(int.Parse(array[0]), array[1]);
		}

		public void OnMSDKMessage(string result)
		{
			byte[] bytes = Convert.FromBase64String(result);
			result = Encoding.UTF8.GetString(bytes);
			MSDKLog.Log("OnMSDKMessage, result= " + result);
			int num = result.IndexOf("@&@");
			if (num < 0)
			{
				MSDKLog.LogError("Error Result, resultJson=" + result);
			}
			else
			{
				string s = result.Substring(0, num);
				OnMSDKRet(ret: result.Substring(num + 3), methodId: int.Parse(s));
			}
		}

		[MonoPInvokeCallback(typeof(MSDKRetJsonEventHandler))]
		public static string OnMSDKRet(int methodId, string ret)
		{
			RetArgsWrapper retArgsWrapper = new RetArgsWrapper(methodId, ret);
			MSDKLog.Log("OnMSDKRet, the methodId is ( " + methodId + " )  ret=\n " + ret);
			switch (methodId)
			{
			case 413:
			case 912:
				ParaseDelegate(retArgsWrapper);
				return "";
			case 1011:
			case 1012:
				return SynchronousDelegate(retArgsWrapper);
			case 114:
				MSDKLog.LogError("MSDK_LOGIN_GETLOGINRESULT");
				return "";
			case 119:
				wakeUpLoginRet = ret;
				break;
			}
			lock (queueLock)
			{
				resultQueue.Enqueue(retArgsWrapper);
			}
			return "";
		}

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setUnityCallback(MSDKRetJsonEventHandler eventHandler);

		public MSDKLoginRet GetWakeUpLoginRet()
		{
			MSDKLog.Log("GetWakeUpLoginRet, wakeUpLoginRet= " + wakeUpLoginRet);
			if (!string.IsNullOrEmpty(wakeUpLoginRet))
			{
				return new MSDKLoginRet(wakeUpLoginRet);
			}
			return null;
		}

		public void ClearWakeUpLoginRet()
		{
			wakeUpLoginRet = "";
		}

		public void Init()
		{
			setUnityCallback(OnMSDKRet);
			MSDKLog.Log("MSDK Init, set unity callback");
		}

		private void Update()
		{
			lock (queueLock)
			{
				if (resultQueue.Count <= 0)
				{
					return;
				}
				try
				{
					ParaseDelegate(resultQueue.Dequeue());
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.Message + "   \n" + ex.StackTrace);
				}
			}
		}

		private static void ParaseDelegate(object arg)
		{
			RetArgsWrapper retArgsWrapper = (RetArgsWrapper)arg;
			int methodId = retArgsWrapper.MethodId;
			string retJson = retArgsWrapper.RetJson;
			MSDKLog.Log("the methodId is ( " + methodId + " ) and json=\n " + retJson);
			switch (methodId)
			{
			case 101:
				MSDK.OnInitRet(retJson);
				break;
			case 111:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 118:
			case 123:
			case 127:
			case 132:
			case 133:
			case 134:
			case 136:
			case 138:
			case 139:
				MSDKLogin.OnLoginRet(retJson);
				break;
			case 124:
			case 126:
				MSDKLogin.OnConnectRet(retJson);
				break;
			case 117:
			case 119:
			case 120:
			case 121:
			case 128:
			case 131:
			case 137:
				MSDKLogin.OnLoginBaseRet(retJson);
				break;
			case 1311:
			case 1312:
			case 1313:
			case 1315:
			case 1316:
			case 1317:
			case 1318:
				MSDKAccount.OnAccountRet(retJson);
				break;
			case 611:
				MSDKNotice.OnNoticeRet(retJson);
				break;
			case 211:
			case 212:
			case 214:
				MSDKFriend.OnFriendMessage(retJson);
				break;
			case 213:
				MSDKFriend.OnFriendQueryFriend(retJson);
				break;
			case 311:
			case 312:
			case 313:
			case 314:
			case 315:
			case 316:
			case 317:
			case 318:
			case 319:
				MSDKGroup.OnGroupRet(retJson);
				break;
			case 320:
				MSDKGroup.OnGroupMemberRet(retJson);
				break;
			case 411:
			case 412:
			case 413:
			case 414:
			case 415:
			case 416:
				MSDKWebView.OnWebViewRet(retJson);
				break;
			case 511:
			case 512:
			case 513:
			case 514:
			case 520:
			case 521:
				MSDKPush.OnPushBaseRet(retJson);
				break;
			case 515:
			case 516:
			case 517:
			case 518:
			case 519:
				MSDKPush.OnPushRet(retJson);
				break;
			case 711:
			case 712:
			case 713:
			case 714:
			case 715:
			case 718:
			case 719:
				MSDKGame.OnGameRet(retJson);
				break;
			case 913:
				MSDKTools.OnToolsFreeFlowRet(retJson);
				break;
			case 911:
			case 912:
			case 914:
				MSDKTools.OnToolsRet(retJson);
				break;
			case 1111:
				MSDKExtend.OnExtendRet(retJson);
				break;
			case 1214:
				MSDKLBS.OnLBSIPInfoRet(retJson);
				break;
			case 1211:
				MSDKLBS.OnLBSLocationRet(retJson);
				break;
			case 1213:
				MSDKLBS.OnLBSRelationRet(retJson);
				break;
			case 1212:
				MSDKLBS.OnLBSBaseRet(retJson);
				break;
			case 1501:
				MSDKMinors.OnMinorsTurnOnRet(retJson);
				break;
			case 1502:
				MSDKMinors.OnMinorsTurnOffRet(retJson);
				break;
			case 1503:
				MSDKMinors.OnMinorsVerifyCredentialRet(retJson);
				break;
			case 1411:
			case 1412:
			case 1413:
			case 1414:
			case 1415:
			case 1416:
			case 1417:
				MSDKPxView.OnPxViewRet(retJson);
				break;
			case 1511:
				MSDKPxVM.OnPxVMRet(retJson);
				break;
			}
		}

		private static string SynchronousDelegate(object arg)
		{
			RetArgsWrapper retArgsWrapper = (RetArgsWrapper)arg;
			int methodId = retArgsWrapper.MethodId;
			string retJson = retArgsWrapper.RetJson;
			MSDKLog.Log("the methodId is ( " + methodId + " ) and json=\n " + retJson);
			return methodId switch
			{
				1012 => MSDKCrash.OnCrashCallbackMessage(retJson), 
				1011 => MSDKCrash.OnCrashCallbackData(retJson), 
				_ => "", 
			};
		}
	}
}
