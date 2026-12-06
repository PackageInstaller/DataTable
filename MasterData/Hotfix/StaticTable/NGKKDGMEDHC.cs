using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGKKDGMEDHC : FNJFJGIKAEC, IMessage<NGKKDGMEDHC>, IMessage, IEquatable<NGKKDGMEDHC>, IDeepCloneable<NGKKDGMEDHC>
{
	private static readonly MessageParser<NGKKDGMEDHC> MMNJJHHIGGP = new MessageParser<NGKKDGMEDHC>(() => new NGKKDGMEDHC());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int EBPKCGOHPKD = 3;

	private uint ADIGBNCLOPB;

	public const int IEAHLCIAPEL = 4;

	private uint KAFIPENOOAF;

	public const int KDNDIOKOEIB = 5;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int DFPOHCEMPHL = 6;

	private uint IKKOELLJELJ;

	public const int EKIDBHLDKNH = 7;

	private JPKBLHJDOAI GDGGABGOGBP;

	public const int ANBELHNACFI = 8;

	private uint ANCENLACLLO;

	public const int EOIJGPKPDHC = 9;

	private uint MFNEJLNBEMI;

	public const int PMBEJOHLPBB = 10;

	private JPKBLHJDOAI GECIDNKNHPM;

	[DebuggerNonUserCode]
	public static MessageParser<NGKKDGMEDHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameIdReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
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

	[DebuggerNonUserCode]
	public uint EDFIAIJKHBP
	{
		get
		{
			return ANCENLACLLO;
		}
		set
		{
			ANCENLACLLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFBNPIPFODH
	{
		get
		{
			return MFNEJLNBEMI;
		}
		set
		{
			MFNEJLNBEMI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JJDGMJMABII
	{
		get
		{
			return GECIDNKNHPM;
		}
		set
		{
			GECIDNKNHPM = value;
		}
	}

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public uint CEIHHNFIKJP => OIOGIAAKIGN;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint KAPIMGHLKFL => PPENAMBEDPK;

	public JPKBLHJDOAI GLJEKJNOIEN => ONBFCOJKIDB;

	public uint LIEKHNPPHCP => EDFIAIJKHBP;

	public uint KNBGJGFKEOM => MFBNPIPFODH;

	public JPKBLHJDOAI HLPCHNLGIPL => JJDGMJMABII;

	[DebuggerNonUserCode]
	public bool Equals(NGKKDGMEDHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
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
		if (EDFIAIJKHBP != FAGMGGJEEDO.EDFIAIJKHBP)
		{
			return false;
		}
		if (MFBNPIPFODH != FAGMGGJEEDO.MFBNPIPFODH)
		{
			return false;
		}
		if (!object.Equals(JJDGMJMABII, FAGMGGJEEDO.JJDGMJMABII))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGKKDGMEDHC);
	}

	[DebuggerNonUserCode]
	public NGKKDGMEDHC(NGKKDGMEDHC FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		IKKOELLJELJ = FAGMGGJEEDO.IKKOELLJELJ;
		ONBFCOJKIDB = ((FAGMGGJEEDO.GDGGABGOGBP != null) ? FAGMGGJEEDO.ONBFCOJKIDB.Clone() : null);
		ANCENLACLLO = FAGMGGJEEDO.ANCENLACLLO;
		MFNEJLNBEMI = FAGMGGJEEDO.MFNEJLNBEMI;
		JJDGMJMABII = ((FAGMGGJEEDO.GECIDNKNHPM != null) ? FAGMGGJEEDO.JJDGMJMABII.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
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
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (PPENAMBEDPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPENAMBEDPK);
		}
		if (GDGGABGOGBP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONBFCOJKIDB);
		}
		if (EDFIAIJKHBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDFIAIJKHBP);
		}
		if (MFBNPIPFODH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBNPIPFODH);
		}
		if (GECIDNKNHPM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJDGMJMABII);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGKKDGMEDHC()
	{
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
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
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (PPENAMBEDPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PPENAMBEDPK);
		}
		if (GDGGABGOGBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(ONBFCOJKIDB);
		}
		if (EDFIAIJKHBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EDFIAIJKHBP);
		}
		if (MFBNPIPFODH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MFBNPIPFODH);
		}
		if (GECIDNKNHPM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(JJDGMJMABII);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NGKKDGMEDHC Clone()
	{
		return new NGKKDGMEDHC(this);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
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
			case 42u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 48u:
				PPENAMBEDPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (GDGGABGOGBP == null)
				{
					GDGGABGOGBP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GDGGABGOGBP);
				break;
			case 64u:
				EDFIAIJKHBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MFBNPIPFODH = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (GECIDNKNHPM == null)
				{
					GECIDNKNHPM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GECIDNKNHPM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGKKDGMEDHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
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
		if (FAGMGGJEEDO.EDFIAIJKHBP != 0)
		{
			EDFIAIJKHBP = FAGMGGJEEDO.EDFIAIJKHBP;
		}
		if (FAGMGGJEEDO.MFBNPIPFODH != 0)
		{
			MFBNPIPFODH = FAGMGGJEEDO.MFBNPIPFODH;
		}
		if (FAGMGGJEEDO.GECIDNKNHPM != null)
		{
			if (GECIDNKNHPM == null)
			{
				GECIDNKNHPM = new JPKBLHJDOAI();
			}
			JJDGMJMABII.MergeFrom(FAGMGGJEEDO.JJDGMJMABII);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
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
		num ^= NLDIEBOKMDP.GetHashCode();
		if (PPENAMBEDPK != 0)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		if (GDGGABGOGBP != null)
		{
			num ^= ONBFCOJKIDB.GetHashCode();
		}
		if (EDFIAIJKHBP != 0)
		{
			num ^= EDFIAIJKHBP.GetHashCode();
		}
		if (MFBNPIPFODH != 0)
		{
			num ^= MFBNPIPFODH.GetHashCode();
		}
		if (GECIDNKNHPM != null)
		{
			num ^= JJDGMJMABII.GetHashCode();
		}
		return num;
	}
}
