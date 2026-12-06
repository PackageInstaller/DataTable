using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMADMDIHMJJ : FNJFJGIKAEC, IMessage<PMADMDIHMJJ>, IMessage, IEquatable<PMADMDIHMJJ>, IDeepCloneable<PMADMDIHMJJ>
{
	private static readonly MessageParser<PMADMDIHMJJ> MMNJJHHIGGP = new MessageParser<PMADMDIHMJJ>(() => new PMADMDIHMJJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int ONPGMFBBKFI = 3;

	private uint EMHAGFGJFMJ;

	public const int AOEJFCLPCMN = 4;

	private uint DLNOLOJPOCC;

	public const int AABGADLJGCJ = 5;

	private static readonly FieldCodec<string> PBKCMEKHCML = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> BJAKIJGGAAD = new RepeatedField<string>();

	public const int PFPAMBJBMLM = 6;

	private uint OCPGHDNDEID;

	public const int OJNDPJGIAGH = 7;

	private string BIBNCFILIKI = "";

	[DebuggerNonUserCode]
	public static MessageParser<PMADMDIHMJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODEOPMDDEOP
	{
		get
		{
			return EMHAGFGJFMJ;
		}
		set
		{
			EMHAGFGJFMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAAGJJPCFPA
	{
		get
		{
			return DLNOLOJPOCC;
		}
		set
		{
			DLNOLOJPOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> JHCDGAEIDPB => BJAKIJGGAAD;

	[DebuggerNonUserCode]
	public uint CDDIOMJGKFC
	{
		get
		{
			return OCPGHDNDEID;
		}
		set
		{
			OCPGHDNDEID = value;
		}
	}

	[DebuggerNonUserCode]
	public string MFOJLLIMNIN
	{
		get
		{
			return BIBNCFILIKI;
		}
		set
		{
			BIBNCFILIKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint PAPIKINCJKG => ODEOPMDDEOP;

	public uint HDPFGMBBLBP => MAAGJJPCFPA;

	public RepeatedField<string> AKECMIKNCMJ => JHCDGAEIDPB;

	public uint EKDEAECNIEG => CDDIOMJGKFC;

	public string AJKMGHMPGPO => MFOJLLIMNIN;

	[DebuggerNonUserCode]
	public void MergeFrom(PMADMDIHMJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.ODEOPMDDEOP != 0)
		{
			ODEOPMDDEOP = FAGMGGJEEDO.ODEOPMDDEOP;
		}
		if (FAGMGGJEEDO.MAAGJJPCFPA != 0)
		{
			MAAGJJPCFPA = FAGMGGJEEDO.MAAGJJPCFPA;
		}
		BJAKIJGGAAD.Add(FAGMGGJEEDO.BJAKIJGGAAD);
		if (FAGMGGJEEDO.CDDIOMJGKFC != 0)
		{
			CDDIOMJGKFC = FAGMGGJEEDO.CDDIOMJGKFC;
		}
		if (FAGMGGJEEDO.MFOJLLIMNIN.Length != 0)
		{
			MFOJLLIMNIN = FAGMGGJEEDO.MFOJLLIMNIN;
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
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (ODEOPMDDEOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ODEOPMDDEOP);
		}
		if (MAAGJJPCFPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MAAGJJPCFPA);
		}
		BJAKIJGGAAD.WriteTo(PIDKCNDGKEF, PBKCMEKHCML);
		if (CDDIOMJGKFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CDDIOMJGKFC);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MFOJLLIMNIN);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (ODEOPMDDEOP != 0)
		{
			num ^= ODEOPMDDEOP.GetHashCode();
		}
		if (MAAGJJPCFPA != 0)
		{
			num ^= MAAGJJPCFPA.GetHashCode();
		}
		num ^= BJAKIJGGAAD.GetHashCode();
		if (CDDIOMJGKFC != 0)
		{
			num ^= CDDIOMJGKFC.GetHashCode();
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num ^= MFOJLLIMNIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PMADMDIHMJJ(PMADMDIHMJJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		EMHAGFGJFMJ = FAGMGGJEEDO.EMHAGFGJFMJ;
		DLNOLOJPOCC = FAGMGGJEEDO.DLNOLOJPOCC;
		BJAKIJGGAAD = FAGMGGJEEDO.BJAKIJGGAAD.Clone();
		OCPGHDNDEID = FAGMGGJEEDO.OCPGHDNDEID;
		BIBNCFILIKI = FAGMGGJEEDO.BIBNCFILIKI;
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
			case 18u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 24u:
				ODEOPMDDEOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MAAGJJPCFPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BJAKIJGGAAD.AddEntriesFrom(NJLELAOLJLP, PBKCMEKHCML);
				break;
			case 48u:
				CDDIOMJGKFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				MFOJLLIMNIN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (ODEOPMDDEOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODEOPMDDEOP);
		}
		if (MAAGJJPCFPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAAGJJPCFPA);
		}
		num += BJAKIJGGAAD.CalculateSize(PBKCMEKHCML);
		if (CDDIOMJGKFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDDIOMJGKFC);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFOJLLIMNIN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PMADMDIHMJJ FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (ODEOPMDDEOP != FAGMGGJEEDO.ODEOPMDDEOP)
		{
			return false;
		}
		if (MAAGJJPCFPA != FAGMGGJEEDO.MAAGJJPCFPA)
		{
			return false;
		}
		if (!BJAKIJGGAAD.Equals(FAGMGGJEEDO.BJAKIJGGAAD))
		{
			return false;
		}
		if (CDDIOMJGKFC != FAGMGGJEEDO.CDDIOMJGKFC)
		{
			return false;
		}
		if (MFOJLLIMNIN != FAGMGGJEEDO.MFOJLLIMNIN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMADMDIHMJJ);
	}

	[DebuggerNonUserCode]
	public PMADMDIHMJJ()
	{
	}

	[DebuggerNonUserCode]
	public PMADMDIHMJJ Clone()
	{
		return new PMADMDIHMJJ(this);
	}
}
