using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBDGOEMFJAM : FNJFJGIKAEC, IMessage<IBDGOEMFJAM>, IMessage, IEquatable<IBDGOEMFJAM>, IDeepCloneable<IBDGOEMFJAM>
{
	private static readonly MessageParser<IBDGOEMFJAM> MMNJJHHIGGP = new MessageParser<IBDGOEMFJAM>(() => new IBDGOEMFJAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int ANCKBDDLBAH = 4;

	private uint HCPDBCCPBPA;

	public const int KHJLDEGMBPK = 5;

	private uint NONADLJIBJH;

	public const int GGHCOFCOJLL = 6;

	private string FFGGBCAIAJB = "";

	public const int EFOFELOPFLF = 7;

	private uint GIMOFODOGDL;

	public const int GANNEBGPCPC = 8;

	private uint ELHINFMKBJF;

	public const int LPJCHLNKJFM = 9;

	private string BGCJHHEDNMD = "";

	public const int LDNEAKLEDAL = 10;

	private static readonly FieldCodec<double> ACGGPKDMIGL = FieldCodec.ForDouble(82u);

	private readonly RepeatedField<double> KMDGCGMEDFE = new RepeatedField<double>();

	public const int BCCCKPKOCNL = 11;

	private uint IAODMHOLFEI;

	[DebuggerNonUserCode]
	public static MessageParser<IBDGOEMFJAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeConsoleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string OCKLGJACEPP
	{
		get
		{
			return FFGGBCAIAJB;
		}
		set
		{
			FFGGBCAIAJB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AHHHMKLGEGB
	{
		get
		{
			return GIMOFODOGDL;
		}
		set
		{
			GIMOFODOGDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CPGGEAGGHBG
	{
		get
		{
			return ELHINFMKBJF;
		}
		set
		{
			ELHINFMKBJF = value;
		}
	}

	[DebuggerNonUserCode]
	public string PPLIBPKKKGE
	{
		get
		{
			return BGCJHHEDNMD;
		}
		set
		{
			BGCJHHEDNMD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> MNHAAINPHIO => KMDGCGMEDFE;

	[DebuggerNonUserCode]
	public uint MAHJBIMDNOP
	{
		get
		{
			return IAODMHOLFEI;
		}
		set
		{
			IAODMHOLFEI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint IJGFEIPLPLK => PGGIPMNNIKI;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string HANOAAINDKB => OCKLGJACEPP;

	public uint IOGBOLABGKI => AHHHMKLGEGB;

	public uint MGGJMEPEMAE => CPGGEAGGHBG;

	public string HFOGBPILMJG => PPLIBPKKKGE;

	public RepeatedField<double> LFGEGAEKFFM => MNHAAINPHIO;

	public uint MPBFKOPIFAO => MAHJBIMDNOP;

	[DebuggerNonUserCode]
	public IBDGOEMFJAM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBDGOEMFJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.PGGIPMNNIKI != 0)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
			if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
			if (FAGMGGJEEDO.OCKLGJACEPP.Length != 0)
			{
				OCKLGJACEPP = FAGMGGJEEDO.OCKLGJACEPP;
			}
			if (FAGMGGJEEDO.AHHHMKLGEGB != 0)
			{
				AHHHMKLGEGB = FAGMGGJEEDO.AHHHMKLGEGB;
			}
			if (FAGMGGJEEDO.CPGGEAGGHBG != 0)
			{
				CPGGEAGGHBG = FAGMGGJEEDO.CPGGEAGGHBG;
			}
			if (FAGMGGJEEDO.PPLIBPKKKGE.Length != 0)
			{
				PPLIBPKKKGE = FAGMGGJEEDO.PPLIBPKKKGE;
			}
			KMDGCGMEDFE.Add(FAGMGGJEEDO.KMDGCGMEDFE);
			if (FAGMGGJEEDO.MAHJBIMDNOP != 0)
			{
				MAHJBIMDNOP = FAGMGGJEEDO.MAHJBIMDNOP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBDGOEMFJAM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (PGGIPMNNIKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGGIPMNNIKI);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (OCKLGJACEPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCKLGJACEPP);
		}
		if (AHHHMKLGEGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHHHMKLGEGB);
		}
		if (CPGGEAGGHBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPGGEAGGHBG);
		}
		if (PPLIBPKKKGE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPLIBPKKKGE);
		}
		num += KMDGCGMEDFE.CalculateSize(ACGGPKDMIGL);
		if (MAHJBIMDNOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAHJBIMDNOP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (PGGIPMNNIKI != 0)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (OCKLGJACEPP.Length != 0)
		{
			num ^= OCKLGJACEPP.GetHashCode();
		}
		if (AHHHMKLGEGB != 0)
		{
			num ^= AHHHMKLGEGB.GetHashCode();
		}
		if (CPGGEAGGHBG != 0)
		{
			num ^= CPGGEAGGHBG.GetHashCode();
		}
		if (PPLIBPKKKGE.Length != 0)
		{
			num ^= PPLIBPKKKGE.GetHashCode();
		}
		num ^= KMDGCGMEDFE.GetHashCode();
		if (MAHJBIMDNOP != 0)
		{
			num ^= MAHJBIMDNOP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (PGGIPMNNIKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PGGIPMNNIKI);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (OCKLGJACEPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OCKLGJACEPP);
		}
		if (AHHHMKLGEGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AHHHMKLGEGB);
		}
		if (CPGGEAGGHBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CPGGEAGGHBG);
		}
		if (PPLIBPKKKGE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(PPLIBPKKKGE);
		}
		KMDGCGMEDFE.WriteTo(PIDKCNDGKEF, ACGGPKDMIGL);
		if (MAHJBIMDNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MAHJBIMDNOP);
		}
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				PGGIPMNNIKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OCKLGJACEPP = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				AHHHMKLGEGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CPGGEAGGHBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				PPLIBPKKKGE = NJLELAOLJLP.ReadString();
				break;
			case 81u:
			case 82u:
				KMDGCGMEDFE.AddEntriesFrom(NJLELAOLJLP, ACGGPKDMIGL);
				break;
			case 88u:
				MAHJBIMDNOP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IBDGOEMFJAM FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (OCKLGJACEPP != FAGMGGJEEDO.OCKLGJACEPP)
		{
			return false;
		}
		if (AHHHMKLGEGB != FAGMGGJEEDO.AHHHMKLGEGB)
		{
			return false;
		}
		if (CPGGEAGGHBG != FAGMGGJEEDO.CPGGEAGGHBG)
		{
			return false;
		}
		if (PPLIBPKKKGE != FAGMGGJEEDO.PPLIBPKKKGE)
		{
			return false;
		}
		if (!KMDGCGMEDFE.Equals(FAGMGGJEEDO.KMDGCGMEDFE))
		{
			return false;
		}
		if (MAHJBIMDNOP != FAGMGGJEEDO.MAHJBIMDNOP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IBDGOEMFJAM(IBDGOEMFJAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		FFGGBCAIAJB = FAGMGGJEEDO.FFGGBCAIAJB;
		GIMOFODOGDL = FAGMGGJEEDO.GIMOFODOGDL;
		ELHINFMKBJF = FAGMGGJEEDO.ELHINFMKBJF;
		BGCJHHEDNMD = FAGMGGJEEDO.BGCJHHEDNMD;
		KMDGCGMEDFE = FAGMGGJEEDO.KMDGCGMEDFE.Clone();
		IAODMHOLFEI = FAGMGGJEEDO.IAODMHOLFEI;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IBDGOEMFJAM Clone()
	{
		return new IBDGOEMFJAM(this);
	}
}
