using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EIOOJNIJIDC : IMessage<EIOOJNIJIDC>, IMessage, IEquatable<EIOOJNIJIDC>, IDeepCloneable<EIOOJNIJIDC>, IBufferMessage
{
	private static readonly MessageParser<EIOOJNIJIDC> MMNJJHHIGGP = new MessageParser<EIOOJNIJIDC>(() => new EIOOJNIJIDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KPKNDPEOBJM = 1;

	private uint GJBLJJAENHM;

	public const int AHFJBGMFEDI = 2;

	private uint KPGCPIGBIOE;

	public const int ANMHDHEOICH = 3;

	private uint LACDDELCCFI;

	public const int CBJNDAJPGJN = 4;

	private bool GNCKLFLBAJD;

	public const int GJIKJPHLGGK = 5;

	private uint GLAAJBOJBEA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EIOOJNIJIDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BCJJNFBAPAN
	{
		get
		{
			return GJBLJJAENHM;
		}
		set
		{
			GJBLJJAENHM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LEMLOIKCHHH
	{
		get
		{
			return KPGCPIGBIOE;
		}
		set
		{
			KPGCPIGBIOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CFMOKOIFKEF
	{
		get
		{
			return GNCKLFLBAJD;
		}
		set
		{
			GNCKLFLBAJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ABLGLHCPKKI
	{
		get
		{
			return GLAAJBOJBEA;
		}
		set
		{
			GLAAJBOJBEA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EIOOJNIJIDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BCJJNFBAPAN != 0)
			{
				BCJJNFBAPAN = FAGMGGJEEDO.BCJJNFBAPAN;
			}
			if (FAGMGGJEEDO.LEMLOIKCHHH != 0)
			{
				LEMLOIKCHHH = FAGMGGJEEDO.LEMLOIKCHHH;
			}
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			if (FAGMGGJEEDO.CFMOKOIFKEF)
			{
				CFMOKOIFKEF = FAGMGGJEEDO.CFMOKOIFKEF;
			}
			if (FAGMGGJEEDO.ABLGLHCPKKI != 0)
			{
				ABLGLHCPKKI = FAGMGGJEEDO.ABLGLHCPKKI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BCJJNFBAPAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LEMLOIKCHHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CFMOKOIFKEF = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				ABLGLHCPKKI = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCJJNFBAPAN != 0)
		{
			num ^= BCJJNFBAPAN.GetHashCode();
		}
		if (LEMLOIKCHHH != 0)
		{
			num ^= LEMLOIKCHHH.GetHashCode();
		}
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (CFMOKOIFKEF)
		{
			num ^= CFMOKOIFKEF.GetHashCode();
		}
		if (ABLGLHCPKKI != 0)
		{
			num ^= ABLGLHCPKKI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIOOJNIJIDC Clone()
	{
		return new EIOOJNIJIDC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIOOJNIJIDC()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIOOJNIJIDC(EIOOJNIJIDC FAGMGGJEEDO)
		: this()
	{
		GJBLJJAENHM = FAGMGGJEEDO.GJBLJJAENHM;
		KPGCPIGBIOE = FAGMGGJEEDO.KPGCPIGBIOE;
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		GNCKLFLBAJD = FAGMGGJEEDO.GNCKLFLBAJD;
		GLAAJBOJBEA = FAGMGGJEEDO.GLAAJBOJBEA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIOOJNIJIDC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BCJJNFBAPAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCJJNFBAPAN);
		}
		if (LEMLOIKCHHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEMLOIKCHHH);
		}
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (CFMOKOIFKEF)
		{
			num += 2;
		}
		if (ABLGLHCPKKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABLGLHCPKKI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EIOOJNIJIDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCJJNFBAPAN != FAGMGGJEEDO.BCJJNFBAPAN)
		{
			return false;
		}
		if (LEMLOIKCHHH != FAGMGGJEEDO.LEMLOIKCHHH)
		{
			return false;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (CFMOKOIFKEF != FAGMGGJEEDO.CFMOKOIFKEF)
		{
			return false;
		}
		if (ABLGLHCPKKI != FAGMGGJEEDO.ABLGLHCPKKI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BCJJNFBAPAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BCJJNFBAPAN);
		}
		if (LEMLOIKCHHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LEMLOIKCHHH);
		}
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (CFMOKOIFKEF)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(CFMOKOIFKEF);
		}
		if (ABLGLHCPKKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ABLGLHCPKKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
