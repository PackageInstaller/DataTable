namespace RemoteFileExplorer.DbgGw
{
	public sealed class GwConnection : Session
	{
		public const int DefaultMaxFrame = 2097152;

		private TcpClient m_Client;

		private readonly int m_MaxFrame;

		private readonly object m_SendLock = new object();

		private HMACSHA256 m_SendMac;

		private volatile HMACSHA256 m_RecvMac;

		private uint m_SendSeq;

		private uint m_RecvSeq;

		private volatile bool m_Authed;

		private int m_Closed;

		private readonly BlockingCollection<GwFrame> m_Inbox = new BlockingCollection<GwFrame>(new ConcurrentQueue<GwFrame>());

		private long m_LastRecvTicks;

		public string Role { get; private set; }

		public string Ident { get; private set; }

		public Dictionary<string, object> AuthOk { get; private set; }

		public int CloseCode { get; private set; }

		public string CloseReason { get; private set; }

		public bool IsClosed => m_Closed != 0;

		public DateTime LastRecvUtc => new DateTime(Interlocked.Read(ref m_LastRecvTicks), DateTimeKind.Utc);

		public override TcpClient CurrentClient => m_Client;

		protected override int MinHeaderLength => 24;

		protected override int MaxFrameLength => m_MaxFrame;

		private GwConnection(int maxFrame)
		{
			m_MaxFrame = maxFrame;
			m_LastRecvTicks = DateTime.UtcNow.Ticks;
		}

		public static GwConnection Open(string host, int port, string role, string ident, byte[] baseKey, string token = null, int timeoutMs = 10000, int maxFrame = 2097152)
		{
			if (!GwProto.ValidIdent(ident))
			{
				throw new GwException(20, "bad ident " + ident);
			}
			GwConnection gwConnection = new GwConnection(maxFrame)
			{
				Role = role,
				Ident = ident
			};
			try
			{
				gwConnection.m_Client = ConnectTcp(host, port, timeoutMs);
				gwConnection.StartTransferThreads();
				gwConnection.Handshake(baseKey, token, timeoutMs);
				return gwConnection;
			}
			catch
			{
				gwConnection.Shutdown(-1, "handshake aborted");
				throw;
			}
		}

		private static TcpClient ConnectTcp(string host, int port, int timeoutMs)
		{
			IPAddress[] array = ((!IPAddress.TryParse(host, out var address)) ? Dns.GetHostAddresses(host) : new IPAddress[1] { address });
			Exception ex = null;
			IPAddress[] array2 = array;
			foreach (IPAddress iPAddress in array2)
			{
				TcpClient tcpClient = new TcpClient(iPAddress.AddressFamily);
				try
				{
					tcpClient.NoDelay = true;
					tcpClient.SendBufferSize = 262144;
					tcpClient.ReceiveBufferSize = 262144;
					if (tcpClient.ConnectAsync(iPAddress, port).Wait(timeoutMs) && tcpClient.Connected)
					{
						return tcpClient;
					}
					ex = new TimeoutException("connect " + iPAddress?.ToString() + ":" + port + " timeout");
				}
				catch (Exception ex2)
				{
					ex = ((ex2 is AggregateException && ex2.InnerException != null) ? ex2.InnerException : ex2);
				}
				tcpClient.Close();
			}
			throw new GwException(-1, "connect failed: " + ((ex != null) ? ex.Message : "no address"));
		}

		private void Handshake(byte[] baseKey, string token, int timeoutMs)
		{
			GwFrame gwFrame = ReceiveOrThrow(timeoutMs, "HELLO");
			if (gwFrame.Type == 4)
			{
				ThrowRejected(gwFrame);
			}
			if (gwFrame.Type != 1)
			{
				throw new GwException(20, "expect HELLO got " + gwFrame.Type);
			}
			byte[] sn = GwProto.B64uDec(GwJson.Str(gwFrame.Json(), "sn"));
			byte[] array = GwProto.Random(16);
			byte[] sk = GwProto.SessionKey(baseKey, Role, Ident, sn, array);
			GwProto.Proofs(sk, out var cp, out var sp);
			GwProto.DirKeys(sk, out var c2s, out var s2c);
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "role", Role },
				{ "id", Ident },
				{
					"cn",
					GwProto.B64u(array)
				},
				{
					"proof",
					GwProto.B64u(cp)
				}
			};
			if (token != null)
			{
				dictionary["tok"] = token;
			}
			m_RecvMac = new HMACSHA256(s2c);
			m_RecvSeq = 0u;
			lock (m_SendLock)
			{
				byte[] array2 = GwJson.Bytes(dictionary);
				byte[] array3 = GwProto.Encode(2, array2, 0, array2.Length, 0u, 0u, null);
				SendRaw(array3, 0, array3.Length);
				m_SendMac = new HMACSHA256(c2s);
				m_SendSeq = 0u;
			}
			gwFrame = ReceiveOrThrow(timeoutMs, "AUTH_OK");
			if (gwFrame.Type == 4)
			{
				ThrowRejected(gwFrame);
			}
			if (gwFrame.Type != 3)
			{
				throw new GwException(20, "expect AUTH_OK got " + gwFrame.Type);
			}
			Dictionary<string, object> dictionary2 = gwFrame.Json();
			byte[] a;
			try
			{
				a = GwProto.B64uDec(GwJson.Str(dictionary2, "sp", ""));
			}
			catch (FormatException)
			{
				a = null;
			}
			if (!GwProto.FixedEquals(a, sp))
			{
				throw new GwException(11, "server proof mismatch");
			}
			AuthOk = dictionary2;
			m_Authed = true;
		}

		private GwFrame ReceiveOrThrow(int timeoutMs, string what)
		{
			if (TryReceive(out var frame, timeoutMs))
			{
				return frame;
			}
			if (IsClosed)
			{
				throw new GwException((CloseCode != 0) ? CloseCode : (-1), "closed before " + what + ": " + CloseReason);
			}
			throw new GwException(10, "timeout waiting " + what);
		}

		private static void ThrowRejected(GwFrame f)
		{
			Dictionary<string, object> d = f.Json();
			throw new GwRejectedException((int)GwJson.Long(d, "code", 11L), GwJson.Str(d, "msg", ""));
		}

		public bool TryReceive(out GwFrame frame, int timeoutMs)
		{
			frame = null;
			try
			{
				return m_Inbox.TryTake(out frame, timeoutMs);
			}
			catch (ObjectDisposedException)
			{
				return false;
			}
			catch (InvalidOperationException)
			{
				return false;
			}
		}

		public void SendFrame(ushort type, byte[] body = null, uint stream = 0u)
		{
			SendFrame(type, body, 0, body?.Length ?? 0, stream);
		}

		public void SendJson(ushort type, Dictionary<string, object> obj, uint stream = 0u)
		{
			SendFrame(type, GwJson.Bytes(obj), stream);
		}

		public void SendFrame(ushort type, byte[] body, int offset, int len, uint stream)
		{
			lock (m_SendLock)
			{
				if (IsClosed)
				{
					throw new GwException((CloseCode != 0) ? CloseCode : (-1), "connection closed");
				}
				if (m_SendMac == null)
				{
					throw new GwException(20, "not authenticated");
				}
				if (m_SendSeq == uint.MaxValue)
				{
					throw new GwException(23, "seq exhausted");
				}
				m_SendSeq++;
				byte[] array = GwProto.Encode(type, body, offset, len, stream, m_SendSeq, m_SendMac);
				SendRaw(array, 0, array.Length);
			}
		}

		protected override void OnRawFrame(Octets octets)
		{
			if (IsClosed)
			{
				return;
			}
			byte[] buffer = octets.Buffer;
			int length = octets.Length;
			if (GwProto.U16(buffer, 4) != 18262 || buffer[6] != 2 || GwProto.U16(buffer, 10) != 0 || GwProto.U32(buffer, 20) != 0)
			{
				Fail(20, "bad magic/version");
				return;
			}
			byte b = buffer[7];
			ushort num = GwProto.U16(buffer, 8);
			uint num2 = GwProto.U32(buffer, 12);
			uint stream = GwProto.U32(buffer, 16);
			bool flag = (b & 1) != 0;
			if (length < 24 + (flag ? 16 : 0))
			{
				Fail(20, "size too small");
				return;
			}
			int num3;
			if (m_RecvMac != null)
			{
				if (!flag)
				{
					if (!m_Authed && num == 4 && num2 == 0)
					{
						Deliver(num, num2, stream, buffer, length - 24);
					}
					else
					{
						Fail(22, "mac required");
					}
					return;
				}
				num3 = length - 24 - 16;
				if (!GwProto.FixedEquals(m_RecvMac.ComputeHash(buffer, 0, 24 + num3), 0, buffer, 24 + num3, 16))
				{
					Fail(22, "mac mismatch");
					return;
				}
				if (num2 != m_RecvSeq + 1)
				{
					Fail(23, "expect " + (m_RecvSeq + 1) + " got " + num2);
					return;
				}
				m_RecvSeq = num2;
			}
			else
			{
				if (flag || num2 != 0)
				{
					Fail(20, "mac/seq before auth");
					return;
				}
				num3 = length - 24;
			}
			Deliver(num, num2, stream, buffer, num3);
		}

		private void Deliver(ushort type, uint seq, uint stream, byte[] buf, int bodyLen)
		{
			byte[] array = new byte[bodyLen];
			Buffer.BlockCopy(buf, 24, array, 0, bodyLen);
			Interlocked.Exchange(ref m_LastRecvTicks, DateTime.UtcNow.Ticks);
			try
			{
				m_Inbox.Add(new GwFrame
				{
					Type = type,
					Seq = seq,
					Stream = stream,
					Body = array
				});
			}
			catch (InvalidOperationException)
			{
			}
		}

		protected override void OnBadFrameLength(int length)
		{
			CloseCode = ((length > m_MaxFrame) ? 21 : 20);
			CloseReason = "frame length " + length;
		}

		private void Fail(int code, string reason)
		{
			GwLog.Warn("[DbgGw] " + Role + "/" + Ident + " protocol fail " + GwClose.Name(code) + ": " + reason);
			Shutdown(code, reason);
		}

		public void Shutdown(int code, string reason)
		{
			if (CloseCode == 0)
			{
				CloseCode = code;
				CloseReason = reason;
			}
			Close();
		}

		public override void Close()
		{
			if (Interlocked.Exchange(ref m_Closed, 1) != 0)
			{
				return;
			}
			if (CloseCode == 0)
			{
				CloseCode = -1;
				CloseReason = "connection lost";
			}
			base.Close();
			try
			{
				if (m_Client != null)
				{
					m_Client.Close();
				}
			}
			catch (Exception)
			{
			}
			m_Inbox.CompleteAdding();
		}
	}
}
