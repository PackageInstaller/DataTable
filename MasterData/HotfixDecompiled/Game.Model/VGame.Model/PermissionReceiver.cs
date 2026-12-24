namespace VGame.Model
{
	public class PermissionReceiver : MonoBehaviour
	{
		private static PermissionReceiver _instance;

		private Action<string, bool> messageCallback;

		public static void Init()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					UnityEngine.Debug.Log(("[PermissionReceiver] Init"));
					if (!(UnityEngine.Object)(_instance))
					{
						break;
					}
					return;
				case 1:
					_instance = ((GameObject)(new GameObject("PermissionReceiver"))).AddComponent<PermissionReceiver>();
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(_instance));
					return;
				}
				num = 1;
			}
		}

		public static void RegisterMessageCallback(Action<string, bool> callback)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(_instance))
					{
						PermissionReceiver.Init();
					}
					break;
				case 1:
					_instance.messageCallback = callback;
					return;
				}
				num = 1;
			}
		}

		public void OnReceivePermissionMessage(string result)
		{
			int num = 5;
			string arg = default;
			string[] array = default;
			int result2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					arg = array[0];
					num = ((!int.TryParse(array[ExprUtility.Xor((-2097817526), (-2097817525))], out result2)) ? 6 : 0);
					break;
				case 2:
					UnityEngine.Debug.LogError(("[PermissionReceiver] Receive result doesn't have 2 parameters!"));
					return;
				case 1:
					UnityEngine.Debug.LogWarning(("[PermissionReceiver] No callback!"));
					return;
				case 6:
					UnityEngine.Debug.LogError(("[PermissionReceiver] Receive result format error!"));
					return;
				default:
					UnityEngine.Debug.Log((ZString.Format((string)("[PermissionReceiver] Receive permission message. result: {0}"), (string)(result))));
					num = ((messageCallback != null) ? 3 : 1);
					break;
				case 3:
					array = result.Split((char)(124), (StringSplitOptions)(0));
					num = ((array.Length == 2) ? 4 : 2);
					break;
				case 0:
					messageCallback(arg, result2 == (1));
					messageCallback = null;
					return;
				}
			}
		}

		public void OnPhotoErrTips()
		{
			int num = 0;
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((32825107));
			UIHelper.ShowTips((string)("当前没有相册权限，请前往iOS系统设置开启"), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		public void OnPhotoSuccessTips()
		{
			int num = ExprUtility.Multiply((-1691519837), (0));
			int num2 = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((153161138));
			UIHelper.ShowTips((string)("保存相册成功"), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}
	}
}
