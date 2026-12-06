using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JKNAJKNCGNN : IMessage<JKNAJKNCGNN>, IMessage, IEquatable<JKNAJKNCGNN>, IDeepCloneable<JKNAJKNCGNN>, IBufferMessage
{
	private static readonly MessageParser<JKNAJKNCGNN> MMNJJHHIGGP = new MessageParser<JKNAJKNCGNN>(() => new JKNAJKNCGNN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MHDEOGHOCDO = 1;

	private uint KCKMJMBHLPJ;

	public const int FNHKMNNIJNE = 2;

	private uint DHNGGCLGFCG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JKNAJKNCGNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JOODKGCGKOL
	{
		get
		{
			return KCKMJMBHLPJ;
		}
		set
		{
			KCKMJMBHLPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JHICILDOFFL
	{
		get
		{
			return DHNGGCLGFCG;
		}
		set
		{
			DHNGGCLGFCG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JOODKGCGKOL != 0)
		{
			num ^= JOODKGCGKOL.GetHashCode();
		}
		if (JHICILDOFFL != 0)
		{
			num ^= JHICILDOFFL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JOODKGCGKOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JOODKGCGKOL);
		}
		if (JHICILDOFFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JHICILDOFFL);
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
				JOODKGCGKOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JHICILDOFFL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JOODKGCGKOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOODKGCGKOL);
		}
		if (JHICILDOFFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHICILDOFFL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKNAJKNCGNN()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JKNAJKNCGNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JOODKGCGKOL != FAGMGGJEEDO.JOODKGCGKOL)
		{
			return false;
		}
		if (JHICILDOFFL != FAGMGGJEEDO.JHICILDOFFL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JKNAJKNCGNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JOODKGCGKOL != 0)
			{
				JOODKGCGKOL = FAGMGGJEEDO.JOODKGCGKOL;
			}
			if (FAGMGGJEEDO.JHICILDOFFL != 0)
			{
				JHICILDOFFL = FAGMGGJEEDO.JHICILDOFFL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKNAJKNCGNN Clone()
	{
		return new JKNAJKNCGNN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKNAJKNCGNN(JKNAJKNCGNN FAGMGGJEEDO)
		: this()
	{
		KCKMJMBHLPJ = FAGMGGJEEDO.KCKMJMBHLPJ;
		DHNGGCLGFCG = FAGMGGJEEDO.DHNGGCLGFCG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKNAJKNCGNN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
