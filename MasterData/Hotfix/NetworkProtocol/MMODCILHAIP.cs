using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;
using ProtoObject;

public sealed class MMODCILHAIP : IMessage<MMODCILHAIP>, IMessage, IEquatable<MMODCILHAIP>, IDeepCloneable<MMODCILHAIP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MMODCILHAIP> MMNJJHHIGGP = new MessageParser<MMODCILHAIP>(() => new MMODCILHAIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MJOJOCCODOF = 2;

	private StageBattle OKCIGEFNANL;

	public const int CEEOFHFENAA = 3;

	private StageOther POMJDLOGLLM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MMODCILHAIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ProtoCsmsg.StageReflection.Descriptor.MessageTypes.get_Item(68);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageBattle MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageOther BPGBGHNBPBI
	{
		get
		{
			return POMJDLOGLLM;
		}
		set
		{
			POMJDLOGLLM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMODCILHAIP()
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

	public uint KGGCAEPMFHB()
	{
		return 10327u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMODCILHAIP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMODCILHAIP(MMODCILHAIP FAGMGGJEEDO)
		: this()
	{
		OKCIGEFNANL = ((FAGMGGJEEDO.OKCIGEFNANL != null) ? FAGMGGJEEDO.OKCIGEFNANL.Clone() : null);
		POMJDLOGLLM = ((FAGMGGJEEDO.POMJDLOGLLM != null) ? FAGMGGJEEDO.POMJDLOGLLM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 18u:
				if (OKCIGEFNANL == null)
				{
					MKFKIGOPDGB = new StageBattle();
				}
				NJLELAOLJLP.ReadMessage(MKFKIGOPDGB);
				break;
			case 26u:
				if (POMJDLOGLLM == null)
				{
					BPGBGHNBPBI = new StageOther();
				}
				NJLELAOLJLP.ReadMessage(BPGBGHNBPBI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMODCILHAIP Clone()
	{
		return new MMODCILHAIP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MMODCILHAIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OKCIGEFNANL != null)
		{
			if (OKCIGEFNANL == null)
			{
				MKFKIGOPDGB = new StageBattle();
			}
			MKFKIGOPDGB.MergeFrom(FAGMGGJEEDO.MKFKIGOPDGB);
		}
		if (FAGMGGJEEDO.POMJDLOGLLM != null)
		{
			if (POMJDLOGLLM == null)
			{
				BPGBGHNBPBI = new StageOther();
			}
			BPGBGHNBPBI.MergeFrom(FAGMGGJEEDO.BPGBGHNBPBI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MMODCILHAIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MKFKIGOPDGB, FAGMGGJEEDO.MKFKIGOPDGB))
		{
			return false;
		}
		if (!object.Equals(BPGBGHNBPBI, FAGMGGJEEDO.BPGBGHNBPBI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OKCIGEFNANL != null)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (POMJDLOGLLM != null)
		{
			num ^= BPGBGHNBPBI.GetHashCode();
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
		if (OKCIGEFNANL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MKFKIGOPDGB);
		}
		if (POMJDLOGLLM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BPGBGHNBPBI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OKCIGEFNANL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MKFKIGOPDGB);
		}
		if (POMJDLOGLLM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BPGBGHNBPBI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
