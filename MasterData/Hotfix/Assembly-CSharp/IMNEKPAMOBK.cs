using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Google.Protobuf;
using LogEngine;
using UnityEngine;

internal sealed class IMNEKPAMOBK : global::MMAJNENNFBA<IMNEKPAMOBK>, KLJDCKDNBAN
{
	private sealed class BAAEAAKIDDF
	{
		private readonly Socket GKDADMNEEKH;

		private readonly object CJCNPNHPIMH;

		public Socket BBAPNGNAPKN => GKDADMNEEKH;

		public object CEGOMBCLFEM => CJCNPNHPIMH;

		public BAAEAAKIDDF(Socket HHPGDANNKOD, object LCHDHKPOFMB)
		{
			GKDADMNEEKH = HHPGDANNKOD;
			CJCNPNHPIMH = LCHDHKPOFMB;
		}
	}

	private sealed class KDLKEAGHPKG
	{
		private float PACKEBEDCKH;

		private int GBLIOHNKIFG;

		public float ENFPBKJLOEL
		{
			get
			{
				return PACKEBEDCKH;
			}
			set
			{
				PACKEBEDCKH = value;
			}
		}

		public int GFMHKFBCDBA
		{
			get
			{
				return GBLIOHNKIFG;
			}
			set
			{
				GBLIOHNKIFG = value;
			}
		}

		public void GGMBBFPLMHH(bool MBHKNBBJPCF)
		{
			if (MBHKNBBJPCF)
			{
				PACKEBEDCKH = 0f;
			}
			GBLIOHNKIFG = 0;
		}

		public KDLKEAGHPKG()
		{
			PACKEBEDCKH = 0f;
			GBLIOHNKIFG = 0;
		}
	}

	private class MDKGOFKPDDM
	{
		public Socket BBAPNGNAPKN;

		public byte[] KCGDBGCCECC;

		public int BGMEMBDDLLI;

		public int HKBOMMAKIHP;

		public void GGMBBFPLMHH()
		{
			BBAPNGNAPKN = null;
			KCGDBGCCECC = null;
			BGMEMBDDLLI = 0;
			HKBOMMAKIHP = 0;
		}

		public MDKGOFKPDDM()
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

	private abstract class EKIDPIGEHII : EMPGHOMAFPH, IDisposable
	{
		private const float HOCPNLIBOBC = 30f;

		private readonly string FLIMFFGBMFM;

		protected readonly Queue<NJEHENANDJI> AOKOFGELNEP;

		protected readonly global::MAPPBOJPBDK<NJEHENANDJI> DNFLHKCGHLL;

		protected readonly OJPIPNNBJPN CKPOFGGPFPD;

		protected LBBMFOKCMAD JEGKBLHCEFI;

		protected bool CMIKBDALGKE;

		protected float BOEEFCPGFKP;

		protected Socket GKDADMNEEKH;

		protected readonly CCHFLBGGFOC PNGPCLBJKAH;

		protected readonly LDEECJPMBEC GEGHBFAHIDN;

		protected readonly KDLKEAGHPKG EIHLMIMFHON;

		protected int HDCGAHNGCCB;

		protected int ALPNFDKOEAC;

		protected bool FPPPIOHACKE;

		private bool LOALNFOHCMF;

		protected bool HFKJCGIJGHG;

		protected MDKGOFKPDDM FHLOLJDDAPO;

		public Action<EKIDPIGEHII, object> ONKDODKCOBK;

		public Action<EKIDPIGEHII> DJHPBMLBHPA;

		public Action<EKIDPIGEHII, int> MBKGFHFPFBB;

		public Action<EKIDPIGEHII, JCHJBLLAAEN, SocketError, string> NMHEHEFLADO;

		public Action<EKIDPIGEHII, object> ADALPDGMDDD;

		public string MOLMKCBPIAH => FLIMFFGBMFM;

		public Socket BBAPNGNAPKN => GKDADMNEEKH;

		public bool AIMHFOIHCMM
		{
			get
			{
				if (GKDADMNEEKH != null)
				{
					return GKDADMNEEKH.Connected;
				}
				return false;
			}
		}

		public abstract EGBMLAMKGJF IKBPJAJNHGD { get; }

		public LBBMFOKCMAD MOIJADKMEIH => JEGKBLHCEFI;

		public int CLPJJAGAIME => AOKOFGELNEP.Count;

		public int CNDKFIILKEG => HDCGAHNGCCB;

		public int HOKCLADADBC => DNFLHKCGHLL.BCGFPADDGJM + (GEGHBFAHIDN?.OCMKAPCLIGD() ?? 0);

		public int GBFKBFAECPA => ALPNFDKOEAC;

		public bool ACMDMNACCPF
		{
			get
			{
				return CMIKBDALGKE;
			}
			set
			{
				CMIKBDALGKE = value;
			}
		}

		public int GFMHKFBCDBA => EIHLMIMFHON.GFMHKFBCDBA;

		public float HLBJPKDFBJB
		{
			get
			{
				return BOEEFCPGFKP;
			}
			set
			{
				BOEEFCPGFKP = value;
			}
		}

		public float ENFPBKJLOEL => EIHLMIMFHON.ENFPBKJLOEL;

		public virtual void GOKEFOCGEKO(IPAddress ALDGCKLHKJK, int ECMOCKMILON, object LCHDHKPOFMB)
		{
			if (GKDADMNEEKH != null)
			{
				ENGADFKMDHK();
				GKDADMNEEKH = null;
			}
			if (ALDGCKLHKJK == null)
			{
				NMHEHEFLADO?.Invoke(this, JCHJBLLAAEN.ConnectError, SocketError.Success, "IpAddress Error");
				return;
			}
			switch (ALDGCKLHKJK.AddressFamily)
			{
			case AddressFamily.InterNetwork:
				JEGKBLHCEFI = LBBMFOKCMAD.IPv4;
				break;
			case AddressFamily.InterNetworkV6:
				JEGKBLHCEFI = LBBMFOKCMAD.IPv6;
				break;
			default:
			{
				string text = $"Not supported address family '{ALDGCKLHKJK.AddressFamily}'.";
				if (NMHEHEFLADO != null)
				{
					NMHEHEFLADO(this, JCHJBLLAAEN.AddressFamilyError, SocketError.Success, text);
					return;
				}
				throw new Exception(text);
			}
			}
			HFKJCGIJGHG = false;
			PNGPCLBJKAH.GGMBBFPLMHH();
			GEGHBFAHIDN.GGMBBFPLMHH();
			FHLOLJDDAPO?.GGMBBFPLMHH();
		}

		protected void CFEHGNOMOJC(float AANEOANGHGB)
		{
			if (!(BOEEFCPGFKP > 0f))
			{
				return;
			}
			bool flag = false;
			int num = 0;
			lock (EIHLMIMFHON)
			{
				if (GKDADMNEEKH == null || !FPPPIOHACKE)
				{
					return;
				}
				EIHLMIMFHON.ENFPBKJLOEL += AANEOANGHGB;
				if (EIHLMIMFHON.ENFPBKJLOEL >= BOEEFCPGFKP)
				{
					flag = true;
					num = EIHLMIMFHON.GFMHKFBCDBA;
					EIHLMIMFHON.ENFPBKJLOEL = 0f;
					EIHLMIMFHON.GFMHKFBCDBA++;
				}
			}
			if (flag && CKPOFGGPFPD.NHDMLEICHJH() && num > 0 && MBKGFHFPFBB != null)
			{
				MBKGFHFPFBB(this, num);
			}
		}

		public void CDAEAHCKCOP(EventHandler<NJEHENANDJI> BKAAJALFCPE)
		{
			DNFLHKCGHLL.CDAEAHCKCOP(BKAAJALFCPE);
		}

		public void GOKEFOCGEKO(IPAddress ALDGCKLHKJK, int ECMOCKMILON)
		{
			GOKEFOCGEKO(ALDGCKLHKJK, ECMOCKMILON, null);
		}

		public EKIDPIGEHII(string LOFOELMBDBM, OJPIPNNBJPN CIMGGGIIILF)
		{
			FLIMFFGBMFM = LOFOELMBDBM ?? string.Empty;
			AOKOFGELNEP = new Queue<NJEHENANDJI>();
			DNFLHKCGHLL = new global::MAPPBOJPBDK<NJEHENANDJI>(DIJKNNNLPCI.Default);
			CKPOFGGPFPD = CIMGGGIIILF;
			JEGKBLHCEFI = LBBMFOKCMAD.Unknown;
			CMIKBDALGKE = false;
			BOEEFCPGFKP = 30f;
			GKDADMNEEKH = null;
			PNGPCLBJKAH = new CCHFLBGGFOC();
			GEGHBFAHIDN = new LDEECJPMBEC();
			EIHLMIMFHON = new KDLKEAGHPKG();
			HDCGAHNGCCB = 0;
			ALPNFDKOEAC = 0;
			FPPPIOHACKE = false;
			LOALNFOHCMF = false;
			HFKJCGIJGHG = false;
			ONKDODKCOBK = null;
			DJHPBMLBHPA = null;
			MBKGFHFPFBB = null;
			NMHEHEFLADO = null;
			ADALPDGMDDD = null;
			CIMGGGIIILF.NPDMGKJOMDO(this);
			GEGHBFAHIDN.NCLBNALCAPE(CIMGGGIIILF.CHIPLPAIEIK());
		}

		private void IMFHJAPNPDF()
		{
			Queue<NJEHENANDJI> queue = GEGHBFAHIDN.GCDPOPNDBHL();
			if (queue == null)
			{
				return;
			}
			foreach (NJEHENANDJI item in queue)
			{
				DNFLHKCGHLL.MGKGKLHBNBM(this, item);
			}
			DNFLHKCGHLL.Update(0f, 0f);
		}

		protected virtual bool KCEDGOOGKHK()
		{
			lock (EIHLMIMFHON)
			{
				EIHLMIMFHON.GGMBBFPLMHH(CMIKBDALGKE);
			}
			return true;
		}

		private void FKBEHNIDJED(bool IHBJCAIGINM)
		{
			if (!LOALNFOHCMF)
			{
				if (IHBJCAIGINM)
				{
					ENGADFKMDHK();
					HFKJCGIJGHG = false;
					FHLOLJDDAPO?.GGMBBFPLMHH();
					PNGPCLBJKAH.Dispose();
					GEGHBFAHIDN.Dispose();
				}
				LOALNFOHCMF = true;
			}
		}

		public void PDOFDHDHOMD(JFFGIDKLPOF BKAAJALFCPE)
		{
			if (BKAAJALFCPE == null)
			{
				throw new Exception("Packet handler is invalid.");
			}
			DNFLHKCGHLL.EEIPOPIDPGA(BKAAJALFCPE.BJHIGAPDGBP, BKAAJALFCPE.CINCEPAENNM);
		}

		public void Dispose()
		{
			FKBEHNIDJED(IHBJCAIGINM: true);
			GC.SuppressFinalize(this);
		}

		public virtual void Update(float LPEDLCHNPJK, float AANEOANGHGB)
		{
			if (GKDADMNEEKH == null || !FPPPIOHACKE)
			{
				IMFHJAPNPDF();
				return;
			}
			IMFHJAPNPDF();
			KGAIDEBFIOH();
			CFEHGNOMOJC(AANEOANGHGB);
		}

		public void ENGADFKMDHK()
		{
			lock (this)
			{
				if (GKDADMNEEKH == null)
				{
					return;
				}
				FPPPIOHACKE = false;
				try
				{
					GKDADMNEEKH.Shutdown(SocketShutdown.Both);
				}
				catch
				{
				}
				finally
				{
					GKDADMNEEKH.Close();
					GKDADMNEEKH = null;
					if (DJHPBMLBHPA != null)
					{
						DJHPBMLBHPA(this);
					}
				}
				HDCGAHNGCCB = 0;
				ALPNFDKOEAC = 0;
				AOKOFGELNEP.Clear();
				DNFLHKCGHLL.NIJCKENBIHJ();
				HFKJCGIJGHG = false;
				FHLOLJDDAPO.GGMBBFPLMHH();
				PNGPCLBJKAH.GGMBBFPLMHH();
				GEGHBFAHIDN.GGMBBFPLMHH();
				lock (EIHLMIMFHON)
				{
					EIHLMIMFHON.GGMBBFPLMHH(MBHKNBBJPCF: true);
				}
			}
		}

		public void LOICCCNFFCA<T>(T IPPKNICKMLE) where T : NJEHENANDJI
		{
			if (GKDADMNEEKH == null)
			{
				string text = "You must connect first.";
				if (NMHEHEFLADO == null)
				{
					throw new Exception(text);
				}
				NMHEHEFLADO(this, JCHJBLLAAEN.BeforeSendError, SocketError.Success, text);
			}
			else if (!FPPPIOHACKE)
			{
				string text2 = "Socket is not active.";
				if (NMHEHEFLADO == null)
				{
					throw new Exception(text2);
				}
				NMHEHEFLADO(this, JCHJBLLAAEN.BeforeSendError, SocketError.Success, text2);
			}
			else if (IPPKNICKMLE == null)
			{
				string text3 = "Packet is invalid.";
				if (NMHEHEFLADO == null)
				{
					throw new Exception(text3);
				}
				NMHEHEFLADO(this, JCHJBLLAAEN.BeforeSendError, SocketError.Success, text3);
			}
			else
			{
				AOKOFGELNEP.Enqueue(IPPKNICKMLE);
			}
		}

		protected virtual bool KGAIDEBFIOH()
		{
			if (AOKOFGELNEP.Count == 0)
			{
				return false;
			}
			PNGPCLBJKAH.AOGOEFPDBGL(AOKOFGELNEP);
			AOKOFGELNEP.Clear();
			return true;
		}

		public void GCOIBHGFMOC()
		{
			HFKJCGIJGHG = false;
			FHLOLJDDAPO?.GGMBBFPLMHH();
			PNGPCLBJKAH?.Dispose();
			GEGHBFAHIDN?.Dispose();
			Dispose();
		}

		public virtual void KDJGOAOGOLM()
		{
			ENGADFKMDHK();
			DNFLHKCGHLL.KDJGOAOGOLM();
			CKPOFGGPFPD.KDJGOAOGOLM();
		}
	}

	private sealed class LDEECJPMBEC : IDisposable
	{
		private readonly object FGBHNKPJHMG = new object();

		private readonly object NBGBFMAHPGP = new object();

		private const int MELENPBHLJA = 65536;

		private const int LPKMPGKDIPF = 1024;

		private MemoryStream HOAAJBMBNMO;

		private LDMMIEKMDGK MCAJFOGGLAO;

		private bool LOALNFOHCMF;

		private byte[] DAOMEIPIAHK;

		private byte[] GMHPKNIIFCB;

		private int AHGBIPKLJPD;

		private Queue<NJEHENANDJI> JKCOGIOOFHO = new Queue<NJEHENANDJI>(20);

		private ConcurrentQueue<NJEHENANDJI> DGMJGGDHCGJ = new ConcurrentQueue<NJEHENANDJI>();

		private byte[] IKICPLIBKBK;

		private static Dictionary<ushort, Type> OGIFECGFOID = new Dictionary<ushort, Type>();

		private bool IJGLKJPONFC;

		private CancellationTokenSource DHMIKGOMCNN;

		private int LMJHAFIJBIC
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public void GGMBBFPLMHH()
		{
			DHMIKGOMCNN?.Cancel();
			lock (FGBHNKPJHMG)
			{
				HOAAJBMBNMO.Position = 0L;
				HOAAJBMBNMO.SetLength(0L);
				MCAJFOGGLAO = null;
				AHGBIPKLJPD = 0;
				JKCOGIOOFHO.Clear();
				while (DGMJGGDHCGJ.Count > 0)
				{
					DGMJGGDHCGJ.TryDequeue(out var _);
				}
			}
		}

		private void LNKJDBCHFDA()
		{
			long position = HOAAJBMBNMO.Position;
			HOAAJBMBNMO.Position = HOAAJBMBNMO.Length;
			HOAAJBMBNMO.Write(GMHPKNIIFCB, 0, AHGBIPKLJPD);
			HOAAJBMBNMO.Position = position;
			AHGBIPKLJPD = 0;
		}

		private void FBNNBMKFNKD(object BPNAMLNEDMJ)
		{
			IJGLKJPONFC = true;
			CancellationToken cancellationToken = (CancellationToken)BPNAMLNEDMJ;
			lock (FGBHNKPJHMG)
			{
				while (true)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						IJGLKJPONFC = false;
						return;
					}
					try
					{
						if (MCAJFOGGLAO != null)
						{
							if (HOAAJBMBNMO.Length - HOAAJBMBNMO.Position >= MCAJFOGGLAO.HLIFPALGFEL)
							{
								NJEHENANDJI item = JEFBMHMCHKL(MCAJFOGGLAO, HOAAJBMBNMO);
								DGMJGGDHCGJ.Enqueue(item);
								MCAJFOGGLAO = null;
								if (HOAAJBMBNMO.Position != HOAAJBMBNMO.Length)
								{
									continue;
								}
								HOAAJBMBNMO.Position = 0L;
								HOAAJBMBNMO.SetLength(0L);
							}
						}
						else if (HOAAJBMBNMO.Length - HOAAJBMBNMO.Position >= LMJHAFIJBIC)
						{
							MCAJFOGGLAO = JHDCFOLJPEO(HOAAJBMBNMO);
							continue;
						}
					}
					catch (Exception arg)
					{
						Debug.LogError($" --------> Deserialize Error {arg}");
						HOAAJBMBNMO.Position = 0L;
						HOAAJBMBNMO.SetLength(0L);
					}
					break;
				}
			}
			bool flag = false;
			lock (NBGBFMAHPGP)
			{
				if (AHGBIPKLJPD > 0)
				{
					LNKJDBCHFDA();
					flag = true;
				}
				else
				{
					IJGLKJPONFC = false;
				}
			}
			if (flag)
			{
				FBNNBMKFNKD(BPNAMLNEDMJ);
			}
		}

		public void Dispose()
		{
			DHMIKGOMCNN?.Cancel();
			lock (FGBHNKPJHMG)
			{
				if (!LOALNFOHCMF)
				{
					HOAAJBMBNMO.Dispose();
					MCAJFOGGLAO = null;
					JKCOGIOOFHO.Clear();
					LOALNFOHCMF = true;
					AHGBIPKLJPD = 0;
					while (DGMJGGDHCGJ.Count > 0)
					{
						DGMJGGDHCGJ.TryDequeue(out var _);
					}
				}
			}
		}

		public Queue<NJEHENANDJI> GCDPOPNDBHL()
		{
			JKCOGIOOFHO.Clear();
			if (DGMJGGDHCGJ.Count == 0)
			{
				return null;
			}
			while (DGMJGGDHCGJ.Count > 0)
			{
				if (DGMJGGDHCGJ.TryDequeue(out var result))
				{
					JKCOGIOOFHO.Enqueue(result);
				}
			}
			return JKCOGIOOFHO;
		}

		private LDMMIEKMDGK JHDCFOLJPEO(Stream IMJEPJKHLDA)
		{
			return new FBNAEKLJNDN(IMJEPJKHLDA);
		}

		public void CPFBMAEILCN(byte[] CBGJPGEAHKH, int JKGKBGCPPDN)
		{
			lock (NBGBFMAHPGP)
			{
				if (JKGKBGCPPDN + AHGBIPKLJPD > GMHPKNIIFCB.Length)
				{
					HBCFMNMEBBK(JKGKBGCPPDN + AHGBIPKLJPD);
				}
				for (int i = 0; i < JKGKBGCPPDN; i++)
				{
					GMHPKNIIFCB[AHGBIPKLJPD + i] = CBGJPGEAHKH[i];
				}
				AHGBIPKLJPD += JKGKBGCPPDN;
				if (!IJGLKJPONFC)
				{
					IJGLKJPONFC = true;
					LNKJDBCHFDA();
					DHMIKGOMCNN = new CancellationTokenSource();
					ThreadPool.QueueUserWorkItem(FBNNBMKFNKD, DHMIKGOMCNN.Token);
				}
			}
		}

		public byte[] NEJMMHMAENF()
		{
			return DAOMEIPIAHK;
		}

		public void NCLBNALCAPE(Dictionary<ushort, Type> PCNFNPAEJFK)
		{
			OGIFECGFOID = PCNFNPAEJFK;
		}

		public int OCMKAPCLIGD()
		{
			if (IJGLKJPONFC)
			{
				return 1;
			}
			if (AHGBIPKLJPD > 0)
			{
				return 1;
			}
			if (HOAAJBMBNMO.Position != HOAAJBMBNMO.Length)
			{
				return 1;
			}
			return DGMJGGDHCGJ.Count;
		}

		private void HBCFMNMEBBK(int JHIKIJJLLOP)
		{
			int num;
			for (num = GMHPKNIIFCB.Length; num < JHIKIJJLLOP; num *= 2)
			{
			}
			byte[] array = new byte[num];
			Array.Copy(GMHPKNIIFCB, 0, array, 0, AHGBIPKLJPD);
			GMHPKNIIFCB = array;
		}

		public LDEECJPMBEC()
		{
			HOAAJBMBNMO = new MemoryStream(65536);
			GMHPKNIIFCB = new byte[65536];
			IKICPLIBKBK = new byte[65536];
			DAOMEIPIAHK = new byte[1024];
			MCAJFOGGLAO = null;
			LOALNFOHCMF = false;
		}

		private NJEHENANDJI JEFBMHMCHKL(LDMMIEKMDGK DBCLIMBHOGG, Stream IMJEPJKHLDA)
		{
			FPLJGFNBPOI fPLJGFNBPOI = global::CBJBMMNFNCJ<FPLJGFNBPOI>.BPNNBLKPKGL();
			FBNAEKLJNDN obj = (DBCLIMBHOGG as FBNAEKLJNDN) ?? throw new Exception("packetHeader must be MainMessagePacketHeader");
			int num = obj.HLIFPALGFEL;
			int num2 = IMJEPJKHLDA.Read(IKICPLIBKBK, 0, num);
			if (num2 != num)
			{
				throw new Exception($"Read PacketHeader Length less than PackageLength, desired {num} byte ,but read {num2} byte");
			}
			int num3 = 0;
			ushort eOEOODJGNGC = obj.JDIBHADACCL;
			do
			{
				ushort num4 = BitConverter.ToUInt16(IKICPLIBKBK, num3);
				num3 += 2;
				ushort num5 = BitConverter.ToUInt16(IKICPLIBKBK, num3);
				num3 += 2;
				OGIFECGFOID.TryGetValue(num4, out var value);
				if (value != null)
				{
					IMessage message = (IMessage)Activator.CreateInstance(value);
					message.MergeFrom(IKICPLIBKBK, num3, num5);
					num3 += num5;
					fPLJGFNBPOI.GJHBENFIHGD(message);
				}
				else
				{
					LoggerHelper.Error($"未反序列化的MSG_ID:{(AFKDMDMGOAJ)num4} Length:{num5}");
				}
			}
			while (num3 < num);
			fPLJGFNBPOI.PBILDFFHPAC(eOEOODJGNGC);
			return fPLJGFNBPOI;
		}
	}

	private sealed class KDLBMKNIFCI : IDisposable
	{
		private const int MELENPBHLJA = 65536;

		private MemoryStream HOAAJBMBNMO;

		private bool LOALNFOHCMF;

		public MemoryStream HEDJNCAKJNB => HOAAJBMBNMO;

		public void Dispose()
		{
			FKBEHNIDJED(IHBJCAIGINM: true);
			GC.SuppressFinalize(this);
		}

		public KDLBMKNIFCI()
		{
			HOAAJBMBNMO = new MemoryStream(65536);
			LOALNFOHCMF = false;
		}

		public void GGMBBFPLMHH()
		{
			HOAAJBMBNMO.Position = 0L;
			HOAAJBMBNMO.SetLength(0L);
		}

		private void FKBEHNIDJED(bool IHBJCAIGINM)
		{
			if (!LOALNFOHCMF)
			{
				if (IHBJCAIGINM && HOAAJBMBNMO != null)
				{
					HOAAJBMBNMO.Dispose();
					HOAAJBMBNMO = null;
				}
				LOALNFOHCMF = true;
			}
		}
	}

	private sealed class CCHFLBGGFOC : IDisposable
	{
		private Queue<NJEHENANDJI> HFDALBPMHMJ;

		private Queue<NJEHENANDJI> LCOCBFJEIGJ;

		private MemoryStream PIDMCLKDIJL;

		private readonly object BIPMCMDCGKG = new object();

		private readonly object BJBFNLIMMBL = new object();

		private readonly object NAMFMIMFPPL = new object();

		private string JLMHPJBHEAE = string.Empty;

		private const int MELENPBHLJA = 1024;

		private bool LOALNFOHCMF;

		private bool OHMGDAECBFN;

		private byte[] DIGCPJIMPCG;

		private byte[] EHGMCCMGGHC;

		private long CMHFBCLEPIL;

		private EIIJGCDBNDI JEJAEHCACIK;

		private CancellationTokenSource DHMIKGOMCNN;

		public void AOGOEFPDBGL(Queue<NJEHENANDJI> LEJEBCPFLGF)
		{
			lock (BJBFNLIMMBL)
			{
				foreach (NJEHENANDJI item in LEJEBCPFLGF)
				{
					HFDALBPMHMJ.Enqueue(item);
				}
				if (!OHMGDAECBFN)
				{
					OHMGDAECBFN = true;
					KAODFHIDMDO();
					DHMIKGOMCNN = new CancellationTokenSource();
					ThreadPool.QueueUserWorkItem(BCACFCLBIBI, DHMIKGOMCNN.Token);
				}
			}
		}

		public void Dispose()
		{
			if (DHMIKGOMCNN != null)
			{
				DHMIKGOMCNN.Cancel();
			}
			lock (BIPMCMDCGKG)
			{
				if (!LOALNFOHCMF)
				{
					PIDMCLKDIJL.Position = 0L;
					PIDMCLKDIJL.SetLength(0L);
					PIDMCLKDIJL.Dispose();
					HFDALBPMHMJ.Clear();
					LOALNFOHCMF = true;
					CMHFBCLEPIL = 0L;
					OHMGDAECBFN = false;
					HFDALBPMHMJ.Clear();
					LCOCBFJEIGJ.Clear();
					JEJAEHCACIK.MLLJGOONJAF();
				}
			}
		}

		public void GGMBBFPLMHH()
		{
			if (DHMIKGOMCNN != null)
			{
				DHMIKGOMCNN.Cancel();
			}
			lock (BIPMCMDCGKG)
			{
				PIDMCLKDIJL.Position = 0L;
				PIDMCLKDIJL.SetLength(0L);
				CMHFBCLEPIL = 0L;
				OHMGDAECBFN = false;
				HFDALBPMHMJ.Clear();
				LCOCBFJEIGJ.Clear();
				JEJAEHCACIK.MLLJGOONJAF();
			}
		}

		public CCHFLBGGFOC()
		{
			LOALNFOHCMF = false;
			HFDALBPMHMJ = new Queue<NJEHENANDJI>(20);
			LCOCBFJEIGJ = new Queue<NJEHENANDJI>(20);
			PIDMCLKDIJL = new MemoryStream(1024);
			DIGCPJIMPCG = new byte[1024];
			JEJAEHCACIK = new EIIJGCDBNDI(65536);
			EHGMCCMGGHC = new byte[1024];
			CMHFBCLEPIL = 0L;
			OHMGDAECBFN = false;
		}

		private void BCACFCLBIBI(object BPNAMLNEDMJ)
		{
			CancellationToken cancellationToken = (CancellationToken)BPNAMLNEDMJ;
			OHMGDAECBFN = true;
			lock (BIPMCMDCGKG)
			{
				foreach (NJEHENANDJI item in LCOCBFJEIGJ)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						OHMGDAECBFN = false;
						return;
					}
					if (item is KIONAMLKAFB { FDGEILFLDCM: var message } kIONAMLKAFB && message is DJNHOCIIBMF hBCFHOLICIK)
					{
						PKDDGJNMOMK.KFHFGALLIDK(kIONAMLKAFB.JDIBHADACCL, hBCFHOLICIK, message, JLMHPJBHEAE, PIDMCLKDIJL);
					}
				}
				LCOCBFJEIGJ.Clear();
				lock (NAMFMIMFPPL)
				{
					long length = PIDMCLKDIJL.Length;
					byte[] buffer = PIDMCLKDIJL.GetBuffer();
					if (CMHFBCLEPIL + length > DIGCPJIMPCG.Length)
					{
						EPNFMIFFEPB(CMHFBCLEPIL + length);
					}
					for (int i = 0; i < length; i++)
					{
						DIGCPJIMPCG[i + CMHFBCLEPIL] = buffer[i];
					}
					CMHFBCLEPIL += PIDMCLKDIJL.Length;
				}
				PIDMCLKDIJL.SetLength(0L);
				PIDMCLKDIJL.Position = 0L;
			}
			lock (BJBFNLIMMBL)
			{
				if (HFDALBPMHMJ.Count > 0)
				{
					KAODFHIDMDO();
				}
				else
				{
					OHMGDAECBFN = false;
				}
			}
			if (LCOCBFJEIGJ.Count > 0)
			{
				BCACFCLBIBI(BPNAMLNEDMJ);
			}
		}

		public byte[] MEGDBLFFCMA(out long JKGKBGCPPDN)
		{
			if (CMHFBCLEPIL != 0L)
			{
				lock (NAMFMIMFPPL)
				{
					long num = JEJAEHCACIK.PEAIFHKADGH();
					if (num >= CMHFBCLEPIL)
					{
						JEJAEHCACIK.KKOFLOEDLCF(DIGCPJIMPCG, 0, (int)CMHFBCLEPIL);
						CMHFBCLEPIL = 0L;
					}
					else
					{
						JEJAEHCACIK.KKOFLOEDLCF(DIGCPJIMPCG, 0, (int)num);
						for (int i = 0; i < CMHFBCLEPIL - num; i++)
						{
							DIGCPJIMPCG[i] = DIGCPJIMPCG[i + num];
						}
						CMHFBCLEPIL -= num;
					}
				}
			}
			JKGKBGCPPDN = JEJAEHCACIK.DIIELFEDCEA(EHGMCCMGGHC, 0, EHGMCCMGGHC.Length);
			return EHGMCCMGGHC;
		}

		private void KAODFHIDMDO()
		{
			Queue<NJEHENANDJI> lCOCBFJEIGJ = LCOCBFJEIGJ;
			LCOCBFJEIGJ = HFDALBPMHMJ;
			HFDALBPMHMJ = lCOCBFJEIGJ;
		}

		private void EPNFMIFFEPB(long JHIKIJJLLOP)
		{
			long num;
			for (num = DIGCPJIMPCG.Length; num < JHIKIJJLLOP; num *= 2)
			{
			}
			byte[] array = new byte[num];
			Array.Copy(DIGCPJIMPCG, 0L, array, 0L, CMHFBCLEPIL);
			DIGCPJIMPCG = array;
		}
	}

	private sealed class GLHPFGLEDKC : EKIDPIGEHII
	{
		private readonly AsyncCallback HIEKFCBPNFK;

		private readonly AsyncCallback NGAJPPMMEKK;

		private readonly AsyncCallback GENLGCAOIJK;

		public override EGBMLAMKGJF IKBPJAJNHGD
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public override void GOKEFOCGEKO(IPAddress ALDGCKLHKJK, int ECMOCKMILON, object LCHDHKPOFMB)
		{
			base.GOKEFOCGEKO(ALDGCKLHKJK, ECMOCKMILON, LCHDHKPOFMB);
			if (ALDGCKLHKJK != null)
			{
				GKDADMNEEKH = new Socket(ALDGCKLHKJK.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				if (GKDADMNEEKH == null)
				{
					string bOCLDIAIIEM = "Initialize network channel failure.";
					OPFKMPPGKHE(JCHJBLLAAEN.SocketError, SocketError.Success, bOCLDIAIIEM);
				}
				else
				{
					CKPOFGGPFPD.OEHDJEFELML();
					BPOHJLGHPOJ(ALDGCKLHKJK, ECMOCKMILON, LCHDHKPOFMB);
				}
			}
		}

		private void OPFKMPPGKHE(JCHJBLLAAEN JENJHNLHGFO, SocketError IKCGDGCKGAI, string BOCLDIAIIEM)
		{
			FPPPIOHACKE = false;
			if (NMHEHEFLADO != null)
			{
				NMHEHEFLADO(this, JENJHNLHGFO, IKCGDGCKGAI, BOCLDIAIIEM);
			}
		}

		private void JCFDFAPAGLN()
		{
			try
			{
				byte[] array = PNGPCLBJKAH.MEGDBLFFCMA(out var JKGKBGCPPDN);
				if (JKGKBGCPPDN > 0)
				{
					HFKJCGIJGHG = true;
					FHLOLJDDAPO.BBAPNGNAPKN = GKDADMNEEKH;
					FHLOLJDDAPO.KCGDBGCCECC = array;
					FHLOLJDDAPO.BGMEMBDDLLI = (int)JKGKBGCPPDN;
					FHLOLJDDAPO.HKBOMMAKIHP = 0;
					GKDADMNEEKH.BeginSend(array, 0, (int)JKGKBGCPPDN, SocketFlags.None, NGAJPPMMEKK, FHLOLJDDAPO);
				}
				else
				{
					HFKJCGIJGHG = false;
				}
			}
			catch (Exception ex)
			{
				HFKJCGIJGHG = false;
				SocketException ex2 = ex as SocketException;
				LoggerHelper.Info(" NetworkSend SendError  " + ex2.Message);
				OPFKMPPGKHE(JCHJBLLAAEN.SendError, ex2?.SocketErrorCode ?? SocketError.Success, ex.ToString());
			}
		}

		private void GHCKCEEIDIO()
		{
			try
			{
				GKDADMNEEKH?.BeginReceive(GEGHBFAHIDN.NEJMMHMAENF(), 0, GEGHBFAHIDN.NEJMMHMAENF().Length, SocketFlags.None, GENLGCAOIJK, GKDADMNEEKH);
			}
			catch (Exception ex)
			{
				SocketException ex2 = ex as SocketException;
				LoggerHelper.Error("  BeginReceiveAync NetworkError ReceiveError  ErrorMsg " + ex2.Message + " ErrorCode : " + ex2.ErrorCode);
				OPFKMPPGKHE(JCHJBLLAAEN.ReceiveError, ex2?.SocketErrorCode ?? SocketError.Success, ex.ToString());
			}
		}

		private void JEJPBGGCGDA(IAsyncResult DENNCCCJDAC)
		{
			MDKGOFKPDDM mDKGOFKPDDM = (MDKGOFKPDDM)DENNCCCJDAC.AsyncState;
			Socket bBAPNGNAPKN = mDKGOFKPDDM.BBAPNGNAPKN;
			if (!bBAPNGNAPKN.Connected)
			{
				HFKJCGIJGHG = false;
				return;
			}
			try
			{
				int num = (mDKGOFKPDDM.HKBOMMAKIHP = bBAPNGNAPKN.EndSend(DENNCCCJDAC) + mDKGOFKPDDM.HKBOMMAKIHP);
				if (num < mDKGOFKPDDM.BGMEMBDDLLI)
				{
					LoggerHelper.Info($" Socket Send Not Completion: FullSize {mDKGOFKPDDM.BGMEMBDDLLI}  SendSize {num}");
					bBAPNGNAPKN.BeginSend(mDKGOFKPDDM.KCGDBGCCECC, num, mDKGOFKPDDM.BGMEMBDDLLI - num, SocketFlags.None, NGAJPPMMEKK, mDKGOFKPDDM);
					return;
				}
				HFKJCGIJGHG = false;
			}
			catch (Exception ex)
			{
				HFKJCGIJGHG = false;
				SocketException ex2 = ex as SocketException;
				LoggerHelper.Info(" NetworkSend SendCallBackError  " + ex2.Message);
				OPFKMPPGKHE(JCHJBLLAAEN.SendError, ex2?.SocketErrorCode ?? SocketError.Success, ex.ToString());
				return;
			}
			HDCGAHNGCCB++;
		}

		private void BPOHJLGHPOJ(IPAddress ALDGCKLHKJK, int ECMOCKMILON, object LCHDHKPOFMB)
		{
			try
			{
				GKDADMNEEKH.BeginConnect(ALDGCKLHKJK, ECMOCKMILON, HIEKFCBPNFK, new BAAEAAKIDDF(GKDADMNEEKH, LCHDHKPOFMB));
			}
			catch (Exception ex)
			{
				OPFKMPPGKHE(JCHJBLLAAEN.ConnectError, (ex as SocketException)?.SocketErrorCode ?? SocketError.Success, ex.ToString());
			}
		}

		public GLHPFGLEDKC(string LOFOELMBDBM, OJPIPNNBJPN CIMGGGIIILF)
			: base(LOFOELMBDBM, CIMGGGIIILF)
		{
			HIEKFCBPNFK = JFGMALFOAIM;
			NGAJPPMMEKK = JEJPBGGCGDA;
			GENLGCAOIJK = BHHBNFGCHEJ;
			HFKJCGIJGHG = false;
			FHLOLJDDAPO = new MDKGOFKPDDM();
		}

		private void BHHBNFGCHEJ(IAsyncResult DENNCCCJDAC)
		{
			Socket socket = (Socket)DENNCCCJDAC.AsyncState;
			if (!socket.Connected)
			{
				return;
			}
			int num = 0;
			try
			{
				num = socket.EndReceive(DENNCCCJDAC);
			}
			catch (Exception ex)
			{
				SocketException ex2 = ex as SocketException;
				LoggerHelper.Error(" ReceiveCallBack  NetworkError ReceiveError " + ex2.Message + " ErrorCode " + ex2.ErrorCode);
				OPFKMPPGKHE(JCHJBLLAAEN.ReceiveError, ex2?.SocketErrorCode ?? SocketError.Success, ex.ToString());
				return;
			}
			if (num <= 0)
			{
				LoggerHelper.Error("  NetworkError ReceiveError  byteReceive: " + num);
				OPFKMPPGKHE(JCHJBLLAAEN.ReceiveError, SocketError.SocketError, SocketError.SocketError.ToString());
				return;
			}
			GEGHBFAHIDN.CPFBMAEILCN(GEGHBFAHIDN.NEJMMHMAENF(), num);
			GHCKCEEIDIO();
			lock (EIHLMIMFHON)
			{
				EIHLMIMFHON.GGMBBFPLMHH(CMIKBDALGKE);
			}
		}

		protected override bool KGAIDEBFIOH()
		{
			base.KGAIDEBFIOH();
			if (!HFKJCGIJGHG)
			{
				JCFDFAPAGLN();
			}
			return true;
		}

		private void JFGMALFOAIM(IAsyncResult DENNCCCJDAC)
		{
			BAAEAAKIDDF bAAEAAKIDDF = (BAAEAAKIDDF)DENNCCCJDAC.AsyncState;
			try
			{
				bAAEAAKIDDF.BBAPNGNAPKN.EndConnect(DENNCCCJDAC);
			}
			catch (ObjectDisposedException)
			{
				return;
			}
			catch (Exception ex2)
			{
				OPFKMPPGKHE(JCHJBLLAAEN.ConnectError, (ex2 as SocketException)?.SocketErrorCode ?? SocketError.Success, ex2.ToString());
				return;
			}
			HDCGAHNGCCB = 0;
			ALPNFDKOEAC = 0;
			AOKOFGELNEP.Clear();
			DNFLHKCGHLL.NIJCKENBIHJ();
			lock (EIHLMIMFHON)
			{
				EIHLMIMFHON.GGMBBFPLMHH(MBHKNBBJPCF: true);
			}
			if (ONKDODKCOBK != null)
			{
				ONKDODKCOBK(this, bAAEAAKIDDF.CEGOMBCLFEM);
			}
			FPPPIOHACKE = true;
			GHCKCEEIDIO();
		}
	}

	private readonly Dictionary<string, EKIDPIGEHII> COKFKJKLDKJ;

	private EventHandler<DINEJKGLFBF> PBPJABINFPM;

	private EventHandler<DOICDPIDJIC> CGMBANAINHE;

	private EventHandler<LEKDAACFOJB> CCKMBBIBNJF;

	private EventHandler<OJHHOJHJOIF> EFCLDDBGDIC;

	private EventHandler<MOHEENPEFKN> LBECFNBPKOH;

	public int BLHOANNODII => COKFKJKLDKJ.Count;

	public event EventHandler<DINEJKGLFBF> FIGIGBCBPEA
	{
		add
		{
			PBPJABINFPM = (EventHandler<DINEJKGLFBF>)Delegate.Combine(PBPJABINFPM, value);
		}
		remove
		{
			PBPJABINFPM = (EventHandler<DINEJKGLFBF>)Delegate.Remove(PBPJABINFPM, value);
		}
	}

	public event EventHandler<DOICDPIDJIC> NKAHAHFDEBF
	{
		add
		{
			CGMBANAINHE = (EventHandler<DOICDPIDJIC>)Delegate.Combine(CGMBANAINHE, value);
		}
		remove
		{
			CGMBANAINHE = (EventHandler<DOICDPIDJIC>)Delegate.Remove(CGMBANAINHE, value);
		}
	}

	public event EventHandler<LEKDAACFOJB> ELMAABPJNJE
	{
		add
		{
			CCKMBBIBNJF = (EventHandler<LEKDAACFOJB>)Delegate.Combine(CCKMBBIBNJF, value);
		}
		remove
		{
			CCKMBBIBNJF = (EventHandler<LEKDAACFOJB>)Delegate.Remove(CCKMBBIBNJF, value);
		}
	}

	public event EventHandler<OJHHOJHJOIF> DKCOMPPBDOJ
	{
		add
		{
			EFCLDDBGDIC = (EventHandler<OJHHOJHJOIF>)Delegate.Combine(EFCLDDBGDIC, value);
		}
		remove
		{
			EFCLDDBGDIC = (EventHandler<OJHHOJHJOIF>)Delegate.Remove(EFCLDDBGDIC, value);
		}
	}

	public event EventHandler<MOHEENPEFKN> FEENDCOEKBJ
	{
		add
		{
			LBECFNBPKOH = (EventHandler<MOHEENPEFKN>)Delegate.Combine(LBECFNBPKOH, value);
		}
		remove
		{
			LBECFNBPKOH = (EventHandler<MOHEENPEFKN>)Delegate.Remove(LBECFNBPKOH, value);
		}
	}

	internal void KDJGOAOGOLM()
	{
		foreach (KeyValuePair<string, EKIDPIGEHII> item in COKFKJKLDKJ)
		{
			EKIDPIGEHII value = item.Value;
			value.ONKDODKCOBK = (Action<EKIDPIGEHII, object>)Delegate.Remove(value.ONKDODKCOBK, new Action<EKIDPIGEHII, object>(GKLLIOKMCEH));
			value.DJHPBMLBHPA = (Action<EKIDPIGEHII>)Delegate.Remove(value.DJHPBMLBHPA, new Action<EKIDPIGEHII>(AGPJLIIILBC));
			value.MBKGFHFPFBB = (Action<EKIDPIGEHII, int>)Delegate.Remove(value.MBKGFHFPFBB, new Action<EKIDPIGEHII, int>(DNCCFBMOEHO));
			value.NMHEHEFLADO = (Action<EKIDPIGEHII, JCHJBLLAAEN, SocketError, string>)Delegate.Remove(value.NMHEHEFLADO, new Action<EKIDPIGEHII, JCHJBLLAAEN, SocketError, string>(BHBBFCNFDAA));
			value.ADALPDGMDDD = (Action<EKIDPIGEHII, object>)Delegate.Remove(value.ADALPDGMDDD, new Action<EKIDPIGEHII, object>(PBJFMKOMMJA));
			value.KDJGOAOGOLM();
		}
		COKFKJKLDKJ.Clear();
	}

	private void GKLLIOKMCEH(EKIDPIGEHII OLDKECHADPF, object LCHDHKPOFMB)
	{
		if (PBPJABINFPM != null)
		{
			lock (PBPJABINFPM)
			{
				DINEJKGLFBF dINEJKGLFBF = DINEJKGLFBF.CPHAJOBJLKL(OLDKECHADPF, LCHDHKPOFMB);
				PBPJABINFPM(this, dINEJKGLFBF);
				global::CBJBMMNFNCJ<DINEJKGLFBF>.ReleaseGlobal(dINEJKGLFBF);
			}
		}
	}

	public IMNEKPAMOBK()
	{
		COKFKJKLDKJ = new Dictionary<string, EKIDPIGEHII>(StringComparer.Ordinal);
		PBPJABINFPM = null;
		CGMBANAINHE = null;
		CCKMBBIBNJF = null;
		EFCLDDBGDIC = null;
		LBECFNBPKOH = null;
	}

	private void AGPJLIIILBC(EKIDPIGEHII OLDKECHADPF)
	{
		if (CGMBANAINHE != null)
		{
			lock (CGMBANAINHE)
			{
				DOICDPIDJIC dOICDPIDJIC = DOICDPIDJIC.CPHAJOBJLKL(OLDKECHADPF);
				CGMBANAINHE(this, dOICDPIDJIC);
				global::CBJBMMNFNCJ<DOICDPIDJIC>.ReleaseGlobal(dOICDPIDJIC);
			}
		}
	}

	public EMPGHOMAFPH[] MFEALLPNLDE()
	{
		int num = 0;
		EMPGHOMAFPH[] array = new EMPGHOMAFPH[COKFKJKLDKJ.Count];
		foreach (KeyValuePair<string, EKIDPIGEHII> item in COKFKJKLDKJ)
		{
			array[num++] = item.Value;
		}
		return array;
	}

	internal void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		foreach (KeyValuePair<string, EKIDPIGEHII> item in COKFKJKLDKJ)
		{
			item.Value.Update(LPEDLCHNPJK, AANEOANGHGB);
		}
	}

	public void MFEALLPNLDE(List<EMPGHOMAFPH> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		foreach (KeyValuePair<string, EKIDPIGEHII> item in COKFKJKLDKJ)
		{
			JNPKKNPHAOK.Add(item.Value);
		}
	}

	public bool MPGDFOICDLH(string LOFOELMBDBM)
	{
		return COKFKJKLDKJ.ContainsKey(LOFOELMBDBM ?? string.Empty);
	}

	public EMPGHOMAFPH DOILNDICIJM(string LOFOELMBDBM, EGBMLAMKGJF DMNIDNJNJEF, OJPIPNNBJPN CIMGGGIIILF)
	{
		if (CIMGGGIIILF == null)
		{
			throw new Exception("Network channel helper is invalid.");
		}
		if (CIMGGGIIILF.LMJHAFIJBIC < 0)
		{
			throw new Exception("Packet header length is invalid.");
		}
		if (MPGDFOICDLH(LOFOELMBDBM))
		{
			throw new Exception($"Already exist network channel '{LOFOELMBDBM ?? string.Empty}'.");
		}
		EKIDPIGEHII eKIDPIGEHII = null;
		if (DMNIDNJNJEF == EGBMLAMKGJF.Tcp)
		{
			eKIDPIGEHII = new GLHPFGLEDKC(LOFOELMBDBM, CIMGGGIIILF);
			EKIDPIGEHII eKIDPIGEHII2 = eKIDPIGEHII;
			eKIDPIGEHII2.ONKDODKCOBK = (Action<EKIDPIGEHII, object>)Delegate.Combine(eKIDPIGEHII2.ONKDODKCOBK, new Action<EKIDPIGEHII, object>(GKLLIOKMCEH));
			EKIDPIGEHII eKIDPIGEHII3 = eKIDPIGEHII;
			eKIDPIGEHII3.DJHPBMLBHPA = (Action<EKIDPIGEHII>)Delegate.Combine(eKIDPIGEHII3.DJHPBMLBHPA, new Action<EKIDPIGEHII>(AGPJLIIILBC));
			EKIDPIGEHII eKIDPIGEHII4 = eKIDPIGEHII;
			eKIDPIGEHII4.MBKGFHFPFBB = (Action<EKIDPIGEHII, int>)Delegate.Combine(eKIDPIGEHII4.MBKGFHFPFBB, new Action<EKIDPIGEHII, int>(DNCCFBMOEHO));
			EKIDPIGEHII eKIDPIGEHII5 = eKIDPIGEHII;
			eKIDPIGEHII5.NMHEHEFLADO = (Action<EKIDPIGEHII, JCHJBLLAAEN, SocketError, string>)Delegate.Combine(eKIDPIGEHII5.NMHEHEFLADO, new Action<EKIDPIGEHII, JCHJBLLAAEN, SocketError, string>(BHBBFCNFDAA));
			EKIDPIGEHII eKIDPIGEHII6 = eKIDPIGEHII;
			eKIDPIGEHII6.ADALPDGMDDD = (Action<EKIDPIGEHII, object>)Delegate.Combine(eKIDPIGEHII6.ADALPDGMDDD, new Action<EKIDPIGEHII, object>(PBJFMKOMMJA));
			COKFKJKLDKJ.Add(LOFOELMBDBM, eKIDPIGEHII);
			return eKIDPIGEHII;
		}
		throw new Exception($"Not supported service type '{DMNIDNJNJEF}'.");
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		KDJGOAOGOLM();
	}

	private void BHBBFCNFDAA(EKIDPIGEHII OLDKECHADPF, JCHJBLLAAEN JENJHNLHGFO, SocketError ALEAIINLBKG, string MMIMCGDGAMJ)
	{
		if (EFCLDDBGDIC != null)
		{
			lock (EFCLDDBGDIC)
			{
				OJHHOJHJOIF oJHHOJHJOIF = OJHHOJHJOIF.CPHAJOBJLKL(OLDKECHADPF, JENJHNLHGFO, ALEAIINLBKG, MMIMCGDGAMJ);
				EFCLDDBGDIC(this, oJHHOJHJOIF);
				global::CBJBMMNFNCJ<OJHHOJHJOIF>.ReleaseGlobal(oJHHOJHJOIF);
			}
		}
	}

	public EMPGHOMAFPH HHDIBFIFEBP(string LOFOELMBDBM)
	{
		EKIDPIGEHII value = null;
		if (COKFKJKLDKJ.TryGetValue(LOFOELMBDBM ?? string.Empty, out value))
		{
			return value;
		}
		return null;
	}

	private void DNCCFBMOEHO(EKIDPIGEHII OLDKECHADPF, int JJJAFHOCDNK)
	{
		if (CCKMBBIBNJF != null)
		{
			lock (CCKMBBIBNJF)
			{
				LEKDAACFOJB lEKDAACFOJB = LEKDAACFOJB.CPHAJOBJLKL(OLDKECHADPF, JJJAFHOCDNK);
				CCKMBBIBNJF(this, lEKDAACFOJB);
				global::CBJBMMNFNCJ<LEKDAACFOJB>.ReleaseGlobal(lEKDAACFOJB);
			}
		}
	}

	private void PBJFMKOMMJA(EKIDPIGEHII OLDKECHADPF, object MHDJNHAGNFO)
	{
		if (LBECFNBPKOH != null)
		{
			lock (LBECFNBPKOH)
			{
				MOHEENPEFKN mOHEENPEFKN = MOHEENPEFKN.CPHAJOBJLKL(OLDKECHADPF, MHDJNHAGNFO);
				LBECFNBPKOH(this, mOHEENPEFKN);
				global::CBJBMMNFNCJ<MOHEENPEFKN>.ReleaseGlobal(mOHEENPEFKN);
			}
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		Update(Time.deltaTime, Time.unscaledDeltaTime);
	}

	public bool EAGFPEHNLMF(string LOFOELMBDBM)
	{
		EKIDPIGEHII value = null;
		if (COKFKJKLDKJ.TryGetValue(LOFOELMBDBM ?? string.Empty, out value))
		{
			EKIDPIGEHII eKIDPIGEHII = value;
			eKIDPIGEHII.ONKDODKCOBK = (Action<EKIDPIGEHII, object>)Delegate.Remove(eKIDPIGEHII.ONKDODKCOBK, new Action<EKIDPIGEHII, object>(GKLLIOKMCEH));
			EKIDPIGEHII eKIDPIGEHII2 = value;
			eKIDPIGEHII2.DJHPBMLBHPA = (Action<EKIDPIGEHII>)Delegate.Remove(eKIDPIGEHII2.DJHPBMLBHPA, new Action<EKIDPIGEHII>(AGPJLIIILBC));
			EKIDPIGEHII eKIDPIGEHII3 = value;
			eKIDPIGEHII3.MBKGFHFPFBB = (Action<EKIDPIGEHII, int>)Delegate.Remove(eKIDPIGEHII3.MBKGFHFPFBB, new Action<EKIDPIGEHII, int>(DNCCFBMOEHO));
			EKIDPIGEHII eKIDPIGEHII4 = value;
			eKIDPIGEHII4.NMHEHEFLADO = (Action<EKIDPIGEHII, JCHJBLLAAEN, SocketError, string>)Delegate.Remove(eKIDPIGEHII4.NMHEHEFLADO, new Action<EKIDPIGEHII, JCHJBLLAAEN, SocketError, string>(BHBBFCNFDAA));
			EKIDPIGEHII eKIDPIGEHII5 = value;
			eKIDPIGEHII5.ADALPDGMDDD = (Action<EKIDPIGEHII, object>)Delegate.Remove(eKIDPIGEHII5.ADALPDGMDDD, new Action<EKIDPIGEHII, object>(PBJFMKOMMJA));
			value.KDJGOAOGOLM();
			return COKFKJKLDKJ.Remove(LOFOELMBDBM);
		}
		return false;
	}
}
