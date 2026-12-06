using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HFGOMFGDHAP : IMessage<HFGOMFGDHAP>, IMessage, IEquatable<HFGOMFGDHAP>, IDeepCloneable<HFGOMFGDHAP>, IBufferMessage
{
	private static readonly MessageParser<HFGOMFGDHAP> MMNJJHHIGGP = new MessageParser<HFGOMFGDHAP>(() => new HFGOMFGDHAP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 5;

	private long GOAJGHEMLFI;

	public const int CFGHCIIPFNJ = 1;

	private int LHDAJFJDNGB;

	public const int NNMCMOEEIFI = 2;

	private uint EINIILAMJDK;

	public const int DDIJFDKJOOE = 3;

	private uint OCCKIAPBNFJ;

	public const int JILNOPFCECC = 4;

	private int PLKKCGCGHGJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFGOMFGDHAP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FDGBMNHFJAL
	{
		get
		{
			return LHDAJFJDNGB;
		}
		set
		{
			LHDAJFJDNGB = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FJEGIIJKDDE
	{
		get
		{
			return OCCKIAPBNFJ;
		}
		set
		{
			OCCKIAPBNFJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LCCIGGBKMJF
	{
		get
		{
			return PLKKCGCGHGJ;
		}
		set
		{
			PLKKCGCGHGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HFGOMFGDHAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.FDGBMNHFJAL != 0)
			{
				FDGBMNHFJAL = FAGMGGJEEDO.FDGBMNHFJAL;
			}
			if (FAGMGGJEEDO.NFIFNLJNCJD != 0)
			{
				NFIFNLJNCJD = FAGMGGJEEDO.NFIFNLJNCJD;
			}
			if (FAGMGGJEEDO.FJEGIIJKDDE != 0)
			{
				FJEGIIJKDDE = FAGMGGJEEDO.FJEGIIJKDDE;
			}
			if (FAGMGGJEEDO.LCCIGGBKMJF != 0)
			{
				LCCIGGBKMJF = FAGMGGJEEDO.LCCIGGBKMJF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFGOMFGDHAP(HFGOMFGDHAP FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		LHDAJFJDNGB = FAGMGGJEEDO.LHDAJFJDNGB;
		EINIILAMJDK = FAGMGGJEEDO.EINIILAMJDK;
		OCCKIAPBNFJ = FAGMGGJEEDO.OCCKIAPBNFJ;
		PLKKCGCGHGJ = FAGMGGJEEDO.PLKKCGCGHGJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFGOMFGDHAP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFGOMFGDHAP Clone()
	{
		return new HFGOMFGDHAP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFGOMFGDHAP()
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
	public bool Equals(HFGOMFGDHAP FAGMGGJEEDO)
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
		if (FDGBMNHFJAL != FAGMGGJEEDO.FDGBMNHFJAL)
		{
			return false;
		}
		if (NFIFNLJNCJD != FAGMGGJEEDO.NFIFNLJNCJD)
		{
			return false;
		}
		if (FJEGIIJKDDE != FAGMGGJEEDO.FJEGIIJKDDE)
		{
			return false;
		}
		if (LCCIGGBKMJF != FAGMGGJEEDO.LCCIGGBKMJF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (FDGBMNHFJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FDGBMNHFJAL);
		}
		if (NFIFNLJNCJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFIFNLJNCJD);
		}
		if (FJEGIIJKDDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJEGIIJKDDE);
		}
		if (LCCIGGBKMJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LCCIGGBKMJF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (FDGBMNHFJAL != 0)
		{
			num ^= FDGBMNHFJAL.GetHashCode();
		}
		if (NFIFNLJNCJD != 0)
		{
			num ^= NFIFNLJNCJD.GetHashCode();
		}
		if (FJEGIIJKDDE != 0)
		{
			num ^= FJEGIIJKDDE.GetHashCode();
		}
		if (LCCIGGBKMJF != 0)
		{
			num ^= LCCIGGBKMJF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				FDGBMNHFJAL = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				NFIFNLJNCJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FJEGIIJKDDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LCCIGGBKMJF = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FDGBMNHFJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(FDGBMNHFJAL);
		}
		if (NFIFNLJNCJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NFIFNLJNCJD);
		}
		if (FJEGIIJKDDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FJEGIIJKDDE);
		}
		if (LCCIGGBKMJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(LCCIGGBKMJF);
		}
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
