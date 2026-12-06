using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PFMHOIHLNNB : IMessage<PFMHOIHLNNB>, IMessage, IEquatable<PFMHOIHLNNB>, IDeepCloneable<PFMHOIHLNNB>, IBufferMessage
{
	private static readonly MessageParser<PFMHOIHLNNB> MMNJJHHIGGP = new MessageParser<PFMHOIHLNNB>(() => new PFMHOIHLNNB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CHLCHEOKLOG = 1;

	private bool NHJJDGHGFHE;

	public const int HIBEJDMJJIC = 2;

	private static readonly FieldCodec<ulong> GDOBPKFNEJP = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> PLKLLADGPPJ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PFMHOIHLNNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HighPvpReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public bool CEICEIFKIBB
	{
		get
		{
			return NHJJDGHGFHE;
		}
		set
		{
			NHJJDGHGFHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> BIBAPICEIFF => PLKLLADGPPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEICEIFKIBB)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(CEICEIFKIBB);
		}
		PLKLLADGPPJ.WriteTo(ref PIDKCNDGKEF, GDOBPKFNEJP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PFMHOIHLNNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CEICEIFKIBB)
			{
				CEICEIFKIBB = FAGMGGJEEDO.CEICEIFKIBB;
			}
			PLKLLADGPPJ.Add(FAGMGGJEEDO.PLKLLADGPPJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFMHOIHLNNB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CEICEIFKIBB)
		{
			num += 2;
		}
		num += PLKLLADGPPJ.CalculateSize(GDOBPKFNEJP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFMHOIHLNNB(PFMHOIHLNNB FAGMGGJEEDO)
		: this()
	{
		NHJJDGHGFHE = FAGMGGJEEDO.NHJJDGHGFHE;
		PLKLLADGPPJ = FAGMGGJEEDO.PLKLLADGPPJ.Clone();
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
			case 8u:
				CEICEIFKIBB = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
			case 18u:
				PLKLLADGPPJ.AddEntriesFrom(ref NJLELAOLJLP, GDOBPKFNEJP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFMHOIHLNNB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFMHOIHLNNB Clone()
	{
		return new PFMHOIHLNNB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CEICEIFKIBB)
		{
			num ^= CEICEIFKIBB.GetHashCode();
		}
		num ^= PLKLLADGPPJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PFMHOIHLNNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CEICEIFKIBB != FAGMGGJEEDO.CEICEIFKIBB)
		{
			return false;
		}
		if (!PLKLLADGPPJ.Equals(FAGMGGJEEDO.PLKLLADGPPJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
