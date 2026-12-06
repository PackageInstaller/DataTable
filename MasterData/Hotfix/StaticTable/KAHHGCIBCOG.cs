using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KAHHGCIBCOG : FNJFJGIKAEC, IMessage<KAHHGCIBCOG>, IMessage, IEquatable<KAHHGCIBCOG>, IDeepCloneable<KAHHGCIBCOG>
{
	private static readonly MessageParser<KAHHGCIBCOG> MMNJJHHIGGP = new MessageParser<KAHHGCIBCOG>(() => new KAHHGCIBCOG());

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int ILGNCEKLDCI = 3;

	private uint JNLKMFNAODC;

	public const int KNFKEMIMAKJ = 4;

	private uint INIKPGNNPIB;

	public const int GCDPNIAGFDI = 5;

	private string OFPHJABODPE = "";

	public const int IGHPDMJIMGE = 6;

	private uint BKHAMEGEKDM;

	public const int DGOOMCBIMKG = 7;

	private uint JNFMEJGKGBE;

	public const int IIKELDLOOFM = 8;

	private uint IHHBEMMENOH;

	public const int HGDPAEDOMCG = 9;

	private uint NPLJLMHKGDE;

	public const int EHNIOCFDLKK = 10;

	private uint DNGEONMILNF;

	public const int HBOLIKKABAD = 11;

	private uint LOPJLIOMOOP;

	public const int AILAJFIFDJL = 12;

	private uint IIHNOJMGAIO;

	[DebuggerNonUserCode]
	public static MessageParser<KAHHGCIBCOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyActionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LCGJGHODNLB
	{
		get
		{
			return JNLKMFNAODC;
		}
		set
		{
			JNLKMFNAODC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CKDHEAJMPMI
	{
		get
		{
			return INIKPGNNPIB;
		}
		set
		{
			INIKPGNNPIB = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LPKHEECLCMA
	{
		get
		{
			return BKHAMEGEKDM;
		}
		set
		{
			BKHAMEGEKDM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCDBPPIJCDF
	{
		get
		{
			return JNFMEJGKGBE;
		}
		set
		{
			JNFMEJGKGBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPLAGAOJECP
	{
		get
		{
			return DNGEONMILNF;
		}
		set
		{
			DNGEONMILNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCLNEIJCFHP
	{
		get
		{
			return LOPJLIOMOOP;
		}
		set
		{
			LOPJLIOMOOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJCNEOAEGCP
	{
		get
		{
			return IIHNOJMGAIO;
		}
		set
		{
			IIHNOJMGAIO = value;
		}
	}

	public uint DLPENACKIEB => KPHCPDGPJBC;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public uint KGPAJGNMILN => CKDHEAJMPMI;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public uint FIPEMHKGJEO => LPKHEECLCMA;

	public uint ELICMKOKKFL => CCDBPPIJCDF;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint EHBGLFGJMHF => EPLAGAOJECP;

	public uint PNMEDAHDPAI => JCLNEIJCFHP;

	public uint DMNKKONKLPI => KJCNEOAEGCP;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CKDHEAJMPMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				LPKHEECLCMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CCDBPPIJCDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EPLAGAOJECP = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				JCLNEIJCFHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				KJCNEOAEGCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAHHGCIBCOG);
	}

	[DebuggerNonUserCode]
	public KAHHGCIBCOG(KAHHGCIBCOG FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		INIKPGNNPIB = FAGMGGJEEDO.INIKPGNNPIB;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		BKHAMEGEKDM = FAGMGGJEEDO.BKHAMEGEKDM;
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		DNGEONMILNF = FAGMGGJEEDO.DNGEONMILNF;
		LOPJLIOMOOP = FAGMGGJEEDO.LOPJLIOMOOP;
		IIHNOJMGAIO = FAGMGGJEEDO.IIHNOJMGAIO;
	}

	[DebuggerNonUserCode]
	public KAHHGCIBCOG Clone()
	{
		return new KAHHGCIBCOG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		if (CKDHEAJMPMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKDHEAJMPMI);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (LPKHEECLCMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDBPPIJCDF);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (EPLAGAOJECP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPLAGAOJECP);
		}
		if (JCLNEIJCFHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCLNEIJCFHP);
		}
		if (KJCNEOAEGCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCNEOAEGCP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KAHHGCIBCOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (CKDHEAJMPMI != FAGMGGJEEDO.CKDHEAJMPMI)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (LPKHEECLCMA != FAGMGGJEEDO.LPKHEECLCMA)
		{
			return false;
		}
		if (CCDBPPIJCDF != FAGMGGJEEDO.CCDBPPIJCDF)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (EPLAGAOJECP != FAGMGGJEEDO.EPLAGAOJECP)
		{
			return false;
		}
		if (JCLNEIJCFHP != FAGMGGJEEDO.JCLNEIJCFHP)
		{
			return false;
		}
		if (KJCNEOAEGCP != FAGMGGJEEDO.KJCNEOAEGCP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KAHHGCIBCOG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KAHHGCIBCOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.LCGJGHODNLB != 0)
			{
				LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
			}
			if (FAGMGGJEEDO.CKDHEAJMPMI != 0)
			{
				CKDHEAJMPMI = FAGMGGJEEDO.CKDHEAJMPMI;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.LPKHEECLCMA != 0)
			{
				LPKHEECLCMA = FAGMGGJEEDO.LPKHEECLCMA;
			}
			if (FAGMGGJEEDO.CCDBPPIJCDF != 0)
			{
				CCDBPPIJCDF = FAGMGGJEEDO.CCDBPPIJCDF;
			}
			if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
			{
				IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.EPLAGAOJECP != 0)
			{
				EPLAGAOJECP = FAGMGGJEEDO.EPLAGAOJECP;
			}
			if (FAGMGGJEEDO.JCLNEIJCFHP != 0)
			{
				JCLNEIJCFHP = FAGMGGJEEDO.JCLNEIJCFHP;
			}
			if (FAGMGGJEEDO.KJCNEOAEGCP != 0)
			{
				KJCNEOAEGCP = FAGMGGJEEDO.KJCNEOAEGCP;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		if (CKDHEAJMPMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CKDHEAJMPMI);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (LPKHEECLCMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CCDBPPIJCDF);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (EPLAGAOJECP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EPLAGAOJECP);
		}
		if (JCLNEIJCFHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(JCLNEIJCFHP);
		}
		if (KJCNEOAEGCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KJCNEOAEGCP);
		}
	}

	public override long GetID()
	{
		return KPHCPDGPJBC;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		if (CKDHEAJMPMI != 0)
		{
			num ^= CKDHEAJMPMI.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (LPKHEECLCMA != 0)
		{
			num ^= LPKHEECLCMA.GetHashCode();
		}
		if (CCDBPPIJCDF != 0)
		{
			num ^= CCDBPPIJCDF.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (EPLAGAOJECP != 0)
		{
			num ^= EPLAGAOJECP.GetHashCode();
		}
		if (JCLNEIJCFHP != 0)
		{
			num ^= JCLNEIJCFHP.GetHashCode();
		}
		if (KJCNEOAEGCP != 0)
		{
			num ^= KJCNEOAEGCP.GetHashCode();
		}
		return num;
	}
}
