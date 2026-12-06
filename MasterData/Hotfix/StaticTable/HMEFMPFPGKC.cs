using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMEFMPFPGKC : FNJFJGIKAEC, IMessage<HMEFMPFPGKC>, IMessage, IEquatable<HMEFMPFPGKC>, IDeepCloneable<HMEFMPFPGKC>
{
	private static readonly MessageParser<HMEFMPFPGKC> MMNJJHHIGGP = new MessageParser<HMEFMPFPGKC>(() => new HMEFMPFPGKC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPGKGEFGMPK = 2;

	private uint PBCJDKJAKAI;

	public const int NMEJHFOEFIG = 3;

	private string PHHKBLAPOLN = "";

	public const int DDDIBKOKHKK = 4;

	private string CBEDEOEGADN = "";

	public const int LMCKPKHFNHA = 5;

	private string OCPCBPOGIEK = "";

	public const int GEONDMGMIOK = 6;

	private static readonly MapField<uint, uint>.Codec AEEEBDIIIKG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LCAGEDJBDMO = new MapField<uint, uint>();

	public const int CBGAKLFPJJD = 7;

	private static readonly FieldCodec<uint> JMMKMFONDON = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> BMPJNKEIAOP = new RepeatedField<uint>();

	public const int HEJDNPFJAJD = 8;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HMEFMPFPGKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CampFileReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DKBMLKJBFGP
	{
		get
		{
			return PBCJDKJAKAI;
		}
		set
		{
			PBCJDKJAKAI = value;
		}
	}

	[DebuggerNonUserCode]
	public string PCHJHNEAPGG
	{
		get
		{
			return PHHKBLAPOLN;
		}
		set
		{
			PHHKBLAPOLN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GMEBEJJFBAI
	{
		get
		{
			return OCPCBPOGIEK;
		}
		set
		{
			OCPCBPOGIEK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NBGJBKAKGMN => LCAGEDJBDMO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IJDFFNEKOEH => BMPJNKEIAOP;

	[DebuggerNonUserCode]
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AHBDNJBNMKM => DKBMLKJBFGP;

	public string LGBKMADJNPD => PCHJHNEAPGG;

	public string FGEANDDHBBM => GOLAOIABNFD;

	public string GILKJABBCCK => GMEBEJJFBAI;

	public MapField<uint, uint> CAGJEAGFFID => NBGJBKAKGMN;

	public RepeatedField<uint> NONJKDIOLHC => IJDFFNEKOEH;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DKBMLKJBFGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DKBMLKJBFGP);
		}
		if (PCHJHNEAPGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PCHJHNEAPGG);
		}
		if (GOLAOIABNFD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GOLAOIABNFD);
		}
		if (GMEBEJJFBAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GMEBEJJFBAI);
		}
		LCAGEDJBDMO.WriteTo(PIDKCNDGKEF, AEEEBDIIIKG);
		BMPJNKEIAOP.WriteTo(PIDKCNDGKEF, JMMKMFONDON);
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HMEFMPFPGKC FAGMGGJEEDO)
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
		if (DKBMLKJBFGP != FAGMGGJEEDO.DKBMLKJBFGP)
		{
			return false;
		}
		if (PCHJHNEAPGG != FAGMGGJEEDO.PCHJHNEAPGG)
		{
			return false;
		}
		if (GOLAOIABNFD != FAGMGGJEEDO.GOLAOIABNFD)
		{
			return false;
		}
		if (GMEBEJJFBAI != FAGMGGJEEDO.GMEBEJJFBAI)
		{
			return false;
		}
		if (!NBGJBKAKGMN.Equals(FAGMGGJEEDO.NBGJBKAKGMN))
		{
			return false;
		}
		if (!BMPJNKEIAOP.Equals(FAGMGGJEEDO.BMPJNKEIAOP))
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
	public void MergeFrom(HMEFMPFPGKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DKBMLKJBFGP != 0)
			{
				DKBMLKJBFGP = FAGMGGJEEDO.DKBMLKJBFGP;
			}
			if (FAGMGGJEEDO.PCHJHNEAPGG.Length != 0)
			{
				PCHJHNEAPGG = FAGMGGJEEDO.PCHJHNEAPGG;
			}
			if (FAGMGGJEEDO.GOLAOIABNFD.Length != 0)
			{
				GOLAOIABNFD = FAGMGGJEEDO.GOLAOIABNFD;
			}
			if (FAGMGGJEEDO.GMEBEJJFBAI.Length != 0)
			{
				GMEBEJJFBAI = FAGMGGJEEDO.GMEBEJJFBAI;
			}
			LCAGEDJBDMO.Add(FAGMGGJEEDO.LCAGEDJBDMO);
			BMPJNKEIAOP.Add(FAGMGGJEEDO.BMPJNKEIAOP);
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				DKBMLKJBFGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PCHJHNEAPGG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GOLAOIABNFD = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GMEBEJJFBAI = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				LCAGEDJBDMO.AddEntriesFrom(NJLELAOLJLP, AEEEBDIIIKG);
				break;
			case 56u:
			case 58u:
				BMPJNKEIAOP.AddEntriesFrom(NJLELAOLJLP, JMMKMFONDON);
				break;
			case 66u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HMEFMPFPGKC()
	{
	}

	[DebuggerNonUserCode]
	public HMEFMPFPGKC Clone()
	{
		return new HMEFMPFPGKC(this);
	}

	[DebuggerNonUserCode]
	public HMEFMPFPGKC(HMEFMPFPGKC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBCJDKJAKAI = FAGMGGJEEDO.PBCJDKJAKAI;
		PHHKBLAPOLN = FAGMGGJEEDO.PHHKBLAPOLN;
		CBEDEOEGADN = FAGMGGJEEDO.CBEDEOEGADN;
		OCPCBPOGIEK = FAGMGGJEEDO.OCPCBPOGIEK;
		LCAGEDJBDMO = FAGMGGJEEDO.LCAGEDJBDMO.Clone();
		BMPJNKEIAOP = FAGMGGJEEDO.BMPJNKEIAOP.Clone();
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMEFMPFPGKC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DKBMLKJBFGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKBMLKJBFGP);
		}
		if (PCHJHNEAPGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PCHJHNEAPGG);
		}
		if (GOLAOIABNFD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOLAOIABNFD);
		}
		if (GMEBEJJFBAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GMEBEJJFBAI);
		}
		num += LCAGEDJBDMO.CalculateSize(AEEEBDIIIKG);
		num += BMPJNKEIAOP.CalculateSize(JMMKMFONDON);
		return num + OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DKBMLKJBFGP != 0)
		{
			num ^= DKBMLKJBFGP.GetHashCode();
		}
		if (PCHJHNEAPGG.Length != 0)
		{
			num ^= PCHJHNEAPGG.GetHashCode();
		}
		if (GOLAOIABNFD.Length != 0)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (GMEBEJJFBAI.Length != 0)
		{
			num ^= GMEBEJJFBAI.GetHashCode();
		}
		num ^= NBGJBKAKGMN.GetHashCode();
		num ^= BMPJNKEIAOP.GetHashCode();
		return num ^ BAAFFGEDLBK.GetHashCode();
	}
}
