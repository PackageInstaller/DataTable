using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GOPLFEMBHDL : IMessage<GOPLFEMBHDL>, IMessage, IEquatable<GOPLFEMBHDL>, IDeepCloneable<GOPLFEMBHDL>, IBufferMessage
{
	private static readonly MessageParser<GOPLFEMBHDL> MMNJJHHIGGP = new MessageParser<GOPLFEMBHDL>(() => new GOPLFEMBHDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOKECHHKICK = 1;

	private static readonly MapField<ulong, uint>.Codec OJIPMPDBCFO = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<ulong, uint> BBBFPKMJNGL = new MapField<ulong, uint>();

	public const int JCPFIHABGJF = 2;

	private uint EBCFFIJJPBG;

	public const int NGCNHFBBFPD = 3;

	private static readonly MapField<ulong, uint>.Codec HPIKHJIONDA = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<ulong, uint> NEDDFEIILEL = new MapField<ulong, uint>();

	public const int FDJMEMEADNC = 4;

	private uint NEKOEDBACPM;

	public const int MPLFBKLCAGK = 5;

	private static readonly MapField<uint, CIPEMAKOPIG>.Codec OGCMCHAFLJD = new MapField<uint, CIPEMAKOPIG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CIPEMAKOPIG.IDHIIDONIOL), 42u);

	private readonly MapField<uint, CIPEMAKOPIG> KGEOICEJODD = new MapField<uint, CIPEMAKOPIG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GOPLFEMBHDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, uint> MOBOKNEKBCM => BBBFPKMJNGL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, uint> DPFBMDAKDMG => NEDDFEIILEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AFPGDODMNNO
	{
		get
		{
			return NEKOEDBACPM;
		}
		set
		{
			NEKOEDBACPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CIPEMAKOPIG> FCBELLCGDJA => KGEOICEJODD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GOPLFEMBHDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBBFPKMJNGL.Add(FAGMGGJEEDO.BBBFPKMJNGL);
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			NEDDFEIILEL.Add(FAGMGGJEEDO.NEDDFEIILEL);
			if (FAGMGGJEEDO.AFPGDODMNNO != 0)
			{
				AFPGDODMNNO = FAGMGGJEEDO.AFPGDODMNNO;
			}
			KGEOICEJODD.Add(FAGMGGJEEDO.KGEOICEJODD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOPLFEMBHDL Clone()
	{
		return new GOPLFEMBHDL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBBFPKMJNGL.CalculateSize(OJIPMPDBCFO);
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += NEDDFEIILEL.CalculateSize(HPIKHJIONDA);
		if (AFPGDODMNNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFPGDODMNNO);
		}
		num += KGEOICEJODD.CalculateSize(OGCMCHAFLJD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOPLFEMBHDL(GOPLFEMBHDL FAGMGGJEEDO)
		: this()
	{
		BBBFPKMJNGL = FAGMGGJEEDO.BBBFPKMJNGL.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		NEDDFEIILEL = FAGMGGJEEDO.NEDDFEIILEL.Clone();
		NEKOEDBACPM = FAGMGGJEEDO.NEKOEDBACPM;
		KGEOICEJODD = FAGMGGJEEDO.KGEOICEJODD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOPLFEMBHDL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBBFPKMJNGL.WriteTo(ref PIDKCNDGKEF, OJIPMPDBCFO);
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		NEDDFEIILEL.WriteTo(ref PIDKCNDGKEF, HPIKHJIONDA);
		if (AFPGDODMNNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AFPGDODMNNO);
		}
		KGEOICEJODD.WriteTo(ref PIDKCNDGKEF, OGCMCHAFLJD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MOBOKNEKBCM.GetHashCode();
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= DPFBMDAKDMG.GetHashCode();
		if (AFPGDODMNNO != 0)
		{
			num ^= AFPGDODMNNO.GetHashCode();
		}
		num ^= FCBELLCGDJA.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GOPLFEMBHDL()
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
				BBBFPKMJNGL.AddEntriesFrom(ref NJLELAOLJLP, OJIPMPDBCFO);
				break;
			case 16u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NEDDFEIILEL.AddEntriesFrom(ref NJLELAOLJLP, HPIKHJIONDA);
				break;
			case 32u:
				AFPGDODMNNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				KGEOICEJODD.AddEntriesFrom(ref NJLELAOLJLP, OGCMCHAFLJD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GOPLFEMBHDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MOBOKNEKBCM.Equals(FAGMGGJEEDO.MOBOKNEKBCM))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!DPFBMDAKDMG.Equals(FAGMGGJEEDO.DPFBMDAKDMG))
		{
			return false;
		}
		if (AFPGDODMNNO != FAGMGGJEEDO.AFPGDODMNNO)
		{
			return false;
		}
		if (!FCBELLCGDJA.Equals(FAGMGGJEEDO.FCBELLCGDJA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
