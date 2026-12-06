using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNALBMBFDJK : IMessage<LNALBMBFDJK>, IMessage, IEquatable<LNALBMBFDJK>, IDeepCloneable<LNALBMBFDJK>, IBufferMessage
{
	private static readonly MessageParser<LNALBMBFDJK> MMNJJHHIGGP = new MessageParser<LNALBMBFDJK>(() => new LNALBMBFDJK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MODNNJAKBFM = 1;

	private uint OGMPOFPKLOP;

	public const int HLCEMLBLECH = 2;

	private uint NBMNFBNOIHA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LNALBMBFDJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IPLDLONALHG
	{
		get
		{
			return OGMPOFPKLOP;
		}
		set
		{
			OGMPOFPKLOP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HMPBNEAMBBL
	{
		get
		{
			return NBMNFBNOIHA;
		}
		set
		{
			NBMNFBNOIHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNALBMBFDJK);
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
		if (IPLDLONALHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPLDLONALHG);
		}
		if (HMPBNEAMBBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMPBNEAMBBL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LNALBMBFDJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IPLDLONALHG != 0)
			{
				IPLDLONALHG = FAGMGGJEEDO.IPLDLONALHG;
			}
			if (FAGMGGJEEDO.HMPBNEAMBBL != 0)
			{
				HMPBNEAMBBL = FAGMGGJEEDO.HMPBNEAMBBL;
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
				IPLDLONALHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HMPBNEAMBBL = NJLELAOLJLP.ReadUInt32();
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
	public LNALBMBFDJK(LNALBMBFDJK FAGMGGJEEDO)
		: this()
	{
		OGMPOFPKLOP = FAGMGGJEEDO.OGMPOFPKLOP;
		NBMNFBNOIHA = FAGMGGJEEDO.NBMNFBNOIHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNALBMBFDJK()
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
	public bool Equals(LNALBMBFDJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IPLDLONALHG != FAGMGGJEEDO.IPLDLONALHG)
		{
			return false;
		}
		if (HMPBNEAMBBL != FAGMGGJEEDO.HMPBNEAMBBL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IPLDLONALHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IPLDLONALHG);
		}
		if (HMPBNEAMBBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMPBNEAMBBL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IPLDLONALHG != 0)
		{
			num ^= IPLDLONALHG.GetHashCode();
		}
		if (HMPBNEAMBBL != 0)
		{
			num ^= HMPBNEAMBBL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNALBMBFDJK Clone()
	{
		return new LNALBMBFDJK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
