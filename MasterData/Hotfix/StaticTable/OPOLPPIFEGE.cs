using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OPOLPPIFEGE : FNJFJGIKAEC, IMessage<OPOLPPIFEGE>, IMessage, IEquatable<OPOLPPIFEGE>, IDeepCloneable<OPOLPPIFEGE>
{
	private static readonly MessageParser<OPOLPPIFEGE> MMNJJHHIGGP = new MessageParser<OPOLPPIFEGE>(() => new OPOLPPIFEGE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FFOCCEGHLCB = 2;

	private uint KAPJLKLAOFJ;

	public const int MMIFKHEDEMN = 3;

	private uint ANDJEOKFLIM;

	public const int PKPCINKDCFN = 4;

	private double PDHJEHCJIDA;

	public const int OMGIHBDPKLA = 5;

	private string HNJNDOOFJEO = "";

	public const int ELIGECDIHOM = 6;

	private string EMJCHNFGLJP = "";

	public const int CEMEKCLEPJM = 7;

	private double NAGKGHIKNNO;

	[DebuggerNonUserCode]
	public static MessageParser<OPOLPPIFEGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MBGCGHNLCCB
	{
		get
		{
			return KAPJLKLAOFJ;
		}
		set
		{
			KAPJLKLAOFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIFOEEDKKJG
	{
		get
		{
			return ANDJEOKFLIM;
		}
		set
		{
			ANDJEOKFLIM = value;
		}
	}

	[DebuggerNonUserCode]
	public double LOLINHPOAKE
	{
		get
		{
			return PDHJEHCJIDA;
		}
		set
		{
			PDHJEHCJIDA = value;
		}
	}

	[DebuggerNonUserCode]
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FLGMINIDCLP
	{
		get
		{
			return EMJCHNFGLJP;
		}
		set
		{
			EMJCHNFGLJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double FPNAKJAILAE
	{
		get
		{
			return NAGKGHIKNNO;
		}
		set
		{
			NAGKGHIKNNO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OJKIBICLLHK => MBGCGHNLCCB;

	public uint AFBCAAPGAIL => CIFOEEDKKJG;

	public double EBOPKJGNDIC => LOLINHPOAKE;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public string AMAECFCGNNP => FLGMINIDCLP;

	public double KKOJMEIPGHM => FPNAKJAILAE;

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
				MBGCGHNLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CIFOEEDKKJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 33u:
				LOLINHPOAKE = NJLELAOLJLP.ReadDouble();
				break;
			case 42u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FLGMINIDCLP = NJLELAOLJLP.ReadString();
				break;
			case 57u:
				FPNAKJAILAE = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPOLPPIFEGE);
	}

	[DebuggerNonUserCode]
	public OPOLPPIFEGE Clone()
	{
		return new OPOLPPIFEGE(this);
	}

	[DebuggerNonUserCode]
	public OPOLPPIFEGE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(OPOLPPIFEGE FAGMGGJEEDO)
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
		if (MBGCGHNLCCB != FAGMGGJEEDO.MBGCGHNLCCB)
		{
			return false;
		}
		if (CIFOEEDKKJG != FAGMGGJEEDO.CIFOEEDKKJG)
		{
			return false;
		}
		if (LOLINHPOAKE != FAGMGGJEEDO.LOLINHPOAKE)
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (FLGMINIDCLP != FAGMGGJEEDO.FLGMINIDCLP)
		{
			return false;
		}
		if (FPNAKJAILAE != FAGMGGJEEDO.FPNAKJAILAE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OPOLPPIFEGE(OPOLPPIFEGE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAPJLKLAOFJ = FAGMGGJEEDO.KAPJLKLAOFJ;
		ANDJEOKFLIM = FAGMGGJEEDO.ANDJEOKFLIM;
		PDHJEHCJIDA = FAGMGGJEEDO.PDHJEHCJIDA;
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		EMJCHNFGLJP = FAGMGGJEEDO.EMJCHNFGLJP;
		NAGKGHIKNNO = FAGMGGJEEDO.NAGKGHIKNNO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPOLPPIFEGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MBGCGHNLCCB != 0)
			{
				MBGCGHNLCCB = FAGMGGJEEDO.MBGCGHNLCCB;
			}
			if (FAGMGGJEEDO.CIFOEEDKKJG != 0)
			{
				CIFOEEDKKJG = FAGMGGJEEDO.CIFOEEDKKJG;
			}
			if (FAGMGGJEEDO.LOLINHPOAKE != 0.0)
			{
				LOLINHPOAKE = FAGMGGJEEDO.LOLINHPOAKE;
			}
			if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
			{
				PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
			}
			if (FAGMGGJEEDO.FLGMINIDCLP.Length != 0)
			{
				FLGMINIDCLP = FAGMGGJEEDO.FLGMINIDCLP;
			}
			if (FAGMGGJEEDO.FPNAKJAILAE != 0.0)
			{
				FPNAKJAILAE = FAGMGGJEEDO.FPNAKJAILAE;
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
		if (MBGCGHNLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBGCGHNLCCB);
		}
		if (CIFOEEDKKJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CIFOEEDKKJG);
		}
		if (LOLINHPOAKE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(LOLINHPOAKE);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (FLGMINIDCLP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FLGMINIDCLP);
		}
		if (FPNAKJAILAE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(FPNAKJAILAE);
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
		if (MBGCGHNLCCB != 0)
		{
			num ^= MBGCGHNLCCB.GetHashCode();
		}
		if (CIFOEEDKKJG != 0)
		{
			num ^= CIFOEEDKKJG.GetHashCode();
		}
		if (LOLINHPOAKE != 0.0)
		{
			num ^= LOLINHPOAKE.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (FLGMINIDCLP.Length != 0)
		{
			num ^= FLGMINIDCLP.GetHashCode();
		}
		if (FPNAKJAILAE != 0.0)
		{
			num ^= FPNAKJAILAE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MBGCGHNLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBGCGHNLCCB);
		}
		if (CIFOEEDKKJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIFOEEDKKJG);
		}
		if (LOLINHPOAKE != 0.0)
		{
			num += 9;
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (FLGMINIDCLP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FLGMINIDCLP);
		}
		if (FPNAKJAILAE != 0.0)
		{
			num += 9;
		}
		return num;
	}
}
