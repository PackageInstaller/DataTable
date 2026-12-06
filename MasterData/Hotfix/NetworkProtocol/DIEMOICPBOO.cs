using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DIEMOICPBOO : IMessage<DIEMOICPBOO>, IMessage, IEquatable<DIEMOICPBOO>, IDeepCloneable<DIEMOICPBOO>, IBufferMessage
{
	private static readonly MessageParser<DIEMOICPBOO> MMNJJHHIGGP = new MessageParser<DIEMOICPBOO>(() => new DIEMOICPBOO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HIBKJHLILPE = 1;

	private ulong GMHKEPJKMIJ;

	public const int OCGHPKAEPFL = 2;

	private double AADOIBGMNHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DIEMOICPBOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AHJPDMPGKDO
	{
		get
		{
			return GMHKEPJKMIJ;
		}
		set
		{
			GMHKEPJKMIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AHJPDMPGKDO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(AHJPDMPGKDO);
		}
		if (DNKINNAGKKE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(DNKINNAGKKE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DIEMOICPBOO()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DIEMOICPBOO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DIEMOICPBOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AHJPDMPGKDO != 0L)
			{
				AHJPDMPGKDO = FAGMGGJEEDO.AHJPDMPGKDO;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0.0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DIEMOICPBOO Clone()
	{
		return new DIEMOICPBOO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AHJPDMPGKDO != 0L)
		{
			num ^= AHJPDMPGKDO.GetHashCode();
		}
		if (DNKINNAGKKE != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(DNKINNAGKKE);
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DIEMOICPBOO(DIEMOICPBOO FAGMGGJEEDO)
		: this()
	{
		GMHKEPJKMIJ = FAGMGGJEEDO.GMHKEPJKMIJ;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AHJPDMPGKDO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AHJPDMPGKDO);
		}
		if (DNKINNAGKKE != 0.0)
		{
			num += 9;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DIEMOICPBOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AHJPDMPGKDO != FAGMGGJEEDO.AHJPDMPGKDO)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(DNKINNAGKKE, FAGMGGJEEDO.DNKINNAGKKE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				AHJPDMPGKDO = NJLELAOLJLP.ReadUInt64();
				break;
			case 17u:
				DNKINNAGKKE = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}
}
