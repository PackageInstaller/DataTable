using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PHHCLFGIMAM : IMessage<PHHCLFGIMAM>, IMessage, IEquatable<PHHCLFGIMAM>, IDeepCloneable<PHHCLFGIMAM>, IBufferMessage
{
	private static readonly MessageParser<PHHCLFGIMAM> MMNJJHHIGGP = new MessageParser<PHHCLFGIMAM>(() => new PHHCLFGIMAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JCAFJKBDJFC = 1;

	private static readonly FieldCodec<uint> CBIJMJGAFMJ = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> IEHNOBLLHNJ = new RepeatedField<uint>();

	public const int PGGODFINCJP = 2;

	private static readonly FieldCodec<uint> JPKHHFFEBBC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LKEJALENPPF = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PHHCLFGIMAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => KittycafeReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PFPFOFBNHBD => IEHNOBLLHNJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JCPNOKPBFLD => LKEJALENPPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PHHCLFGIMAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IEHNOBLLHNJ.Equals(FAGMGGJEEDO.IEHNOBLLHNJ))
		{
			return false;
		}
		if (!LKEJALENPPF.Equals(FAGMGGJEEDO.LKEJALENPPF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IEHNOBLLHNJ.CalculateSize(CBIJMJGAFMJ);
		num += LKEJALENPPF.CalculateSize(JPKHHFFEBBC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			case 10u:
				IEHNOBLLHNJ.AddEntriesFrom(ref NJLELAOLJLP, CBIJMJGAFMJ);
				break;
			case 16u:
			case 18u:
				LKEJALENPPF.AddEntriesFrom(ref NJLELAOLJLP, JPKHHFFEBBC);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IEHNOBLLHNJ.GetHashCode();
		num ^= LKEJALENPPF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHHCLFGIMAM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IEHNOBLLHNJ.WriteTo(ref PIDKCNDGKEF, CBIJMJGAFMJ);
		LKEJALENPPF.WriteTo(ref PIDKCNDGKEF, JPKHHFFEBBC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHHCLFGIMAM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHHCLFGIMAM Clone()
	{
		return new PHHCLFGIMAM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHHCLFGIMAM(PHHCLFGIMAM FAGMGGJEEDO)
		: this()
	{
		IEHNOBLLHNJ = FAGMGGJEEDO.IEHNOBLLHNJ.Clone();
		LKEJALENPPF = FAGMGGJEEDO.LKEJALENPPF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PHHCLFGIMAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IEHNOBLLHNJ.Add(FAGMGGJEEDO.IEHNOBLLHNJ);
			LKEJALENPPF.Add(FAGMGGJEEDO.LKEJALENPPF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
