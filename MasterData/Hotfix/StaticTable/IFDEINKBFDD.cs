using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFDEINKBFDD : FNJFJGIKAEC, IMessage<IFDEINKBFDD>, IMessage, IEquatable<IFDEINKBFDD>, IDeepCloneable<IFDEINKBFDD>
{
	private static readonly MessageParser<IFDEINKBFDD> MMNJJHHIGGP = new MessageParser<IFDEINKBFDD>(() => new IFDEINKBFDD());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int JMHGNHKAPDK = 2;

	private JPKBLHJDOAI MNKCHAIBGIM;

	public const int BANAKEDLOEA = 3;

	private uint PLLLACDKHNI;

	public const int BKDEONIBEMC = 4;

	private static readonly FieldCodec<uint> EMMLLJMGKEN = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LJPKLJNIFCO = new RepeatedField<uint>();

	public const int PJIKOMIJNMO = 5;

	private uint OIDGJIPPJKA;

	public const int OIOIAIJKDPD = 6;

	private uint PBIAOLFIJOP;

	public const int HJGAMILCFKD = 7;

	private uint PHKICILMGIO;

	public const int ILGNCEKLDCI = 8;

	private uint JNLKMFNAODC;

	public const int MJNPHGFFDAA = 9;

	private static readonly FieldCodec<string> IPHDNNLMIBM = FieldCodec.ForString(74u);

	private readonly RepeatedField<string> HGCOFJKGNHC = new RepeatedField<string>();

	public const int ABJKCGPAINC = 10;

	private static readonly FieldCodec<uint> HMNLHMIHAEL = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> FAONHONPHNA = new RepeatedField<uint>();

	public const int GDIOGIPJJGC = 11;

	private static readonly FieldCodec<string> OLGHPKDJOKK = FieldCodec.ForString(90u);

	private readonly RepeatedField<string> CNBDPFAIBJK = new RepeatedField<string>();

	public const int HPGJEJADBNM = 12;

	private string MJOMCJHDBNM = "";

	[DebuggerNonUserCode]
	public static MessageParser<IFDEINKBFDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyAsmrGunReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI INHOLFACNPH
	{
		get
		{
			return MNKCHAIBGIM;
		}
		set
		{
			MNKCHAIBGIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMHCKOJOPNN
	{
		get
		{
			return PLLLACDKHNI;
		}
		set
		{
			PLLLACDKHNI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AMOIFFMDJEN => LJPKLJNIFCO;

	[DebuggerNonUserCode]
	public uint APDFMFPFCGC
	{
		get
		{
			return OIDGJIPPJKA;
		}
		set
		{
			OIDGJIPPJKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LCGJGHODNLB
	{
		get
		{
			return JNLKMFNAODC;
		}
		set
		{
			JNLKMFNAODC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> CCHLKHOEGPI => HGCOFJKGNHC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HAMNOLINIFG => FAONHONPHNA;

	[DebuggerNonUserCode]
	public RepeatedField<string> GPBPDJEFFOC => CNBDPFAIBJK;

	[DebuggerNonUserCode]
	public string CDEKPGKJMJK
	{
		get
		{
			return MJOMCJHDBNM;
		}
		set
		{
			MJOMCJHDBNM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public JPKBLHJDOAI BBNMFHLOONG => INHOLFACNPH;

	public uint IOEOPLEFHBJ => DMHCKOJOPNN;

	public RepeatedField<uint> FILLLFMAMGE => AMOIFFMDJEN;

	public uint GEJNOHKMBAL => APDFMFPFCGC;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public RepeatedField<string> LOIKIKCNOIP => CCHLKHOEGPI;

	public RepeatedField<uint> MHEGKKDEMMK => HAMNOLINIFG;

	public RepeatedField<string> AMGKGHLMOOH => GPBPDJEFFOC;

	public string LPONCKMKGJO => CDEKPGKJMJK;

	[DebuggerNonUserCode]
	public IFDEINKBFDD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IFDEINKBFDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!object.Equals(INHOLFACNPH, FAGMGGJEEDO.INHOLFACNPH))
		{
			return false;
		}
		if (DMHCKOJOPNN != FAGMGGJEEDO.DMHCKOJOPNN)
		{
			return false;
		}
		if (!LJPKLJNIFCO.Equals(FAGMGGJEEDO.LJPKLJNIFCO))
		{
			return false;
		}
		if (APDFMFPFCGC != FAGMGGJEEDO.APDFMFPFCGC)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (!HGCOFJKGNHC.Equals(FAGMGGJEEDO.HGCOFJKGNHC))
		{
			return false;
		}
		if (!FAONHONPHNA.Equals(FAGMGGJEEDO.FAONHONPHNA))
		{
			return false;
		}
		if (!CNBDPFAIBJK.Equals(FAGMGGJEEDO.CNBDPFAIBJK))
		{
			return false;
		}
		if (CDEKPGKJMJK != FAGMGGJEEDO.CDEKPGKJMJK)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public IFDEINKBFDD Clone()
	{
		return new IFDEINKBFDD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFDEINKBFDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.MNKCHAIBGIM != null)
		{
			if (MNKCHAIBGIM == null)
			{
				MNKCHAIBGIM = new JPKBLHJDOAI();
			}
			INHOLFACNPH.MergeFrom(FAGMGGJEEDO.INHOLFACNPH);
		}
		if (FAGMGGJEEDO.DMHCKOJOPNN != 0)
		{
			DMHCKOJOPNN = FAGMGGJEEDO.DMHCKOJOPNN;
		}
		LJPKLJNIFCO.Add(FAGMGGJEEDO.LJPKLJNIFCO);
		if (FAGMGGJEEDO.APDFMFPFCGC != 0)
		{
			APDFMFPFCGC = FAGMGGJEEDO.APDFMFPFCGC;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
		{
			NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
		}
		if (FAGMGGJEEDO.LCGJGHODNLB != 0)
		{
			LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
		}
		HGCOFJKGNHC.Add(FAGMGGJEEDO.HGCOFJKGNHC);
		FAONHONPHNA.Add(FAGMGGJEEDO.FAONHONPHNA);
		CNBDPFAIBJK.Add(FAGMGGJEEDO.CNBDPFAIBJK);
		if (FAGMGGJEEDO.CDEKPGKJMJK.Length != 0)
		{
			CDEKPGKJMJK = FAGMGGJEEDO.CDEKPGKJMJK;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (MNKCHAIBGIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(INHOLFACNPH);
		}
		if (DMHCKOJOPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHCKOJOPNN);
		}
		num += LJPKLJNIFCO.CalculateSize(EMMLLJMGKEN);
		if (APDFMFPFCGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APDFMFPFCGC);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		num += HGCOFJKGNHC.CalculateSize(IPHDNNLMIBM);
		num += FAONHONPHNA.CalculateSize(HMNLHMIHAEL);
		num += CNBDPFAIBJK.CalculateSize(OLGHPKDJOKK);
		if (CDEKPGKJMJK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDEKPGKJMJK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IFDEINKBFDD(IFDEINKBFDD FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		INHOLFACNPH = ((FAGMGGJEEDO.MNKCHAIBGIM != null) ? FAGMGGJEEDO.INHOLFACNPH.Clone() : null);
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI;
		LJPKLJNIFCO = FAGMGGJEEDO.LJPKLJNIFCO.Clone();
		OIDGJIPPJKA = FAGMGGJEEDO.OIDGJIPPJKA;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		HGCOFJKGNHC = FAGMGGJEEDO.HGCOFJKGNHC.Clone();
		FAONHONPHNA = FAGMGGJEEDO.FAONHONPHNA.Clone();
		CNBDPFAIBJK = FAGMGGJEEDO.CNBDPFAIBJK.Clone();
		MJOMCJHDBNM = FAGMGGJEEDO.MJOMCJHDBNM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (MNKCHAIBGIM != null)
		{
			num ^= INHOLFACNPH.GetHashCode();
		}
		if (DMHCKOJOPNN != 0)
		{
			num ^= DMHCKOJOPNN.GetHashCode();
		}
		num ^= LJPKLJNIFCO.GetHashCode();
		if (APDFMFPFCGC != 0)
		{
			num ^= APDFMFPFCGC.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		num ^= HGCOFJKGNHC.GetHashCode();
		num ^= FAONHONPHNA.GetHashCode();
		num ^= CNBDPFAIBJK.GetHashCode();
		if (CDEKPGKJMJK.Length != 0)
		{
			num ^= CDEKPGKJMJK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (MNKCHAIBGIM == null)
				{
					MNKCHAIBGIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MNKCHAIBGIM);
				break;
			case 24u:
				DMHCKOJOPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				LJPKLJNIFCO.AddEntriesFrom(NJLELAOLJLP, EMMLLJMGKEN);
				break;
			case 40u:
				APDFMFPFCGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				HGCOFJKGNHC.AddEntriesFrom(NJLELAOLJLP, IPHDNNLMIBM);
				break;
			case 80u:
			case 82u:
				FAONHONPHNA.AddEntriesFrom(NJLELAOLJLP, HMNLHMIHAEL);
				break;
			case 90u:
				CNBDPFAIBJK.AddEntriesFrom(NJLELAOLJLP, OLGHPKDJOKK);
				break;
			case 98u:
				CDEKPGKJMJK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFDEINKBFDD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (MNKCHAIBGIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(INHOLFACNPH);
		}
		if (DMHCKOJOPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DMHCKOJOPNN);
		}
		LJPKLJNIFCO.WriteTo(PIDKCNDGKEF, EMMLLJMGKEN);
		if (APDFMFPFCGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(APDFMFPFCGC);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		HGCOFJKGNHC.WriteTo(PIDKCNDGKEF, IPHDNNLMIBM);
		FAONHONPHNA.WriteTo(PIDKCNDGKEF, HMNLHMIHAEL);
		CNBDPFAIBJK.WriteTo(PIDKCNDGKEF, OLGHPKDJOKK);
		if (CDEKPGKJMJK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(CDEKPGKJMJK);
		}
	}
}
