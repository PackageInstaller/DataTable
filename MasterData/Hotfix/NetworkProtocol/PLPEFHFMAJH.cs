using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PLPEFHFMAJH : IMessage<PLPEFHFMAJH>, IMessage, IEquatable<PLPEFHFMAJH>, IDeepCloneable<PLPEFHFMAJH>, IBufferMessage
{
	private static readonly MessageParser<PLPEFHFMAJH> MMNJJHHIGGP = new MessageParser<PLPEFHFMAJH>(() => new PLPEFHFMAJH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int INCDJICBNBK = 1;

	private ulong DJCMAMKCPPM;

	public const int PAIMCPPOHAI = 2;

	private ulong BCMPLBCHPBF;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int HOKBCGJMFMC = 4;

	private uint FDEDHAHMGNB;

	public const int NFLKMCACCLK = 5;

	private uint FDEFIHDMAPD;

	public const int HLBAODPAFKL = 6;

	private long BKCOGPJPJMM;

	public const int HIDGCJAGLMA = 7;

	private JDPFJEMAMIN MMJEANIMMGJ;

	public const int MFOCKEJGLFC = 8;

	private CKAPHICAFCE KPEDFJNNPMP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PLPEFHFMAJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChannelMessageReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong OEEJMMKLOLE
	{
		get
		{
			return DJCMAMKCPPM;
		}
		set
		{
			DJCMAMKCPPM = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDPFJEMAMIN CKDFAGOEICG
	{
		get
		{
			return MMJEANIMMGJ;
		}
		set
		{
			MMJEANIMMGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				OEEJMMKLOLE = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				GDCAAELMKBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KAPPEHLAOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 58u:
				if (MMJEANIMMGJ == null)
				{
					CKDFAGOEICG = new JDPFJEMAMIN();
				}
				NJLELAOLJLP.ReadMessage(CKDFAGOEICG);
				break;
			case 64u:
				FNECFFMCLPM = (CKAPHICAFCE)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OEEJMMKLOLE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(OEEJMMKLOLE);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (GDCAAELMKBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDCAAELMKBE);
		}
		if (KAPPEHLAOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAPPEHLAOFG);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (MMJEANIMMGJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKDFAGOEICG);
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FNECFFMCLPM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PLPEFHFMAJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OEEJMMKLOLE != FAGMGGJEEDO.OEEJMMKLOLE)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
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
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (!object.Equals(CKDFAGOEICG, FAGMGGJEEDO.CKDFAGOEICG))
		{
			return false;
		}
		if (FNECFFMCLPM != FAGMGGJEEDO.FNECFFMCLPM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PLPEFHFMAJH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLPEFHFMAJH(PLPEFHFMAJH FAGMGGJEEDO)
		: this()
	{
		DJCMAMKCPPM = FAGMGGJEEDO.DJCMAMKCPPM;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		FDEDHAHMGNB = FAGMGGJEEDO.FDEDHAHMGNB;
		FDEFIHDMAPD = FAGMGGJEEDO.FDEFIHDMAPD;
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		MMJEANIMMGJ = ((FAGMGGJEEDO.MMJEANIMMGJ != null) ? FAGMGGJEEDO.MMJEANIMMGJ.Clone() : null);
		KPEDFJNNPMP = FAGMGGJEEDO.KPEDFJNNPMP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PLPEFHFMAJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OEEJMMKLOLE != 0L)
		{
			OEEJMMKLOLE = FAGMGGJEEDO.OEEJMMKLOLE;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.GDCAAELMKBE != 0)
		{
			GDCAAELMKBE = FAGMGGJEEDO.GDCAAELMKBE;
		}
		if (FAGMGGJEEDO.KAPPEHLAOFG != 0)
		{
			KAPPEHLAOFG = FAGMGGJEEDO.KAPPEHLAOFG;
		}
		if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
		{
			PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
		}
		if (FAGMGGJEEDO.MMJEANIMMGJ != null)
		{
			if (MMJEANIMMGJ == null)
			{
				CKDFAGOEICG = new JDPFJEMAMIN();
			}
			CKDFAGOEICG.MergeFrom(FAGMGGJEEDO.CKDFAGOEICG);
		}
		if (FAGMGGJEEDO.FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			FNECFFMCLPM = FAGMGGJEEDO.FNECFFMCLPM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OEEJMMKLOLE != 0L)
		{
			num ^= OEEJMMKLOLE.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GDCAAELMKBE != 0)
		{
			num ^= GDCAAELMKBE.GetHashCode();
		}
		if (KAPPEHLAOFG != 0)
		{
			num ^= KAPPEHLAOFG.GetHashCode();
		}
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (MMJEANIMMGJ != null)
		{
			num ^= CKDFAGOEICG.GetHashCode();
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			num ^= FNECFFMCLPM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLPEFHFMAJH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLPEFHFMAJH Clone()
	{
		return new PLPEFHFMAJH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OEEJMMKLOLE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(OEEJMMKLOLE);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (GDCAAELMKBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GDCAAELMKBE);
		}
		if (KAPPEHLAOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KAPPEHLAOFG);
		}
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (MMJEANIMMGJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CKDFAGOEICG);
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)FNECFFMCLPM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
