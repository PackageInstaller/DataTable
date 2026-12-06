using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BACLDCBLLNI : IMessage<BACLDCBLLNI>, IMessage, IEquatable<BACLDCBLLNI>, IDeepCloneable<BACLDCBLLNI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BACLDCBLLNI> MMNJJHHIGGP = new MessageParser<BACLDCBLLNI>(() => new BACLDCBLLNI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NJIIBOOACAH = 1;

	private static readonly FieldCodec<uint> PJJJPMHMCHA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> AOBBCDCDNCC = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BACLDCBLLNI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(146);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> INELHKGBGEE => AOBBCDCDNCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BACLDCBLLNI Clone()
	{
		return new BACLDCBLLNI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BACLDCBLLNI(BACLDCBLLNI FAGMGGJEEDO)
		: this()
	{
		AOBBCDCDNCC = FAGMGGJEEDO.AOBBCDCDNCC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				AOBBCDCDNCC.AddEntriesFrom(ref NJLELAOLJLP, PJJJPMHMCHA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BACLDCBLLNI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AOBBCDCDNCC.CalculateSize(PJJJPMHMCHA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AOBBCDCDNCC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BACLDCBLLNI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BACLDCBLLNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AOBBCDCDNCC.Add(FAGMGGJEEDO.AOBBCDCDNCC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AOBBCDCDNCC.WriteTo(ref PIDKCNDGKEF, PJJJPMHMCHA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12605u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BACLDCBLLNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AOBBCDCDNCC.Equals(FAGMGGJEEDO.AOBBCDCDNCC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
