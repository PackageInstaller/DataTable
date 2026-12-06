using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PHIPPOLNLNF : IMessage<PHIPPOLNLNF>, IMessage, IEquatable<PHIPPOLNLNF>, IDeepCloneable<PHIPPOLNLNF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PHIPPOLNLNF> MMNJJHHIGGP = new MessageParser<PHIPPOLNLNF>(() => new PHIPPOLNLNF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOMFEELIAMI = 1;

	private static readonly MapField<uint, BELNHMPKJFP>.Codec DFDOJLNOMEC = new MapField<uint, BELNHMPKJFP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BELNHMPKJFP.IDHIIDONIOL), 10u);

	private readonly MapField<uint, BELNHMPKJFP> JOAMJMMGLNE = new MapField<uint, BELNHMPKJFP>();

	public const int OBCACOIFIML = 2;

	private static readonly MapField<uint, long>.Codec LEALDFHFJCB = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 18u);

	private readonly MapField<uint, long> ELJPKPONEMA = new MapField<uint, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PHIPPOLNLNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, BELNHMPKJFP> DPKKCNDIHKI => JOAMJMMGLNE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> IPGJFMJCEBE => ELJPKPONEMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHIPPOLNLNF);
	}

	public uint KGGCAEPMFHB()
	{
		return 12501u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHIPPOLNLNF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHIPPOLNLNF Clone()
	{
		return new PHIPPOLNLNF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHIPPOLNLNF(PHIPPOLNLNF FAGMGGJEEDO)
		: this()
	{
		JOAMJMMGLNE = FAGMGGJEEDO.JOAMJMMGLNE.Clone();
		ELJPKPONEMA = FAGMGGJEEDO.ELJPKPONEMA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JOAMJMMGLNE.CalculateSize(DFDOJLNOMEC);
		num += ELJPKPONEMA.CalculateSize(LEALDFHFJCB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PHIPPOLNLNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DPKKCNDIHKI.Equals(FAGMGGJEEDO.DPKKCNDIHKI))
		{
			return false;
		}
		if (!IPGJFMJCEBE.Equals(FAGMGGJEEDO.IPGJFMJCEBE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DPKKCNDIHKI.GetHashCode();
		num ^= IPGJFMJCEBE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JOAMJMMGLNE.WriteTo(ref PIDKCNDGKEF, DFDOJLNOMEC);
		ELJPKPONEMA.WriteTo(ref PIDKCNDGKEF, LEALDFHFJCB);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PHIPPOLNLNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JOAMJMMGLNE.Add(FAGMGGJEEDO.JOAMJMMGLNE);
			ELJPKPONEMA.Add(FAGMGGJEEDO.ELJPKPONEMA);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				JOAMJMMGLNE.AddEntriesFrom(ref NJLELAOLJLP, DFDOJLNOMEC);
				break;
			case 18u:
				ELJPKPONEMA.AddEntriesFrom(ref NJLELAOLJLP, LEALDFHFJCB);
				break;
			}
		}
	}
}
