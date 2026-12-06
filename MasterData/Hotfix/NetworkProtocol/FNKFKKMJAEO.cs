using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FNKFKKMJAEO : IMessage<FNKFKKMJAEO>, IMessage, IEquatable<FNKFKKMJAEO>, IDeepCloneable<FNKFKKMJAEO>, IBufferMessage
{
	private static readonly MessageParser<FNKFKKMJAEO> MMNJJHHIGGP = new MessageParser<FNKFKKMJAEO>(() => new FNKFKKMJAEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int IKMNANKECFO = 2;

	private uint BMBBMLLFIJH;

	public const int NNMCMOEEIFI = 3;

	private uint EINIILAMJDK;

	public const int EMHGEIMLNOD = 4;

	private int IINCPHMGKLC;

	public const int NCIKPIBHCHB = 5;

	private bool ELGFAOPDKHL;

	public const int PNBLNDPENOD = 6;

	private uint IFCAPDJIFAJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FNKFKKMJAEO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AMIFEELGCLH
	{
		get
		{
			return BMBBMLLFIJH;
		}
		set
		{
			BMBBMLLFIJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NFIFNLJNCJD
	{
		get
		{
			return EINIILAMJDK;
		}
		set
		{
			EINIILAMJDK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int KPNMKGPNDEO
	{
		get
		{
			return IINCPHMGKLC;
		}
		set
		{
			IINCPHMGKLC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ECMLPHCKBDP
	{
		get
		{
			return ELGFAOPDKHL;
		}
		set
		{
			ELGFAOPDKHL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JMJPPEMFMFN
	{
		get
		{
			return IFCAPDJIFAJ;
		}
		set
		{
			IFCAPDJIFAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (AMIFEELGCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMIFEELGCLH);
		}
		if (NFIFNLJNCJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFIFNLJNCJD);
		}
		if (KPNMKGPNDEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KPNMKGPNDEO);
		}
		if (ECMLPHCKBDP)
		{
			num += 2;
		}
		if (JMJPPEMFMFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMJPPEMFMFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNKFKKMJAEO(FNKFKKMJAEO FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		BMBBMLLFIJH = FAGMGGJEEDO.BMBBMLLFIJH;
		EINIILAMJDK = FAGMGGJEEDO.EINIILAMJDK;
		IINCPHMGKLC = FAGMGGJEEDO.IINCPHMGKLC;
		ELGFAOPDKHL = FAGMGGJEEDO.ELGFAOPDKHL;
		IFCAPDJIFAJ = FAGMGGJEEDO.IFCAPDJIFAJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (AMIFEELGCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AMIFEELGCLH);
		}
		if (NFIFNLJNCJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NFIFNLJNCJD);
		}
		if (KPNMKGPNDEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KPNMKGPNDEO);
		}
		if (ECMLPHCKBDP)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ECMLPHCKBDP);
		}
		if (JMJPPEMFMFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JMJPPEMFMFN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				AMIFEELGCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NFIFNLJNCJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KPNMKGPNDEO = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				ECMLPHCKBDP = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				JMJPPEMFMFN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FNKFKKMJAEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (AMIFEELGCLH != FAGMGGJEEDO.AMIFEELGCLH)
		{
			return false;
		}
		if (NFIFNLJNCJD != FAGMGGJEEDO.NFIFNLJNCJD)
		{
			return false;
		}
		if (KPNMKGPNDEO != FAGMGGJEEDO.KPNMKGPNDEO)
		{
			return false;
		}
		if (ECMLPHCKBDP != FAGMGGJEEDO.ECMLPHCKBDP)
		{
			return false;
		}
		if (JMJPPEMFMFN != FAGMGGJEEDO.JMJPPEMFMFN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNKFKKMJAEO Clone()
	{
		return new FNKFKKMJAEO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNKFKKMJAEO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FNKFKKMJAEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.AMIFEELGCLH != 0)
			{
				AMIFEELGCLH = FAGMGGJEEDO.AMIFEELGCLH;
			}
			if (FAGMGGJEEDO.NFIFNLJNCJD != 0)
			{
				NFIFNLJNCJD = FAGMGGJEEDO.NFIFNLJNCJD;
			}
			if (FAGMGGJEEDO.KPNMKGPNDEO != 0)
			{
				KPNMKGPNDEO = FAGMGGJEEDO.KPNMKGPNDEO;
			}
			if (FAGMGGJEEDO.ECMLPHCKBDP)
			{
				ECMLPHCKBDP = FAGMGGJEEDO.ECMLPHCKBDP;
			}
			if (FAGMGGJEEDO.JMJPPEMFMFN != 0)
			{
				JMJPPEMFMFN = FAGMGGJEEDO.JMJPPEMFMFN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (AMIFEELGCLH != 0)
		{
			num ^= AMIFEELGCLH.GetHashCode();
		}
		if (NFIFNLJNCJD != 0)
		{
			num ^= NFIFNLJNCJD.GetHashCode();
		}
		if (KPNMKGPNDEO != 0)
		{
			num ^= KPNMKGPNDEO.GetHashCode();
		}
		if (ECMLPHCKBDP)
		{
			num ^= ECMLPHCKBDP.GetHashCode();
		}
		if (JMJPPEMFMFN != 0)
		{
			num ^= JMJPPEMFMFN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNKFKKMJAEO);
	}
}
