using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CADEFBNLODC : IMessage<CADEFBNLODC>, IMessage, IEquatable<CADEFBNLODC>, IDeepCloneable<CADEFBNLODC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CADEFBNLODC> MMNJJHHIGGP = new MessageParser<CADEFBNLODC>(() => new CADEFBNLODC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int GMHIEDPKOLI = 2;

	private static readonly MapField<uint, HILFKKKNJLI>.Codec EAHHHEENIIJ = new MapField<uint, HILFKKKNJLI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HILFKKKNJLI.IDHIIDONIOL), 18u);

	private readonly MapField<uint, HILFKKKNJLI> FEENMAJJHJJ = new MapField<uint, HILFKKKNJLI>();

	public const int FEMFMMHEPND = 3;

	private static readonly FieldCodec<uint> MLHEIKFAFLH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GPALEMEOPNB = new RepeatedField<uint>();

	public const int GDGBHEOFEEC = 4;

	private static readonly FieldCodec<uint> NJDAGMBDGCJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OMDGHFEICFK = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CADEFBNLODC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(87);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HILFKKKNJLI> HPOFMLPILJM => FEENMAJJHJJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IGGMDFIFEJF => GPALEMEOPNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GFCBODPNPKI => OMDGHFEICFK;

	public uint KGGCAEPMFHB()
	{
		return 21752u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		num ^= HPOFMLPILJM.GetHashCode();
		num ^= GPALEMEOPNB.GetHashCode();
		num ^= OMDGHFEICFK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CADEFBNLODC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CADEFBNLODC Clone()
	{
		return new CADEFBNLODC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CADEFBNLODC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!HPOFMLPILJM.Equals(FAGMGGJEEDO.HPOFMLPILJM))
		{
			return false;
		}
		if (!GPALEMEOPNB.Equals(FAGMGGJEEDO.GPALEMEOPNB))
		{
			return false;
		}
		if (!OMDGHFEICFK.Equals(FAGMGGJEEDO.OMDGHFEICFK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		FEENMAJJHJJ.WriteTo(ref PIDKCNDGKEF, EAHHHEENIIJ);
		GPALEMEOPNB.WriteTo(ref PIDKCNDGKEF, MLHEIKFAFLH);
		OMDGHFEICFK.WriteTo(ref PIDKCNDGKEF, NJDAGMBDGCJ);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				FEENMAJJHJJ.AddEntriesFrom(ref NJLELAOLJLP, EAHHHEENIIJ);
				break;
			case 24u:
			case 26u:
				GPALEMEOPNB.AddEntriesFrom(ref NJLELAOLJLP, MLHEIKFAFLH);
				break;
			case 32u:
			case 34u:
				OMDGHFEICFK.AddEntriesFrom(ref NJLELAOLJLP, NJDAGMBDGCJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CADEFBNLODC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CADEFBNLODC(CADEFBNLODC FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		FEENMAJJHJJ = FAGMGGJEEDO.FEENMAJJHJJ.Clone();
		GPALEMEOPNB = FAGMGGJEEDO.GPALEMEOPNB.Clone();
		OMDGHFEICFK = FAGMGGJEEDO.OMDGHFEICFK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += FEENMAJJHJJ.CalculateSize(EAHHHEENIIJ);
		num += GPALEMEOPNB.CalculateSize(MLHEIKFAFLH);
		num += OMDGHFEICFK.CalculateSize(NJDAGMBDGCJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CADEFBNLODC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			FEENMAJJHJJ.Add(FAGMGGJEEDO.FEENMAJJHJJ);
			GPALEMEOPNB.Add(FAGMGGJEEDO.GPALEMEOPNB);
			OMDGHFEICFK.Add(FAGMGGJEEDO.OMDGHFEICFK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
