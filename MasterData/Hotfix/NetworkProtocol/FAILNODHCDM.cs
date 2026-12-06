using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class FAILNODHCDM : IMessage<FAILNODHCDM>, IMessage, IEquatable<FAILNODHCDM>, IDeepCloneable<FAILNODHCDM>, IBufferMessage
{
	private static readonly MessageParser<FAILNODHCDM> MMNJJHHIGGP = new MessageParser<FAILNODHCDM>(() => new FAILNODHCDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int MFOCKEJGLFC = 5;

	private CKAPHICAFCE KPEDFJNNPMP;

	public const int HOKBCGJMFMC = 7;

	private uint FDEDHAHMGNB;

	public const int NFLKMCACCLK = 21;

	private uint FDEFIHDMAPD;

	public const int GHONMABMPJO = 22;

	private string PLHCBHLMBGC = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FAILNODHCDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKAPHICAFCE FNECFFMCLPM
	{
		get
		{
			return KPEDFJNNPMP;
		}
		set
		{
			KPEDFJNNPMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GDCAAELMKBE
	{
		get
		{
			return FDEDHAHMGNB;
		}
		set
		{
			FDEDHAHMGNB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KAPPEHLAOFG
	{
		get
		{
			return FDEFIHDMAPD;
		}
		set
		{
			FDEFIHDMAPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AEHFGJIIJBL
	{
		get
		{
			return PLHCBHLMBGC;
		}
		set
		{
			PLHCBHLMBGC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAILNODHCDM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAILNODHCDM Clone()
	{
		return new FAILNODHCDM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)FNECFFMCLPM);
		}
		if (GDCAAELMKBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GDCAAELMKBE);
		}
		if (KAPPEHLAOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(KAPPEHLAOFG);
		}
		if (AEHFGJIIJBL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(178, 1);
			PIDKCNDGKEF.WriteString(AEHFGJIIJBL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FAILNODHCDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (FNECFFMCLPM != FAGMGGJEEDO.FNECFFMCLPM)
		{
			return false;
		}
		if (GDCAAELMKBE != FAGMGGJEEDO.GDCAAELMKBE)
		{
			return false;
		}
		if (KAPPEHLAOFG != FAGMGGJEEDO.KAPPEHLAOFG)
		{
			return false;
		}
		if (AEHFGJIIJBL != FAGMGGJEEDO.AEHFGJIIJBL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			num ^= FNECFFMCLPM.GetHashCode();
		}
		if (GDCAAELMKBE != 0)
		{
			num ^= GDCAAELMKBE.GetHashCode();
		}
		if (KAPPEHLAOFG != 0)
		{
			num ^= KAPPEHLAOFG.GetHashCode();
		}
		if (AEHFGJIIJBL.Length != 0)
		{
			num ^= AEHFGJIIJBL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAILNODHCDM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FNECFFMCLPM = (CKAPHICAFCE)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				GDCAAELMKBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				KAPPEHLAOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 178u:
				AEHFGJIIJBL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FNECFFMCLPM);
		}
		if (GDCAAELMKBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDCAAELMKBE);
		}
		if (KAPPEHLAOFG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KAPPEHLAOFG);
		}
		if (AEHFGJIIJBL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AEHFGJIIJBL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FAILNODHCDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.FNECFFMCLPM != CKAPHICAFCE.Male)
			{
				FNECFFMCLPM = FAGMGGJEEDO.FNECFFMCLPM;
			}
			if (FAGMGGJEEDO.GDCAAELMKBE != 0)
			{
				GDCAAELMKBE = FAGMGGJEEDO.GDCAAELMKBE;
			}
			if (FAGMGGJEEDO.KAPPEHLAOFG != 0)
			{
				KAPPEHLAOFG = FAGMGGJEEDO.KAPPEHLAOFG;
			}
			if (FAGMGGJEEDO.AEHFGJIIJBL.Length != 0)
			{
				AEHFGJIIJBL = FAGMGGJEEDO.AEHFGJIIJBL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAILNODHCDM(FAILNODHCDM FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		KPEDFJNNPMP = FAGMGGJEEDO.KPEDFJNNPMP;
		FDEDHAHMGNB = FAGMGGJEEDO.FDEDHAHMGNB;
		FDEFIHDMAPD = FAGMGGJEEDO.FDEFIHDMAPD;
		PLHCBHLMBGC = FAGMGGJEEDO.PLHCBHLMBGC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
