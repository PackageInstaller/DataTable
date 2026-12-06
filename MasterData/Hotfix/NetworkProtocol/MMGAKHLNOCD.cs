using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MMGAKHLNOCD : IMessage<MMGAKHLNOCD>, IMessage, IEquatable<MMGAKHLNOCD>, IDeepCloneable<MMGAKHLNOCD>, IBufferMessage
{
	private static readonly MessageParser<MMGAKHLNOCD> MMNJJHHIGGP = new MessageParser<MMGAKHLNOCD>(() => new MMGAKHLNOCD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AIKNDDGBIDL = 1;

	private static readonly FieldCodec<MJDMIPNMJDN> KKMBFCFKMKM = FieldCodec.ForMessage(10u, MJDMIPNMJDN.IDHIIDONIOL);

	private readonly RepeatedField<MJDMIPNMJDN> EKHGKBKCIMK = new RepeatedField<MJDMIPNMJDN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MMGAKHLNOCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MJDMIPNMJDN> HHCCPINIOMA => EKHGKBKCIMK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMGAKHLNOCD Clone()
	{
		return new MMGAKHLNOCD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMGAKHLNOCD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		return Equals(FAGMGGJEEDO as MMGAKHLNOCD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MMGAKHLNOCD FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MMGAKHLNOCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EKHGKBKCIMK.Add(FAGMGGJEEDO.EKHGKBKCIMK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EKHGKBKCIMK.WriteTo(ref PIDKCNDGKEF, KKMBFCFKMKM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMGAKHLNOCD(MMGAKHLNOCD FAGMGGJEEDO)
		: this()
	{
		EKHGKBKCIMK = FAGMGGJEEDO.EKHGKBKCIMK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
}
