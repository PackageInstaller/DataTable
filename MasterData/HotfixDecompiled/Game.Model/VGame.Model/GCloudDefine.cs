namespace VGame.Model
{
	public class GCloudDefine
	{
		public const long GCLOUD_GAME_ID = 714456880L;

		public const string GCLOUD_GAME_KEY = "6d6fd55bd75e661d9aa8ac7fc6f72ab7";

		public static bool isDebug = (byte)(0) != 0;

		public static int ENV = 0;

		public static bool PRE_PUBLISH = (byte)(0) != 0;

		private static readonly string[] UPDATE_URL_LIST;

		private static readonly Dictionary<int, uint> PRODUCT_ID_DICT;

		private static readonly string[] PUFFER_UPDATE_URL_LIST;

		private static readonly Dictionary<int, Dictionary<uint, uint>> PUFFER_PRODUCT_ID_DICT;

		private static Dictionary<uint, string> valid_err_code;

		public static bool hasInited;

		public static string UPDATE_URL
		{
			get
			{
				int num = 1;
				string[] array3 = default;
				string[] array = default;
				int num2 = default;
				while (true)
				{
					string[] array2;
					int num3;
					switch (num)
					{
					case 2:
						array2 = array3;
						num3 = 1;
						goto IL_0062;
					case 0:
						array2 = array3;
						num3 = 0;
						goto IL_0062;
					case 3:
						{
							return array[num2];
						}
						IL_0062:
						num2 = num3;
						array = array2;
						num = 3;
						continue;
					}
					string[] uPDATE_URL_LIST = UPDATE_URL_LIST;
					if (!PRE_PUBLISH)
					{
						array3 = uPDATE_URL_LIST;
						num = 2;
					}
					else
					{
						array3 = uPDATE_URL_LIST;
						num = 0;
					}
				}
			}
		}

		public static uint CHANNEL_ID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						object[] array = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
						array[0] = ENV;
						UnityEngine.Debug.LogErrorFormat((string)("环境错误，请使用GCloud启动, ENV: {0}"), (array));
						return (uint)(0);
					}
					default:
						num = (PRODUCT_ID_DICT.ContainsKey(ENV) ? 2 : 0);
						break;
					case 2:
						return PRODUCT_ID_DICT[ENV];
					}
				}
			}
		}

		public static string PUFFER_URL
		{
			get
			{
				int num = 3;
				string[] array3 = default;
				string[] array = default;
				int num2 = default;
				while (true)
				{
					string[] array2;
					int num3;
					switch (num)
					{
					case 0:
						array2 = array3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006b;
					case 1:
						array2 = array3;
						num3 = 1;
						goto IL_006b;
					case 2:
						{
							return array[num2];
						}
						IL_006b:
						num2 = num3;
						array = array2;
						num = 2;
						continue;
					}
					string[] pUFFER_UPDATE_URL_LIST = PUFFER_UPDATE_URL_LIST;
					if (!PRE_PUBLISH)
					{
						array3 = pUFFER_UPDATE_URL_LIST;
						num = 1;
					}
					else
					{
						array3 = pUFFER_UPDATE_URL_LIST;
						num = 0;
					}
				}
			}
		}

		public static uint GetPufferProductId(uint pkg_id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					if (!PUFFER_PRODUCT_ID_DICT[ENV].TryGetValue(pkg_id, out var value))
					{
						break;
					}
					return value;
				}
				case 0:
					Log.Error((string)(ZString.Concat((string)("[GCloudDefine] Error pkg id: "), (pkg_id))));
					return (uint)(0);
				}
				num = 0;
			}
		}

		public static void InitGCloud()
		{
			if (hasInited)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((IGCloud)(IGCloud.Instance)).SetLogger((LogPriority)(ExprUtility.Add((2018297415), (-2018297411))), (LogHandler)(null));
					goto IL_0060;
				case 1:
					((IGCloud)(IGCloud.Instance)).SetLogger((LogPriority)(ExprUtility.Multiply((-1691519837), (0))), (LogHandler)(null));
					goto IL_0060;
				default:
				{
					((GCloudCore)(GCloudCore.Instance)).Initialize();
					InitializeInfo initializeInfo = new InitializeInfo(714456880, "6d6fd55bd75e661d9aa8ac7fc6f72ab7");
					((IGCloud)(IGCloud.Instance)).Initialize((InitializeInfo)(initializeInfo));
					num = (isDebug ? 1 : 3);
					break;
				}
				case 2:
					{
						GCloudDefine.SetCouldCollectSensitiveInfo();
						hasInited = (byte)(1) != 0;
						Log.Info((string)(ZString.Format((string)("[GCloudDefine] GCloud init:{0};{1}"), (714456880), (string)("6d6fd55bd75e661d9aa8ac7fc6f72ab7"))));
						Log.Info((string)(ZString.Format((string)("[GCloudDefine] DolphinUrl: {0}"), (string)(GCloudDefine.UPDATE_URL))));
						Log.Info((string)(ZString.Format((string)("[GCloudDefine] DolphinID: {0}"), (GCloudDefine.CHANNEL_ID))));
						Log.Info((string)(ZString.Format((string)("[GCloudDefine] PufferUrl: {0}"), (string)(GCloudDefine.PUFFER_URL))));
						return;
					}
					IL_0060:
					num = 2;
					break;
				}
			}
		}

		public static bool IsValidErrorCode(uint errcode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!valid_err_code.ContainsKey(errcode)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					Log.Info((string)(ZString.Concat((string)("<color=#68DAE5>"), (string)(valid_err_code[errcode]), (string)("</color>"))));
					return (byte)(1) != 0;
				}
			}
		}

		public static void SetCouldCollectSensitiveInfo()
		{
			UnityEngine.Debug.Log(("[GCloud] SetCouldCollectSensitiveInfo called!"));
			MSDKSensitive.SetCouldCollectSensitiveInfo((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			GCloudDefine.SetSensitiveInfo();
		}

		public static void SetSensitiveInfo()
		{
			MSDKSensitive.SetSensitiveInfo((string)("{\"Model\":\"xxx\"}"));
		}

		static GCloudDefine()
		{
			string[] array = new string[2];
			array[0] = "pre-download.3.10218.tc.gcloudgbs.com";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "download.1.10218.tc.gcloudgbs.com";
			UPDATE_URL_LIST = array;
			PRODUCT_ID_DICT = new Dictionary<int, uint>
			{
				{
					ExprUtility.Multiply((-1691519837), (0)),
					(uint)(10000860)
				},
				{
					1,
					(uint)10000880
				},
				{
					2,
					(uint)10000890
				},
				{
					3,
					(uint)(10001070)
				},
				{
					4,
					(uint)(10001090)
				},
				{
					5,
					(uint)ExprUtility.Multiply((1489746563), (-814644320))
				},
				{
					6,
					(uint)10001130
				},
				{
					7,
					(uint)(10001150)
				},
				{
					8,
					(uint)(10001160)
				},
				{
					9,
					(uint)ExprUtility.Multiply((-775660155), (-1191249302))
				}
			};
			string[] array2 = new string[2];
			array2[0] = "pre-puffer.4.10218.tc.gcloudgbs.com";
			array2[1] = "puffer.2.10218.tc.gcloudgbs.com";
			PUFFER_UPDATE_URL_LIST = array2;
			PUFFER_PRODUCT_ID_DICT = new Dictionary<int, Dictionary<uint, uint>>
			{
				{
					0,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)ExprUtility.Add((1055684991), (-1045684771))
						},
						{
							(uint)5,
							(uint)(0x16B99E19 ^ 371263871)
						}
					}
				},
				{
					1,
					new Dictionary<uint, uint>
					{
						{
							(uint)ExprUtility.Xor((-2097817526), (-2097817525)),
							(uint)10000250
						},
						{
							(uint)5,
							(uint)10000260
						}
					}
				},
				{
					2,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)(10000270)
						},
						{
							(uint)5,
							(uint)(10000280)
						}
					}
				},
				{
					3,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)10000400
						},
						{
							(uint)5,
							(uint)10000410
						}
					}
				},
				{
					4,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)(10000420)
						},
						{
							(uint)5,
							(uint)10000430
						}
					}
				},
				{
					5,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)ExprUtility.Add((-1414390525), (1424391005))
						},
						{
							(uint)5,
							(uint)10000470
						}
					}
				},
				{
					6,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)10000490
						},
						{
							(uint)5,
							(uint)ExprUtility.Multiply((-1807015849), (-361409876))
						}
					}
				},
				{
					7,
					new Dictionary<uint, uint>
					{
						{
							(uint)ExprUtility.Xor((-2097817526), (-2097817525)),
							(uint)10000510
						},
						{
							(uint)5,
							(uint)10000520
						}
					}
				},
				{
					8,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)ExprUtility.Add((-1642916875), (1652917485))
						},
						{
							(uint)5,
							(uint)10000620
						}
					}
				},
				{
					9,
					new Dictionary<uint, uint>
					{
						{
							(uint)(1),
							(uint)(10000630)
						},
						{
							(uint)5,
							(uint)(661944227 ^ 0x27ECEEA3)
						}
					}
				}
			};
			valid_err_code = new Dictionary<uint, string>
			{
				{
					(uint)154140688,
					"检查网络，服务器配置，客户端配置(资源和程序版本上传是否匹配)---当前版本不支持更新，当前版本在mtcls上不存在，资源上传到程序版本ps：一个游戏把资源上传到程序地址，导致该错误。"
				},
				{
					(uint)154140709,
					"apoolo：上传的版本号不可用 根据配置也无法找到可用版本更新(要资源可以下载，那肯定不能填审核版本，审核版本就是更新不到的版本)-- ngame有出现这个错误gcloud：程序版本下没有上传初始资源版本，进行资源更新检查的时候会报这个错误，就是没有上传初始资源版本。"
				}
			};
			hasInited = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
