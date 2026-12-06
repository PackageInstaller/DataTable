using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LKGKHIGKFDF : IMessage<LKGKHIGKFDF>, IMessage, IEquatable<LKGKHIGKFDF>, IDeepCloneable<LKGKHIGKFDF>, IBufferMessage
{
	private static readonly MessageParser<LKGKHIGKFDF> MMNJJHHIGGP = new MessageParser<LKGKHIGKFDF>(() => new LKGKHIGKFDF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFLHKMKEIPJ = 1;

	private static readonly MapField<ulong, DBEDEPKKCOG>.Codec IJFIHBGAGNO = new MapField<ulong, DBEDEPKKCOG>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DBEDEPKKCOG.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, DBEDEPKKCOG> NIHGCGJIOPB = new MapField<ulong, DBEDEPKKCOG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LKGKHIGKFDF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommonStatReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, DBEDEPKKCOG> NMDEIGADJOP => NIHGCGJIOPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NMDEIGADJOP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKGKHIGKFDF(LKGKHIGKFDF FAGMGGJEEDO)
		: this()
	{
		NIHGCGJIOPB = FAGMGGJEEDO.NIHGCGJIOPB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NIHGCGJIOPB.AddEntriesFrom(ref NJLELAOLJLP, IJFIHBGAGNO);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LKGKHIGKFDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NIHGCGJIOPB.Add(FAGMGGJEEDO.NIHGCGJIOPB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKGKHIGKFDF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKGKHIGKFDF Clone()
	{
		return new LKGKHIGKFDF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LKGKHIGKFDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NMDEIGADJOP.Equals(FAGMGGJEEDO.NMDEIGADJOP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKGKHIGKFDF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NIHGCGJIOPB.WriteTo(ref PIDKCNDGKEF, IJFIHBGAGNO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NIHGCGJIOPB.CalculateSize(IJFIHBGAGNO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
