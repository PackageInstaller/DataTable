namespace RemoteFileExplorer.DbgGw
{
	public sealed class GwDeviceClient
	{
		public enum State
		{
			Idle,
			Connecting,
			Online,
			Backoff,
			Stopped
		}

		private static readonly object s_Lock = new object();

		private static GwDeviceClient s_Current;

		public static Func<string> BaseDirProvider;

		public static Func<Dictionary<string, object>> InfoProvider;

		public static Func<string, Dictionary<string, object>, Dictionary<string, object>> CommandHandler;

		public static Action<string> ChannelHandler;

		public const string ChannelCmdName = "chan";

		private readonly byte[] m_Mk;

		private GwTokenInfo m_Info;

		private readonly Thread m_Thread;

		private readonly ManualResetEvent m_StopEvent = new ManualResetEvent(initialState: false);

		private volatile bool m_Stop;

		private volatile GwConnection m_Conn;

		private readonly System.Random m_Rand = new System.Random();

		public int HeartbeatSec = 15;

		public int ConnectTimeoutMs = 10000;

		public static GwDeviceClient Current
		{
			get
			{
				lock (s_Lock)
				{
					return s_Current;
				}
			}
		}

		public State CurrentState { get; private set; }

		public string Did => m_Info.Did;

		public long Exp => m_Info.Exp;

		public int LastCloseCode { get; private set; }

		public static event Action<State, string> StateChanged;

		public static event Action<string, int, int> XferCompleted;

		public static bool Start(string token, string mkB64u, out string error)
		{
			GwTokenInfo gwTokenInfo = GwToken.Verify(token, GwToken.NowUnix(), out error);
			if (gwTokenInfo == null)
			{
				return false;
			}
			byte[] array;
			try
			{
				array = GwProto.B64uDec(mkB64u);
			}
			catch (FormatException)
			{
				error = "bad dbgMk";
				return false;
			}
			if (array.Length != 32)
			{
				error = "bad dbgMk length";
				return false;
			}
			lock (s_Lock)
			{
				if (s_Current != null)
				{
					if (s_Current.m_Info.Raw == token && s_Current.CurrentState != State.Stopped)
					{
						return true;
					}
					s_Current.Stop("replaced by new deeplink");
				}
				s_Current = new GwDeviceClient(gwTokenInfo, array);
			}
			GwLog.Info("[DbgGw] start did=" + gwTokenInfo.Did + " gw=" + gwTokenInfo.Gw + " exp=" + gwTokenInfo.Exp + " perm=" + string.Join(",", gwTokenInfo.Perm));
			return true;
		}

		public static void StopCurrent(string reason)
		{
			lock (s_Lock)
			{
				if (s_Current != null)
				{
					s_Current.Stop(reason);
				}
				s_Current = null;
			}
		}

		public static bool Push(string payload)
		{
			if (string.IsNullOrEmpty(payload))
			{
				return false;
			}
			GwDeviceClient gwDeviceClient;
			lock (s_Lock)
			{
				gwDeviceClient = s_Current;
			}
			if (gwDeviceClient == null || gwDeviceClient.CurrentState != State.Online)
			{
				return false;
			}
			GwConnection conn = gwDeviceClient.m_Conn;
			if (conn == null || conn.IsClosed)
			{
				return false;
			}
			try
			{
				conn.SendFrame(50, Encoding.UTF8.GetBytes(payload));
				return true;
			}
			catch (Exception ex)
			{
				GwLog.Warn("[DbgGw] push failed: " + ex.Message);
				return false;
			}
		}

		private GwDeviceClient(GwTokenInfo info, byte[] mk)
		{
			m_Info = info;
			m_Mk = mk;
			m_Thread = new Thread(Run)
			{
				IsBackground = true,
				Name = "DbgGwDevice"
			};
			m_Thread.Start();
		}

		public void Stop(string reason)
		{
			if (!m_Stop)
			{
				m_Stop = true;
				m_StopEvent.Set();
				m_Conn?.Shutdown(-2, reason);
			}
		}

		private void SetState(State s, string msg)
		{
			CurrentState = s;
			GwLog.Info("[DbgGw] " + s.ToString() + " " + msg);
			Action<State, string> stateChanged = StateChanged;
			if (stateChanged != null)
			{
				try
				{
					stateChanged(s, msg);
				}
				catch (Exception ex)
				{
					GwLog.Error("[DbgGw] StateChanged handler: " + ex);
				}
			}
		}

		private static bool IsFatal(int code)
		{
			if (code != 11 && code != 12 && code != 13 && code != 14)
			{
				return code == -2;
			}
			return true;
		}

		private void Run()
		{
			int num = 1000;
			while (!m_Stop)
			{
				if (GwToken.NowUnix() > m_Info.Exp + 300)
				{
					SetState(State.Stopped, "token 已过期，请重新扫码");
					return;
				}
				GwConnection c = null;
				GwFileReceiver gwFileReceiver = null;
				int num2;
				string reason;
				try
				{
					SetState(State.Connecting, m_Info.Gw);
					c = GwConnection.Open(m_Info.Host, m_Info.Port, "device", m_Info.Did, m_Mk, m_Info.Raw, ConnectTimeoutMs);
					m_Conn = c;
					if (m_Stop)
					{
						break;
					}
					num = 1000;
					string[] array = IntersectPerm(GwJson.StrArray(c.AuthOk, "perm"), m_Info.Perm);
					int hbSec = (int)Math.Max(3.0, GwJson.Num(c.AuthOk, "hb", HeartbeatSec));
					gwFileReceiver = new GwFileReceiver(ResolveBaseDir(), array, (ushort t, Dictionary<string, object> body, uint stream) =>
					{
						c.SendJson(t, body, stream);
					});
					gwFileReceiver.OnXferDone = FireXferDone;
					SetState(State.Online, "did=" + m_Info.Did + " perm=" + string.Join(",", array) + " hb=" + hbSec);
					num2 = Pump(c, gwFileReceiver, array, hbSec, out reason);
					goto IL_020e;
				}
				catch (GwException ex)
				{
					num2 = ex.Code;
					reason = ex.Message;
					goto IL_020e;
				}
				catch (Exception ex2)
				{
					num2 = -1;
					reason = ex2.GetType().Name + ": " + ex2.Message;
					goto IL_020e;
				}
				finally
				{
					gwFileReceiver?.DropCur();
					if (c != null)
					{
						c.Shutdown(1, "client loop exit");
					}
					m_Conn = null;
				}
				IL_020e:
				LastCloseCode = num2;
				if (m_Stop)
				{
					break;
				}
				if (IsFatal(num2))
				{
					SetState(State.Stopped, GwClose.Name(num2) + " " + reason + "（需重新扫码/审批）");
					return;
				}
				int millisecondsTimeout = num + m_Rand.Next(0, num / 2 + 1);
				SetState(State.Backoff, GwClose.Name(num2) + " " + reason + "，" + millisecondsTimeout + "ms 后重连");
				num = Math.Min(num * 2, 30000);
				if (m_StopEvent.WaitOne(millisecondsTimeout))
				{
					break;
				}
			}
			SetState(State.Stopped, "stopped");
		}

		private static string[] IntersectPerm(string[] fromGateway, string[] fromToken)
		{
			if (fromGateway == null || fromToken == null)
			{
				return new string[0];
			}
			List<string> list = new List<string>(fromGateway.Length);
			foreach (string text in fromGateway)
			{
				if (Array.IndexOf(fromToken, text) >= 0 && !list.Contains(text))
				{
					list.Add(text);
				}
			}
			return list.ToArray();
		}

		private string ResolveBaseDir()
		{
			string text = BaseDirProvider?.Invoke();
			if (string.IsNullOrEmpty(text))
			{
				throw new GwException(-2, "BaseDirProvider 未注入");
			}
			return text;
		}

		private void FireXferDone(string root, int ok, int fail)
		{
			Action<string, int, int> xferCompleted = XferCompleted;
			if (xferCompleted == null)
			{
				return;
			}
			try
			{
				xferCompleted(root, ok, fail);
			}
			catch (Exception ex)
			{
				GwLog.Error("[DbgGw] XferCompleted handler: " + ex);
			}
		}

		private int Pump(GwConnection c, GwFileReceiver rx, string[] perms, int hbSec, out string reason)
		{
			DateTime dateTime = DateTime.UtcNow;
			TimeSpan timeSpan = TimeSpan.FromSeconds(hbSec);
			TimeSpan timeSpan2 = TimeSpan.FromSeconds(hbSec * 3);
			while (!m_Stop)
			{
				if (c.TryReceive(out var frame, 500))
				{
					switch (frame.Type)
					{
					case 4:
					{
						Dictionary<string, object> d = frame.Json();
						reason = GwJson.Str(d, "msg", "");
						return (int)GwJson.Long(d, "code", 1L);
					}
					case 69:
						SetState(State.Online, "token 即将过期 exp=" + GwJson.Long(frame.Json(), "exp", 0L) + "，请在内网 Web 续期");
						break;
					case 68:
						OnRenew(frame.Json());
						break;
					case 48:
						OnCmd(c, frame, perms);
						break;
					default:
						rx.OnFrame(frame);
						break;
					case 6:
						break;
					}
				}
				else if (c.IsClosed)
				{
					reason = c.CloseReason;
					return c.CloseCode;
				}
				DateTime utcNow = DateTime.UtcNow;
				if (utcNow - dateTime >= timeSpan)
				{
					c.SendFrame(5);
					dateTime = utcNow;
				}
				if (utcNow - c.LastRecvUtc > timeSpan2)
				{
					reason = "no frame in " + timeSpan2.TotalSeconds + "s (zombie)";
					return 40;
				}
			}
			reason = "stopped";
			return -2;
		}

		private void OnRenew(Dictionary<string, object> a)
		{
			GwTokenInfo gwTokenInfo = GwToken.Verify(GwJson.Str(a, "tok"), GwToken.NowUnix(), out var error);
			if (gwTokenInfo == null || gwTokenInfo.Did != m_Info.Did || gwTokenInfo.Jti != m_Info.Jti)
			{
				GwLog.Error("[DbgGw] ignore TOKEN_RENEW: " + (error ?? "did/jti mismatch"));
				return;
			}
			m_Info = gwTokenInfo;
			SetState(State.Online, "token renewed exp=" + gwTokenInfo.Exp);
		}

		private void OnCmd(GwConnection c, GwFrame f, string[] perms)
		{
			Dictionary<string, object> dictionary2;
			try
			{
				Dictionary<string, object> dictionary = f.Json();
				string text = GwJson.Str(dictionary, "cmd", "");
				if (Array.IndexOf(perms, "cmd") < 0)
				{
					dictionary2 = new Dictionary<string, object>
					{
						{ "ok", false },
						{ "err", "forbidden: cmd" }
					};
				}
				else
				{
					switch (text)
					{
					case "ping":
						dictionary2 = new Dictionary<string, object>
						{
							{ "ok", true },
							{
								"t",
								GwToken.NowUnix()
							}
						};
						break;
					case "chan":
					{
						Action<string> channelHandler = ChannelHandler;
						if (channelHandler == null)
						{
							dictionary2 = new Dictionary<string, object>
							{
								{ "ok", false },
								{ "err", "no channel handler" }
							};
						}
						else
						{
							channelHandler(GwJson.Str(dictionary, "payload", ""));
							dictionary2 = new Dictionary<string, object> { { "ok", true } };
						}
						break;
					}
					case "info":
					{
						Func<Dictionary<string, object>> infoProvider = InfoProvider;
						dictionary2 = ((infoProvider != null) ? new Dictionary<string, object>(infoProvider()) : new Dictionary<string, object>());
						dictionary2["ok"] = true;
						dictionary2["did"] = m_Info.Did;
						dictionary2["exp"] = m_Info.Exp;
						dictionary2["perm"] = perms;
						break;
					}
					default:
						dictionary2 = CommandHandler?.Invoke(text, dictionary);
						if (dictionary2 == null)
						{
							dictionary2 = new Dictionary<string, object>
							{
								{ "ok", false },
								{
									"err",
									"unknown cmd " + text
								}
							};
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				dictionary2 = new Dictionary<string, object>
				{
					{ "ok", false },
					{
						"err",
						ex.GetType().Name + ": " + ex.Message
					}
				};
			}
			c.SendJson(49, dictionary2, f.Stream);
		}
	}
}
