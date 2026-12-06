using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DLOEOFPJMDI : IMessage<DLOEOFPJMDI>, IMessage, IEquatable<DLOEOFPJMDI>, IDeepCloneable<DLOEOFPJMDI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DLOEOFPJMDI> MMNJJHHIGGP = new MessageParser<DLOEOFPJMDI>(() => new DLOEOFPJMDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JPGLLBOHKLL = 4;

	private static readonly MapField<uint, JDEJMJAMGAI>.Codec DIBAPNPLGHK = new MapField<uint, JDEJMJAMGAI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JDEJMJAMGAI.IDHIIDONIOL), 34u);

	private readonly MapField<uint, JDEJMJAMGAI> CGMEBDNGHBD = new MapField<uint, JDEJMJAMGAI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DLOEOFPJMDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JDEJMJAMGAI> FDAHKFEJPBI => CGMEBDNGHBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CGMEBDNGHBD.WriteTo(ref PIDKCNDGKEF, DIBAPNPLGHK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 34)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				CGMEBDNGHBD.AddEntriesFrom(ref NJLELAOLJLP, DIBAPNPLGHK);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FDAHKFEJPBI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DLOEOFPJMDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FDAHKFEJPBI.Equals(FAGMGGJEEDO.FDAHKFEJPBI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLOEOFPJMDI(DLOEOFPJMDI FAGMGGJEEDO)
		: this()
	{
		CGMEBDNGHBD = FAGMGGJEEDO.CGMEBDNGHBD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29244u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CGMEBDNGHBD.CalculateSize(DIBAPNPLGHK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLOEOFPJMDI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLOEOFPJMDI Clone()
	{
		return new DLOEOFPJMDI(this);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DLOEOFPJMDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CGMEBDNGHBD.Add(FAGMGGJEEDO.CGMEBDNGHBD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLOEOFPJMDI);
	}
}
