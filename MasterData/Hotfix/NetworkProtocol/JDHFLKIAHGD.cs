using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JDHFLKIAHGD : IMessage<JDHFLKIAHGD>, IMessage, IEquatable<JDHFLKIAHGD>, IDeepCloneable<JDHFLKIAHGD>, IBufferMessage
{
	private static readonly MessageParser<JDHFLKIAHGD> MMNJJHHIGGP = new MessageParser<JDHFLKIAHGD>(() => new JDHFLKIAHGD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AIKNDDGBIDL = 1;

	private static readonly FieldCodec<MJDMIPNMJDN> KKMBFCFKMKM = FieldCodec.ForMessage(10u, MJDMIPNMJDN.IDHIIDONIOL);

	private readonly RepeatedField<MJDMIPNMJDN> EKHGKBKCIMK = new RepeatedField<MJDMIPNMJDN>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JDHFLKIAHGD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MJDMIPNMJDN> HHCCPINIOMA => EKHGKBKCIMK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDHFLKIAHGD Clone()
	{
		return new JDHFLKIAHGD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDHFLKIAHGD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JDHFLKIAHGD FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JDHFLKIAHGD FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDHFLKIAHGD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDHFLKIAHGD(JDHFLKIAHGD FAGMGGJEEDO)
		: this()
	{
		EKHGKBKCIMK = FAGMGGJEEDO.EKHGKBKCIMK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
}
