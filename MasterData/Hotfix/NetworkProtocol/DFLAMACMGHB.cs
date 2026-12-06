using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DFLAMACMGHB : IMessage<DFLAMACMGHB>, IMessage, IEquatable<DFLAMACMGHB>, IDeepCloneable<DFLAMACMGHB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DFLAMACMGHB> MMNJJHHIGGP = new MessageParser<DFLAMACMGHB>(() => new DFLAMACMGHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FGAJIOCCEOB = 1;

	private uint BMHHFPHHLHI;

	public const int JHMJOBLOOGP = 2;

	private uint HALFKPDBIFM;

	public const int JJJADKFEDPC = 3;

	private uint JDGCGHLHEMP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFLAMACMGHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FCHMBHOJKCP
	{
		get
		{
			return BMHHFPHHLHI;
		}
		set
		{
			BMHHFPHHLHI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHFOFEGEJEO
	{
		get
		{
			return HALFKPDBIFM;
		}
		set
		{
			HALFKPDBIFM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOPLCBMAPIL
	{
		get
		{
			return JDGCGHLHEMP;
		}
		set
		{
			JDGCGHLHEMP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFLAMACMGHB(DFLAMACMGHB FAGMGGJEEDO)
		: this()
	{
		BMHHFPHHLHI = FAGMGGJEEDO.BMHHFPHHLHI;
		HALFKPDBIFM = FAGMGGJEEDO.HALFKPDBIFM;
		JDGCGHLHEMP = FAGMGGJEEDO.JDGCGHLHEMP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DFLAMACMGHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FCHMBHOJKCP != FAGMGGJEEDO.FCHMBHOJKCP)
		{
			return false;
		}
		if (DHFOFEGEJEO != FAGMGGJEEDO.DHFOFEGEJEO)
		{
			return false;
		}
		if (JOPLCBMAPIL != FAGMGGJEEDO.JOPLCBMAPIL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFLAMACMGHB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FCHMBHOJKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FCHMBHOJKCP);
		}
		if (DHFOFEGEJEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DHFOFEGEJEO);
		}
		if (JOPLCBMAPIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JOPLCBMAPIL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				FCHMBHOJKCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DHFOFEGEJEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOPLCBMAPIL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FCHMBHOJKCP != 0)
		{
			num ^= FCHMBHOJKCP.GetHashCode();
		}
		if (DHFOFEGEJEO != 0)
		{
			num ^= DHFOFEGEJEO.GetHashCode();
		}
		if (JOPLCBMAPIL != 0)
		{
			num ^= JOPLCBMAPIL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFLAMACMGHB Clone()
	{
		return new DFLAMACMGHB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFLAMACMGHB()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DFLAMACMGHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FCHMBHOJKCP != 0)
			{
				FCHMBHOJKCP = FAGMGGJEEDO.FCHMBHOJKCP;
			}
			if (FAGMGGJEEDO.DHFOFEGEJEO != 0)
			{
				DHFOFEGEJEO = FAGMGGJEEDO.DHFOFEGEJEO;
			}
			if (FAGMGGJEEDO.JOPLCBMAPIL != 0)
			{
				JOPLCBMAPIL = FAGMGGJEEDO.JOPLCBMAPIL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FCHMBHOJKCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCHMBHOJKCP);
		}
		if (DHFOFEGEJEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHFOFEGEJEO);
		}
		if (JOPLCBMAPIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOPLCBMAPIL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10129u;
	}
}
