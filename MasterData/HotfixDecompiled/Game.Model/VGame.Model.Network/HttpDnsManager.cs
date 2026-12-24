namespace VGame.Model.Network
{
	public class HttpDnsManager : Singleton<HttpDnsManager>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public HttpDnsManager <>4__this;

			public string host;

			public TaskCompletionSource<(string, string)> tcs;

			internal void <QueryHostByNameAsync>b__0()
			{
				try
				{
					switch (0)
					{
					}
					(string ipv4, string ipv6) result = ((HttpDnsManager)(<>4__this)).ResolveDnsCore((IHttpDnsService)(<>4__this._service), (string)(host));
					((MainThreadSynchronizationContext)(Singleton<MainThreadSynchronizationContext>.Instance)).Post((System.Action)((System.Action)(() =>
					{
						tcs.SetResult(result);
					})));
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					Exception ex3 = ex2;
					((MainThreadSynchronizationContext)(Singleton<MainThreadSynchronizationContext>.Instance)).Post((System.Action)((System.Action)(() =>
					{
						tcs.SetException(ex3);
					})));
				}
				finally
				{
					switch (0)
					{
					default:
					{
						object taskCacheLock = <>4__this._taskCacheLock;
						bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						try
						{
							switch (0)
							{
							default:
								Monitor.Enter(taskCacheLock, ref lockTaken);
								<>4__this._taskCache.Remove(host);
								break;
							}
						}
						finally
						{
							if (lockTaken)
							{
								Monitor.Exit(taskCacheLock);
							}
						}
						break;
					}
					}
				}
			}
		}

		private const string DefaultOpenId = "NULL";

		private readonly Dictionary<string, Task<(string ipv4, string ipv6)>> _taskCache = new Dictionary<string, Task<(string, string)>>();

		private readonly object _taskCacheLock = new object();

		private readonly IHttpDnsService _service = new HttpDnsService();

		private bool _isInitialized;

		private string _currentOpenId;

		private int mTimeoutMs = ExprUtility.Add((1943620627), (-1943618627));

		public bool IsInitialized => _isInitialized;

		public string CurrentOpenId => _currentOpenId;

		public void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isInitialized)
					{
						return;
					}
					break;
				case 1:
					((IHttpDnsService)(_service)).Init((string)(PatchOptions.GCLOUD_GAME_ID.ToString()), ((GameOptions.EnableDebug ? ((byte)1) : ((byte)0))) != 0, (mTimeoutMs));
					_isInitialized = (byte)(1) != 0;
					Log.Info((string)(ZString.Concat((string)("[HttpDns] Initialized.debug="), (string)(GameOptions.EnableDebug.ToString()), (string)(", timeoutMs="), (string)(mTimeoutMs.ToString()))));
					((HttpDnsManager)(this)).ApplyCurrentOpenId();
					return;
				}
				num = 1;
			}
		}

		public bool SetOpenId(string openId)
		{
			int num = 0;
			object obj2 = default;
			object obj3 = default;
			string text2 = default;
			while (true)
			{
				object obj;
				string text;
				switch (num)
				{
				case 3:
					Log.Warning((string)(ZString.Concat((string)(obj2), (string)(obj3))));
					return (byte)(0) != 0;
				default:
					text2 = (_currentOpenId = ((HttpDnsManager)(this)).NormalizeOpenId((string)(openId)));
					num = ((!_isInitialized) ? 4 : 1);
					break;
				case 4:
					obj = "[HttpDns] SetOpenId cached before Initialize. openId=";
					text = text2;
					if (text == null)
					{
						obj3 = text;
						obj2 = obj;
						num = 2;
						break;
					}
					goto IL_00a2;
				case 2:
					obj = obj2;
					text = "NULL";
					goto IL_00a2;
				case 1:
					{
						return ((HttpDnsManager)(this)).ApplyCurrentOpenId();
					}
					IL_00a2:
					obj3 = text;
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public Task<(string ipv4, string ipv6)> QueryHostByNameAsync(string host)
		{
			int num = 0;
			<>c__DisplayClass13_0 obj = default;
			Task<(string, string)> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass13_0();
					obj.<>4__this = this;
					obj.host = host;
					num = ((!((HttpDnsManager)(this)).EnsureInitialized()) ? 1 : 2);
					break;
				case 1:
					return System.Threading.Tasks.Task.FromResult<(string, string)>((null, null));
				case 2:
				{
					object taskCacheLock = _taskCacheLock;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								Monitor.Enter(taskCacheLock, ref lockTaken);
								num = (_taskCache.TryGetValue(obj.host, out value) ? 0 : 1);
								continue;
							case 0:
								return value;
							case 1:
								obj.tcs = new TaskCompletionSource<(string, string)>();
								_taskCache[obj.host] = obj.tcs.Task;
								break;
							}
							break;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(taskCacheLock);
						}
					}
					switch (0)
					{
					default:
						System.Threading.Tasks.Task.Run((System.Action)obj.<QueryHostByNameAsync>b__0);
						return obj.tcs.Task;
					}
				}
				}
			}
		}

		private unsafe (string ipv4, string ipv6) ResolveDnsCore(IHttpDnsService service, string host)
		{
			try
			{
				int num = 9;
				string text2 = default;
				object obj9 = default;
				object obj8 = default;
				object obj7 = default;
				object obj6 = default;
				object obj15 = default;
				object obj16 = default;
				object obj17 = default;
				object obj18 = default;
				object obj19 = default;
				object obj20 = default;
				string text = default;
				object obj2 = default;
				object obj4 = default;
				while (true)
				{
					object obj10;
					object obj11;
					object obj12;
					object obj13;
					object obj14;
					string text4;
					object obj;
					object obj3;
					object obj5;
					string text3;
					object obj21;
					string text5;
					switch (num)
					{
					case 5:
						if (!string.IsNullOrEmpty(text2))
						{
							goto IL_00f6;
						}
						num = 6;
						break;
					case 4:
						obj10 = obj9;
						obj11 = obj8;
						obj12 = obj7;
						obj13 = obj6;
						obj14 = ", ipv6=";
						text4 = text2;
						if (text4 == null)
						{
							obj15 = text4;
							obj16 = obj14;
							obj17 = obj13;
							obj18 = obj12;
							obj19 = obj11;
							obj20 = obj10;
							num = 8;
							break;
						}
						goto IL_0233;
					case 7:
						obj = obj9;
						obj3 = obj8;
						obj5 = obj7;
						text3 = "NULL";
						goto IL_0207;
					case 2:
						Log.Info((string)(ZString.Concat((string)(obj20), (string)(obj19), (string)(obj18), (string)(obj17), (string)(obj16), (string)(obj15))));
						goto IL_00ea;
					case 1:
						if (string.IsNullOrEmpty(text2))
						{
							goto IL_00ea;
						}
						goto IL_0146;
					case 12:
						return (ipv4: text, ipv6: text2);
					default:
					{
						string text7 = ((IHttpDnsService)(service)).GetAddrByName((string)(host));
						((HttpDnsManager)(this)).ParseRawResult((string)(text7), out *(string*)((UIntPtr)(&text)), out *(string*)((UIntPtr)(&text2)));
						text = ((HttpDnsManager)(this)).ValidateIp((string)(text));
						text2 = ((HttpDnsManager)(this)).ValidateIp((string)(text2));
						if (string.IsNullOrEmpty(text))
						{
							num = 5;
							break;
						}
						goto IL_00f6;
					}
					case 11:
						obj21 = obj2;
						text5 = "NULL";
						goto IL_01e3;
					case 6:
					{
						string text6 = ((IHttpDnsService)(service)).GetAddrByNameRecursive((string)(host));
						((HttpDnsManager)(this)).ParseRawResult((string)(text6), out *(string*)((UIntPtr)(&text)), out *(string*)((UIntPtr)(&text2)));
						text = ((HttpDnsManager)(this)).ValidateIp((string)(text));
						text2 = ((HttpDnsManager)(this)).ValidateIp((string)(text2));
						if (string.IsNullOrEmpty(text))
						{
							num = 1;
							break;
						}
						goto IL_0146;
					}
					case 8:
						obj10 = obj20;
						obj11 = obj19;
						obj12 = obj18;
						obj13 = obj17;
						obj14 = obj16;
						text4 = "NULL";
						goto IL_0233;
					case 0:
						obj21 = "[HttpDns] Recursive fallback hit. host=";
						text5 = host;
						if (text5 == null)
						{
							obj4 = text5;
							obj2 = obj21;
							num = 11;
							break;
						}
						goto IL_01e3;
					case 10:
						obj = obj2;
						obj3 = obj4;
						obj5 = ", ipv4=";
						text3 = text;
						if (text3 == null)
						{
							obj6 = text3;
							obj7 = obj5;
							obj8 = obj3;
							obj9 = obj;
							num = 7;
							break;
						}
						goto IL_0207;
					case 3:
						{
							return (ipv4: text, ipv6: text2);
						}
						IL_00f6:
						num = 12;
						break;
						IL_0233:
						obj15 = text4;
						obj16 = obj14;
						obj17 = obj13;
						obj18 = obj12;
						obj19 = obj11;
						obj20 = obj10;
						num = 2;
						break;
						IL_01e3:
						obj4 = text5;
						obj2 = obj21;
						num = 10;
						break;
						IL_0146:
						num = 0;
						break;
						IL_00ea:
						num = 3;
						break;
						IL_0207:
						obj6 = text3;
						obj7 = obj5;
						obj8 = obj3;
						obj9 = obj;
						num = 4;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				int num = 0;
				object obj22 = default;
				Exception ex2 = default;
				object obj23 = default;
				while (true)
				{
					object obj24;
					string text8;
					switch (num)
					{
					case 1:
						obj24 = obj22;
						text8 = "NULL";
						goto IL_02aa;
					default:
						ex2 = ex;
						obj24 = "[HttpDns] ResolveDnsCore exception. host=";
						text8 = host;
						if (text8 == null)
						{
							obj23 = text8;
							obj22 = obj24;
							num = 1;
							break;
						}
						goto IL_02aa;
					case 2:
						{
							Log.Warning((string)(ZString.Concat((string)(obj22), (string)(obj23), (string)(", ex="), (string)(ex2.ToString()))));
							return (ipv4: null, ipv6: null);
						}
						IL_02aa:
						obj23 = text8;
						obj22 = obj24;
						num = 2;
						break;
					}
				}
			}
		}

		private (string ipv4, string ipv6) ResolveEditorDns(string host)
		{
			int num = 2;
			string text2 = default;
			IPAddress iPAddress = default;
			int num2 = default;
			string text = default;
			IPAddress[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					text2 = iPAddress.ToString();
					goto IL_0037;
				case 5:
					num2 = 0;
					goto IL_007b;
				case 6:
					num2 += 1;
					goto IL_007b;
				case 4:
					text = iPAddress.ToString();
					goto IL_0037;
				case 0:
					if (num2 >= array.Length)
					{
						goto IL_00b7;
					}
					num = 1;
					break;
				case 8:
					if (((IPAddress)(iPAddress)).AddressFamily == (AddressFamily)23 && text2 == null)
					{
						num = 3;
						break;
					}
					goto IL_0037;
				default:
					text = null;
					text2 = null;
					array = Dns.GetHostAddresses((string)(host));
					if (array.Length != 0)
					{
						num = 5;
						break;
					}
					goto IL_00b7;
				case 1:
					iPAddress = array[num2];
					num = ((((IPAddress)(iPAddress)).AddressFamily != (AddressFamily)2 || text != null) ? 8 : 4);
					break;
				case 7:
					{
						return (ipv4: ((HttpDnsManager)(this)).ValidateIp((string)(text)), ipv6: ((HttpDnsManager)(this)).ValidateIp((string)(text2)));
					}
					IL_007b:
					num = 0;
					break;
					IL_0037:
					if (text == null || text2 == null)
					{
						num = 6;
						break;
					}
					goto IL_00b7;
					IL_00b7:
					num = 7;
					break;
				}
			}
		}

		private void ParseRawResult(string rawResult, out string ipv4, out string ipv6)
		{
			int num = 0;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					ipv6 = array[1];
					return;
				case 3:
					ipv4 = array[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_003b;
				case 4:
					array = rawResult.Split((char)(0x7D30D9B4 ^ 2100353423), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					if (array.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_003b;
				case 2:
					{
						if (array.Length > (1))
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_003b:
					num = 2;
					continue;
				}
				ipv4 = null;
				ipv6 = null;
				if (string.IsNullOrEmpty(rawResult))
				{
					return;
				}
				num = 4;
			}
		}

		private bool EnsureInitialized()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_isInitialized ? 2 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				case 0:
					Log.Error((string)(ZString.Concat((string)("[HttpDns] called before Initialize. 请先在主线程、且 MSDK.Init 之后调用 HttpDnsManager.Initialize。"))));
					return (byte)(0) != 0;
				}
			}
		}

		private bool ApplyCurrentOpenId()
		{
			int num = 2;
			int num2 = default;
			string text = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = num2;
					Log.Warning((string)(ZString.Concat((string)("[HttpDns] SetOpenId failed. openId="), (string)(text))));
					goto IL_006a;
				default:
					text = ((HttpDnsManager)(this)).GetCurrentOrDefaultOpenId();
					num3 = (((IHttpDnsService)(_service)).SetOpenId((string)(text)) ? 1 : 0);
					if (num3 == 0)
					{
						num2 = num3;
						num = 1;
						break;
					}
					goto IL_006a;
				case 0:
					{
						return (byte)num2 != 0;
					}
					IL_006a:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private string GetCurrentOrDefaultOpenId()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return _currentOpenId;
				}
				if (!string.IsNullOrEmpty(_currentOpenId))
				{
					num = 0;
					continue;
				}
				return "NULL";
			}
		}

		private string NormalizeOpenId(string openId)
		{
			switch (0)
			{
			default:
				if (!string.IsNullOrEmpty(openId))
				{
					return openId;
				}
				return null;
			}
		}

		private string ValidateIp(string ip)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (ip != "0")
					{
						break;
					}
					goto IL_0035;
				case 0:
					{
						if (string.IsNullOrEmpty(ip))
						{
							goto IL_0035;
						}
						return ip;
					}
					IL_0035:
					return null;
				}
				num = 0;
			}
		}
	}
}
