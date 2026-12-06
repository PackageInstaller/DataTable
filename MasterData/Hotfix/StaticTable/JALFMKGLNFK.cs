using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JALFMKGLNFK : FNJFJGIKAEC, IMessage<JALFMKGLNFK>, IMessage, IEquatable<JALFMKGLNFK>, IDeepCloneable<JALFMKGLNFK>
{
	private static readonly MessageParser<JALFMKGLNFK> MMNJJHHIGGP = new MessageParser<JALFMKGLNFK>(() => new JALFMKGLNFK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int GANJKIFJGNL = 3;

	private uint HMDNPLIMFDN;

	public const int KHJEMHJPNEA = 4;

	private bool LHGAEIEAAFD;

	public const int EGNKMLNEOKN = 5;

	private long FIIEMIBNMEL;

	public const int JJDFMPPDHBO = 6;

	private long ODGCPBOJDFH;

	public const int HNDHJOKPPDM = 7;

	private static readonly MapField<uint, uint>.Codec DDBABPKJFAO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> KKFOBLHFEGL = new MapField<uint, uint>();

	public const int CKAPLGELHHF = 8;

	private uint GLDOFNHIDJC;

	public const int GBDHDCOKKAH = 9;

	private uint HCOJDKJBFPP;

	public const int KJDGCMPNEGF = 10;

	private static readonly MapField<uint, uint>.Codec ADDKAOKINIM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> DLCJDMPHCIK = new MapField<uint, uint>();

	public const int LLMJCBECOLP = 11;

	private uint EMCFGGHMOND;

	public const int GFMONLAJKED = 12;

	private double DBFEDDBHHJB;

	public const int PMOBALKJOME = 13;

	private uint CDJCFJOCKOK;

	[DebuggerNonUserCode]
	public static MessageParser<JALFMKGLNFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JHPBPHNNDNB
	{
		get
		{
			return LHGAEIEAAFD;
		}
		set
		{
			LHGAEIEAAFD = value;
		}
	}

	[DebuggerNonUserCode]
	public long FCNCKMHPJIB
	{
		get
		{
			return FIIEMIBNMEL;
		}
		set
		{
			FIIEMIBNMEL = value;
		}
	}

	[DebuggerNonUserCode]
	public long CDCNLILJKPM
	{
		get
		{
			return ODGCPBOJDFH;
		}
		set
		{
			ODGCPBOJDFH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LOJDLMJMNGA => KKFOBLHFEGL;

	[DebuggerNonUserCode]
	public uint AADCAMIDAFA
	{
		get
		{
			return GLDOFNHIDJC;
		}
		set
		{
			GLDOFNHIDJC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HPFJDJLMIGD => DLCJDMPHCIK;

	[DebuggerNonUserCode]
	public uint BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	[DebuggerNonUserCode]
	public double KOGAAACBEKG
	{
		get
		{
			return DBFEDDBHHJB;
		}
		set
		{
			DBFEDDBHHJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OAMLOCKKFKL
	{
		get
		{
			return CDJCFJOCKOK;
		}
		set
		{
			CDJCFJOCKOK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint OGCDMPENHOI => BMIIGAFHLBN;

	public bool NMBFAHLNFFF => JHPBPHNNDNB;

	public long LEDLCINNHFN => FCNCKMHPJIB;

	public long EAGOEPHAJGD => CDCNLILJKPM;

	public MapField<uint, uint> JBBKPDPMJLB => LOJDLMJMNGA;

	public uint FHEBJDCKAKO => AADCAMIDAFA;

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	public MapField<uint, uint> EPCOOECJFFH => HPFJDJLMIGD;

	public uint FEEFMPNHIOM => BGNGHDPGLFL;

	public double EHDHLJMEOLN => KOGAAACBEKG;

	public uint JNBEPGLDLJB => OAMLOCKKFKL;

	[DebuggerNonUserCode]
	public JALFMKGLNFK(JALFMKGLNFK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		LHGAEIEAAFD = FAGMGGJEEDO.LHGAEIEAAFD;
		FIIEMIBNMEL = FAGMGGJEEDO.FIIEMIBNMEL;
		ODGCPBOJDFH = FAGMGGJEEDO.ODGCPBOJDFH;
		KKFOBLHFEGL = FAGMGGJEEDO.KKFOBLHFEGL.Clone();
		GLDOFNHIDJC = FAGMGGJEEDO.GLDOFNHIDJC;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		DLCJDMPHCIK = FAGMGGJEEDO.DLCJDMPHCIK.Clone();
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		DBFEDDBHHJB = FAGMGGJEEDO.DBFEDDBHHJB;
		CDJCFJOCKOK = FAGMGGJEEDO.CDJCFJOCKOK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (JHPBPHNNDNB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JHPBPHNNDNB);
		}
		if (FCNCKMHPJIB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(FCNCKMHPJIB);
		}
		if (CDCNLILJKPM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(CDCNLILJKPM);
		}
		KKFOBLHFEGL.WriteTo(PIDKCNDGKEF, DDBABPKJFAO);
		if (AADCAMIDAFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AADCAMIDAFA);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		DLCJDMPHCIK.WriteTo(PIDKCNDGKEF, ADDKAOKINIM);
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
		}
		if (KOGAAACBEKG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(KOGAAACBEKG);
		}
		if (OAMLOCKKFKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(OAMLOCKKFKL);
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (JHPBPHNNDNB)
		{
			num ^= JHPBPHNNDNB.GetHashCode();
		}
		if (FCNCKMHPJIB != 0L)
		{
			num ^= FCNCKMHPJIB.GetHashCode();
		}
		if (CDCNLILJKPM != 0L)
		{
			num ^= CDCNLILJKPM.GetHashCode();
		}
		num ^= LOJDLMJMNGA.GetHashCode();
		if (AADCAMIDAFA != 0)
		{
			num ^= AADCAMIDAFA.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		num ^= HPFJDJLMIGD.GetHashCode();
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (KOGAAACBEKG != 0.0)
		{
			num ^= KOGAAACBEKG.GetHashCode();
		}
		if (OAMLOCKKFKL != 0)
		{
			num ^= OAMLOCKKFKL.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JALFMKGLNFK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JALFMKGLNFK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JALFMKGLNFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			if (FAGMGGJEEDO.JHPBPHNNDNB)
			{
				JHPBPHNNDNB = FAGMGGJEEDO.JHPBPHNNDNB;
			}
			if (FAGMGGJEEDO.FCNCKMHPJIB != 0L)
			{
				FCNCKMHPJIB = FAGMGGJEEDO.FCNCKMHPJIB;
			}
			if (FAGMGGJEEDO.CDCNLILJKPM != 0L)
			{
				CDCNLILJKPM = FAGMGGJEEDO.CDCNLILJKPM;
			}
			KKFOBLHFEGL.Add(FAGMGGJEEDO.KKFOBLHFEGL);
			if (FAGMGGJEEDO.AADCAMIDAFA != 0)
			{
				AADCAMIDAFA = FAGMGGJEEDO.AADCAMIDAFA;
			}
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			DLCJDMPHCIK.Add(FAGMGGJEEDO.DLCJDMPHCIK);
			if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
			{
				BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
			}
			if (FAGMGGJEEDO.KOGAAACBEKG != 0.0)
			{
				KOGAAACBEKG = FAGMGGJEEDO.KOGAAACBEKG;
			}
			if (FAGMGGJEEDO.OAMLOCKKFKL != 0)
			{
				OAMLOCKKFKL = FAGMGGJEEDO.OAMLOCKKFKL;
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
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (JHPBPHNNDNB)
		{
			num += 2;
		}
		if (FCNCKMHPJIB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FCNCKMHPJIB);
		}
		if (CDCNLILJKPM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CDCNLILJKPM);
		}
		num += KKFOBLHFEGL.CalculateSize(DDBABPKJFAO);
		if (AADCAMIDAFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AADCAMIDAFA);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		num += DLCJDMPHCIK.CalculateSize(ADDKAOKINIM);
		if (BGNGHDPGLFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
		}
		if (KOGAAACBEKG != 0.0)
		{
			num += 9;
		}
		if (OAMLOCKKFKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAMLOCKKFKL);
		}
		return num;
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JHPBPHNNDNB = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				FCNCKMHPJIB = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				CDCNLILJKPM = NJLELAOLJLP.ReadInt64();
				break;
			case 58u:
				KKFOBLHFEGL.AddEntriesFrom(NJLELAOLJLP, DDBABPKJFAO);
				break;
			case 64u:
				AADCAMIDAFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				DLCJDMPHCIK.AddEntriesFrom(NJLELAOLJLP, ADDKAOKINIM);
				break;
			case 88u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 97u:
				KOGAAACBEKG = NJLELAOLJLP.ReadDouble();
				break;
			case 104u:
				OAMLOCKKFKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JALFMKGLNFK FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (JHPBPHNNDNB != FAGMGGJEEDO.JHPBPHNNDNB)
		{
			return false;
		}
		if (FCNCKMHPJIB != FAGMGGJEEDO.FCNCKMHPJIB)
		{
			return false;
		}
		if (CDCNLILJKPM != FAGMGGJEEDO.CDCNLILJKPM)
		{
			return false;
		}
		if (!LOJDLMJMNGA.Equals(FAGMGGJEEDO.LOJDLMJMNGA))
		{
			return false;
		}
		if (AADCAMIDAFA != FAGMGGJEEDO.AADCAMIDAFA)
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (!HPFJDJLMIGD.Equals(FAGMGGJEEDO.HPFJDJLMIGD))
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (KOGAAACBEKG != FAGMGGJEEDO.KOGAAACBEKG)
		{
			return false;
		}
		if (OAMLOCKKFKL != FAGMGGJEEDO.OAMLOCKKFKL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JALFMKGLNFK Clone()
	{
		return new JALFMKGLNFK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
