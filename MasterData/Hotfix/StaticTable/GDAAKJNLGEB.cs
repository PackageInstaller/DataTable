using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GDAAKJNLGEB : FNJFJGIKAEC, IMessage<GDAAKJNLGEB>, IMessage, IEquatable<GDAAKJNLGEB>, IDeepCloneable<GDAAKJNLGEB>
{
	private static readonly MessageParser<GDAAKJNLGEB> MMNJJHHIGGP = new MessageParser<GDAAKJNLGEB>(() => new GDAAKJNLGEB());

	public const int COJDKLGBOIM = 1;

	private uint PMMNMFLMOIF;

	public const int IPNLBJMEJGB = 2;

	private JPKBLHJDOAI HNPPBHMEBMJ;

	public const int DAIAIGIDIPE = 3;

	private int KEOIPFNEIFK;

	public const int MDKIJJJFOIP = 4;

	private uint LEADGOGEAOC;

	public const int BEFICGPLLJB = 5;

	private string MMNBHONHEBI = "";

	public const int BHCKJLILJOH = 6;

	private uint LCEPNBKHNNL;

	public const int BHBBICPBMNE = 7;

	private uint LMHCINKDMPE;

	public const int OGLAIJFCCMC = 8;

	private uint DKPKAHOMFFC;

	public const int OJBMBJOLCBI = 9;

	private string LKBMKDOODCB = "";

	public const int JMLHEIFGBHF = 10;

	private string LKLHMGOOAOF = "";

	public const int MMPHABFPPNF = 11;

	private uint DCCEMEOBGAH;

	[DebuggerNonUserCode]
	public static MessageParser<GDAAKJNLGEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DialogTreeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FCILFNOMKLC
	{
		get
		{
			return PMMNMFLMOIF;
		}
		set
		{
			PMMNMFLMOIF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DHIGMFKMCOD
	{
		get
		{
			return HNPPBHMEBMJ;
		}
		set
		{
			HNPPBHMEBMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IHCGHEDFHID
	{
		get
		{
			return KEOIPFNEIFK;
		}
		set
		{
			KEOIPFNEIFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMOCHBFCGAP
	{
		get
		{
			return LEADGOGEAOC;
		}
		set
		{
			LEADGOGEAOC = value;
		}
	}

	[DebuggerNonUserCode]
	public string DELICBJCBLC
	{
		get
		{
			return MMNBHONHEBI;
		}
		set
		{
			MMNBHONHEBI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KAGLPGPKCOF
	{
		get
		{
			return LCEPNBKHNNL;
		}
		set
		{
			LCEPNBKHNNL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GADIGGGKFGK
	{
		get
		{
			return LMHCINKDMPE;
		}
		set
		{
			LMHCINKDMPE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	public string DCGNCDLIACG
	{
		get
		{
			return LKBMKDOODCB;
		}
		set
		{
			LKBMKDOODCB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IOGMBOPFLKG
	{
		get
		{
			return LKLHMGOOAOF;
		}
		set
		{
			LKLHMGOOAOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EHNCKPDDCGG
	{
		get
		{
			return DCCEMEOBGAH;
		}
		set
		{
			DCCEMEOBGAH = value;
		}
	}

	public uint KEKPANLEADE => FCILFNOMKLC;

	public JPKBLHJDOAI BKAFHOAHKOI => DHIGMFKMCOD;

	public int GJNEJMLAGKO => IHCGHEDFHID;

	public uint DPOAMAKKDKN => PMOCHBFCGAP;

	public string FINENFDIKFP => DELICBJCBLC;

	public uint NDAFGFIJEDL => KAGLPGPKCOF;

	public uint NAAPHNEMLGF => GADIGGGKFGK;

	public uint JBCIIOFOBAC => BJJDGJBHGNC;

	public string CCKONBFAPEH => DCGNCDLIACG;

	public string AEJKEDIBEMC => IOGMBOPFLKG;

	public uint OKICHEGAMFA => EHNCKPDDCGG;

	[DebuggerNonUserCode]
	public bool Equals(GDAAKJNLGEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FCILFNOMKLC != FAGMGGJEEDO.FCILFNOMKLC)
		{
			return false;
		}
		if (!object.Equals(DHIGMFKMCOD, FAGMGGJEEDO.DHIGMFKMCOD))
		{
			return false;
		}
		if (IHCGHEDFHID != FAGMGGJEEDO.IHCGHEDFHID)
		{
			return false;
		}
		if (PMOCHBFCGAP != FAGMGGJEEDO.PMOCHBFCGAP)
		{
			return false;
		}
		if (DELICBJCBLC != FAGMGGJEEDO.DELICBJCBLC)
		{
			return false;
		}
		if (KAGLPGPKCOF != FAGMGGJEEDO.KAGLPGPKCOF)
		{
			return false;
		}
		if (GADIGGGKFGK != FAGMGGJEEDO.GADIGGGKFGK)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (DCGNCDLIACG != FAGMGGJEEDO.DCGNCDLIACG)
		{
			return false;
		}
		if (IOGMBOPFLKG != FAGMGGJEEDO.IOGMBOPFLKG)
		{
			return false;
		}
		if (EHNCKPDDCGG != FAGMGGJEEDO.EHNCKPDDCGG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FCILFNOMKLC != 0)
		{
			num ^= FCILFNOMKLC.GetHashCode();
		}
		if (HNPPBHMEBMJ != null)
		{
			num ^= DHIGMFKMCOD.GetHashCode();
		}
		if (IHCGHEDFHID != 0)
		{
			num ^= IHCGHEDFHID.GetHashCode();
		}
		if (PMOCHBFCGAP != 0)
		{
			num ^= PMOCHBFCGAP.GetHashCode();
		}
		if (DELICBJCBLC.Length != 0)
		{
			num ^= DELICBJCBLC.GetHashCode();
		}
		if (KAGLPGPKCOF != 0)
		{
			num ^= KAGLPGPKCOF.GetHashCode();
		}
		if (GADIGGGKFGK != 0)
		{
			num ^= GADIGGGKFGK.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (DCGNCDLIACG.Length != 0)
		{
			num ^= DCGNCDLIACG.GetHashCode();
		}
		if (IOGMBOPFLKG.Length != 0)
		{
			num ^= IOGMBOPFLKG.GetHashCode();
		}
		if (EHNCKPDDCGG != 0)
		{
			num ^= EHNCKPDDCGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FCILFNOMKLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCILFNOMKLC);
		}
		if (HNPPBHMEBMJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DHIGMFKMCOD);
		}
		if (IHCGHEDFHID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IHCGHEDFHID);
		}
		if (PMOCHBFCGAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMOCHBFCGAP);
		}
		if (DELICBJCBLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DELICBJCBLC);
		}
		if (KAGLPGPKCOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAGLPGPKCOF);
		}
		if (GADIGGGKFGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GADIGGGKFGK);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (DCGNCDLIACG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCGNCDLIACG);
		}
		if (IOGMBOPFLKG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IOGMBOPFLKG);
		}
		if (EHNCKPDDCGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EHNCKPDDCGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDAAKJNLGEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FCILFNOMKLC != 0)
		{
			FCILFNOMKLC = FAGMGGJEEDO.FCILFNOMKLC;
		}
		if (FAGMGGJEEDO.HNPPBHMEBMJ != null)
		{
			if (HNPPBHMEBMJ == null)
			{
				HNPPBHMEBMJ = new JPKBLHJDOAI();
			}
			DHIGMFKMCOD.MergeFrom(FAGMGGJEEDO.DHIGMFKMCOD);
		}
		if (FAGMGGJEEDO.IHCGHEDFHID != 0)
		{
			IHCGHEDFHID = FAGMGGJEEDO.IHCGHEDFHID;
		}
		if (FAGMGGJEEDO.PMOCHBFCGAP != 0)
		{
			PMOCHBFCGAP = FAGMGGJEEDO.PMOCHBFCGAP;
		}
		if (FAGMGGJEEDO.DELICBJCBLC.Length != 0)
		{
			DELICBJCBLC = FAGMGGJEEDO.DELICBJCBLC;
		}
		if (FAGMGGJEEDO.KAGLPGPKCOF != 0)
		{
			KAGLPGPKCOF = FAGMGGJEEDO.KAGLPGPKCOF;
		}
		if (FAGMGGJEEDO.GADIGGGKFGK != 0)
		{
			GADIGGGKFGK = FAGMGGJEEDO.GADIGGGKFGK;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.DCGNCDLIACG.Length != 0)
		{
			DCGNCDLIACG = FAGMGGJEEDO.DCGNCDLIACG;
		}
		if (FAGMGGJEEDO.IOGMBOPFLKG.Length != 0)
		{
			IOGMBOPFLKG = FAGMGGJEEDO.IOGMBOPFLKG;
		}
		if (FAGMGGJEEDO.EHNCKPDDCGG != 0)
		{
			EHNCKPDDCGG = FAGMGGJEEDO.EHNCKPDDCGG;
		}
	}

	public override long GetID()
	{
		return FCILFNOMKLC;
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
				FCILFNOMKLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (HNPPBHMEBMJ == null)
				{
					HNPPBHMEBMJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HNPPBHMEBMJ);
				break;
			case 24u:
				IHCGHEDFHID = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				PMOCHBFCGAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				DELICBJCBLC = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				KAGLPGPKCOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GADIGGGKFGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				DCGNCDLIACG = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				IOGMBOPFLKG = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				EHNCKPDDCGG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GDAAKJNLGEB(GDAAKJNLGEB FAGMGGJEEDO)
		: this()
	{
		PMMNMFLMOIF = FAGMGGJEEDO.PMMNMFLMOIF;
		DHIGMFKMCOD = ((FAGMGGJEEDO.HNPPBHMEBMJ != null) ? FAGMGGJEEDO.DHIGMFKMCOD.Clone() : null);
		KEOIPFNEIFK = FAGMGGJEEDO.KEOIPFNEIFK;
		LEADGOGEAOC = FAGMGGJEEDO.LEADGOGEAOC;
		MMNBHONHEBI = FAGMGGJEEDO.MMNBHONHEBI;
		LCEPNBKHNNL = FAGMGGJEEDO.LCEPNBKHNNL;
		LMHCINKDMPE = FAGMGGJEEDO.LMHCINKDMPE;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		LKBMKDOODCB = FAGMGGJEEDO.LKBMKDOODCB;
		LKLHMGOOAOF = FAGMGGJEEDO.LKLHMGOOAOF;
		DCCEMEOBGAH = FAGMGGJEEDO.DCCEMEOBGAH;
	}

	[DebuggerNonUserCode]
	public GDAAKJNLGEB Clone()
	{
		return new GDAAKJNLGEB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDAAKJNLGEB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FCILFNOMKLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FCILFNOMKLC);
		}
		if (HNPPBHMEBMJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DHIGMFKMCOD);
		}
		if (IHCGHEDFHID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IHCGHEDFHID);
		}
		if (PMOCHBFCGAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PMOCHBFCGAP);
		}
		if (DELICBJCBLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DELICBJCBLC);
		}
		if (KAGLPGPKCOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KAGLPGPKCOF);
		}
		if (GADIGGGKFGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GADIGGGKFGK);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (DCGNCDLIACG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(DCGNCDLIACG);
		}
		if (IOGMBOPFLKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(IOGMBOPFLKG);
		}
		if (EHNCKPDDCGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(EHNCKPDDCGG);
		}
	}

	[DebuggerNonUserCode]
	public GDAAKJNLGEB()
	{
	}
}
