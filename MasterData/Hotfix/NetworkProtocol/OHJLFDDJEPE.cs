using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OHJLFDDJEPE : IMessage<OHJLFDDJEPE>, IMessage, IEquatable<OHJLFDDJEPE>, IDeepCloneable<OHJLFDDJEPE>, IBufferMessage
{
	private static readonly MessageParser<OHJLFDDJEPE> MMNJJHHIGGP = new MessageParser<OHJLFDDJEPE>(() => new OHJLFDDJEPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GCABHJDNEPM = 1;

	private uint IMMCNMGLCBG;

	public const int PDCGADFPLPO = 2;

	private uint AODIIKDOPFC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OHJLFDDJEPE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(51);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJOMALJCNHD
	{
		get
		{
			return IMMCNMGLCBG;
		}
		set
		{
			IMMCNMGLCBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OIEOOBHFIJO
	{
		get
		{
			return AODIIKDOPFC;
		}
		set
		{
			AODIIKDOPFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHJLFDDJEPE Clone()
	{
		return new OHJLFDDJEPE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHJLFDDJEPE()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJOMALJCNHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJOMALJCNHD);
		}
		if (OIEOOBHFIJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OIEOOBHFIJO);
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
				MJOMALJCNHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OIEOOBHFIJO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OHJLFDDJEPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJOMALJCNHD != FAGMGGJEEDO.MJOMALJCNHD)
		{
			return false;
		}
		if (OIEOOBHFIJO != FAGMGGJEEDO.OIEOOBHFIJO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OHJLFDDJEPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJOMALJCNHD != 0)
			{
				MJOMALJCNHD = FAGMGGJEEDO.MJOMALJCNHD;
			}
			if (FAGMGGJEEDO.OIEOOBHFIJO != 0)
			{
				OIEOOBHFIJO = FAGMGGJEEDO.OIEOOBHFIJO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHJLFDDJEPE(OHJLFDDJEPE FAGMGGJEEDO)
		: this()
	{
		IMMCNMGLCBG = FAGMGGJEEDO.IMMCNMGLCBG;
		AODIIKDOPFC = FAGMGGJEEDO.AODIIKDOPFC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MJOMALJCNHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJOMALJCNHD);
		}
		if (OIEOOBHFIJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIEOOBHFIJO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHJLFDDJEPE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJOMALJCNHD != 0)
		{
			num ^= MJOMALJCNHD.GetHashCode();
		}
		if (OIEOOBHFIJO != 0)
		{
			num ^= OIEOOBHFIJO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
