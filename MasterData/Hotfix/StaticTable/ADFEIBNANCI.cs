using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ADFEIBNANCI : FNJFJGIKAEC, IMessage<ADFEIBNANCI>, IMessage, IEquatable<ADFEIBNANCI>, IDeepCloneable<ADFEIBNANCI>
{
	private static readonly MessageParser<ADFEIBNANCI> MMNJJHHIGGP = new MessageParser<ADFEIBNANCI>(() => new ADFEIBNANCI());

	public const int ILGNCEKLDCI = 1;

	private uint JNLKMFNAODC;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HFOEIADPFPG = 3;

	private string DBNFABEGFGN = "";

	public const int BANAKEDLOEA = 4;

	private uint PLLLACDKHNI;

	public const int IIKELDLOOFM = 5;

	private uint IHHBEMMENOH;

	public const int ILEGCBLKFFH = 6;

	private static readonly FieldCodec<uint> DCEMHDLFBGO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> PLECGJJKLBO = new RepeatedField<uint>();

	public const int KLCJMIIPCIC = 7;

	private uint ANGLNHPKLGM;

	public const int EPKKCFHDGMP = 8;

	private uint DBFAKPEDFDA;

	public const int HJGAMILCFKD = 9;

	private uint PHKICILMGIO;

	public const int OEJGECFMCOE = 10;

	private uint ACOGPALPAFG;

	public const int NJMCGNPHPEB = 11;

	private string GFMHBNCAEHB = "";

	[DebuggerNonUserCode]
	public static MessageParser<ADFEIBNANCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyWeddingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DBCEJODMJIC => PLECGJJKLBO;

	[DebuggerNonUserCode]
	public uint BBEMADFJCNO
	{
		get
		{
			return ANGLNHPKLGM;
		}
		set
		{
			ANGLNHPKLGM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDPNHLKMFJL
	{
		get
		{
			return DBFAKPEDFDA;
		}
		set
		{
			DBFAKPEDFDA = value;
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
	public uint PBOAIIHLMIN
	{
		get
		{
			return ACOGPALPAFG;
		}
		set
		{
			ACOGPALPAFG = value;
		}
	}

	[DebuggerNonUserCode]
	public string JHIGLKHHPCI
	{
		get
		{
			return GFMHBNCAEHB;
		}
		set
		{
			GFMHBNCAEHB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	public uint IOEOPLEFHBJ => DMHCKOJOPNN;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public RepeatedField<uint> ADALPGJPHEM => DBCEJODMJIC;

	public uint FIKGBNBAOAI => BBEMADFJCNO;

	public uint EAINOAEJKIH => BDPNHLKMFJL;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint OLHOLPKHIEI => PBOAIIHLMIN;

	public string AFFOJMAEIAG => JHIGLKHHPCI;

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
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				DMHCKOJOPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				PLECGJJKLBO.AddEntriesFrom(NJLELAOLJLP, DCEMHDLFBGO);
				break;
			case 56u:
				BBEMADFJCNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BDPNHLKMFJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PBOAIIHLMIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				JHIGLKHHPCI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return LCGJGHODNLB;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		if (DMHCKOJOPNN != 0)
		{
			num ^= DMHCKOJOPNN.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= PLECGJJKLBO.GetHashCode();
		if (BBEMADFJCNO != 0)
		{
			num ^= BBEMADFJCNO.GetHashCode();
		}
		if (BDPNHLKMFJL != 0)
		{
			num ^= BDPNHLKMFJL.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (PBOAIIHLMIN != 0)
		{
			num ^= PBOAIIHLMIN.GetHashCode();
		}
		if (JHIGLKHHPCI.Length != 0)
		{
			num ^= JHIGLKHHPCI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ADFEIBNANCI(ADFEIBNANCI FAGMGGJEEDO)
		: this()
	{
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		PLECGJJKLBO = FAGMGGJEEDO.PLECGJJKLBO.Clone();
		ANGLNHPKLGM = FAGMGGJEEDO.ANGLNHPKLGM;
		DBFAKPEDFDA = FAGMGGJEEDO.DBFAKPEDFDA;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG;
		GFMHBNCAEHB = FAGMGGJEEDO.GFMHBNCAEHB;
	}

	[DebuggerNonUserCode]
	public bool Equals(ADFEIBNANCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		if (DMHCKOJOPNN != FAGMGGJEEDO.DMHCKOJOPNN)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!PLECGJJKLBO.Equals(FAGMGGJEEDO.PLECGJJKLBO))
		{
			return false;
		}
		if (BBEMADFJCNO != FAGMGGJEEDO.BBEMADFJCNO)
		{
			return false;
		}
		if (BDPNHLKMFJL != FAGMGGJEEDO.BDPNHLKMFJL)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (PBOAIIHLMIN != FAGMGGJEEDO.PBOAIIHLMIN)
		{
			return false;
		}
		if (JHIGLKHHPCI != FAGMGGJEEDO.JHIGLKHHPCI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
		if (DMHCKOJOPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DMHCKOJOPNN);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		PLECGJJKLBO.WriteTo(PIDKCNDGKEF, DCEMHDLFBGO);
		if (BBEMADFJCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BBEMADFJCNO);
		}
		if (BDPNHLKMFJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BDPNHLKMFJL);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (PBOAIIHLMIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PBOAIIHLMIN);
		}
		if (JHIGLKHHPCI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(JHIGLKHHPCI);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		if (DMHCKOJOPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHCKOJOPNN);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		num += PLECGJJKLBO.CalculateSize(DCEMHDLFBGO);
		if (BBEMADFJCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBEMADFJCNO);
		}
		if (BDPNHLKMFJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDPNHLKMFJL);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (PBOAIIHLMIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBOAIIHLMIN);
		}
		if (JHIGLKHHPCI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHIGLKHHPCI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADFEIBNANCI);
	}

	[DebuggerNonUserCode]
	public ADFEIBNANCI Clone()
	{
		return new ADFEIBNANCI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ADFEIBNANCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LCGJGHODNLB != 0)
		{
			LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
		{
			OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
		}
		if (FAGMGGJEEDO.DMHCKOJOPNN != 0)
		{
			DMHCKOJOPNN = FAGMGGJEEDO.DMHCKOJOPNN;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		PLECGJJKLBO.Add(FAGMGGJEEDO.PLECGJJKLBO);
		if (FAGMGGJEEDO.BBEMADFJCNO != 0)
		{
			BBEMADFJCNO = FAGMGGJEEDO.BBEMADFJCNO;
		}
		if (FAGMGGJEEDO.BDPNHLKMFJL != 0)
		{
			BDPNHLKMFJL = FAGMGGJEEDO.BDPNHLKMFJL;
		}
		if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
		{
			NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
		}
		if (FAGMGGJEEDO.PBOAIIHLMIN != 0)
		{
			PBOAIIHLMIN = FAGMGGJEEDO.PBOAIIHLMIN;
		}
		if (FAGMGGJEEDO.JHIGLKHHPCI.Length != 0)
		{
			JHIGLKHHPCI = FAGMGGJEEDO.JHIGLKHHPCI;
		}
	}

	[DebuggerNonUserCode]
	public ADFEIBNANCI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
