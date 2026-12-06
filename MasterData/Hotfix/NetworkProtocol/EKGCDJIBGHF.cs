using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EKGCDJIBGHF : IMessage<EKGCDJIBGHF>, IMessage, IEquatable<EKGCDJIBGHF>, IDeepCloneable<EKGCDJIBGHF>, IBufferMessage
{
	private static readonly MessageParser<EKGCDJIBGHF> MMNJJHHIGGP = new MessageParser<EKGCDJIBGHF>(() => new EKGCDJIBGHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OONAOIIMBDB = 1;

	private long ICHOMKDFNLI;

	public const int PAIMCPPOHAI = 2;

	private ulong BCMPLBCHPBF;

	public const int NBEDJHGLICA = 3;

	private CAEGLBFAMDG AKMCAOAKOPC;

	public const int AHPCCAMPION = 4;

	private int FGKHLDKKLJL;

	public const int GGKFBHKANLA = 5;

	private uint ANIGEPFCIAD;

	public const int LAJALFJENKH = 6;

	private uint PIHDDFKBLJN;

	public const int OHDLDDKACKN = 10;

	private DPBIOJJNBOM OHEKKFEFIIN;

	public const int LGGHMEGCALN = 11;

	private uint MJLALMLBKDN;

	public const int JCJOABIDPPM = 12;

	private uint ILKIBLGFBHE;

	public const int FHMLJOBLGLG = 13;

	private uint IFAKNLKPCGM;

	public const int IEBIMCJGOGB = 14;

	private static readonly FieldCodec<MELCILJEJDL> ANALKPICNFN = FieldCodec.ForMessage(114u, MELCILJEJDL.IDHIIDONIOL);

	private readonly RepeatedField<MELCILJEJDL> LPMGHNMKHEN = new RepeatedField<MELCILJEJDL>();

	public const int PLGKFBDKJOP = 15;

	private static readonly FieldCodec<NDBOOJCFJGD> LPHCDIKOPMD = FieldCodec.ForMessage(122u, NDBOOJCFJGD.IDHIIDONIOL);

	private readonly RepeatedField<NDBOOJCFJGD> PCPBAAKMHHO = new RepeatedField<NDBOOJCFJGD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EKGCDJIBGHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NIHNJNIKMHE
	{
		get
		{
			return ICHOMKDFNLI;
		}
		set
		{
			ICHOMKDFNLI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG DLKHDPHKFON
	{
		get
		{
			return AKMCAOAKOPC;
		}
		set
		{
			AKMCAOAKOPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPBIOJJNBOM KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKHGGMNLBII
	{
		get
		{
			return IFAKNLKPCGM;
		}
		set
		{
			IFAKNLKPCGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MELCILJEJDL> BMIPDBFEGDB => LPMGHNMKHEN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NDBOOJCFJGD> FOOKALPIOEN => PCPBAAKMHHO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGCDJIBGHF Clone()
	{
		return new EKGCDJIBGHF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EKGCDJIBGHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIHNJNIKMHE != FAGMGGJEEDO.NIHNJNIKMHE)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (IKHGGMNLBII != FAGMGGJEEDO.IKHGGMNLBII)
		{
			return false;
		}
		if (!LPMGHNMKHEN.Equals(FAGMGGJEEDO.LPMGHNMKHEN))
		{
			return false;
		}
		if (!PCPBAAKMHHO.Equals(FAGMGGJEEDO.PCPBAAKMHHO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGCDJIBGHF(EKGCDJIBGHF FAGMGGJEEDO)
		: this()
	{
		ICHOMKDFNLI = FAGMGGJEEDO.ICHOMKDFNLI;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		IFAKNLKPCGM = FAGMGGJEEDO.IFAKNLKPCGM;
		LPMGHNMKHEN = FAGMGGJEEDO.LPMGHNMKHEN.Clone();
		PCPBAAKMHHO = FAGMGGJEEDO.PCPBAAKMHHO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKGCDJIBGHF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIHNJNIKMHE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NIHNJNIKMHE);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (AKMCAOAKOPC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJKEAFKNBND);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (KMJFHKHIHJC != DPBIOJJNBOM.NrtPvpNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KMJFHKHIHJC);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
		}
		if (IKHGGMNLBII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKHGGMNLBII);
		}
		num += LPMGHNMKHEN.CalculateSize(ANALKPICNFN);
		num += PCPBAAKMHHO.CalculateSize(LPHCDIKOPMD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGCDJIBGHF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIHNJNIKMHE != 0L)
		{
			num ^= NIHNJNIKMHE.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (AKMCAOAKOPC != null)
		{
			num ^= DLKHDPHKFON.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (KMJFHKHIHJC != DPBIOJJNBOM.NrtPvpNone)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		if (IKHGGMNLBII != 0)
		{
			num ^= IKHGGMNLBII.GetHashCode();
		}
		num ^= LPMGHNMKHEN.GetHashCode();
		num ^= PCPBAAKMHHO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				NIHNJNIKMHE = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				if (AKMCAOAKOPC == null)
				{
					DLKHDPHKFON = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
				break;
			case 32u:
				IJKEAFKNBND = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KMJFHKHIHJC = (DPBIOJJNBOM)NJLELAOLJLP.ReadEnum();
				break;
			case 88u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				IKHGGMNLBII = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				LPMGHNMKHEN.AddEntriesFrom(ref NJLELAOLJLP, ANALKPICNFN);
				break;
			case 122u:
				PCPBAAKMHHO.AddEntriesFrom(ref NJLELAOLJLP, LPHCDIKOPMD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EKGCDJIBGHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIHNJNIKMHE != 0L)
		{
			NIHNJNIKMHE = FAGMGGJEEDO.NIHNJNIKMHE;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.AKMCAOAKOPC != null)
		{
			if (AKMCAOAKOPC == null)
			{
				DLKHDPHKFON = new CAEGLBFAMDG();
			}
			DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.KMJFHKHIHJC != DPBIOJJNBOM.NrtPvpNone)
		{
			KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
		{
			DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
		}
		if (FAGMGGJEEDO.IKHGGMNLBII != 0)
		{
			IKHGGMNLBII = FAGMGGJEEDO.IKHGGMNLBII;
		}
		LPMGHNMKHEN.Add(FAGMGGJEEDO.LPMGHNMKHEN);
		PCPBAAKMHHO.Add(FAGMGGJEEDO.PCPBAAKMHHO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIHNJNIKMHE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(NIHNJNIKMHE);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (AKMCAOAKOPC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(IJKEAFKNBND);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (KMJFHKHIHJC != DPBIOJJNBOM.NrtPvpNone)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteEnum((int)KMJFHKHIHJC);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
		}
		if (IKHGGMNLBII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IKHGGMNLBII);
		}
		LPMGHNMKHEN.WriteTo(ref PIDKCNDGKEF, ANALKPICNFN);
		PCPBAAKMHHO.WriteTo(ref PIDKCNDGKEF, LPHCDIKOPMD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
