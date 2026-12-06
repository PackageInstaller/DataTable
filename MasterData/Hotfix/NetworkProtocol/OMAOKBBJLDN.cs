using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class OMAOKBBJLDN : IMessage<OMAOKBBJLDN>, IMessage, IEquatable<OMAOKBBJLDN>, IDeepCloneable<OMAOKBBJLDN>, IBufferMessage
{
	private static readonly MessageParser<OMAOKBBJLDN> MMNJJHHIGGP = new MessageParser<OMAOKBBJLDN>(() => new OMAOKBBJLDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LBPNHOLKFAC = 1;

	private static readonly MapField<uint, uint>.Codec KACKAFHJDEC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> IEODCNEKBJE = new MapField<uint, uint>();

	public const int OJPJKIKCNHN = 2;

	private static readonly MapField<uint, uint>.Codec GMJNGDLNEEM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> NDDMMCOIKLF = new MapField<uint, uint>();

	public const int AGDPJNEDMKN = 3;

	private long FPBIFHGDLDC;

	public const int LHJKEFOMNDK = 4;

	private uint JMMOFKJLCKM;

	public const int LANIEOALAKG = 5;

	private static readonly MapField<uint, uint>.Codec JDOMDJAMGKI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> CNODCENCJPL = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OMAOKBBJLDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HNPGKBHAJEB => IEODCNEKBJE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> ODMJAANDFKJ => NDDMMCOIKLF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long JCJKCJIGLJE
	{
		get
		{
			return FPBIFHGDLDC;
		}
		set
		{
			FPBIFHGDLDC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CPLOOMLCBIG
	{
		get
		{
			return JMMOFKJLCKM;
		}
		set
		{
			JMMOFKJLCKM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> PFOHFJIMILB => CNODCENCJPL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMAOKBBJLDN(OMAOKBBJLDN FAGMGGJEEDO)
		: this()
	{
		IEODCNEKBJE = FAGMGGJEEDO.IEODCNEKBJE.Clone();
		NDDMMCOIKLF = FAGMGGJEEDO.NDDMMCOIKLF.Clone();
		FPBIFHGDLDC = FAGMGGJEEDO.FPBIFHGDLDC;
		JMMOFKJLCKM = FAGMGGJEEDO.JMMOFKJLCKM;
		CNODCENCJPL = FAGMGGJEEDO.CNODCENCJPL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IEODCNEKBJE.CalculateSize(KACKAFHJDEC);
		num += NDDMMCOIKLF.CalculateSize(GMJNGDLNEEM);
		if (JCJKCJIGLJE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JCJKCJIGLJE);
		}
		if (CPLOOMLCBIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPLOOMLCBIG);
		}
		num += CNODCENCJPL.CalculateSize(JDOMDJAMGKI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IEODCNEKBJE.WriteTo(ref PIDKCNDGKEF, KACKAFHJDEC);
		NDDMMCOIKLF.WriteTo(ref PIDKCNDGKEF, GMJNGDLNEEM);
		if (JCJKCJIGLJE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(JCJKCJIGLJE);
		}
		if (CPLOOMLCBIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CPLOOMLCBIG);
		}
		CNODCENCJPL.WriteTo(ref PIDKCNDGKEF, JDOMDJAMGKI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				IEODCNEKBJE.AddEntriesFrom(ref NJLELAOLJLP, KACKAFHJDEC);
				break;
			case 18u:
				NDDMMCOIKLF.AddEntriesFrom(ref NJLELAOLJLP, GMJNGDLNEEM);
				break;
			case 24u:
				JCJKCJIGLJE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				CPLOOMLCBIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CNODCENCJPL.AddEntriesFrom(ref NJLELAOLJLP, JDOMDJAMGKI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMAOKBBJLDN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OMAOKBBJLDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IEODCNEKBJE.Add(FAGMGGJEEDO.IEODCNEKBJE);
			NDDMMCOIKLF.Add(FAGMGGJEEDO.NDDMMCOIKLF);
			if (FAGMGGJEEDO.JCJKCJIGLJE != 0L)
			{
				JCJKCJIGLJE = FAGMGGJEEDO.JCJKCJIGLJE;
			}
			if (FAGMGGJEEDO.CPLOOMLCBIG != 0)
			{
				CPLOOMLCBIG = FAGMGGJEEDO.CPLOOMLCBIG;
			}
			CNODCENCJPL.Add(FAGMGGJEEDO.CNODCENCJPL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMAOKBBJLDN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMAOKBBJLDN Clone()
	{
		return new OMAOKBBJLDN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HNPGKBHAJEB.GetHashCode();
		num ^= ODMJAANDFKJ.GetHashCode();
		if (JCJKCJIGLJE != 0L)
		{
			num ^= JCJKCJIGLJE.GetHashCode();
		}
		if (CPLOOMLCBIG != 0)
		{
			num ^= CPLOOMLCBIG.GetHashCode();
		}
		num ^= PFOHFJIMILB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OMAOKBBJLDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HNPGKBHAJEB.Equals(FAGMGGJEEDO.HNPGKBHAJEB))
		{
			return false;
		}
		if (!ODMJAANDFKJ.Equals(FAGMGGJEEDO.ODMJAANDFKJ))
		{
			return false;
		}
		if (JCJKCJIGLJE != FAGMGGJEEDO.JCJKCJIGLJE)
		{
			return false;
		}
		if (CPLOOMLCBIG != FAGMGGJEEDO.CPLOOMLCBIG)
		{
			return false;
		}
		if (!PFOHFJIMILB.Equals(FAGMGGJEEDO.PFOHFJIMILB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
