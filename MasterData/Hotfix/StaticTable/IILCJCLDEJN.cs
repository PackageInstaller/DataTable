using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IILCJCLDEJN : FNJFJGIKAEC, IMessage<IILCJCLDEJN>, IMessage, IEquatable<IILCJCLDEJN>, IDeepCloneable<IILCJCLDEJN>
{
	private static readonly MessageParser<IILCJCLDEJN> MMNJJHHIGGP = new MessageParser<IILCJCLDEJN>(() => new IILCJCLDEJN());

	public const int CJAIDBBKJLF = 1;

	private uint DILGNLDHIAD;

	public const int OMCECJLKAKA = 2;

	private uint AOJEBELKCGG;

	public const int MJOJOCCODOF = 3;

	private uint OKCIGEFNANL;

	public const int KPKKIFANGNB = 4;

	private uint HJNMPFDNEAE;

	public const int NLAMEBIOEAJ = 5;

	private string EADEAODDJND = "";

	public const int HBIAMGFJIPP = 6;

	private string NLIPHGEKMKE = "";

	public const int OOJLNONNMFP = 7;

	private bool IALLKHCEGHD;

	public const int KMHNHNLBKBM = 8;

	private uint NGJCPKNLAHE;

	public const int BPFLGBJAMCI = 9;

	private bool CFKJKHEPNCC;

	public const int IIIIPGKBJCP = 10;

	private string IPIGFHNENIM = "";

	[DebuggerNonUserCode]
	public static MessageParser<IILCJCLDEJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ADOJIOMJMAD
	{
		get
		{
			return DILGNLDHIAD;
		}
		set
		{
			DILGNLDHIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLOAHFAOKCP
	{
		get
		{
			return AOJEBELKCGG;
		}
		set
		{
			AOJEBELKCGG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKOJIKIGGNO
	{
		get
		{
			return HJNMPFDNEAE;
		}
		set
		{
			HJNMPFDNEAE = value;
		}
	}

	[DebuggerNonUserCode]
	public string FJODJPHEMMI
	{
		get
		{
			return EADEAODDJND;
		}
		set
		{
			EADEAODDJND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KJMKNIGOMGO
	{
		get
		{
			return NLIPHGEKMKE;
		}
		set
		{
			NLIPHGEKMKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool AGCCHIDIENA
	{
		get
		{
			return IALLKHCEGHD;
		}
		set
		{
			IALLKHCEGHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGOMADGFNEN
	{
		get
		{
			return NGJCPKNLAHE;
		}
		set
		{
			NGJCPKNLAHE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ANPOOLOPBPL
	{
		get
		{
			return CFKJKHEPNCC;
		}
		set
		{
			CFKJKHEPNCC = value;
		}
	}

	[DebuggerNonUserCode]
	public string FPNLDECFPIC
	{
		get
		{
			return IPIGFHNENIM;
		}
		set
		{
			IPIGFHNENIM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint DHKHKODMHFB => ADOJIOMJMAD;

	public uint ALIEKLKFKJL => KLOAHFAOKCP;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public uint DBDMHNGGMGH => KKOJIKIGGNO;

	public string FBJCGEFPPIK => FJODJPHEMMI;

	public string GBLAHMJAAPE => KJMKNIGOMGO;

	public bool HLOFIJILFBF => AGCCHIDIENA;

	public uint FCOADNDMIGJ => DGOMADGFNEN;

	public bool CNOGJIELIKL => ANPOOLOPBPL;

	public string APAHLDBNELK => FPNLDECFPIC;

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
				ADOJIOMJMAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KLOAHFAOKCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KKOJIKIGGNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				FJODJPHEMMI = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				KJMKNIGOMGO = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				AGCCHIDIENA = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				DGOMADGFNEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				ANPOOLOPBPL = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
				FPNLDECFPIC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IILCJCLDEJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ADOJIOMJMAD != 0)
			{
				ADOJIOMJMAD = FAGMGGJEEDO.ADOJIOMJMAD;
			}
			if (FAGMGGJEEDO.KLOAHFAOKCP != 0)
			{
				KLOAHFAOKCP = FAGMGGJEEDO.KLOAHFAOKCP;
			}
			if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
			{
				MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
			}
			if (FAGMGGJEEDO.KKOJIKIGGNO != 0)
			{
				KKOJIKIGGNO = FAGMGGJEEDO.KKOJIKIGGNO;
			}
			if (FAGMGGJEEDO.FJODJPHEMMI.Length != 0)
			{
				FJODJPHEMMI = FAGMGGJEEDO.FJODJPHEMMI;
			}
			if (FAGMGGJEEDO.KJMKNIGOMGO.Length != 0)
			{
				KJMKNIGOMGO = FAGMGGJEEDO.KJMKNIGOMGO;
			}
			if (FAGMGGJEEDO.AGCCHIDIENA)
			{
				AGCCHIDIENA = FAGMGGJEEDO.AGCCHIDIENA;
			}
			if (FAGMGGJEEDO.DGOMADGFNEN != 0)
			{
				DGOMADGFNEN = FAGMGGJEEDO.DGOMADGFNEN;
			}
			if (FAGMGGJEEDO.ANPOOLOPBPL)
			{
				ANPOOLOPBPL = FAGMGGJEEDO.ANPOOLOPBPL;
			}
			if (FAGMGGJEEDO.FPNLDECFPIC.Length != 0)
			{
				FPNLDECFPIC = FAGMGGJEEDO.FPNLDECFPIC;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IILCJCLDEJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ADOJIOMJMAD != FAGMGGJEEDO.ADOJIOMJMAD)
		{
			return false;
		}
		if (KLOAHFAOKCP != FAGMGGJEEDO.KLOAHFAOKCP)
		{
			return false;
		}
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (KKOJIKIGGNO != FAGMGGJEEDO.KKOJIKIGGNO)
		{
			return false;
		}
		if (FJODJPHEMMI != FAGMGGJEEDO.FJODJPHEMMI)
		{
			return false;
		}
		if (KJMKNIGOMGO != FAGMGGJEEDO.KJMKNIGOMGO)
		{
			return false;
		}
		if (AGCCHIDIENA != FAGMGGJEEDO.AGCCHIDIENA)
		{
			return false;
		}
		if (DGOMADGFNEN != FAGMGGJEEDO.DGOMADGFNEN)
		{
			return false;
		}
		if (ANPOOLOPBPL != FAGMGGJEEDO.ANPOOLOPBPL)
		{
			return false;
		}
		if (FPNLDECFPIC != FAGMGGJEEDO.FPNLDECFPIC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IILCJCLDEJN);
	}

	[DebuggerNonUserCode]
	public IILCJCLDEJN()
	{
	}

	[DebuggerNonUserCode]
	public IILCJCLDEJN(IILCJCLDEJN FAGMGGJEEDO)
		: this()
	{
		DILGNLDHIAD = FAGMGGJEEDO.DILGNLDHIAD;
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		HJNMPFDNEAE = FAGMGGJEEDO.HJNMPFDNEAE;
		EADEAODDJND = FAGMGGJEEDO.EADEAODDJND;
		NLIPHGEKMKE = FAGMGGJEEDO.NLIPHGEKMKE;
		IALLKHCEGHD = FAGMGGJEEDO.IALLKHCEGHD;
		NGJCPKNLAHE = FAGMGGJEEDO.NGJCPKNLAHE;
		CFKJKHEPNCC = FAGMGGJEEDO.CFKJKHEPNCC;
		IPIGFHNENIM = FAGMGGJEEDO.IPIGFHNENIM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ADOJIOMJMAD != 0)
		{
			num ^= ADOJIOMJMAD.GetHashCode();
		}
		if (KLOAHFAOKCP != 0)
		{
			num ^= KLOAHFAOKCP.GetHashCode();
		}
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (KKOJIKIGGNO != 0)
		{
			num ^= KKOJIKIGGNO.GetHashCode();
		}
		if (FJODJPHEMMI.Length != 0)
		{
			num ^= FJODJPHEMMI.GetHashCode();
		}
		if (KJMKNIGOMGO.Length != 0)
		{
			num ^= KJMKNIGOMGO.GetHashCode();
		}
		if (AGCCHIDIENA)
		{
			num ^= AGCCHIDIENA.GetHashCode();
		}
		if (DGOMADGFNEN != 0)
		{
			num ^= DGOMADGFNEN.GetHashCode();
		}
		if (ANPOOLOPBPL)
		{
			num ^= ANPOOLOPBPL.GetHashCode();
		}
		if (FPNLDECFPIC.Length != 0)
		{
			num ^= FPNLDECFPIC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ADOJIOMJMAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADOJIOMJMAD);
		}
		if (KLOAHFAOKCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLOAHFAOKCP);
		}
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (KKOJIKIGGNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKOJIKIGGNO);
		}
		if (FJODJPHEMMI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJODJPHEMMI);
		}
		if (KJMKNIGOMGO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KJMKNIGOMGO);
		}
		if (AGCCHIDIENA)
		{
			num += 2;
		}
		if (DGOMADGFNEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGOMADGFNEN);
		}
		if (ANPOOLOPBPL)
		{
			num += 2;
		}
		if (FPNLDECFPIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FPNLDECFPIC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ADOJIOMJMAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ADOJIOMJMAD);
		}
		if (KLOAHFAOKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KLOAHFAOKCP);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (KKOJIKIGGNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KKOJIKIGGNO);
		}
		if (FJODJPHEMMI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FJODJPHEMMI);
		}
		if (KJMKNIGOMGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KJMKNIGOMGO);
		}
		if (AGCCHIDIENA)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(AGCCHIDIENA);
		}
		if (DGOMADGFNEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DGOMADGFNEN);
		}
		if (ANPOOLOPBPL)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(ANPOOLOPBPL);
		}
		if (FPNLDECFPIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(FPNLDECFPIC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return ADOJIOMJMAD;
	}

	[DebuggerNonUserCode]
	public IILCJCLDEJN Clone()
	{
		return new IILCJCLDEJN(this);
	}
}
