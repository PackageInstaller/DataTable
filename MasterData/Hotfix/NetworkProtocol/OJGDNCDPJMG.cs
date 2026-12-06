using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OJGDNCDPJMG : IMessage<OJGDNCDPJMG>, IMessage, IEquatable<OJGDNCDPJMG>, IDeepCloneable<OJGDNCDPJMG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OJGDNCDPJMG> MMNJJHHIGGP = new MessageParser<OJGDNCDPJMG>(() => new OJGDNCDPJMG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HBLEOFKHKMD = 1;

	private static readonly FieldCodec<uint> CPBNHIEOGJL = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> DNPCEMAHNOG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OJGDNCDPJMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AsyncPvpReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NFPOOAEMIOM => DNPCEMAHNOG;

	public uint KGGCAEPMFHB()
	{
		return 22962u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DNPCEMAHNOG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OJGDNCDPJMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DNPCEMAHNOG.Equals(FAGMGGJEEDO.DNPCEMAHNOG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJGDNCDPJMG Clone()
	{
		return new OJGDNCDPJMG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJGDNCDPJMG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OJGDNCDPJMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DNPCEMAHNOG.Add(FAGMGGJEEDO.DNPCEMAHNOG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				DNPCEMAHNOG.AddEntriesFrom(ref NJLELAOLJLP, CPBNHIEOGJL);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DNPCEMAHNOG.WriteTo(ref PIDKCNDGKEF, CPBNHIEOGJL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJGDNCDPJMG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DNPCEMAHNOG.CalculateSize(CPBNHIEOGJL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJGDNCDPJMG(OJGDNCDPJMG FAGMGGJEEDO)
		: this()
	{
		DNPCEMAHNOG = FAGMGGJEEDO.DNPCEMAHNOG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
