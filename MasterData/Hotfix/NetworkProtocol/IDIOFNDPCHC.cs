using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDIOFNDPCHC : IMessage<IDIOFNDPCHC>, IMessage, IEquatable<IDIOFNDPCHC>, IDeepCloneable<IDIOFNDPCHC>, IBufferMessage
{
	private static readonly MessageParser<IDIOFNDPCHC> MMNJJHHIGGP = new MessageParser<IDIOFNDPCHC>(() => new IDIOFNDPCHC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DKBIBBGOEOG = 1;

	private uint ABIFJDKFEEE;

	public const int KNLMHANBFIG = 2;

	private static readonly FieldCodec<uint> OBPOKHCFGPK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IFBDJGNMAGM = new RepeatedField<uint>();

	public const int PLONEPEBJHJ = 3;

	private static readonly FieldCodec<uint> OIBPKBELAPG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LMBIBDJPHBH = new RepeatedField<uint>();

	public const int PEDHCFMCDNJ = 4;

	private static readonly FieldCodec<uint> KDMPEAGILCA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> MGBLDLANKPL = new RepeatedField<uint>();

	public const int CDBHIPGDMIC = 5;

	private uint DNBOGGFPKMK;

	public const int AHGMIDIOABI = 6;

	private uint NOPKCLEEDHL;

	public const int JEHDOLCFBCK = 7;

	private static readonly FieldCodec<uint> DJMIDANICAK = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> GBHBPIHLCIF = new RepeatedField<uint>();

	public const int NJFDJFPMPEE = 8;

	private uint KMDPHBEGNFL;

	public const int EGAPBALLLHF = 9;

	private uint FEOPMEJEDCP;

	public const int PPIGIEDNGOK = 10;

	private uint FAAGEKGPLAO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IDIOFNDPCHC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KNEOBGBBHAG
	{
		get
		{
			return ABIFJDKFEEE;
		}
		set
		{
			ABIFJDKFEEE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EOELKKELHDL => IFBDJGNMAGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EMDJFHFFCEG => LMBIBDJPHBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OHNJCNDLBMI => MGBLDLANKPL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NHOLGEDGGKO
	{
		get
		{
			return DNBOGGFPKMK;
		}
		set
		{
			DNBOGGFPKMK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FFIKPILJDOF
	{
		get
		{
			return NOPKCLEEDHL;
		}
		set
		{
			NOPKCLEEDHL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DBONBHAOPKJ => GBHBPIHLCIF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EAKNKKAKJOL
	{
		get
		{
			return KMDPHBEGNFL;
		}
		set
		{
			KMDPHBEGNFL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HLICEDLAMLG
	{
		get
		{
			return FEOPMEJEDCP;
		}
		set
		{
			FEOPMEJEDCP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DIPFOJBBAKF
	{
		get
		{
			return FAAGEKGPLAO;
		}
		set
		{
			FAAGEKGPLAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDIOFNDPCHC Clone()
	{
		return new IDIOFNDPCHC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KNEOBGBBHAG != 0)
		{
			num ^= KNEOBGBBHAG.GetHashCode();
		}
		num ^= IFBDJGNMAGM.GetHashCode();
		num ^= LMBIBDJPHBH.GetHashCode();
		num ^= MGBLDLANKPL.GetHashCode();
		if (NHOLGEDGGKO != 0)
		{
			num ^= NHOLGEDGGKO.GetHashCode();
		}
		if (FFIKPILJDOF != 0)
		{
			num ^= FFIKPILJDOF.GetHashCode();
		}
		num ^= GBHBPIHLCIF.GetHashCode();
		if (EAKNKKAKJOL != 0)
		{
			num ^= EAKNKKAKJOL.GetHashCode();
		}
		if (HLICEDLAMLG != 0)
		{
			num ^= HLICEDLAMLG.GetHashCode();
		}
		if (DIPFOJBBAKF != 0)
		{
			num ^= DIPFOJBBAKF.GetHashCode();
		}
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
		if (KNEOBGBBHAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KNEOBGBBHAG);
		}
		IFBDJGNMAGM.WriteTo(ref PIDKCNDGKEF, OBPOKHCFGPK);
		LMBIBDJPHBH.WriteTo(ref PIDKCNDGKEF, OIBPKBELAPG);
		MGBLDLANKPL.WriteTo(ref PIDKCNDGKEF, KDMPEAGILCA);
		if (NHOLGEDGGKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NHOLGEDGGKO);
		}
		if (FFIKPILJDOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FFIKPILJDOF);
		}
		GBHBPIHLCIF.WriteTo(ref PIDKCNDGKEF, DJMIDANICAK);
		if (EAKNKKAKJOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EAKNKKAKJOL);
		}
		if (HLICEDLAMLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HLICEDLAMLG);
		}
		if (DIPFOJBBAKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DIPFOJBBAKF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDIOFNDPCHC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDIOFNDPCHC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDIOFNDPCHC(IDIOFNDPCHC FAGMGGJEEDO)
		: this()
	{
		ABIFJDKFEEE = FAGMGGJEEDO.ABIFJDKFEEE;
		IFBDJGNMAGM = FAGMGGJEEDO.IFBDJGNMAGM.Clone();
		LMBIBDJPHBH = FAGMGGJEEDO.LMBIBDJPHBH.Clone();
		MGBLDLANKPL = FAGMGGJEEDO.MGBLDLANKPL.Clone();
		DNBOGGFPKMK = FAGMGGJEEDO.DNBOGGFPKMK;
		NOPKCLEEDHL = FAGMGGJEEDO.NOPKCLEEDHL;
		GBHBPIHLCIF = FAGMGGJEEDO.GBHBPIHLCIF.Clone();
		KMDPHBEGNFL = FAGMGGJEEDO.KMDPHBEGNFL;
		FEOPMEJEDCP = FAGMGGJEEDO.FEOPMEJEDCP;
		FAAGEKGPLAO = FAGMGGJEEDO.FAAGEKGPLAO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KNEOBGBBHAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNEOBGBBHAG);
		}
		num += IFBDJGNMAGM.CalculateSize(OBPOKHCFGPK);
		num += LMBIBDJPHBH.CalculateSize(OIBPKBELAPG);
		num += MGBLDLANKPL.CalculateSize(KDMPEAGILCA);
		if (NHOLGEDGGKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHOLGEDGGKO);
		}
		if (FFIKPILJDOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFIKPILJDOF);
		}
		num += GBHBPIHLCIF.CalculateSize(DJMIDANICAK);
		if (EAKNKKAKJOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAKNKKAKJOL);
		}
		if (HLICEDLAMLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLICEDLAMLG);
		}
		if (DIPFOJBBAKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIPFOJBBAKF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				KNEOBGBBHAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				IFBDJGNMAGM.AddEntriesFrom(ref NJLELAOLJLP, OBPOKHCFGPK);
				break;
			case 24u:
			case 26u:
				LMBIBDJPHBH.AddEntriesFrom(ref NJLELAOLJLP, OIBPKBELAPG);
				break;
			case 32u:
			case 34u:
				MGBLDLANKPL.AddEntriesFrom(ref NJLELAOLJLP, KDMPEAGILCA);
				break;
			case 40u:
				NHOLGEDGGKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FFIKPILJDOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				GBHBPIHLCIF.AddEntriesFrom(ref NJLELAOLJLP, DJMIDANICAK);
				break;
			case 64u:
				EAKNKKAKJOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HLICEDLAMLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DIPFOJBBAKF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IDIOFNDPCHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KNEOBGBBHAG != FAGMGGJEEDO.KNEOBGBBHAG)
		{
			return false;
		}
		if (!IFBDJGNMAGM.Equals(FAGMGGJEEDO.IFBDJGNMAGM))
		{
			return false;
		}
		if (!LMBIBDJPHBH.Equals(FAGMGGJEEDO.LMBIBDJPHBH))
		{
			return false;
		}
		if (!MGBLDLANKPL.Equals(FAGMGGJEEDO.MGBLDLANKPL))
		{
			return false;
		}
		if (NHOLGEDGGKO != FAGMGGJEEDO.NHOLGEDGGKO)
		{
			return false;
		}
		if (FFIKPILJDOF != FAGMGGJEEDO.FFIKPILJDOF)
		{
			return false;
		}
		if (!GBHBPIHLCIF.Equals(FAGMGGJEEDO.GBHBPIHLCIF))
		{
			return false;
		}
		if (EAKNKKAKJOL != FAGMGGJEEDO.EAKNKKAKJOL)
		{
			return false;
		}
		if (HLICEDLAMLG != FAGMGGJEEDO.HLICEDLAMLG)
		{
			return false;
		}
		if (DIPFOJBBAKF != FAGMGGJEEDO.DIPFOJBBAKF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IDIOFNDPCHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KNEOBGBBHAG != 0)
			{
				KNEOBGBBHAG = FAGMGGJEEDO.KNEOBGBBHAG;
			}
			IFBDJGNMAGM.Add(FAGMGGJEEDO.IFBDJGNMAGM);
			LMBIBDJPHBH.Add(FAGMGGJEEDO.LMBIBDJPHBH);
			MGBLDLANKPL.Add(FAGMGGJEEDO.MGBLDLANKPL);
			if (FAGMGGJEEDO.NHOLGEDGGKO != 0)
			{
				NHOLGEDGGKO = FAGMGGJEEDO.NHOLGEDGGKO;
			}
			if (FAGMGGJEEDO.FFIKPILJDOF != 0)
			{
				FFIKPILJDOF = FAGMGGJEEDO.FFIKPILJDOF;
			}
			GBHBPIHLCIF.Add(FAGMGGJEEDO.GBHBPIHLCIF);
			if (FAGMGGJEEDO.EAKNKKAKJOL != 0)
			{
				EAKNKKAKJOL = FAGMGGJEEDO.EAKNKKAKJOL;
			}
			if (FAGMGGJEEDO.HLICEDLAMLG != 0)
			{
				HLICEDLAMLG = FAGMGGJEEDO.HLICEDLAMLG;
			}
			if (FAGMGGJEEDO.DIPFOJBBAKF != 0)
			{
				DIPFOJBBAKF = FAGMGGJEEDO.DIPFOJBBAKF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
