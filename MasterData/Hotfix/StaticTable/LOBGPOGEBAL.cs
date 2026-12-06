using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LOBGPOGEBAL : FNJFJGIKAEC, IMessage<LOBGPOGEBAL>, IMessage, IEquatable<LOBGPOGEBAL>, IDeepCloneable<LOBGPOGEBAL>
{
	private static readonly MessageParser<LOBGPOGEBAL> MMNJJHHIGGP = new MessageParser<LOBGPOGEBAL>(() => new LOBGPOGEBAL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FIKCFBDNNHJ = 2;

	private uint LJNCMHDCGIB;

	public const int IDEDKHBPLAD = 3;

	private uint DDFNAOCBPDN;

	public const int NHMFGABDGHF = 4;

	private uint EFFNNPONDHO;

	public const int CPKNGDCJNLI = 5;

	private string PEHMKKOAKNH = "";

	public const int DCNILFMJKJN = 6;

	private string LBMHDAOMMEB = "";

	public const int LKCMGCPOOCE = 7;

	private int GBGAPOEECAO;

	public const int DHIKCMPLHAN = 8;

	private int JGGIDELILID;

	[DebuggerNonUserCode]
	public static MessageParser<LOBGPOGEBAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PotentialSetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ANALHNPJFKJ
	{
		get
		{
			return LJNCMHDCGIB;
		}
		set
		{
			LJNCMHDCGIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PKPMOJOMGNH
	{
		get
		{
			return DDFNAOCBPDN;
		}
		set
		{
			DDFNAOCBPDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNAJPPNIMLK
	{
		get
		{
			return EFFNNPONDHO;
		}
		set
		{
			EFFNNPONDHO = value;
		}
	}

	[DebuggerNonUserCode]
	public string OPBCNOJAGEA
	{
		get
		{
			return PEHMKKOAKNH;
		}
		set
		{
			PEHMKKOAKNH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AFHJMNGIOCE
	{
		get
		{
			return GBGAPOEECAO;
		}
		set
		{
			GBGAPOEECAO = value;
		}
	}

	[DebuggerNonUserCode]
	public int EFPHPNEPIAP
	{
		get
		{
			return JGGIDELILID;
		}
		set
		{
			JGGIDELILID = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KDCOPFPJPON => ANALHNPJFKJ;

	public uint FFHOJAMFPEA => PKPMOJOMGNH;

	public uint KJPMJFBPFDN => KNAJPPNIMLK;

	public string DFHDOEPIAKM => OPBCNOJAGEA;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public int LDOLOFLANBI => AFHJMNGIOCE;

	public int PFBKPJGADGM => EFPHPNEPIAP;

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
				ANALHNPJFKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PKPMOJOMGNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KNAJPPNIMLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OPBCNOJAGEA = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				AFHJMNGIOCE = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				EFPHPNEPIAP = NJLELAOLJLP.ReadInt32();
				break;
			}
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
		if (ANALHNPJFKJ != 0)
		{
			num ^= ANALHNPJFKJ.GetHashCode();
		}
		if (PKPMOJOMGNH != 0)
		{
			num ^= PKPMOJOMGNH.GetHashCode();
		}
		if (KNAJPPNIMLK != 0)
		{
			num ^= KNAJPPNIMLK.GetHashCode();
		}
		if (OPBCNOJAGEA.Length != 0)
		{
			num ^= OPBCNOJAGEA.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (AFHJMNGIOCE != 0)
		{
			num ^= AFHJMNGIOCE.GetHashCode();
		}
		if (EFPHPNEPIAP != 0)
		{
			num ^= EFPHPNEPIAP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LOBGPOGEBAL Clone()
	{
		return new LOBGPOGEBAL(this);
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ANALHNPJFKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANALHNPJFKJ);
		}
		if (PKPMOJOMGNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKPMOJOMGNH);
		}
		if (KNAJPPNIMLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNAJPPNIMLK);
		}
		if (OPBCNOJAGEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPBCNOJAGEA);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (AFHJMNGIOCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AFHJMNGIOCE);
		}
		if (EFPHPNEPIAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EFPHPNEPIAP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOBGPOGEBAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ANALHNPJFKJ != 0)
			{
				ANALHNPJFKJ = FAGMGGJEEDO.ANALHNPJFKJ;
			}
			if (FAGMGGJEEDO.PKPMOJOMGNH != 0)
			{
				PKPMOJOMGNH = FAGMGGJEEDO.PKPMOJOMGNH;
			}
			if (FAGMGGJEEDO.KNAJPPNIMLK != 0)
			{
				KNAJPPNIMLK = FAGMGGJEEDO.KNAJPPNIMLK;
			}
			if (FAGMGGJEEDO.OPBCNOJAGEA.Length != 0)
			{
				OPBCNOJAGEA = FAGMGGJEEDO.OPBCNOJAGEA;
			}
			if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
			{
				CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
			}
			if (FAGMGGJEEDO.AFHJMNGIOCE != 0)
			{
				AFHJMNGIOCE = FAGMGGJEEDO.AFHJMNGIOCE;
			}
			if (FAGMGGJEEDO.EFPHPNEPIAP != 0)
			{
				EFPHPNEPIAP = FAGMGGJEEDO.EFPHPNEPIAP;
			}
		}
	}

	[DebuggerNonUserCode]
	public LOBGPOGEBAL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ANALHNPJFKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ANALHNPJFKJ);
		}
		if (PKPMOJOMGNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PKPMOJOMGNH);
		}
		if (KNAJPPNIMLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KNAJPPNIMLK);
		}
		if (OPBCNOJAGEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OPBCNOJAGEA);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (AFHJMNGIOCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(AFHJMNGIOCE);
		}
		if (EFPHPNEPIAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(EFPHPNEPIAP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LOBGPOGEBAL FAGMGGJEEDO)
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
		if (ANALHNPJFKJ != FAGMGGJEEDO.ANALHNPJFKJ)
		{
			return false;
		}
		if (PKPMOJOMGNH != FAGMGGJEEDO.PKPMOJOMGNH)
		{
			return false;
		}
		if (KNAJPPNIMLK != FAGMGGJEEDO.KNAJPPNIMLK)
		{
			return false;
		}
		if (OPBCNOJAGEA != FAGMGGJEEDO.OPBCNOJAGEA)
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (AFHJMNGIOCE != FAGMGGJEEDO.AFHJMNGIOCE)
		{
			return false;
		}
		if (EFPHPNEPIAP != FAGMGGJEEDO.EFPHPNEPIAP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LOBGPOGEBAL(LOBGPOGEBAL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LJNCMHDCGIB = FAGMGGJEEDO.LJNCMHDCGIB;
		DDFNAOCBPDN = FAGMGGJEEDO.DDFNAOCBPDN;
		EFFNNPONDHO = FAGMGGJEEDO.EFFNNPONDHO;
		PEHMKKOAKNH = FAGMGGJEEDO.PEHMKKOAKNH;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		GBGAPOEECAO = FAGMGGJEEDO.GBGAPOEECAO;
		JGGIDELILID = FAGMGGJEEDO.JGGIDELILID;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOBGPOGEBAL);
	}
}
