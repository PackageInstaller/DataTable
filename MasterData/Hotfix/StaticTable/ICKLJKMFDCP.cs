using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICKLJKMFDCP : FNJFJGIKAEC, IMessage<ICKLJKMFDCP>, IMessage, IEquatable<ICKLJKMFDCP>, IDeepCloneable<ICKLJKMFDCP>
{
	private static readonly MessageParser<ICKLJKMFDCP> MMNJJHHIGGP = new MessageParser<ICKLJKMFDCP>(() => new ICKLJKMFDCP());

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int EBPKCGOHPKD = 3;

	private uint ADIGBNCLOPB;

	public const int IEAHLCIAPEL = 4;

	private uint KAFIPENOOAF;

	public const int CJNAAJNBDDD = 5;

	private uint NIIEPDKCAGH;

	public const int NKHDMCGPNBA = 6;

	private uint BJMNBNGPDCP;

	public const int HBPLDFIMCOA = 7;

	private uint PPGNEGJKBKD;

	public const int KDNDIOKOEIB = 8;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int DFPOHCEMPHL = 9;

	private uint IKKOELLJELJ;

	public const int EKIDBHLDKNH = 10;

	private JPKBLHJDOAI GDGGABGOGBP;

	[DebuggerNonUserCode]
	public static MessageParser<ICKLJKMFDCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameIdReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CNOHJEEMEFI
	{
		get
		{
			return BKCCNFJGMBC;
		}
		set
		{
			BKCCNFJGMBC = value;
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
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKCIGIOEJIB
	{
		get
		{
			return BJMNBNGPDCP;
		}
		set
		{
			BJMNBNGPDCP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHHNMINKFGI
	{
		get
		{
			return PPGNEGJKBKD;
		}
		set
		{
			PPGNEGJKBKD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public uint PPENAMBEDPK
	{
		get
		{
			return IKKOELLJELJ;
		}
		set
		{
			IKKOELLJELJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ONBFCOJKIDB
	{
		get
		{
			return GDGGABGOGBP;
		}
		set
		{
			GDGGABGOGBP = value;
		}
	}

	public uint FGLOBCFHEAG => CNOHJEEMEFI;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public uint CEIHHNFIKJP => OIOGIAAKIGN;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	public uint FCOAFLGGEJH => OKCIGIOEJIB;

	public uint NMILBIFJKLP => BHHNMINKFGI;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint KAPIMGHLKFL => PPENAMBEDPK;

	public JPKBLHJDOAI GLJEKJNOIEN => ONBFCOJKIDB;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICKLJKMFDCP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
		if (OKCIGIOEJIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OKCIGIOEJIB);
		}
		if (BHHNMINKFGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BHHNMINKFGI);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (PPENAMBEDPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PPENAMBEDPK);
		}
		if (GDGGABGOGBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(ONBFCOJKIDB);
		}
	}

	[DebuggerNonUserCode]
	public ICKLJKMFDCP(ICKLJKMFDCP FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
		BJMNBNGPDCP = FAGMGGJEEDO.BJMNBNGPDCP;
		PPGNEGJKBKD = FAGMGGJEEDO.PPGNEGJKBKD;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		IKKOELLJELJ = FAGMGGJEEDO.IKKOELLJELJ;
		ONBFCOJKIDB = ((FAGMGGJEEDO.GDGGABGOGBP != null) ? FAGMGGJEEDO.ONBFCOJKIDB.Clone() : null);
	}

	[DebuggerNonUserCode]
	public ICKLJKMFDCP Clone()
	{
		return new ICKLJKMFDCP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		if (OKCIGIOEJIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKCIGIOEJIB);
		}
		if (BHHNMINKFGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHHNMINKFGI);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (PPENAMBEDPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPENAMBEDPK);
		}
		if (GDGGABGOGBP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONBFCOJKIDB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ICKLJKMFDCP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICKLJKMFDCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
		{
			CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
		{
			OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
		}
		if (FAGMGGJEEDO.JIIEFKICIIB != 0)
		{
			JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
		}
		if (FAGMGGJEEDO.OKCIGIOEJIB != 0)
		{
			OKCIGIOEJIB = FAGMGGJEEDO.OKCIGIOEJIB;
		}
		if (FAGMGGJEEDO.BHHNMINKFGI != 0)
		{
			BHHNMINKFGI = FAGMGGJEEDO.BHHNMINKFGI;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.PPENAMBEDPK != 0)
		{
			PPENAMBEDPK = FAGMGGJEEDO.PPENAMBEDPK;
		}
		if (FAGMGGJEEDO.GDGGABGOGBP != null)
		{
			if (GDGGABGOGBP == null)
			{
				GDGGABGOGBP = new JPKBLHJDOAI();
			}
			ONBFCOJKIDB.MergeFrom(FAGMGGJEEDO.ONBFCOJKIDB);
		}
	}

	public override long GetID()
	{
		return CNOHJEEMEFI;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OKCIGIOEJIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BHHNMINKFGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 72u:
				PPENAMBEDPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (GDGGABGOGBP == null)
				{
					GDGGABGOGBP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GDGGABGOGBP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		if (OKCIGIOEJIB != 0)
		{
			num ^= OKCIGIOEJIB.GetHashCode();
		}
		if (BHHNMINKFGI != 0)
		{
			num ^= BHHNMINKFGI.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (PPENAMBEDPK != 0)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		if (GDGGABGOGBP != null)
		{
			num ^= ONBFCOJKIDB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(ICKLJKMFDCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		if (OKCIGIOEJIB != FAGMGGJEEDO.OKCIGIOEJIB)
		{
			return false;
		}
		if (BHHNMINKFGI != FAGMGGJEEDO.BHHNMINKFGI)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (PPENAMBEDPK != FAGMGGJEEDO.PPENAMBEDPK)
		{
			return false;
		}
		if (!object.Equals(ONBFCOJKIDB, FAGMGGJEEDO.ONBFCOJKIDB))
		{
			return false;
		}
		return true;
	}
}
