using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LFGJOIGPANI : IMessage<LFGJOIGPANI>, IMessage, IEquatable<LFGJOIGPANI>, IDeepCloneable<LFGJOIGPANI>, IBufferMessage
{
	private static readonly MessageParser<LFGJOIGPANI> MMNJJHHIGGP = new MessageParser<LFGJOIGPANI>(() => new LFGJOIGPANI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ILMOAFKGEEL = 1;

	private OIGKOIMDAHL HPFCFIENGDP;

	public const int FNODPMBBJFL = 2;

	private static readonly FieldCodec<FGNGPEKGNJE> LNKNAKKBGCM = FieldCodec.ForMessage(18u, FGNGPEKGNJE.IDHIIDONIOL);

	private readonly RepeatedField<FGNGPEKGNJE> CJIANMPGLNO = new RepeatedField<FGNGPEKGNJE>();

	public const int CNFMCPKGINF = 3;

	private uint OBIJAFOEILH;

	public const int LPNIFPNICNF = 4;

	private uint IOGECOCCCDD;

	public const int JGBAFPOHCEA = 5;

	private static readonly MapField<uint, EAJIBFMKFHD>.Codec BOBCFAJCBMB = new MapField<uint, EAJIBFMKFHD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EAJIBFMKFHD.IDHIIDONIOL), 42u);

	private readonly MapField<uint, EAJIBFMKFHD> OAJFMHFEFGK = new MapField<uint, EAJIBFMKFHD>();

	public const int DOMOCCNBDCF = 6;

	private uint CNBLICCGEEG;

	public const int BAOPGGIHJAP = 7;

	private MACCJLECEOM KJMMOBHAHDE;

	public const int CJGOCJNGAMH = 8;

	private static readonly FieldCodec<ulong> DHKPOIONOPM = FieldCodec.ForUInt64(66u);

	private readonly RepeatedField<ulong> NACJAIFALJN = new RepeatedField<ulong>();

	public const int MNAHILAAIAL = 10;

	private static readonly FieldCodec<ulong> OCFCMBIEEOF = FieldCodec.ForUInt64(82u);

	private readonly RepeatedField<ulong> HCGEJKFBOHB = new RepeatedField<ulong>();

	public const int OLFJOBCDLLN = 11;

	private static readonly FieldCodec<uint> PEKPIBIOEAB = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> GMNKICKCCAE = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LFGJOIGPANI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HighPvpReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIGKOIMDAHL LFCADAOLPPJ
	{
		get
		{
			return HPFCFIENGDP;
		}
		set
		{
			HPFCFIENGDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FGNGPEKGNJE> KKCNHFMMJPK => CJIANMPGLNO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEPCGPHBDFO
	{
		get
		{
			return OBIJAFOEILH;
		}
		set
		{
			OBIJAFOEILH = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CMNFIDONDJH
	{
		get
		{
			return IOGECOCCCDD;
		}
		set
		{
			IOGECOCCCDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EAJIBFMKFHD> BDPIJGACAEP => OAJFMHFEFGK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BKMPPONFLCO
	{
		get
		{
			return CNBLICCGEEG;
		}
		set
		{
			CNBLICCGEEG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MACCJLECEOM KDLNPIECBIH
	{
		get
		{
			return KJMMOBHAHDE;
		}
		set
		{
			KJMMOBHAHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> CJDABAKACPI => NACJAIFALJN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> GBCCJNLBFDJ => HCGEJKFBOHB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ICGOJIDMCKN => GMNKICKCCAE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFGJOIGPANI Clone()
	{
		return new LFGJOIGPANI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFGJOIGPANI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LFGJOIGPANI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LFCADAOLPPJ, FAGMGGJEEDO.LFCADAOLPPJ))
		{
			return false;
		}
		if (!CJIANMPGLNO.Equals(FAGMGGJEEDO.CJIANMPGLNO))
		{
			return false;
		}
		if (NEPCGPHBDFO != FAGMGGJEEDO.NEPCGPHBDFO)
		{
			return false;
		}
		if (CMNFIDONDJH != FAGMGGJEEDO.CMNFIDONDJH)
		{
			return false;
		}
		if (!BDPIJGACAEP.Equals(FAGMGGJEEDO.BDPIJGACAEP))
		{
			return false;
		}
		if (BKMPPONFLCO != FAGMGGJEEDO.BKMPPONFLCO)
		{
			return false;
		}
		if (!object.Equals(KDLNPIECBIH, FAGMGGJEEDO.KDLNPIECBIH))
		{
			return false;
		}
		if (!NACJAIFALJN.Equals(FAGMGGJEEDO.NACJAIFALJN))
		{
			return false;
		}
		if (!HCGEJKFBOHB.Equals(FAGMGGJEEDO.HCGEJKFBOHB))
		{
			return false;
		}
		if (!GMNKICKCCAE.Equals(FAGMGGJEEDO.GMNKICKCCAE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HPFCFIENGDP != null)
		{
			num ^= LFCADAOLPPJ.GetHashCode();
		}
		num ^= CJIANMPGLNO.GetHashCode();
		if (NEPCGPHBDFO != 0)
		{
			num ^= NEPCGPHBDFO.GetHashCode();
		}
		if (CMNFIDONDJH != 0)
		{
			num ^= CMNFIDONDJH.GetHashCode();
		}
		num ^= BDPIJGACAEP.GetHashCode();
		if (BKMPPONFLCO != 0)
		{
			num ^= BKMPPONFLCO.GetHashCode();
		}
		if (KJMMOBHAHDE != null)
		{
			num ^= KDLNPIECBIH.GetHashCode();
		}
		num ^= NACJAIFALJN.GetHashCode();
		num ^= HCGEJKFBOHB.GetHashCode();
		num ^= GMNKICKCCAE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LFGJOIGPANI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HPFCFIENGDP != null)
		{
			if (HPFCFIENGDP == null)
			{
				LFCADAOLPPJ = new OIGKOIMDAHL();
			}
			LFCADAOLPPJ.MergeFrom(FAGMGGJEEDO.LFCADAOLPPJ);
		}
		CJIANMPGLNO.Add(FAGMGGJEEDO.CJIANMPGLNO);
		if (FAGMGGJEEDO.NEPCGPHBDFO != 0)
		{
			NEPCGPHBDFO = FAGMGGJEEDO.NEPCGPHBDFO;
		}
		if (FAGMGGJEEDO.CMNFIDONDJH != 0)
		{
			CMNFIDONDJH = FAGMGGJEEDO.CMNFIDONDJH;
		}
		OAJFMHFEFGK.Add(FAGMGGJEEDO.OAJFMHFEFGK);
		if (FAGMGGJEEDO.BKMPPONFLCO != 0)
		{
			BKMPPONFLCO = FAGMGGJEEDO.BKMPPONFLCO;
		}
		if (FAGMGGJEEDO.KJMMOBHAHDE != null)
		{
			if (KJMMOBHAHDE == null)
			{
				KDLNPIECBIH = new MACCJLECEOM();
			}
			KDLNPIECBIH.MergeFrom(FAGMGGJEEDO.KDLNPIECBIH);
		}
		NACJAIFALJN.Add(FAGMGGJEEDO.NACJAIFALJN);
		HCGEJKFBOHB.Add(FAGMGGJEEDO.HCGEJKFBOHB);
		GMNKICKCCAE.Add(FAGMGGJEEDO.GMNKICKCCAE);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFGJOIGPANI()
	{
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
				if (HPFCFIENGDP == null)
				{
					LFCADAOLPPJ = new OIGKOIMDAHL();
				}
				NJLELAOLJLP.ReadMessage(LFCADAOLPPJ);
				break;
			case 18u:
				CJIANMPGLNO.AddEntriesFrom(ref NJLELAOLJLP, LNKNAKKBGCM);
				break;
			case 24u:
				NEPCGPHBDFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CMNFIDONDJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OAJFMHFEFGK.AddEntriesFrom(ref NJLELAOLJLP, BOBCFAJCBMB);
				break;
			case 48u:
				BKMPPONFLCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (KJMMOBHAHDE == null)
				{
					KDLNPIECBIH = new MACCJLECEOM();
				}
				NJLELAOLJLP.ReadMessage(KDLNPIECBIH);
				break;
			case 64u:
			case 66u:
				NACJAIFALJN.AddEntriesFrom(ref NJLELAOLJLP, DHKPOIONOPM);
				break;
			case 80u:
			case 82u:
				HCGEJKFBOHB.AddEntriesFrom(ref NJLELAOLJLP, OCFCMBIEEOF);
				break;
			case 88u:
			case 90u:
				GMNKICKCCAE.AddEntriesFrom(ref NJLELAOLJLP, PEKPIBIOEAB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HPFCFIENGDP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LFCADAOLPPJ);
		}
		CJIANMPGLNO.WriteTo(ref PIDKCNDGKEF, LNKNAKKBGCM);
		if (NEPCGPHBDFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NEPCGPHBDFO);
		}
		if (CMNFIDONDJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CMNFIDONDJH);
		}
		OAJFMHFEFGK.WriteTo(ref PIDKCNDGKEF, BOBCFAJCBMB);
		if (BKMPPONFLCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BKMPPONFLCO);
		}
		if (KJMMOBHAHDE != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(KDLNPIECBIH);
		}
		NACJAIFALJN.WriteTo(ref PIDKCNDGKEF, DHKPOIONOPM);
		HCGEJKFBOHB.WriteTo(ref PIDKCNDGKEF, OCFCMBIEEOF);
		GMNKICKCCAE.WriteTo(ref PIDKCNDGKEF, PEKPIBIOEAB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HPFCFIENGDP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFCADAOLPPJ);
		}
		num += CJIANMPGLNO.CalculateSize(LNKNAKKBGCM);
		if (NEPCGPHBDFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEPCGPHBDFO);
		}
		if (CMNFIDONDJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNFIDONDJH);
		}
		num += OAJFMHFEFGK.CalculateSize(BOBCFAJCBMB);
		if (BKMPPONFLCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKMPPONFLCO);
		}
		if (KJMMOBHAHDE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KDLNPIECBIH);
		}
		num += NACJAIFALJN.CalculateSize(DHKPOIONOPM);
		num += HCGEJKFBOHB.CalculateSize(OCFCMBIEEOF);
		num += GMNKICKCCAE.CalculateSize(PEKPIBIOEAB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFGJOIGPANI(LFGJOIGPANI FAGMGGJEEDO)
		: this()
	{
		HPFCFIENGDP = ((FAGMGGJEEDO.HPFCFIENGDP != null) ? FAGMGGJEEDO.HPFCFIENGDP.Clone() : null);
		CJIANMPGLNO = FAGMGGJEEDO.CJIANMPGLNO.Clone();
		OBIJAFOEILH = FAGMGGJEEDO.OBIJAFOEILH;
		IOGECOCCCDD = FAGMGGJEEDO.IOGECOCCCDD;
		OAJFMHFEFGK = FAGMGGJEEDO.OAJFMHFEFGK.Clone();
		CNBLICCGEEG = FAGMGGJEEDO.CNBLICCGEEG;
		KJMMOBHAHDE = ((FAGMGGJEEDO.KJMMOBHAHDE != null) ? FAGMGGJEEDO.KJMMOBHAHDE.Clone() : null);
		NACJAIFALJN = FAGMGGJEEDO.NACJAIFALJN.Clone();
		HCGEJKFBOHB = FAGMGGJEEDO.HCGEJKFBOHB.Clone();
		GMNKICKCCAE = FAGMGGJEEDO.GMNKICKCCAE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
