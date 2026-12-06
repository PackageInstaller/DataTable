using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MALOBHBEHJC : IMessage<MALOBHBEHJC>, IMessage, IEquatable<MALOBHBEHJC>, IDeepCloneable<MALOBHBEHJC>, IBufferMessage
{
	private static readonly MessageParser<MALOBHBEHJC> MMNJJHHIGGP = new MessageParser<MALOBHBEHJC>(() => new MALOBHBEHJC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GOMKDOADGLI = 1;

	private static readonly MapField<uint, bool>.Codec ECGMHDLGECG = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> KMBHFNOKILM = new MapField<uint, bool>();

	public const int BEDLFONJJDG = 2;

	private static readonly MapField<uint, bool>.Codec INFIMCKDEBM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> OEDBKJOBFPB = new MapField<uint, bool>();

	public const int OFCDJDACAPF = 3;

	private static readonly MapField<uint, bool>.Codec HHBBPLDMMDB = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> LKFAJALFEPM = new MapField<uint, bool>();

	public const int AMOCCCIOJBP = 4;

	private static readonly MapField<uint, bool>.Codec LKOJJPCEDGL = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> BHOMGNFOJEG = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MALOBHBEHJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> BOGGAAAKMCA => KMBHFNOKILM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> GDGDELMJCPI => OEDBKJOBFPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> FJJCMIECJCN => LKFAJALFEPM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> BLEEPHPJDJO => BHOMGNFOJEG;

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
		return Equals(FAGMGGJEEDO as MALOBHBEHJC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KMBHFNOKILM.CalculateSize(ECGMHDLGECG);
		num += OEDBKJOBFPB.CalculateSize(INFIMCKDEBM);
		num += LKFAJALFEPM.CalculateSize(HHBBPLDMMDB);
		num += BHOMGNFOJEG.CalculateSize(LKOJJPCEDGL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MALOBHBEHJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BOGGAAAKMCA.Equals(FAGMGGJEEDO.BOGGAAAKMCA))
		{
			return false;
		}
		if (!GDGDELMJCPI.Equals(FAGMGGJEEDO.GDGDELMJCPI))
		{
			return false;
		}
		if (!FJJCMIECJCN.Equals(FAGMGGJEEDO.FJJCMIECJCN))
		{
			return false;
		}
		if (!BLEEPHPJDJO.Equals(FAGMGGJEEDO.BLEEPHPJDJO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KMBHFNOKILM.WriteTo(ref PIDKCNDGKEF, ECGMHDLGECG);
		OEDBKJOBFPB.WriteTo(ref PIDKCNDGKEF, INFIMCKDEBM);
		LKFAJALFEPM.WriteTo(ref PIDKCNDGKEF, HHBBPLDMMDB);
		BHOMGNFOJEG.WriteTo(ref PIDKCNDGKEF, LKOJJPCEDGL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MALOBHBEHJC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MALOBHBEHJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KMBHFNOKILM.Add(FAGMGGJEEDO.KMBHFNOKILM);
			OEDBKJOBFPB.Add(FAGMGGJEEDO.OEDBKJOBFPB);
			LKFAJALFEPM.Add(FAGMGGJEEDO.LKFAJALFEPM);
			BHOMGNFOJEG.Add(FAGMGGJEEDO.BHOMGNFOJEG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MALOBHBEHJC Clone()
	{
		return new MALOBHBEHJC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BOGGAAAKMCA.GetHashCode();
		num ^= GDGDELMJCPI.GetHashCode();
		num ^= FJJCMIECJCN.GetHashCode();
		num ^= BLEEPHPJDJO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MALOBHBEHJC(MALOBHBEHJC FAGMGGJEEDO)
		: this()
	{
		KMBHFNOKILM = FAGMGGJEEDO.KMBHFNOKILM.Clone();
		OEDBKJOBFPB = FAGMGGJEEDO.OEDBKJOBFPB.Clone();
		LKFAJALFEPM = FAGMGGJEEDO.LKFAJALFEPM.Clone();
		BHOMGNFOJEG = FAGMGGJEEDO.BHOMGNFOJEG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				KMBHFNOKILM.AddEntriesFrom(ref NJLELAOLJLP, ECGMHDLGECG);
				break;
			case 18u:
				OEDBKJOBFPB.AddEntriesFrom(ref NJLELAOLJLP, INFIMCKDEBM);
				break;
			case 26u:
				LKFAJALFEPM.AddEntriesFrom(ref NJLELAOLJLP, HHBBPLDMMDB);
				break;
			case 34u:
				BHOMGNFOJEG.AddEntriesFrom(ref NJLELAOLJLP, LKOJJPCEDGL);
				break;
			}
		}
	}
}
