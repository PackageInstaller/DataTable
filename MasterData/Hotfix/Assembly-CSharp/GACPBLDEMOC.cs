using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

public class GACPBLDEMOC : IDisposable
{
	[CompilerGenerated]
	private sealed class KJIHMGPHFKL
	{
		public GACPBLDEMOC _003C_003E4__this;

		public byte[] datagram;

		public int bytes;

		internal IAsyncResult BPENMEGBFAI(AsyncCallback callback, object state)
		{
			return _003C_003E4__this.JFEJPMBHNPM(datagram, bytes, callback, state);
		}

		public KJIHMGPHFKL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class KNBCEHJCPNO
	{
		public GACPBLDEMOC _003C_003E4__this;

		public byte[] datagram;

		public int bytes;

		public IPEndPoint endPoint;

		public KNBCEHJCPNO()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal IAsyncResult BPENMEGBFAI(AsyncCallback callback, object state)
		{
			return _003C_003E4__this.JFEJPMBHNPM(datagram, bytes, endPoint, callback, state);
		}
	}

	[CompilerGenerated]
	private sealed class CBGHJEFHEGJ
	{
		public GACPBLDEMOC _003C_003E4__this;

		public byte[] datagram;

		public int bytes;

		public string hostname;

		public int port;

		internal IAsyncResult BPENMEGBFAI(AsyncCallback callback, object state)
		{
			return _003C_003E4__this.JFEJPMBHNPM(datagram, bytes, hostname, port, callback, state);
		}

		public CBGHJEFHEGJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private const int IPKIBMMBDEK = 65536;

	private Socket KILALPCENIJ;

	private bool FPPPIOHACKE;

	private byte[] EFOODHKBNHG = new byte[65536];

	private AddressFamily DOGJHBNDIAC = AddressFamily.InterNetwork;

	private bool BAHOMBINCPK;

	private bool CBICINMLPGK;

	public Socket INKIPKFGMIG
	{
		get
		{
			return KILALPCENIJ;
		}
		set
		{
			KILALPCENIJ = value;
		}
	}

	protected bool CLMHKIKNFKA
	{
		get
		{
			return FPPPIOHACKE;
		}
		set
		{
			FPPPIOHACKE = value;
		}
	}

	public int GPLALFMHHMK
	{
		get
		{
			JKGGLOCIBEI();
			return KILALPCENIJ.Available;
		}
	}

	public short JAKHILNJOED
	{
		get
		{
			JKGGLOCIBEI();
			return KILALPCENIJ.Ttl;
		}
		set
		{
			JKGGLOCIBEI();
			KILALPCENIJ.Ttl = value;
		}
	}

	public bool JGBPHMCOPDO
	{
		get
		{
			JKGGLOCIBEI();
			return KILALPCENIJ.DontFragment;
		}
		set
		{
			JKGGLOCIBEI();
			KILALPCENIJ.DontFragment = value;
		}
	}

	public bool NGHBCNLJJMH
	{
		get
		{
			JKGGLOCIBEI();
			return KILALPCENIJ.MulticastLoopback;
		}
		set
		{
			JKGGLOCIBEI();
			KILALPCENIJ.MulticastLoopback = value;
		}
	}

	public bool HIOMPEFNFJG
	{
		get
		{
			JKGGLOCIBEI();
			return KILALPCENIJ.EnableBroadcast;
		}
		set
		{
			JKGGLOCIBEI();
			KILALPCENIJ.EnableBroadcast = value;
		}
	}

	public bool CFNAFOPCAIF
	{
		get
		{
			JKGGLOCIBEI();
			return KILALPCENIJ.ExclusiveAddressUse;
		}
		set
		{
			JKGGLOCIBEI();
			KILALPCENIJ.ExclusiveAddressUse = value;
		}
	}

	public void ENGADFKMDHK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		_ = 4;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	private static byte[] KDGGENJEHJF(IPAddress MAPDIGENBMH, long LJJJJJNPPOH)
	{
		byte[] addressBytes = MAPDIGENBMH.GetAddressBytes();
		byte[] array = new byte[20];
		Buffer.BlockCopy(addressBytes, 0, array, 0, 16);
		uint num = (uint)LJJJJJNPPOH;
		array[16] = (byte)(num & 0xFF);
		array[17] = (byte)((num >> 8) & 0xFF);
		array[18] = (byte)((num >> 16) & 0xFF);
		array[19] = (byte)((num >> 24) & 0xFF);
		return array;
	}

	public GACPBLDEMOC()
		: this(AddressFamily.InterNetwork)
	{
	}

	private static void OAHFGIDMJFP(byte[] EJAPKFKLGAL, int CBGJPGEAHKH, string CKHLANJCAPL)
	{
		if (CBGJPGEAHKH < 0 || CBGJPGEAHKH > EJAPKFKLGAL.Length)
		{
			throw new ArgumentOutOfRangeException(CKHLANJCAPL);
		}
	}

	public GACPBLDEMOC(string NBKFAKDNDJG, int ECMOCKMILON)
	{
		if (NBKFAKDNDJG == null)
		{
			throw new ArgumentNullException("hostname");
		}
		ANMGBCANAFA(ECMOCKMILON, "port");
		GOKEFOCGEKO(NBKFAKDNDJG, ECMOCKMILON);
	}

	private void NMMFDBHGCCB()
	{
		INKIPKFGMIG = new Socket(DOGJHBNDIAC, SocketType.Dgram, ProtocolType.Udp);
		INKIPKFGMIG.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
	}

	[CompilerGenerated]
	private HCGINHGGDON PKIFHOIEJLI(IAsyncResult DENNCCCJDAC)
	{
		IPEndPoint EHNBCNLNNEF = null;
		return new HCGINHGGDON(DLHJBFCONCO(DENNCCCJDAC, ref EHNBCNLNNEF), EHNBCNLNNEF);
	}

	public Task<int> JCFDFAPAGLN(byte[] GMODPGAFPKB, int CBGJPGEAHKH, IPEndPoint EGOOMCHELHO)
	{
		KNBCEHJCPNO CS_0024_003C_003E8__locals8 = new KNBCEHJCPNO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.datagram = GMODPGAFPKB;
		CS_0024_003C_003E8__locals8.bytes = CBGJPGEAHKH;
		CS_0024_003C_003E8__locals8.endPoint = EGOOMCHELHO;
		return Task<int>.Factory.FromAsync((AsyncCallback callback, object state) => CS_0024_003C_003E8__locals8._003C_003E4__this.JFEJPMBHNPM(CS_0024_003C_003E8__locals8.datagram, CS_0024_003C_003E8__locals8.bytes, CS_0024_003C_003E8__locals8.endPoint, callback, state), FOGEPEEBDCO, null);
	}

	public void DCBCLOMGNNL(IPAddress MAPDIGENBMH, int LJJJJJNPPOH)
	{
		JKGGLOCIBEI();
		if (MAPDIGENBMH == null)
		{
			throw new ArgumentNullException("multicastAddr");
		}
		if (LJJJJJNPPOH < 0)
		{
			throw new ArgumentException("值不能为负数。", "ifindex");
		}
		if (DOGJHBNDIAC != AddressFamily.InterNetworkV6)
		{
			throw new SocketException(10045);
		}
		INKIPKFGMIG.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.DropMembership, KDGGENJEHJF(MAPDIGENBMH, LJJJJJNPPOH));
	}

	public Task<int> JCFDFAPAGLN(byte[] GMODPGAFPKB, int CBGJPGEAHKH, string NBKFAKDNDJG, int ECMOCKMILON)
	{
		CBGHJEFHEGJ CS_0024_003C_003E8__locals10 = new CBGHJEFHEGJ();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.datagram = GMODPGAFPKB;
		CS_0024_003C_003E8__locals10.bytes = CBGJPGEAHKH;
		CS_0024_003C_003E8__locals10.hostname = NBKFAKDNDJG;
		CS_0024_003C_003E8__locals10.port = ECMOCKMILON;
		return Task<int>.Factory.FromAsync((AsyncCallback callback, object state) => CS_0024_003C_003E8__locals10._003C_003E4__this.JFEJPMBHNPM(CS_0024_003C_003E8__locals10.datagram, CS_0024_003C_003E8__locals10.bytes, CS_0024_003C_003E8__locals10.hostname, CS_0024_003C_003E8__locals10.port, callback, state), FOGEPEEBDCO, null);
	}

	public Task<int> JCFDFAPAGLN(byte[] GMODPGAFPKB, int CBGJPGEAHKH)
	{
		KJIHMGPHFKL CS_0024_003C_003E8__locals6 = new KJIHMGPHFKL();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.datagram = GMODPGAFPKB;
		CS_0024_003C_003E8__locals6.bytes = CBGJPGEAHKH;
		return Task<int>.Factory.FromAsync((AsyncCallback callback, object state) => CS_0024_003C_003E8__locals6._003C_003E4__this.JFEJPMBHNPM(CS_0024_003C_003E8__locals6.datagram, CS_0024_003C_003E8__locals6.bytes, callback, state), FOGEPEEBDCO, null);
	}

	public GACPBLDEMOC(IPEndPoint FCCFAJFNKNF)
	{
		if (FCCFAJFNKNF == null)
		{
			throw new ArgumentNullException("localEP");
		}
		DOGJHBNDIAC = FCCFAJFNKNF.AddressFamily;
		FBEHIKHGJJG(DOGJHBNDIAC, "localEP");
		NMMFDBHGCCB();
		INKIPKFGMIG.Bind(FCCFAJFNKNF);
	}

	public Task<HCGINHGGDON> GHCKCEEIDIO()
	{
		return Task<HCGINHGGDON>.Factory.FromAsync((AsyncCallback JJKNCOLEFOO, object DCNCKLOKFJM) => EGCJMJCMHLG(JJKNCOLEFOO, DCNCKLOKFJM), (IAsyncResult DENNCCCJDAC) =>
		{
			IPEndPoint EHNBCNLNNEF = null;
			return new HCGINHGGDON(DLHJBFCONCO(DENNCCCJDAC, ref EHNBCNLNNEF), EHNBCNLNNEF);
		}, null);
	}

	public GACPBLDEMOC(int ECMOCKMILON, AddressFamily DNAAMMFMIOM)
	{
		ANMGBCANAFA(ECMOCKMILON, "port");
		FBEHIKHGJJG(DNAAMMFMIOM, "family");
		DOGJHBNDIAC = DNAAMMFMIOM;
		IPEndPoint localEP = ((DOGJHBNDIAC != AddressFamily.InterNetwork) ? IIPJJMCDFHH(ECMOCKMILON) : DJLBFEHODOJ(ECMOCKMILON));
		NMMFDBHGCCB();
		INKIPKFGMIG.Bind(localEP);
	}

	public byte[] GPKEJKMJNEA(ref IPEndPoint EHNBCNLNNEF)
	{
		JKGGLOCIBEI();
		EndPoint remoteEP = ((DOGJHBNDIAC != AddressFamily.InterNetwork) ? IIPJJMCDFHH(0) : DJLBFEHODOJ(0));
		int num = INKIPKFGMIG.ReceiveFrom(EFOODHKBNHG, 65536, SocketFlags.None, ref remoteEP);
		EHNBCNLNNEF = (IPEndPoint)remoteEP;
		if (num < 65536)
		{
			byte[] array = new byte[num];
			Buffer.BlockCopy(EFOODHKBNHG, 0, array, 0, num);
			return array;
		}
		return EFOODHKBNHG;
	}

	public void LIDAAFFBHCB(IPAddress MAPDIGENBMH)
	{
		JKGGLOCIBEI();
		if (MAPDIGENBMH == null)
		{
			throw new ArgumentNullException("multicastAddr");
		}
		if (MAPDIGENBMH.AddressFamily != DOGJHBNDIAC)
		{
			throw new ArgumentException("多播地址的地址族与当前 UdpClient 不匹配。", "multicastAddr");
		}
		if (DOGJHBNDIAC == AddressFamily.InterNetwork)
		{
			INKIPKFGMIG.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership, GFHNENPOHBI(MAPDIGENBMH, IPAddress.Any));
		}
		else
		{
			INKIPKFGMIG.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.AddMembership, KDGGENJEHJF(MAPDIGENBMH, 0L));
		}
	}

	private static void ANMGBCANAFA(int ECMOCKMILON, string CKHLANJCAPL)
	{
		if (ECMOCKMILON < 0 || ECMOCKMILON > 65535)
		{
			throw new ArgumentOutOfRangeException(CKHLANJCAPL);
		}
	}

	public void LIDAAFFBHCB(int LJJJJJNPPOH, IPAddress MAPDIGENBMH)
	{
		JKGGLOCIBEI();
		if (MAPDIGENBMH == null)
		{
			throw new ArgumentNullException("multicastAddr");
		}
		if (LJJJJJNPPOH < 0)
		{
			throw new ArgumentException("值不能为负数。", "ifindex");
		}
		if (DOGJHBNDIAC != AddressFamily.InterNetworkV6)
		{
			throw new SocketException(10045);
		}
		INKIPKFGMIG.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.AddMembership, KDGGENJEHJF(MAPDIGENBMH, LJJJJJNPPOH));
	}

	private static IPEndPoint IIPJJMCDFHH(int ECMOCKMILON)
	{
		return new IPEndPoint(IPAddress.IPv6Any, ECMOCKMILON);
	}

	[CompilerGenerated]
	private IAsyncResult JNKOKELGMGN(AsyncCallback JJKNCOLEFOO, object DCNCKLOKFJM)
	{
		return EGCJMJCMHLG(JJKNCOLEFOO, DCNCKLOKFJM);
	}

	private static IPEndPoint DJLBFEHODOJ(int ECMOCKMILON)
	{
		return new IPEndPoint(IPAddress.Any, ECMOCKMILON);
	}

	public IAsyncResult EGCJMJCMHLG(AsyncCallback JOLONKPALLO, object DCNCKLOKFJM)
	{
		JKGGLOCIBEI();
		EndPoint remoteEP = ((DOGJHBNDIAC != AddressFamily.InterNetwork) ? IIPJJMCDFHH(0) : DJLBFEHODOJ(0));
		return INKIPKFGMIG.BeginReceiveFrom(EFOODHKBNHG, 0, 65536, SocketFlags.None, ref remoteEP, JOLONKPALLO, DCNCKLOKFJM);
	}

	private void BOAIBIAOOEP()
	{
		if (BAHOMBINCPK)
		{
			return;
		}
		Socket socket = INKIPKFGMIG;
		if (socket != null)
		{
			try
			{
				socket.Shutdown(SocketShutdown.Both);
			}
			catch (SocketException)
			{
			}
			catch (ObjectDisposedException)
			{
			}
			catch (InvalidOperationException)
			{
			}
			socket.Close();
			INKIPKFGMIG = null;
		}
		BAHOMBINCPK = true;
	}

	private void JKGGLOCIBEI()
	{
		if (BAHOMBINCPK)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	public IAsyncResult JFEJPMBHNPM(byte[] GMODPGAFPKB, int CBGJPGEAHKH, AsyncCallback JOLONKPALLO, object DCNCKLOKFJM)
	{
		return JFEJPMBHNPM(GMODPGAFPKB, CBGJPGEAHKH, null, JOLONKPALLO, DCNCKLOKFJM);
	}

	public int LOICCCNFFCA(byte[] MGGFHDEMHOM, int CBGJPGEAHKH)
	{
		JKGGLOCIBEI();
		if (MGGFHDEMHOM == null)
		{
			throw new ArgumentNullException("dgram");
		}
		OAHFGIDMJFP(MGGFHDEMHOM, CBGJPGEAHKH, "bytes");
		if (!FPPPIOHACKE)
		{
			throw new InvalidOperationException("UdpClient 尚未连接，不能使用此 Send 重载。请先 Connect，或指定远程终结点。 ");
		}
		return INKIPKFGMIG.Send(MGGFHDEMHOM, 0, CBGJPGEAHKH, SocketFlags.None);
	}

	private void AOAMNNCMEHB(IPAddress ALDGCKLHKJK)
	{
		if (INKIPKFGMIG != null && !CBICINMLPGK && LMOPNLAGJPN(ALDGCKLHKJK))
		{
			CBICINMLPGK = true;
			INKIPKFGMIG.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, 1);
		}
	}

	public IAsyncResult JFEJPMBHNPM(byte[] GMODPGAFPKB, int CBGJPGEAHKH, IPEndPoint EGOOMCHELHO, AsyncCallback JOLONKPALLO, object DCNCKLOKFJM)
	{
		JKGGLOCIBEI();
		if (GMODPGAFPKB == null)
		{
			throw new ArgumentNullException("datagram");
		}
		OAHFGIDMJFP(GMODPGAFPKB, CBGJPGEAHKH, "bytes");
		if (FPPPIOHACKE && EGOOMCHELHO != null)
		{
			throw new InvalidOperationException("UdpClient 已连接，不能再向任意远程终结点发送数据。请使用 BeginSend(byte[], int, AsyncCallback, object)。");
		}
		if (EGOOMCHELHO == null)
		{
			return INKIPKFGMIG.BeginSend(GMODPGAFPKB, 0, CBGJPGEAHKH, SocketFlags.None, JOLONKPALLO, DCNCKLOKFJM);
		}
		AOAMNNCMEHB(EGOOMCHELHO.Address);
		return INKIPKFGMIG.BeginSendTo(GMODPGAFPKB, 0, CBGJPGEAHKH, SocketFlags.None, EGOOMCHELHO, JOLONKPALLO, DCNCKLOKFJM);
	}

	private static void FBEHIKHGJJG(AddressFamily DNAAMMFMIOM, string CKHLANJCAPL)
	{
		if (DNAAMMFMIOM != AddressFamily.InterNetwork && DNAAMMFMIOM != AddressFamily.InterNetworkV6)
		{
			throw new ArgumentException("UDP 仅支持 InterNetwork 或 InterNetworkV6 地址族。", CKHLANJCAPL);
		}
	}

	public void GOKEFOCGEKO(string NBKFAKDNDJG, int ECMOCKMILON)
	{
		JKGGLOCIBEI();
		if (NBKFAKDNDJG == null)
		{
			throw new ArgumentNullException("hostname");
		}
		ANMGBCANAFA(ECMOCKMILON, "port");
		IPAddress[] hostAddresses = Dns.GetHostAddresses(NBKFAKDNDJG);
		Exception ex = null;
		Socket socket = null;
		Socket socket2 = null;
		try
		{
			if (KILALPCENIJ == null)
			{
				if (Socket.OSSupportsIPv4)
				{
					socket2 = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				}
				if (Socket.OSSupportsIPv6)
				{
					socket = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
				}
			}
			foreach (IPAddress iPAddress in hostAddresses)
			{
				try
				{
					if (KILALPCENIJ == null)
					{
						if (iPAddress.AddressFamily == AddressFamily.InterNetwork && socket2 != null)
						{
							socket2.Connect(iPAddress, ECMOCKMILON);
							KILALPCENIJ = socket2;
							socket?.Close();
							DOGJHBNDIAC = iPAddress.AddressFamily;
							FPPPIOHACKE = true;
							break;
						}
						if (iPAddress.AddressFamily == AddressFamily.InterNetworkV6 && socket != null)
						{
							socket.Connect(iPAddress, ECMOCKMILON);
							KILALPCENIJ = socket;
							socket2?.Close();
							DOGJHBNDIAC = iPAddress.AddressFamily;
							FPPPIOHACKE = true;
							break;
						}
					}
					else if (iPAddress.AddressFamily == DOGJHBNDIAC)
					{
						GOKEFOCGEKO(new IPEndPoint(iPAddress, ECMOCKMILON));
						FPPPIOHACKE = true;
						break;
					}
				}
				catch (Exception ex2)
				{
					if (NDJFMKDGOBL(ex2))
					{
						throw;
					}
					ex = ex2;
				}
			}
		}
		catch (Exception ex3)
		{
			if (NDJFMKDGOBL(ex3))
			{
				throw;
			}
			ex = ex3;
		}
		finally
		{
			if (!FPPPIOHACKE)
			{
				socket?.Close();
				socket2?.Close();
				if (ex != null)
				{
					throw ex;
				}
				throw new SocketException(10057);
			}
		}
	}

	public int FOGEPEEBDCO(IAsyncResult FJBPDIFNOIL)
	{
		JKGGLOCIBEI();
		if (FJBPDIFNOIL == null)
		{
			throw new ArgumentNullException("asyncResult");
		}
		try
		{
			return INKIPKFGMIG.EndSend(FJBPDIFNOIL);
		}
		catch (ArgumentException)
		{
			return INKIPKFGMIG.EndSendTo(FJBPDIFNOIL);
		}
	}

	private static bool LMOPNLAGJPN(IPAddress IJFEJPCDBKJ)
	{
		if (IJFEJPCDBKJ == null)
		{
			return false;
		}
		if (IJFEJPCDBKJ.AddressFamily != AddressFamily.InterNetwork)
		{
			return false;
		}
		byte[] addressBytes = IJFEJPCDBKJ.GetAddressBytes();
		if (addressBytes.Length == 4 && addressBytes[0] == byte.MaxValue && addressBytes[1] == byte.MaxValue && addressBytes[2] == byte.MaxValue)
		{
			return addressBytes[3] == byte.MaxValue;
		}
		return false;
	}

	public void GOKEFOCGEKO(IPAddress GLOCAIMKKHM, int ECMOCKMILON)
	{
		JKGGLOCIBEI();
		if (GLOCAIMKKHM == null)
		{
			throw new ArgumentNullException("addr");
		}
		ANMGBCANAFA(ECMOCKMILON, "port");
		GOKEFOCGEKO(new IPEndPoint(GLOCAIMKKHM, ECMOCKMILON));
	}

	private static byte[] GFHNENPOHBI(IPAddress MAPDIGENBMH, IPAddress CHLIFAJCICM)
	{
		byte[] addressBytes = MAPDIGENBMH.GetAddressBytes();
		byte[] addressBytes2 = CHLIFAJCICM.GetAddressBytes();
		byte[] array = new byte[8];
		Buffer.BlockCopy(addressBytes, 0, array, 0, 4);
		Buffer.BlockCopy(addressBytes2, 0, array, 4, 4);
		return array;
	}

	public void Dispose()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		_ = 4;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	public void DCBCLOMGNNL(IPAddress MAPDIGENBMH)
	{
		JKGGLOCIBEI();
		if (MAPDIGENBMH == null)
		{
			throw new ArgumentNullException("multicastAddr");
		}
		if (MAPDIGENBMH.AddressFamily != DOGJHBNDIAC)
		{
			throw new ArgumentException("多播地址的地址族与当前 UdpClient 不匹配。", "multicastAddr");
		}
		if (DOGJHBNDIAC == AddressFamily.InterNetwork)
		{
			INKIPKFGMIG.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.DropMembership, GFHNENPOHBI(MAPDIGENBMH, IPAddress.Any));
		}
		else
		{
			INKIPKFGMIG.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.DropMembership, KDGGENJEHJF(MAPDIGENBMH, 0L));
		}
	}

	public void LIDAAFFBHCB(IPAddress MAPDIGENBMH, int IAJFONFOCKG)
	{
		JKGGLOCIBEI();
		if (MAPDIGENBMH == null)
		{
			throw new ArgumentNullException("multicastAddr");
		}
		if (IAJFONFOCKG < 0 || IAJFONFOCKG > 255)
		{
			throw new ArgumentOutOfRangeException("timeToLive");
		}
		LIDAAFFBHCB(MAPDIGENBMH);
		INKIPKFGMIG.SetSocketOption((DOGJHBNDIAC != AddressFamily.InterNetwork) ? SocketOptionLevel.IPv6 : SocketOptionLevel.IP, SocketOptionName.MulticastTimeToLive, IAJFONFOCKG);
	}

	protected virtual void FKBEHNIDJED(bool IHBJCAIGINM)
	{
		if (IHBJCAIGINM)
		{
			BOAIBIAOOEP();
			GC.SuppressFinalize(this);
		}
	}

	public GACPBLDEMOC(int ECMOCKMILON)
		: this(ECMOCKMILON, AddressFamily.InterNetwork)
	{
	}

	public int LOICCCNFFCA(byte[] MGGFHDEMHOM, int CBGJPGEAHKH, string NBKFAKDNDJG, int ECMOCKMILON)
	{
		JKGGLOCIBEI();
		if (MGGFHDEMHOM == null)
		{
			throw new ArgumentNullException("dgram");
		}
		OAHFGIDMJFP(MGGFHDEMHOM, CBGJPGEAHKH, "bytes");
		if (FPPPIOHACKE && (NBKFAKDNDJG != null || ECMOCKMILON != 0))
		{
			throw new InvalidOperationException("UdpClient 已连接，不能再向任意远程主机发送数据。请使用 Send(byte[], int)。");
		}
		if (NBKFAKDNDJG == null || ECMOCKMILON == 0)
		{
			return INKIPKFGMIG.Send(MGGFHDEMHOM, 0, CBGJPGEAHKH, SocketFlags.None);
		}
		ANMGBCANAFA(ECMOCKMILON, "port");
		IPAddress[] hostAddresses = Dns.GetHostAddresses(NBKFAKDNDJG);
		for (int i = 0; i < hostAddresses.Length; i++)
		{
			if (hostAddresses[i].AddressFamily == DOGJHBNDIAC)
			{
				AOAMNNCMEHB(hostAddresses[i]);
				return INKIPKFGMIG.SendTo(MGGFHDEMHOM, 0, CBGJPGEAHKH, SocketFlags.None, new IPEndPoint(hostAddresses[i], ECMOCKMILON));
			}
		}
		throw new ArgumentException("没有找到与当前 UdpClient 地址族兼容的远程地址。", "hostname");
	}

	public void GOKEFOCGEKO(IPEndPoint EGOOMCHELHO)
	{
		JKGGLOCIBEI();
		if (EGOOMCHELHO == null)
		{
			throw new ArgumentNullException("endPoint");
		}
		AOAMNNCMEHB(EGOOMCHELHO.Address);
		INKIPKFGMIG.Connect(EGOOMCHELHO);
		FPPPIOHACKE = true;
	}

	public GACPBLDEMOC(AddressFamily DNAAMMFMIOM)
	{
		FBEHIKHGJJG(DNAAMMFMIOM, "family");
		DOGJHBNDIAC = DNAAMMFMIOM;
		NMMFDBHGCCB();
	}

	public void KEMADMMKPIN(bool IKJOHEINOBO)
	{
		JKGGLOCIBEI();
		if (IKJOHEINOBO)
		{
			KILALPCENIJ.SetIPProtectionLevel(IPProtectionLevel.Unrestricted);
		}
		else
		{
			KILALPCENIJ.SetIPProtectionLevel(IPProtectionLevel.EdgeRestricted);
		}
	}

	public int LOICCCNFFCA(byte[] MGGFHDEMHOM, int CBGJPGEAHKH, IPEndPoint EGOOMCHELHO)
	{
		JKGGLOCIBEI();
		if (MGGFHDEMHOM == null)
		{
			throw new ArgumentNullException("dgram");
		}
		OAHFGIDMJFP(MGGFHDEMHOM, CBGJPGEAHKH, "bytes");
		if (FPPPIOHACKE && EGOOMCHELHO != null)
		{
			throw new InvalidOperationException("UdpClient 已连接，不能再向任意远程终结点发送数据。请使用 Send(byte[], int)。");
		}
		if (EGOOMCHELHO == null)
		{
			return INKIPKFGMIG.Send(MGGFHDEMHOM, 0, CBGJPGEAHKH, SocketFlags.None);
		}
		AOAMNNCMEHB(EGOOMCHELHO.Address);
		return INKIPKFGMIG.SendTo(MGGFHDEMHOM, 0, CBGJPGEAHKH, SocketFlags.None, EGOOMCHELHO);
	}

	public void LIDAAFFBHCB(IPAddress MAPDIGENBMH, IPAddress CHLIFAJCICM)
	{
		JKGGLOCIBEI();
		if (MAPDIGENBMH == null)
		{
			throw new ArgumentNullException("multicastAddr");
		}
		if (CHLIFAJCICM == null)
		{
			throw new ArgumentNullException("localAddress");
		}
		if (DOGJHBNDIAC != AddressFamily.InterNetwork)
		{
			throw new SocketException(10045);
		}
		INKIPKFGMIG.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership, GFHNENPOHBI(MAPDIGENBMH, CHLIFAJCICM));
	}

	public byte[] DLHJBFCONCO(IAsyncResult FJBPDIFNOIL, ref IPEndPoint EHNBCNLNNEF)
	{
		JKGGLOCIBEI();
		if (FJBPDIFNOIL == null)
		{
			throw new ArgumentNullException("asyncResult");
		}
		EndPoint endPoint = ((DOGJHBNDIAC != AddressFamily.InterNetwork) ? IIPJJMCDFHH(0) : DJLBFEHODOJ(0));
		int num = INKIPKFGMIG.EndReceiveFrom(FJBPDIFNOIL, ref endPoint);
		EHNBCNLNNEF = (IPEndPoint)endPoint;
		if (num < 65536)
		{
			byte[] array = new byte[num];
			Buffer.BlockCopy(EFOODHKBNHG, 0, array, 0, num);
			return array;
		}
		return EFOODHKBNHG;
	}

	private static bool NDJFMKDGOBL(Exception ACBCOICCOFJ)
	{
		if (!(ACBCOICCOFJ is OutOfMemoryException) && !(ACBCOICCOFJ is StackOverflowException) && !(ACBCOICCOFJ is AccessViolationException) && !(ACBCOICCOFJ is AppDomainUnloadedException))
		{
			return ACBCOICCOFJ is ThreadAbortException;
		}
		return true;
	}

	public IAsyncResult JFEJPMBHNPM(byte[] GMODPGAFPKB, int CBGJPGEAHKH, string NBKFAKDNDJG, int ECMOCKMILON, AsyncCallback JOLONKPALLO, object DCNCKLOKFJM)
	{
		JKGGLOCIBEI();
		if (GMODPGAFPKB == null)
		{
			throw new ArgumentNullException("datagram");
		}
		OAHFGIDMJFP(GMODPGAFPKB, CBGJPGEAHKH, "bytes");
		if (FPPPIOHACKE && (NBKFAKDNDJG != null || ECMOCKMILON != 0))
		{
			throw new InvalidOperationException("UdpClient 已连接，不能再向任意远程主机发送数据。请使用 BeginSend(byte[], int, AsyncCallback, object)。");
		}
		IPEndPoint iPEndPoint = null;
		if (NBKFAKDNDJG != null && ECMOCKMILON != 0)
		{
			ANMGBCANAFA(ECMOCKMILON, "port");
			IPAddress[] hostAddresses = Dns.GetHostAddresses(NBKFAKDNDJG);
			for (int i = 0; i < hostAddresses.Length; i++)
			{
				if (hostAddresses[i].AddressFamily == DOGJHBNDIAC)
				{
					iPEndPoint = new IPEndPoint(hostAddresses[i], ECMOCKMILON);
					break;
				}
			}
			if (iPEndPoint == null)
			{
				throw new ArgumentException("没有找到与当前 UdpClient 地址族兼容的远程地址。", "hostname");
			}
		}
		return JFEJPMBHNPM(GMODPGAFPKB, CBGJPGEAHKH, iPEndPoint, JOLONKPALLO, DCNCKLOKFJM);
	}
}
