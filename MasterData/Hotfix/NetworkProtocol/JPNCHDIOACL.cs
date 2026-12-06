using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JPNCHDIOACL : IMessage<JPNCHDIOACL>, IMessage, IEquatable<JPNCHDIOACL>, IDeepCloneable<JPNCHDIOACL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JPNCHDIOACL> MMNJJHHIGGP = new MessageParser<JPNCHDIOACL>(() => new JPNCHDIOACL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FICDMFOMPHF = 1;

	private static readonly FieldCodec<JMJIHBDNBHF> GLDBOELFAOH = FieldCodec.ForMessage(10u, JMJIHBDNBHF.IDHIIDONIOL);

	private readonly RepeatedField<JMJIHBDNBHF> FJMLFEMHABN = new RepeatedField<JMJIHBDNBHF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JPNCHDIOACL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JMJIHBDNBHF> BMFAOGJCOKA => FJMLFEMHABN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPNCHDIOACL);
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
	public bool Equals(JPNCHDIOACL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FJMLFEMHABN.Equals(FAGMGGJEEDO.FJMLFEMHABN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPNCHDIOACL(JPNCHDIOACL FAGMGGJEEDO)
		: this()
	{
		FJMLFEMHABN = FAGMGGJEEDO.FJMLFEMHABN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10833u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPNCHDIOACL Clone()
	{
		return new JPNCHDIOACL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPNCHDIOACL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FJMLFEMHABN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				FJMLFEMHABN.AddEntriesFrom(ref NJLELAOLJLP, GLDBOELFAOH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JPNCHDIOACL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FJMLFEMHABN.Add(FAGMGGJEEDO.FJMLFEMHABN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FJMLFEMHABN.CalculateSize(GLDBOELFAOH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FJMLFEMHABN.WriteTo(ref PIDKCNDGKEF, GLDBOELFAOH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
