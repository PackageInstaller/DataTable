using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALMABEBNFEE : FNJFJGIKAEC, IMessage<ALMABEBNFEE>, IMessage, IEquatable<ALMABEBNFEE>, IDeepCloneable<ALMABEBNFEE>
{
	private static readonly MessageParser<ALMABEBNFEE> MMNJJHHIGGP = new MessageParser<ALMABEBNFEE>(() => new ALMABEBNFEE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OPFMAIHIBBN = 2;

	private uint BKCCNFJGMBC;

	public const int NMFDKJAEEEE = 3;

	private JPKBLHJDOAI CPNOAGHKKGF;

	public const int BBDJJICJJPA = 4;

	private uint NEMJJPOCKBM;

	public const int ENEPLLHODIB = 5;

	private uint NBNBKLJFLCJ;

	public const int HEJDNPFJAJD = 6;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ALMABEBNFEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMinigameAchievementReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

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
	public JPKBLHJDOAI PKIFLAKFLGJ
	{
		get
		{
			return CPNOAGHKKGF;
		}
		set
		{
			CPNOAGHKKGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FGLOBCFHEAG => CNOHJEEMEFI;

	public JPKBLHJDOAI JFFODKPNJIG => PKIFLAKFLGJ;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (CPNOAGHKKGF != null)
		{
			num ^= PKIFLAKFLGJ.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		return num ^ BAAFFGEDLBK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(ALMABEBNFEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
		{
			return false;
		}
		if (!object.Equals(PKIFLAKFLGJ, FAGMGGJEEDO.PKIFLAKFLGJ))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALMABEBNFEE);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CPNOAGHKKGF == null)
				{
					CPNOAGHKKGF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CPNOAGHKKGF);
				break;
			case 32u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (CPNOAGHKKGF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PKIFLAKFLGJ);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
	}

	[DebuggerNonUserCode]
	public ALMABEBNFEE Clone()
	{
		return new ALMABEBNFEE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (CPNOAGHKKGF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKIFLAKFLGJ);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		return num + OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALMABEBNFEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
		{
			CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
		}
		if (FAGMGGJEEDO.CPNOAGHKKGF != null)
		{
			if (CPNOAGHKKGF == null)
			{
				CPNOAGHKKGF = new JPKBLHJDOAI();
			}
			PKIFLAKFLGJ.MergeFrom(FAGMGGJEEDO.PKIFLAKFLGJ);
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
	}

	[DebuggerNonUserCode]
	public ALMABEBNFEE(ALMABEBNFEE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		PKIFLAKFLGJ = ((FAGMGGJEEDO.CPNOAGHKKGF != null) ? FAGMGGJEEDO.PKIFLAKFLGJ.Clone() : null);
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
	}

	[DebuggerNonUserCode]
	public ALMABEBNFEE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
