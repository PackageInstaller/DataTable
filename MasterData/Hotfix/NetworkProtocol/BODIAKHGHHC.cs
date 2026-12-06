using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BODIAKHGHHC : IMessage<BODIAKHGHHC>, IMessage, IEquatable<BODIAKHGHHC>, IDeepCloneable<BODIAKHGHHC>, IBufferMessage
{
	private static readonly MessageParser<BODIAKHGHHC> MMNJJHHIGGP = new MessageParser<BODIAKHGHHC>(() => new BODIAKHGHHC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EAEDNPFALLN = 1;

	private static readonly FieldCodec<LHCJKDJHBAK> PLJHLIEMNJM = FieldCodec.ForMessage(10u, LHCJKDJHBAK.IDHIIDONIOL);

	private readonly RepeatedField<LHCJKDJHBAK> JIICBPILBFO = new RepeatedField<LHCJKDJHBAK>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BODIAKHGHHC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LHCJKDJHBAK> IIPLJJGIPHD => JIICBPILBFO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BODIAKHGHHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JIICBPILBFO.Equals(FAGMGGJEEDO.JIICBPILBFO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BODIAKHGHHC Clone()
	{
		return new BODIAKHGHHC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JIICBPILBFO.CalculateSize(PLJHLIEMNJM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				JIICBPILBFO.AddEntriesFrom(ref NJLELAOLJLP, PLJHLIEMNJM);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BODIAKHGHHC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JIICBPILBFO.WriteTo(ref PIDKCNDGKEF, PLJHLIEMNJM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BODIAKHGHHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JIICBPILBFO.Add(FAGMGGJEEDO.JIICBPILBFO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BODIAKHGHHC(BODIAKHGHHC FAGMGGJEEDO)
		: this()
	{
		JIICBPILBFO = FAGMGGJEEDO.JIICBPILBFO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BODIAKHGHHC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JIICBPILBFO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
