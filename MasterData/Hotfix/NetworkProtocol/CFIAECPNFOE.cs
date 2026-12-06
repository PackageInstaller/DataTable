using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CFIAECPNFOE : IMessage<CFIAECPNFOE>, IMessage, IEquatable<CFIAECPNFOE>, IDeepCloneable<CFIAECPNFOE>, IBufferMessage
{
	private static readonly MessageParser<CFIAECPNFOE> MMNJJHHIGGP = new MessageParser<CFIAECPNFOE>(() => new CFIAECPNFOE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FEFNOIHIMIH = 1;

	private static readonly FieldCodec<long> JMNOFOPCEAP = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> ILEPBFECLBB = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CFIAECPNFOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<long> FHDHKCANPLA => ILEPBFECLBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFIAECPNFOE Clone()
	{
		return new CFIAECPNFOE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(CFIAECPNFOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ILEPBFECLBB.Add(FAGMGGJEEDO.ILEPBFECLBB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ILEPBFECLBB.GetHashCode();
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
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				ILEPBFECLBB.AddEntriesFrom(ref NJLELAOLJLP, JMNOFOPCEAP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFIAECPNFOE(CFIAECPNFOE FAGMGGJEEDO)
		: this()
	{
		ILEPBFECLBB = FAGMGGJEEDO.ILEPBFECLBB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ILEPBFECLBB.CalculateSize(JMNOFOPCEAP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CFIAECPNFOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ILEPBFECLBB.Equals(FAGMGGJEEDO.ILEPBFECLBB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFIAECPNFOE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFIAECPNFOE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ILEPBFECLBB.WriteTo(ref PIDKCNDGKEF, JMNOFOPCEAP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
