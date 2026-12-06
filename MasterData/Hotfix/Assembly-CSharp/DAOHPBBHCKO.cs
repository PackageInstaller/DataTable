using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using Google.Protobuf;
using LogEngine;
using UnityEngine;

public class DAOHPBBHCKO
{
	private class ONAJFLBCDJF : PPJLGCELKKJ
	{
		private const uint CMHANABHGGI = 65536u;

		private readonly DAOHPBBHCKO GIIKOLLLKFG;

		private readonly byte[] FHFHCJCNFIN = new byte[65536];

		protected override void DILFPGIMHLH()
		{
			while (!PABMKPNONGL())
			{
				try
				{
					bool flag = !DOLEJHAGPHH.DataAvailable;
					if (!flag)
					{
						int num = DOLEJHAGPHH.Read(FHFHCJCNFIN, 0, FHFHCJCNFIN.Length);
						GIIKOLLLKFG.POLCABBOOOJ(FHFHCJCNFIN, num);
						flag = num == 0;
					}
					if (GIIKOLLLKFG.KPBJKEDPODF == NGLOOKBGJJJ.ns_WriteToServerCrash && !DOLEJHAGPHH.DataAvailable)
					{
						GIIKOLLLKFG.OPGEOCMJFLD();
					}
					if (flag)
					{
						Thread.Sleep(5);
					}
				}
				catch (Exception ex)
				{
					LoggerHelper.Except(ex, "接收线程异常！");
					GIIKOLLLKFG.OPGEOCMJFLD();
					break;
				}
			}
		}

		public ONAJFLBCDJF(NetworkStream MLJAAIOBKGA, DAOHPBBHCKO OBOHEJPFBCF)
			: base(MLJAAIOBKGA)
		{
			GIIKOLLLKFG = OBOHEJPFBCF;
		}
	}

	private class MODHODALDAK : PPJLGCELKKJ
	{
		private readonly DAOHPBBHCKO GBMGHFCAJPL;

		protected override void DILFPGIMHLH()
		{
			while (!PABMKPNONGL())
			{
				bool flag = false;
				try
				{
					flag = GBMGHFCAJPL.DDLMNBCEGCM(DOLEJHAGPHH) == 0;
				}
				catch (Exception ex)
				{
					LoggerHelper.Except(ex, "发送线程异常！");
					GBMGHFCAJPL.LHKGNJMEMOJ();
					break;
				}
				if (flag)
				{
					Thread.Sleep(15);
				}
			}
		}

		public MODHODALDAK(NetworkStream MLJAAIOBKGA, DAOHPBBHCKO LMOLAJHALFL)
			: base(MLJAAIOBKGA)
		{
			GBMGHFCAJPL = LMOLAJHALFL;
		}
	}

	public enum NGLOOKBGJJJ
	{
		ns_none,
		ns_Connecting,
		ns_Connected,
		ns_DisConnected,
		ns_ConnectServerErro,
		ns_WriteToServerCrash,
		ns_reTry
	}

	public const int PBCHEMEDBAH = 262144;

	public const int IOEPPPHNNCM = 10000;

	public const int FJMBBKCFALM = 262144;

	public const int HJBCKNGMGBM = 10000;

	private DBFHELDFBLG DGCLHICNPGP;

	private DBFHELDFBLG KKIPMBJFJAH;

	private Action JBPHBAACKAH;

	private Action NAOHKDHPHEN;

	private string GJBDGIIAOLP = string.Empty;

	private int PLFNEBPGAGE;

	private ONAJFLBCDJF GFBBEHIENGN;

	private int OPGAKCOEDJN = 5;

	private float KBIMLMCOEPL;

	private const int NNBIOJOHDKN = 5;

	private MODHODALDAK AKBLCHGKBMH;

	private TcpClient CDGKBDACGNJ;

	private CLNDDBCCJCE DJMEIPPOJPI;

	private MemoryStream FEFGCPKDMFP = new MemoryStream();

	private MemoryStream KOPGCMKFBMI = new MemoryStream();

	[CompilerGenerated]
	private NGLOOKBGJJJ IINMDNAJABO__BackingField;

	private string NOLMNBHGCAB = "";

	public NGLOOKBGJJJ KPBJKEDPODF
	{
		[CompilerGenerated]
		get
		{
			return IINMDNAJABO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IINMDNAJABO__BackingField = value;
		}
	}

	public void BBJFBLCJJAM(string JKNOALOCPCD)
	{
		NOLMNBHGCAB = JKNOALOCPCD;
		DJMEIPPOJPI.BBJFBLCJJAM(JKNOALOCPCD);
	}

	private bool AGLJAAFAHMI()
	{
		if (CDGKBDACGNJ != null && CDGKBDACGNJ.Client != null)
		{
			return CDGKBDACGNJ.Connected;
		}
		return false;
	}

	public void Update()
	{
		CCFEPPHJDMI();
		lock (FEFGCPKDMFP)
		{
			DJMEIPPOJPI.KKOFLOEDLCF(FEFGCPKDMFP.GetBuffer(), 0L, FEFGCPKDMFP.Length);
			FEFGCPKDMFP.SetLength(0L);
		}
		DJMEIPPOJPI.CINCEPAENNM();
	}

	private void HAKHKNPDBBE(IAsyncResult LINACIIPFGI)
	{
		if (CDGKBDACGNJ.Client == null || !CDGKBDACGNJ.Connected)
		{
			KPBJKEDPODF = NGLOOKBGJJJ.ns_ConnectServerErro;
		}
		else
		{
			bool flag = false;
			try
			{
				CDGKBDACGNJ.NoDelay = true;
				CDGKBDACGNJ.ReceiveBufferSize = 262144;
				CDGKBDACGNJ.ReceiveTimeout = 10000;
				CDGKBDACGNJ.SendBufferSize = 262144;
				CDGKBDACGNJ.SendTimeout = 10000;
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				if (ex is SocketException && ((SocketException)ex).ErrorCode == 10055)
				{
					flag = true;
				}
			}
			finally
			{
				if (!flag)
				{
					KPBJKEDPODF = NGLOOKBGJJJ.ns_ConnectServerErro;
				}
			}
		}
		CDGKBDACGNJ.EndConnect(LINACIIPFGI);
	}

	public void GIAKJGIEOLC()
	{
		AKBLCHGKBMH?.GIAKJGIEOLC();
		GFBBEHIENGN?.GIAKJGIEOLC();
	}

	public void FEJIPBKHJIJ(byte[] IHIJNGMLPPK, int MKEMAJFGGCH, int CCFNJIAIHMB)
	{
		lock (KOPGCMKFBMI)
		{
			KOPGCMKFBMI.Write(IHIJNGMLPPK, MKEMAJFGGCH, CCFNJIAIHMB);
		}
	}

	public void LHKGNJMEMOJ()
	{
		KPBJKEDPODF = NGLOOKBGJJJ.ns_WriteToServerCrash;
	}

	private void JNEIMHAAKIE()
	{
		if (CDGKBDACGNJ != null)
		{
			GFBBEHIENGN = new ONAJFLBCDJF(CDGKBDACGNJ.GetStream(), this);
			GFBBEHIENGN.Start();
		}
	}

	private int DDLMNBCEGCM(Stream MLJAAIOBKGA)
	{
		int num = 0;
		lock (KOPGCMKFBMI)
		{
			num = (int)KOPGCMKFBMI.Length;
			if (num != 0)
			{
				MLJAAIOBKGA.Write(KOPGCMKFBMI.GetBuffer(), 0, num);
				MLJAAIOBKGA.Flush();
				KOPGCMKFBMI.SetLength(0L);
			}
		}
		return num;
	}

	private void ENFGAKHHFNM()
	{
		if (CDGKBDACGNJ != null)
		{
			lock (KOPGCMKFBMI)
			{
				AKBLCHGKBMH = new MODHODALDAK(CDGKBDACGNJ.GetStream(), this);
			}
			AKBLCHGKBMH.Start();
		}
	}

	public void DMGJGNEMODA()
	{
		AKBLCHGKBMH?.DMGJGNEMODA();
		GFBBEHIENGN?.DMGJGNEMODA();
	}

	protected void HKMKILPADPF()
	{
		IPAddress[] array = null;
		array = Dns.GetHostAddresses(GJBDGIIAOLP);
		if (array != null && array.Length != 0)
		{
			IPAddress iPAddress = array[0];
			CDGKBDACGNJ?.Close();
			CDGKBDACGNJ = new TcpClient(iPAddress.AddressFamily);
			CDGKBDACGNJ.BeginConnect(iPAddress, PLFNEBPGAGE, HAKHKNPDBBE, this);
			KBIMLMCOEPL = 0f;
			KPBJKEDPODF = NGLOOKBGJJJ.ns_Connecting;
			NAOHKDHPHEN?.Invoke();
		}
	}

	private void POLCABBOOOJ(byte[] EJAPKFKLGAL, int CCFNJIAIHMB)
	{
		lock (FEFGCPKDMFP)
		{
			FEFGCPKDMFP.Write(EJAPKFKLGAL, 0, CCFNJIAIHMB);
		}
	}

	public void KFHFGALLIDK<T>(T DKMPBDOFJNA, out byte[] EJAPKFKLGAL, out int MKEMAJFGGCH, out int CCFNJIAIHMB) where T : IMessage<T>, DJNHOCIIBMF
	{
		PKDDGJNMOMK.KFHFGALLIDK(DKMPBDOFJNA, NOLMNBHGCAB, out EJAPKFKLGAL, out MKEMAJFGGCH, out CCFNJIAIHMB);
	}

	public DAOHPBBHCKO(CLNDDBCCJCE JFOCNLFBLPE)
	{
		DJMEIPPOJPI = JFOCNLFBLPE;
	}

	public void JEOCOEMOFDK()
	{
		if (CDGKBDACGNJ != null)
		{
			OPMEMALNPAK();
		}
	}

	public void ELNDKHICAKP(string HKCMGAMNCMH, int DMFDJBJPCAL, DBFHELDFBLG HFPJKJIANLE, DBFHELDFBLG HNPMGOMEBHB, Action CMPMMNMKPAA, Action MAIIHNDNKGA)
	{
		JEOCOEMOFDK();
		DGCLHICNPGP = HFPJKJIANLE;
		KKIPMBJFJAH = HNPMGOMEBHB;
		NAOHKDHPHEN = MAIIHNDNKGA;
		GJBDGIIAOLP = HKCMGAMNCMH;
		PLFNEBPGAGE = DMFDJBJPCAL;
		OPGAKCOEDJN = 5;
		JBPHBAACKAH = CMPMMNMKPAA;
		HKMKILPADPF();
	}

	public void OPMEMALNPAK()
	{
		if (CDGKBDACGNJ == null)
		{
			return;
		}
		GIAKJGIEOLC();
		CDGKBDACGNJ?.Close();
		CDGKBDACGNJ = null;
		DGCLHICNPGP = null;
		NOLMNBHGCAB = null;
		DJMEIPPOJPI.OPMEMALNPAK();
		lock (FEFGCPKDMFP)
		{
			FEFGCPKDMFP?.SetLength(0L);
		}
		lock (KOPGCMKFBMI)
		{
			KOPGCMKFBMI?.SetLength(0L);
		}
	}

	public void OPGEOCMJFLD()
	{
		KPBJKEDPODF = NGLOOKBGJJJ.ns_ConnectServerErro;
		CDGKBDACGNJ?.Close();
	}

	private void CCFEPPHJDMI()
	{
		switch (KPBJKEDPODF)
		{
		case NGLOOKBGJJJ.ns_Connecting:
			if (KBIMLMCOEPL > 15f)
			{
				KPBJKEDPODF = NGLOOKBGJJJ.ns_ConnectServerErro;
				break;
			}
			KBIMLMCOEPL += Time.deltaTime;
			if (AGLJAAFAHMI())
			{
				ENFGAKHHFNM();
				JNEIMHAAKIE();
				if (OPGAKCOEDJN != 5)
				{
					OPGAKCOEDJN = 5;
					KKIPMBJFJAH?.Invoke(LGFHEIHFHMF: true);
				}
				else
				{
					DGCLHICNPGP?.Invoke(LGFHEIHFHMF: true);
				}
				KBIMLMCOEPL = 0f;
				KPBJKEDPODF = NGLOOKBGJJJ.ns_Connected;
			}
			break;
		case NGLOOKBGJJJ.ns_Connected:
		case NGLOOKBGJJJ.ns_ConnectServerErro:
			if (!AGLJAAFAHMI())
			{
				KPBJKEDPODF = ((OPGAKCOEDJN > 0) ? NGLOOKBGJJJ.ns_reTry : NGLOOKBGJJJ.ns_DisConnected);
			}
			break;
		case NGLOOKBGJJJ.ns_reTry:
			if (OPGAKCOEDJN > 0)
			{
				OPGAKCOEDJN--;
				OPMEMALNPAK();
				HKMKILPADPF();
				Debug.LogError("尝试重连~");
			}
			else
			{
				KPBJKEDPODF = NGLOOKBGJJJ.ns_DisConnected;
			}
			break;
		case NGLOOKBGJJJ.ns_DisConnected:
			Debug.LogError("连接断开");
			JBPHBAACKAH?.Invoke();
			OPMEMALNPAK();
			KPBJKEDPODF = NGLOOKBGJJJ.ns_none;
			OPGAKCOEDJN = 5;
			break;
		case NGLOOKBGJJJ.ns_WriteToServerCrash:
			break;
		}
	}

	public bool LKFOKKNJMCA()
	{
		if (CDGKBDACGNJ != null)
		{
			return CDGKBDACGNJ.Connected;
		}
		return false;
	}
}
