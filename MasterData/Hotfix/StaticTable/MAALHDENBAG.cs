using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MAALHDENBAG : FNJFJGIKAEC, IMessage<MAALHDENBAG>, IMessage, IEquatable<MAALHDENBAG>, IDeepCloneable<MAALHDENBAG>
{
	private static readonly MessageParser<MAALHDENBAG> MMNJJHHIGGP = new MessageParser<MAALHDENBAG>(() => new MAALHDENBAG());

	public const int JEMEHILIADL = 1;

	private uint HBLGHHKJIFE;

	public const int GCICJFGFJJN = 2;

	private string PGOICDFFOBF = "";

	public const int EANNANKFGBC = 3;

	private static readonly FieldCodec<uint> NIPIIPFODAA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KAKIPKKNCKC = new RepeatedField<uint>();

	public const int BFFELCGFJJH = 4;

	private string KIIJDINCHPE = "";

	public const int DDDIBKOKHKK = 5;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int JBNHEGEGKGP = 6;

	private uint DGKHAIJBDPH;

	public const int APBJKFMMJHP = 7;

	private uint CIGLDCMHPDO;

	public const int CKLMPOCJHBN = 8;

	private JHCFGJPMEPJ DMCIOBGILMC;

	public const int DLCNLBDNMAJ = 9;

	private static readonly FieldCodec<uint> DJLDMMECPHI = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> BNACGNADKGD = new RepeatedField<uint>();

	public const int EMKEHJCCAMK = 10;

	private uint ILELENBMLHO;

	[DebuggerNonUserCode]
	public static MessageParser<MAALHDENBAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivityMainclass3DReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GPNFDGAOIBF
	{
		get
		{
			return HBLGHHKJIFE;
		}
		set
		{
			HBLGHHKJIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public string JPAOADCNIAN
	{
		get
		{
			return PGOICDFFOBF;
		}
		set
		{
			PGOICDFFOBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NEFEJDJNENA => KAKIPKKNCKC;

	[DebuggerNonUserCode]
	public string JHBHBAINNCP
	{
		get
		{
			return KIIJDINCHPE;
		}
		set
		{
			KIIJDINCHPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEGLGAPEGLD
	{
		get
		{
			return DGKHAIJBDPH;
		}
		set
		{
			DGKHAIJBDPH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PNBBJCIAHIB
	{
		get
		{
			return CIGLDCMHPDO;
		}
		set
		{
			CIGLDCMHPDO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ JEGNIPDNBCJ
	{
		get
		{
			return DMCIOBGILMC;
		}
		set
		{
			DMCIOBGILMC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ADJAFBOFNAI => BNACGNADKGD;

	[DebuggerNonUserCode]
	public uint MGJMJHJGNLO
	{
		get
		{
			return ILELENBMLHO;
		}
		set
		{
			ILELENBMLHO = value;
		}
	}

	public uint AMDJDDPDGED => GPNFDGAOIBF;

	public string AFBMMJHAAPH => JPAOADCNIAN;

	public RepeatedField<uint> HLCMLKBLLOM => NEFEJDJNENA;

	public string DJHKCIMONGH => JHBHBAINNCP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public uint BDNMOJECJNO => KEGLGAPEGLD;

	public uint HIMIDMCEBCL => PNBBJCIAHIB;

	public JHCFGJPMEPJ NAMDKJMLFHP => JEGNIPDNBCJ;

	public RepeatedField<uint> HCGLNJGFCGI => ADJAFBOFNAI;

	public uint EICPEEJJDGN => MGJMJHJGNLO;

	public override long GetID()
	{
		return GPNFDGAOIBF;
	}

	[DebuggerNonUserCode]
	public bool Equals(MAALHDENBAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNFDGAOIBF != FAGMGGJEEDO.GPNFDGAOIBF)
		{
			return false;
		}
		if (JPAOADCNIAN != FAGMGGJEEDO.JPAOADCNIAN)
		{
			return false;
		}
		if (!KAKIPKKNCKC.Equals(FAGMGGJEEDO.KAKIPKKNCKC))
		{
			return false;
		}
		if (JHBHBAINNCP != FAGMGGJEEDO.JHBHBAINNCP)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (KEGLGAPEGLD != FAGMGGJEEDO.KEGLGAPEGLD)
		{
			return false;
		}
		if (PNBBJCIAHIB != FAGMGGJEEDO.PNBBJCIAHIB)
		{
			return false;
		}
		if (!object.Equals(JEGNIPDNBCJ, FAGMGGJEEDO.JEGNIPDNBCJ))
		{
			return false;
		}
		if (!BNACGNADKGD.Equals(FAGMGGJEEDO.BNACGNADKGD))
		{
			return false;
		}
		if (MGJMJHJGNLO != FAGMGGJEEDO.MGJMJHJGNLO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNFDGAOIBF != 0)
		{
			num ^= GPNFDGAOIBF.GetHashCode();
		}
		if (JPAOADCNIAN.Length != 0)
		{
			num ^= JPAOADCNIAN.GetHashCode();
		}
		num ^= KAKIPKKNCKC.GetHashCode();
		if (JHBHBAINNCP.Length != 0)
		{
			num ^= JHBHBAINNCP.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (KEGLGAPEGLD != 0)
		{
			num ^= KEGLGAPEGLD.GetHashCode();
		}
		if (PNBBJCIAHIB != 0)
		{
			num ^= PNBBJCIAHIB.GetHashCode();
		}
		if (DMCIOBGILMC != null)
		{
			num ^= JEGNIPDNBCJ.GetHashCode();
		}
		num ^= BNACGNADKGD.GetHashCode();
		if (MGJMJHJGNLO != 0)
		{
			num ^= MGJMJHJGNLO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MAALHDENBAG()
	{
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
				GPNFDGAOIBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JPAOADCNIAN = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				KAKIPKKNCKC.AddEntriesFrom(NJLELAOLJLP, NIPIIPFODAA);
				break;
			case 34u:
				JHBHBAINNCP = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 48u:
				KEGLGAPEGLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PNBBJCIAHIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (DMCIOBGILMC == null)
				{
					DMCIOBGILMC = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(DMCIOBGILMC);
				break;
			case 72u:
			case 74u:
				BNACGNADKGD.AddEntriesFrom(NJLELAOLJLP, DJLDMMECPHI);
				break;
			case 80u:
				MGJMJHJGNLO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MAALHDENBAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNFDGAOIBF != 0)
		{
			GPNFDGAOIBF = FAGMGGJEEDO.GPNFDGAOIBF;
		}
		if (FAGMGGJEEDO.JPAOADCNIAN.Length != 0)
		{
			JPAOADCNIAN = FAGMGGJEEDO.JPAOADCNIAN;
		}
		KAKIPKKNCKC.Add(FAGMGGJEEDO.KAKIPKKNCKC);
		if (FAGMGGJEEDO.JHBHBAINNCP.Length != 0)
		{
			JHBHBAINNCP = FAGMGGJEEDO.JHBHBAINNCP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.KEGLGAPEGLD != 0)
		{
			KEGLGAPEGLD = FAGMGGJEEDO.KEGLGAPEGLD;
		}
		if (FAGMGGJEEDO.PNBBJCIAHIB != 0)
		{
			PNBBJCIAHIB = FAGMGGJEEDO.PNBBJCIAHIB;
		}
		if (FAGMGGJEEDO.DMCIOBGILMC != null)
		{
			if (DMCIOBGILMC == null)
			{
				DMCIOBGILMC = new JHCFGJPMEPJ();
			}
			JEGNIPDNBCJ.MergeFrom(FAGMGGJEEDO.JEGNIPDNBCJ);
		}
		BNACGNADKGD.Add(FAGMGGJEEDO.BNACGNADKGD);
		if (FAGMGGJEEDO.MGJMJHJGNLO != 0)
		{
			MGJMJHJGNLO = FAGMGGJEEDO.MGJMJHJGNLO;
		}
	}

	[DebuggerNonUserCode]
	public MAALHDENBAG Clone()
	{
		return new MAALHDENBAG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNFDGAOIBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPNFDGAOIBF);
		}
		if (JPAOADCNIAN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JPAOADCNIAN);
		}
		num += KAKIPKKNCKC.CalculateSize(NIPIIPFODAA);
		if (JHBHBAINNCP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHBHBAINNCP);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (KEGLGAPEGLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEGLGAPEGLD);
		}
		if (PNBBJCIAHIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNBBJCIAHIB);
		}
		if (DMCIOBGILMC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEGNIPDNBCJ);
		}
		num += BNACGNADKGD.CalculateSize(DJLDMMECPHI);
		if (MGJMJHJGNLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGJMJHJGNLO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MAALHDENBAG(MAALHDENBAG FAGMGGJEEDO)
		: this()
	{
		HBLGHHKJIFE = FAGMGGJEEDO.HBLGHHKJIFE;
		PGOICDFFOBF = FAGMGGJEEDO.PGOICDFFOBF;
		KAKIPKKNCKC = FAGMGGJEEDO.KAKIPKKNCKC.Clone();
		KIIJDINCHPE = FAGMGGJEEDO.KIIJDINCHPE;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		DGKHAIJBDPH = FAGMGGJEEDO.DGKHAIJBDPH;
		CIGLDCMHPDO = FAGMGGJEEDO.CIGLDCMHPDO;
		JEGNIPDNBCJ = ((FAGMGGJEEDO.DMCIOBGILMC != null) ? FAGMGGJEEDO.JEGNIPDNBCJ.Clone() : null);
		BNACGNADKGD = FAGMGGJEEDO.BNACGNADKGD.Clone();
		ILELENBMLHO = FAGMGGJEEDO.ILELENBMLHO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAALHDENBAG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GPNFDGAOIBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GPNFDGAOIBF);
		}
		if (JPAOADCNIAN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(JPAOADCNIAN);
		}
		KAKIPKKNCKC.WriteTo(PIDKCNDGKEF, NIPIIPFODAA);
		if (JHBHBAINNCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JHBHBAINNCP);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (KEGLGAPEGLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KEGLGAPEGLD);
		}
		if (PNBBJCIAHIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PNBBJCIAHIB);
		}
		if (DMCIOBGILMC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JEGNIPDNBCJ);
		}
		BNACGNADKGD.WriteTo(PIDKCNDGKEF, DJLDMMECPHI);
		if (MGJMJHJGNLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MGJMJHJGNLO);
		}
	}
}
