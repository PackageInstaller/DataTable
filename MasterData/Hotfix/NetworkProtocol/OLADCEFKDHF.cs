using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OLADCEFKDHF : IMessage<OLADCEFKDHF>, IMessage, IEquatable<OLADCEFKDHF>, IDeepCloneable<OLADCEFKDHF>, IBufferMessage
{
	private static readonly MessageParser<OLADCEFKDHF> MMNJJHHIGGP = new MessageParser<OLADCEFKDHF>(() => new OLADCEFKDHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CENHIOECADO = 1;

	private static readonly FieldCodec<uint> OBNLKAEFGKB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> MOPGFKLHCDD = new RepeatedField<uint>();

	public const int ALBLOAKGMAJ = 2;

	private static readonly FieldCodec<uint> JJDCLAHIEFI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GDLAINEBOOM = new RepeatedField<uint>();

	public const int MJLCDAEADMD = 3;

	private uint OKKGMDFAENL;

	public const int DOFLAIIDNPH = 4;

	private uint EMHDJOAKACI;

	public const int NKIKFFBLKAA = 5;

	private static readonly FieldCodec<ulong> NHJNMPKPNDE = FieldCodec.ForUInt64(42u);

	private readonly RepeatedField<ulong> DHDFLHHFFCB = new RepeatedField<ulong>();

	public const int PJBPPLCEEKK = 6;

	private static readonly MapField<ulong, uint>.Codec BHNJPBJEHPL = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<ulong, uint> MKOIPHNHOHL = new MapField<ulong, uint>();

	public const int IILKMMALIFF = 7;

	private static readonly FieldCodec<NKONNFBHNPD> PPNJJFDAGFK = FieldCodec.ForMessage(58u, NKONNFBHNPD.IDHIIDONIOL);

	private readonly RepeatedField<NKONNFBHNPD> GMEKBNIDMCO = new RepeatedField<NKONNFBHNPD>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OLADCEFKDHF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ABMPPHLKAPF => MOPGFKLHCDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AHECBGOILFI => GDLAINEBOOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OPLJIBBDCDE
	{
		get
		{
			return OKKGMDFAENL;
		}
		set
		{
			OKKGMDFAENL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFBBLNDDNGC
	{
		get
		{
			return EMHDJOAKACI;
		}
		set
		{
			EMHDJOAKACI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> GOCKJDCIHMA => DHDFLHHFFCB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, uint> LOIGJGJHIAN => MKOIPHNHOHL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NKONNFBHNPD> OEJFAPGEMLF => GMEKBNIDMCO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLADCEFKDHF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLADCEFKDHF(OLADCEFKDHF FAGMGGJEEDO)
		: this()
	{
		MOPGFKLHCDD = FAGMGGJEEDO.MOPGFKLHCDD.Clone();
		GDLAINEBOOM = FAGMGGJEEDO.GDLAINEBOOM.Clone();
		OKKGMDFAENL = FAGMGGJEEDO.OKKGMDFAENL;
		EMHDJOAKACI = FAGMGGJEEDO.EMHDJOAKACI;
		DHDFLHHFFCB = FAGMGGJEEDO.DHDFLHHFFCB.Clone();
		MKOIPHNHOHL = FAGMGGJEEDO.MKOIPHNHOHL.Clone();
		GMEKBNIDMCO = FAGMGGJEEDO.GMEKBNIDMCO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MOPGFKLHCDD.WriteTo(ref PIDKCNDGKEF, OBNLKAEFGKB);
		GDLAINEBOOM.WriteTo(ref PIDKCNDGKEF, JJDCLAHIEFI);
		if (OPLJIBBDCDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MFBBLNDDNGC);
		}
		DHDFLHHFFCB.WriteTo(ref PIDKCNDGKEF, NHJNMPKPNDE);
		MKOIPHNHOHL.WriteTo(ref PIDKCNDGKEF, BHNJPBJEHPL);
		GMEKBNIDMCO.WriteTo(ref PIDKCNDGKEF, PPNJJFDAGFK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OLADCEFKDHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MOPGFKLHCDD.Add(FAGMGGJEEDO.MOPGFKLHCDD);
			GDLAINEBOOM.Add(FAGMGGJEEDO.GDLAINEBOOM);
			if (FAGMGGJEEDO.OPLJIBBDCDE != 0)
			{
				OPLJIBBDCDE = FAGMGGJEEDO.OPLJIBBDCDE;
			}
			if (FAGMGGJEEDO.MFBBLNDDNGC != 0)
			{
				MFBBLNDDNGC = FAGMGGJEEDO.MFBBLNDDNGC;
			}
			DHDFLHHFFCB.Add(FAGMGGJEEDO.DHDFLHHFFCB);
			MKOIPHNHOHL.Add(FAGMGGJEEDO.MKOIPHNHOHL);
			GMEKBNIDMCO.Add(FAGMGGJEEDO.GMEKBNIDMCO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MOPGFKLHCDD.CalculateSize(OBNLKAEFGKB);
		num += GDLAINEBOOM.CalculateSize(JJDCLAHIEFI);
		if (OPLJIBBDCDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBBLNDDNGC);
		}
		num += DHDFLHHFFCB.CalculateSize(NHJNMPKPNDE);
		num += MKOIPHNHOHL.CalculateSize(BHNJPBJEHPL);
		num += GMEKBNIDMCO.CalculateSize(PPNJJFDAGFK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MOPGFKLHCDD.GetHashCode();
		num ^= GDLAINEBOOM.GetHashCode();
		if (OPLJIBBDCDE != 0)
		{
			num ^= OPLJIBBDCDE.GetHashCode();
		}
		if (MFBBLNDDNGC != 0)
		{
			num ^= MFBBLNDDNGC.GetHashCode();
		}
		num ^= DHDFLHHFFCB.GetHashCode();
		num ^= LOIGJGJHIAN.GetHashCode();
		num ^= GMEKBNIDMCO.GetHashCode();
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
		return Equals(FAGMGGJEEDO as OLADCEFKDHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OLADCEFKDHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MOPGFKLHCDD.Equals(FAGMGGJEEDO.MOPGFKLHCDD))
		{
			return false;
		}
		if (!GDLAINEBOOM.Equals(FAGMGGJEEDO.GDLAINEBOOM))
		{
			return false;
		}
		if (OPLJIBBDCDE != FAGMGGJEEDO.OPLJIBBDCDE)
		{
			return false;
		}
		if (MFBBLNDDNGC != FAGMGGJEEDO.MFBBLNDDNGC)
		{
			return false;
		}
		if (!DHDFLHHFFCB.Equals(FAGMGGJEEDO.DHDFLHHFFCB))
		{
			return false;
		}
		if (!LOIGJGJHIAN.Equals(FAGMGGJEEDO.LOIGJGJHIAN))
		{
			return false;
		}
		if (!GMEKBNIDMCO.Equals(FAGMGGJEEDO.GMEKBNIDMCO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
			case 10u:
				MOPGFKLHCDD.AddEntriesFrom(ref NJLELAOLJLP, OBNLKAEFGKB);
				break;
			case 16u:
			case 18u:
				GDLAINEBOOM.AddEntriesFrom(ref NJLELAOLJLP, JJDCLAHIEFI);
				break;
			case 24u:
				OPLJIBBDCDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MFBBLNDDNGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				DHDFLHHFFCB.AddEntriesFrom(ref NJLELAOLJLP, NHJNMPKPNDE);
				break;
			case 50u:
				MKOIPHNHOHL.AddEntriesFrom(ref NJLELAOLJLP, BHNJPBJEHPL);
				break;
			case 58u:
				GMEKBNIDMCO.AddEntriesFrom(ref NJLELAOLJLP, PPNJJFDAGFK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLADCEFKDHF Clone()
	{
		return new OLADCEFKDHF(this);
	}
}
