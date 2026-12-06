using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGPGANDNGMI : FNJFJGIKAEC, IMessage<PGPGANDNGMI>, IMessage, IEquatable<PGPGANDNGMI>, IDeepCloneable<PGPGANDNGMI>
{
	private static readonly MessageParser<PGPGANDNGMI> MMNJJHHIGGP = new MessageParser<PGPGANDNGMI>(() => new PGPGANDNGMI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int HKLELLBJJIJ = 3;

	private string EFNPLDPDBEL = "";

	public const int OCGHPKAEPFL = 4;

	private int AADOIBGMNHK;

	public const int CGFJNLJOGLE = 5;

	private uint AFHEJLGIDKB;

	public const int NKALOLGINHF = 6;

	private string FKIPDFFGANG = "";

	public const int JCNLAJELEIA = 7;

	private string GAOGFOMMBDA = "";

	public const int BJOCPDMHOJN = 8;

	private string KIDDDGHKIGK = "";

	public const int OBFLEIEEFNM = 9;

	private string LLDPGCIBIMJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<PGPGANDNGMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEstimateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string OPPJLAANDMD
	{
		get
		{
			return EFNPLDPDBEL;
		}
		set
		{
			EFNPLDPDBEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[DebuggerNonUserCode]
	public string EOKMEBKMKNC
	{
		get
		{
			return FKIPDFFGANG;
		}
		set
		{
			FKIPDFFGANG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ODFNNDKHJOC
	{
		get
		{
			return GAOGFOMMBDA;
		}
		set
		{
			GAOGFOMMBDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KFJFOIHGMAI
	{
		get
		{
			return KIDDDGHKIGK;
		}
		set
		{
			KIDDDGHKIGK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FDNAMLJMNIM
	{
		get
		{
			return LLDPGCIBIMJ;
		}
		set
		{
			LLDPGCIBIMJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string EFKLPICPEEE => OPPJLAANDMD;

	public int IMBDBDFDNLH => DNKINNAGKKE;

	public uint JHFANBOIACB => ABJMHMEFHOE;

	public string OCMDNBHCBEH => EOKMEBKMKNC;

	public string AJKJLCIDBCL => ODFNNDKHJOC;

	public string LGNGOKAGHNJ => KFJFOIHGMAI;

	public string OONLFGDFPIG => FDNAMLJMNIM;

	[DebuggerNonUserCode]
	public PGPGANDNGMI Clone()
	{
		return new PGPGANDNGMI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OPPJLAANDMD.Length != 0)
		{
			num ^= OPPJLAANDMD.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (ABJMHMEFHOE != 0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (EOKMEBKMKNC.Length != 0)
		{
			num ^= EOKMEBKMKNC.GetHashCode();
		}
		if (ODFNNDKHJOC.Length != 0)
		{
			num ^= ODFNNDKHJOC.GetHashCode();
		}
		if (KFJFOIHGMAI.Length != 0)
		{
			num ^= KFJFOIHGMAI.GetHashCode();
		}
		if (FDNAMLJMNIM.Length != 0)
		{
			num ^= FDNAMLJMNIM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PGPGANDNGMI(PGPGANDNGMI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		EFNPLDPDBEL = FAGMGGJEEDO.EFNPLDPDBEL;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		FKIPDFFGANG = FAGMGGJEEDO.FKIPDFFGANG;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA;
		KIDDDGHKIGK = FAGMGGJEEDO.KIDDDGHKIGK;
		LLDPGCIBIMJ = FAGMGGJEEDO.LLDPGCIBIMJ;
	}

	[DebuggerNonUserCode]
	public PGPGANDNGMI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGPGANDNGMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.OPPJLAANDMD.Length != 0)
			{
				OPPJLAANDMD = FAGMGGJEEDO.OPPJLAANDMD;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			if (FAGMGGJEEDO.ABJMHMEFHOE != 0)
			{
				ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
			}
			if (FAGMGGJEEDO.EOKMEBKMKNC.Length != 0)
			{
				EOKMEBKMKNC = FAGMGGJEEDO.EOKMEBKMKNC;
			}
			if (FAGMGGJEEDO.ODFNNDKHJOC.Length != 0)
			{
				ODFNNDKHJOC = FAGMGGJEEDO.ODFNNDKHJOC;
			}
			if (FAGMGGJEEDO.KFJFOIHGMAI.Length != 0)
			{
				KFJFOIHGMAI = FAGMGGJEEDO.KFJFOIHGMAI;
			}
			if (FAGMGGJEEDO.FDNAMLJMNIM.Length != 0)
			{
				FDNAMLJMNIM = FAGMGGJEEDO.FDNAMLJMNIM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGPGANDNGMI);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				OPPJLAANDMD = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				ABJMHMEFHOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				EOKMEBKMKNC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				ODFNNDKHJOC = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				KFJFOIHGMAI = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				FDNAMLJMNIM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (OPPJLAANDMD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPPJLAANDMD);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
		}
		if (ABJMHMEFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABJMHMEFHOE);
		}
		if (EOKMEBKMKNC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EOKMEBKMKNC);
		}
		if (ODFNNDKHJOC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ODFNNDKHJOC);
		}
		if (KFJFOIHGMAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KFJFOIHGMAI);
		}
		if (FDNAMLJMNIM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDNAMLJMNIM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OPPJLAANDMD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OPPJLAANDMD);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
		}
		if (ABJMHMEFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ABJMHMEFHOE);
		}
		if (EOKMEBKMKNC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(EOKMEBKMKNC);
		}
		if (ODFNNDKHJOC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ODFNNDKHJOC);
		}
		if (KFJFOIHGMAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KFJFOIHGMAI);
		}
		if (FDNAMLJMNIM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(FDNAMLJMNIM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(PGPGANDNGMI FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (OPPJLAANDMD != FAGMGGJEEDO.OPPJLAANDMD)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		if (EOKMEBKMKNC != FAGMGGJEEDO.EOKMEBKMKNC)
		{
			return false;
		}
		if (ODFNNDKHJOC != FAGMGGJEEDO.ODFNNDKHJOC)
		{
			return false;
		}
		if (KFJFOIHGMAI != FAGMGGJEEDO.KFJFOIHGMAI)
		{
			return false;
		}
		if (FDNAMLJMNIM != FAGMGGJEEDO.FDNAMLJMNIM)
		{
			return false;
		}
		return true;
	}
}
