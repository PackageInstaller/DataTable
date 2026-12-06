using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JDEJMJAMGAI : IMessage<JDEJMJAMGAI>, IMessage, IEquatable<JDEJMJAMGAI>, IDeepCloneable<JDEJMJAMGAI>, IBufferMessage
{
	private static readonly MessageParser<JDEJMJAMGAI> MMNJJHHIGGP = new MessageParser<JDEJMJAMGAI>(() => new JDEJMJAMGAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OKMLHDAHKMB = 1;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int KBPICMIPFAE = 2;

	private ByteString BNDCECEADME = ByteString.Empty;

	public const int PIEDIFEKKAI = 3;

	private static readonly MapField<uint, PELBMGMLDEN>.Codec PLCBPDCANMJ = new MapField<uint, PELBMGMLDEN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PELBMGMLDEN.IDHIIDONIOL), 26u);

	private readonly MapField<uint, PELBMGMLDEN> DFNCPJMJIDM = new MapField<uint, PELBMGMLDEN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JDEJMJAMGAI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString PLNKLPAGDGJ
	{
		get
		{
			return BNDCECEADME;
		}
		set
		{
			BNDCECEADME = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, PELBMGMLDEN> NMFOMJGCGAG => DFNCPJMJIDM;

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
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 18u:
				PLNKLPAGDGJ = NJLELAOLJLP.ReadBytes();
				break;
			case 26u:
				DFNCPJMJIDM.AddEntriesFrom(ref NJLELAOLJLP, PLCBPDCANMJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDEJMJAMGAI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JDEJMJAMGAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (PLNKLPAGDGJ != FAGMGGJEEDO.PLNKLPAGDGJ)
		{
			return false;
		}
		if (!NMFOMJGCGAG.Equals(FAGMGGJEEDO.NMFOMJGCGAG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		if (PLNKLPAGDGJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteBytes(PLNKLPAGDGJ);
		}
		DFNCPJMJIDM.WriteTo(ref PIDKCNDGKEF, PLCBPDCANMJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDEJMJAMGAI(JDEJMJAMGAI FAGMGGJEEDO)
		: this()
	{
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		BNDCECEADME = FAGMGGJEEDO.BNDCECEADME;
		DFNCPJMJIDM = FAGMGGJEEDO.DFNCPJMJIDM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as JDEJMJAMGAI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JDEJMJAMGAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			if (FAGMGGJEEDO.PLNKLPAGDGJ.Length != 0)
			{
				PLNKLPAGDGJ = FAGMGGJEEDO.PLNKLPAGDGJ;
			}
			DFNCPJMJIDM.Add(FAGMGGJEEDO.DFNCPJMJIDM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDEJMJAMGAI Clone()
	{
		return new JDEJMJAMGAI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		if (PLNKLPAGDGJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(PLNKLPAGDGJ);
		}
		num += DFNCPJMJIDM.CalculateSize(PLCBPDCANMJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CDLGLPAMBLK.GetHashCode();
		if (PLNKLPAGDGJ.Length != 0)
		{
			num ^= PLNKLPAGDGJ.GetHashCode();
		}
		num ^= NMFOMJGCGAG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
