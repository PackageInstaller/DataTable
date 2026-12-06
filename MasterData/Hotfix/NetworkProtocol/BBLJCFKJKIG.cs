using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BBLJCFKJKIG : IMessage<BBLJCFKJKIG>, IMessage, IEquatable<BBLJCFKJKIG>, IDeepCloneable<BBLJCFKJKIG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BBLJCFKJKIG> MMNJJHHIGGP = new MessageParser<BBLJCFKJKIG>(() => new BBLJCFKJKIG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JCPFIHABGJF = 1;

	private uint EBCFFIJJPBG;

	public const int FDJMEMEADNC = 2;

	private uint NEKOEDBACPM;

	public const int LKPBJFDBGIJ = 3;

	private static readonly MapField<uint, CIPEMAKOPIG>.Codec LOGPEKHBDLM = new MapField<uint, CIPEMAKOPIG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CIPEMAKOPIG.IDHIIDONIOL), 26u);

	private readonly MapField<uint, CIPEMAKOPIG> BBNALJPIKLN = new MapField<uint, CIPEMAKOPIG>();

	public const int FDKHLMIMDFN = 4;

	private uint KNMOEHPGIFE;

	public const int NGCNHFBBFPD = 5;

	private static readonly MapField<ulong, uint>.Codec HPIKHJIONDA = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<ulong, uint> NEDDFEIILEL = new MapField<ulong, uint>();

	public const int NPOFIENLEEE = 6;

	private static readonly MapField<ulong, uint>.Codec NFOEBJEPGLJ = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<ulong, uint> JENDFCPALEE = new MapField<ulong, uint>();

	public const int LJGFIGJMHHC = 7;

	private uint LGHDJDPLNAF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BBLJCFKJKIG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public MapField<uint, CIPEMAKOPIG> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, uint> DPFBMDAKDMG => NEDDFEIILEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, uint> MDJAHAGBGPA => JENDFCPALEE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KBOKOCEAPNN
	{
		get
		{
			return LGHDJDPLNAF;
		}
		set
		{
			LGHDJDPLNAF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBLJCFKJKIG(BBLJCFKJKIG FAGMGGJEEDO)
		: this()
	{
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		NEKOEDBACPM = FAGMGGJEEDO.NEKOEDBACPM;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		NEDDFEIILEL = FAGMGGJEEDO.NEDDFEIILEL.Clone();
		JENDFCPALEE = FAGMGGJEEDO.JENDFCPALEE.Clone();
		LGHDJDPLNAF = FAGMGGJEEDO.LGHDJDPLNAF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BBLJCFKJKIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (AFPGDODMNNO != FAGMGGJEEDO.AFPGDODMNNO)
		{
			return false;
		}
		if (!NNLNCDFHMCM.Equals(FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!DPFBMDAKDMG.Equals(FAGMGGJEEDO.DPFBMDAKDMG))
		{
			return false;
		}
		if (!MDJAHAGBGPA.Equals(FAGMGGJEEDO.MDJAHAGBGPA))
		{
			return false;
		}
		if (KBOKOCEAPNN != FAGMGGJEEDO.KBOKOCEAPNN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (AFPGDODMNNO != 0)
		{
			num ^= AFPGDODMNNO.GetHashCode();
		}
		num ^= NNLNCDFHMCM.GetHashCode();
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		num ^= DPFBMDAKDMG.GetHashCode();
		num ^= MDJAHAGBGPA.GetHashCode();
		if (KBOKOCEAPNN != 0)
		{
			num ^= KBOKOCEAPNN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (AFPGDODMNNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFPGDODMNNO);
		}
		num += BBNALJPIKLN.CalculateSize(LOGPEKHBDLM);
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		num += NEDDFEIILEL.CalculateSize(HPIKHJIONDA);
		num += JENDFCPALEE.CalculateSize(NFOEBJEPGLJ);
		if (KBOKOCEAPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBOKOCEAPNN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBLJCFKJKIG()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 21209u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BBLJCFKJKIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.AFPGDODMNNO != 0)
			{
				AFPGDODMNNO = FAGMGGJEEDO.AFPGDODMNNO;
			}
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			NEDDFEIILEL.Add(FAGMGGJEEDO.NEDDFEIILEL);
			JENDFCPALEE.Add(FAGMGGJEEDO.JENDFCPALEE);
			if (FAGMGGJEEDO.KBOKOCEAPNN != 0)
			{
				KBOKOCEAPNN = FAGMGGJEEDO.KBOKOCEAPNN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (AFPGDODMNNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AFPGDODMNNO);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, LOGPEKHBDLM);
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		NEDDFEIILEL.WriteTo(ref PIDKCNDGKEF, HPIKHJIONDA);
		JENDFCPALEE.WriteTo(ref PIDKCNDGKEF, NFOEBJEPGLJ);
		if (KBOKOCEAPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KBOKOCEAPNN);
		}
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
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AFPGDODMNNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, LOGPEKHBDLM);
				break;
			case 32u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				NEDDFEIILEL.AddEntriesFrom(ref NJLELAOLJLP, HPIKHJIONDA);
				break;
			case 50u:
				JENDFCPALEE.AddEntriesFrom(ref NJLELAOLJLP, NFOEBJEPGLJ);
				break;
			case 56u:
				KBOKOCEAPNN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBLJCFKJKIG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBLJCFKJKIG Clone()
	{
		return new BBLJCFKJKIG(this);
	}
}
