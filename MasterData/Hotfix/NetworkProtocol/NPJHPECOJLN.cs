using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NPJHPECOJLN : IMessage<NPJHPECOJLN>, IMessage, IEquatable<NPJHPECOJLN>, IDeepCloneable<NPJHPECOJLN>, IBufferMessage
{
	private static readonly MessageParser<NPJHPECOJLN> MMNJJHHIGGP = new MessageParser<NPJHPECOJLN>(() => new NPJHPECOJLN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFJHCKNIHOK = 1;

	private static readonly MapField<uint, uint>.Codec CEADEBMNANE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> KGIGPABCNIL = new MapField<uint, uint>();

	public const int HFGKBFAHCBP = 2;

	private uint ANOFLGBOKHD;

	public const int LLPPHICIIAI = 3;

	private static readonly MapField<uint, APKHAOCKAAP>.Codec BMPCEMMHABF = new MapField<uint, APKHAOCKAAP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, APKHAOCKAAP.IDHIIDONIOL), 26u);

	private readonly MapField<uint, APKHAOCKAAP> HIMKFFPMIGD = new MapField<uint, APKHAOCKAAP>();

	public const int NJJOJHOPHIK = 4;

	private static readonly MapField<uint, APKHAOCKAAP>.Codec JJPCFKHLNOI = new MapField<uint, APKHAOCKAAP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, APKHAOCKAAP.IDHIIDONIOL), 34u);

	private readonly MapField<uint, APKHAOCKAAP> HNONOOEGADK = new MapField<uint, APKHAOCKAAP>();

	public const int AIIJNKMOBJO = 5;

	private uint MHJELLFJIKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NPJHPECOJLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PracticeBossReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NNNILBJNMKB => KGIGPABCNIL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NMGCIHPGCHC
	{
		get
		{
			return ANOFLGBOKHD;
		}
		set
		{
			ANOFLGBOKHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, APKHAOCKAAP> IBDOBBOJOIA => HIMKFFPMIGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, APKHAOCKAAP> CCBFOEDFJDD => HNONOOEGADK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JGAGOMHMHLM
	{
		get
		{
			return MHJELLFJIKP;
		}
		set
		{
			MHJELLFJIKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += KGIGPABCNIL.CalculateSize(CEADEBMNANE);
		if (NMGCIHPGCHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMGCIHPGCHC);
		}
		num += HIMKFFPMIGD.CalculateSize(BMPCEMMHABF);
		num += HNONOOEGADK.CalculateSize(JJPCFKHLNOI);
		if (JGAGOMHMHLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGAGOMHMHLM);
		}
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
		KGIGPABCNIL.WriteTo(ref PIDKCNDGKEF, CEADEBMNANE);
		if (NMGCIHPGCHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NMGCIHPGCHC);
		}
		HIMKFFPMIGD.WriteTo(ref PIDKCNDGKEF, BMPCEMMHABF);
		HNONOOEGADK.WriteTo(ref PIDKCNDGKEF, JJPCFKHLNOI);
		if (JGAGOMHMHLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JGAGOMHMHLM);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPJHPECOJLN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NNNILBJNMKB.GetHashCode();
		if (NMGCIHPGCHC != 0)
		{
			num ^= NMGCIHPGCHC.GetHashCode();
		}
		num ^= IBDOBBOJOIA.GetHashCode();
		num ^= CCBFOEDFJDD.GetHashCode();
		if (JGAGOMHMHLM != 0)
		{
			num ^= JGAGOMHMHLM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NPJHPECOJLN Clone()
	{
		return new NPJHPECOJLN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPJHPECOJLN(NPJHPECOJLN FAGMGGJEEDO)
		: this()
	{
		KGIGPABCNIL = FAGMGGJEEDO.KGIGPABCNIL.Clone();
		ANOFLGBOKHD = FAGMGGJEEDO.ANOFLGBOKHD;
		HIMKFFPMIGD = FAGMGGJEEDO.HIMKFFPMIGD.Clone();
		HNONOOEGADK = FAGMGGJEEDO.HNONOOEGADK.Clone();
		MHJELLFJIKP = FAGMGGJEEDO.MHJELLFJIKP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NPJHPECOJLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KGIGPABCNIL.Add(FAGMGGJEEDO.KGIGPABCNIL);
			if (FAGMGGJEEDO.NMGCIHPGCHC != 0)
			{
				NMGCIHPGCHC = FAGMGGJEEDO.NMGCIHPGCHC;
			}
			HIMKFFPMIGD.Add(FAGMGGJEEDO.HIMKFFPMIGD);
			HNONOOEGADK.Add(FAGMGGJEEDO.HNONOOEGADK);
			if (FAGMGGJEEDO.JGAGOMHMHLM != 0)
			{
				JGAGOMHMHLM = FAGMGGJEEDO.JGAGOMHMHLM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NPJHPECOJLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NNNILBJNMKB.Equals(FAGMGGJEEDO.NNNILBJNMKB))
		{
			return false;
		}
		if (NMGCIHPGCHC != FAGMGGJEEDO.NMGCIHPGCHC)
		{
			return false;
		}
		if (!IBDOBBOJOIA.Equals(FAGMGGJEEDO.IBDOBBOJOIA))
		{
			return false;
		}
		if (!CCBFOEDFJDD.Equals(FAGMGGJEEDO.CCBFOEDFJDD))
		{
			return false;
		}
		if (JGAGOMHMHLM != FAGMGGJEEDO.JGAGOMHMHLM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NPJHPECOJLN()
	{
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
				KGIGPABCNIL.AddEntriesFrom(ref NJLELAOLJLP, CEADEBMNANE);
				break;
			case 16u:
				NMGCIHPGCHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HIMKFFPMIGD.AddEntriesFrom(ref NJLELAOLJLP, BMPCEMMHABF);
				break;
			case 34u:
				HNONOOEGADK.AddEntriesFrom(ref NJLELAOLJLP, JJPCFKHLNOI);
				break;
			case 40u:
				JGAGOMHMHLM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
