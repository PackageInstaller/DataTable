using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ELJBBNMGNLL : IMessage<ELJBBNMGNLL>, IMessage, IEquatable<ELJBBNMGNLL>, IDeepCloneable<ELJBBNMGNLL>, IBufferMessage
{
	private static readonly MessageParser<ELJBBNMGNLL> MMNJJHHIGGP = new MessageParser<ELJBBNMGNLL>(() => new ELJBBNMGNLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ONANEBCAKGA = 1;

	private static readonly FieldCodec<DOLMMFBECKG> HEOLCBFLMDE = FieldCodec.ForMessage(10u, DOLMMFBECKG.IDHIIDONIOL);

	private readonly RepeatedField<DOLMMFBECKG> NLLDHBODLMK = new RepeatedField<DOLMMFBECKG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ELJBBNMGNLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(190);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DOLMMFBECKG> NHHBMMJFHOA => NLLDHBODLMK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ELJBBNMGNLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NLLDHBODLMK.Equals(FAGMGGJEEDO.NLLDHBODLMK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ELJBBNMGNLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NLLDHBODLMK.Add(FAGMGGJEEDO.NLLDHBODLMK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELJBBNMGNLL(ELJBBNMGNLL FAGMGGJEEDO)
		: this()
	{
		NLLDHBODLMK = FAGMGGJEEDO.NLLDHBODLMK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NLLDHBODLMK.CalculateSize(HEOLCBFLMDE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ELJBBNMGNLL Clone()
	{
		return new ELJBBNMGNLL(this);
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
		num ^= NLLDHBODLMK.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NLLDHBODLMK.WriteTo(ref PIDKCNDGKEF, HEOLCBFLMDE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELJBBNMGNLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELJBBNMGNLL()
	{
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
				NLLDHBODLMK.AddEntriesFrom(ref NJLELAOLJLP, HEOLCBFLMDE);
			}
		}
	}
}
