using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BPMEIGEDOFM : IMessage<BPMEIGEDOFM>, IMessage, IEquatable<BPMEIGEDOFM>, IDeepCloneable<BPMEIGEDOFM>, IBufferMessage
{
	private static readonly MessageParser<BPMEIGEDOFM> MMNJJHHIGGP = new MessageParser<BPMEIGEDOFM>(() => new BPMEIGEDOFM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AIKNDDGBIDL = 1;

	private static readonly FieldCodec<HGDLAOFPDJA> KKMBFCFKMKM = FieldCodec.ForMessage(10u, HGDLAOFPDJA.IDHIIDONIOL);

	private readonly RepeatedField<HGDLAOFPDJA> EKHGKBKCIMK = new RepeatedField<HGDLAOFPDJA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BPMEIGEDOFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HGDLAOFPDJA> HHCCPINIOMA => EKHGKBKCIMK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPMEIGEDOFM(BPMEIGEDOFM FAGMGGJEEDO)
		: this()
	{
		EKHGKBKCIMK = FAGMGGJEEDO.EKHGKBKCIMK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BPMEIGEDOFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EKHGKBKCIMK.Add(FAGMGGJEEDO.EKHGKBKCIMK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				EKHGKBKCIMK.AddEntriesFrom(ref NJLELAOLJLP, KKMBFCFKMKM);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPMEIGEDOFM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPMEIGEDOFM Clone()
	{
		return new BPMEIGEDOFM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EKHGKBKCIMK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += EKHGKBKCIMK.CalculateSize(KKMBFCFKMKM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EKHGKBKCIMK.WriteTo(ref PIDKCNDGKEF, KKMBFCFKMKM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BPMEIGEDOFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EKHGKBKCIMK.Equals(FAGMGGJEEDO.EKHGKBKCIMK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPMEIGEDOFM()
	{
	}
}
