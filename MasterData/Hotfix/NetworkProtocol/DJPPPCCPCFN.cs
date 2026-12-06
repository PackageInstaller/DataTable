using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DJPPPCCPCFN : IMessage<DJPPPCCPCFN>, IMessage, IEquatable<DJPPPCCPCFN>, IDeepCloneable<DJPPPCCPCFN>, IBufferMessage
{
	private static readonly MessageParser<DJPPPCCPCFN> MMNJJHHIGGP = new MessageParser<DJPPPCCPCFN>(() => new DJPPPCCPCFN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFCCKLDCP = 1;

	private static readonly MapField<uint, IDPELMDLEKL>.Codec NDLHAFIONHP = new MapField<uint, IDPELMDLEKL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IDPELMDLEKL.IDHIIDONIOL), 10u);

	private readonly MapField<uint, IDPELMDLEKL> KKJEIFLFKKB = new MapField<uint, IDPELMDLEKL>();

	public const int GHIFMDKICNB = 2;

	private uint NEBEOEIEGAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DJPPPCCPCFN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IDPELMDLEKL> CHBIKBFNFHL => KKJEIFLFKKB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KKJEIFLFKKB.WriteTo(ref PIDKCNDGKEF, NDLHAFIONHP);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJPPPCCPCFN(DJPPPCCPCFN FAGMGGJEEDO)
		: this()
	{
		KKJEIFLFKKB = FAGMGGJEEDO.KKJEIFLFKKB.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJPPPCCPCFN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += KKJEIFLFKKB.CalculateSize(NDLHAFIONHP);
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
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
		num ^= CHBIKBFNFHL.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DJPPPCCPCFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CHBIKBFNFHL.Equals(FAGMGGJEEDO.CHBIKBFNFHL))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DJPPPCCPCFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KKJEIFLFKKB.Add(FAGMGGJEEDO.KKJEIFLFKKB);
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public DJPPPCCPCFN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJPPPCCPCFN Clone()
	{
		return new DJPPPCCPCFN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				KKJEIFLFKKB.AddEntriesFrom(ref NJLELAOLJLP, NDLHAFIONHP);
				break;
			case 16u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
