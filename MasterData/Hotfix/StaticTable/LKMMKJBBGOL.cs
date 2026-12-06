using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKMMKJBBGOL : FNJFJGIKAEC, IMessage<LKMMKJBBGOL>, IMessage, IEquatable<LKMMKJBBGOL>, IDeepCloneable<LKMMKJBBGOL>
{
	private static readonly MessageParser<LKMMKJBBGOL> MMNJJHHIGGP = new MessageParser<LKMMKJBBGOL>(() => new LKMMKJBBGOL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOIMBPCKLC = 2;

	private uint DJDIBEDOBJN;

	public const int BIHPLFCMCGO = 3;

	private uint KCFNMIDEEBE;

	public const int DMJFIOLBIFD = 4;

	private uint FMFCHCGLGNO;

	public const int LKLGFFBMGNN = 5;

	private uint BLBHJKJBAKM;

	public const int NEKNBODMGFB = 6;

	private uint LOONDJKNCNF;

	public const int FJNFGMIEGAF = 7;

	private uint NKGGBLJEGKC;

	public const int JGHMJDEJOCD = 8;

	private uint DABBNEPCNOC;

	public const int MNODELGHEFF = 9;

	private uint POBNLNIJDGP;

	public const int AILEHJPINAN = 10;

	private string APBMLPDIBEE = "";

	public const int LFGMALIFMAA = 11;

	private string CPJKJJEJMDD = "";

	public const int IIKELDLOOFM = 12;

	private static readonly FieldCodec<uint> NHAOMPPICKB = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> IHHBEMMENOH = new RepeatedField<uint>();

	public const int KHJLDEGMBPK = 13;

	private uint NONADLJIBJH;

	public const int JJCDADJLFNE = 14;

	private static readonly FieldCodec<int> JDJIAHKFKKA = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> JLMBBAFLIGP = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<LKMMKJBBGOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCharacterConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JLIBOCHGJIE
	{
		get
		{
			return DJDIBEDOBJN;
		}
		set
		{
			DJDIBEDOBJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOPGIGPCOOF
	{
		get
		{
			return KCFNMIDEEBE;
		}
		set
		{
			KCFNMIDEEBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LGCFOBMLIIB
	{
		get
		{
			return FMFCHCGLGNO;
		}
		set
		{
			FMFCHCGLGNO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PDFPIEOBAOG
	{
		get
		{
			return LOONDJKNCNF;
		}
		set
		{
			LOONDJKNCNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GFDLNOHIOOF
	{
		get
		{
			return NKGGBLJEGKC;
		}
		set
		{
			NKGGBLJEGKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GNNMAIPDODC
	{
		get
		{
			return DABBNEPCNOC;
		}
		set
		{
			DABBNEPCNOC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJELAGDNJJK
	{
		get
		{
			return POBNLNIJDGP;
		}
		set
		{
			POBNLNIJDGP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BKACCKAGBCL
	{
		get
		{
			return APBMLPDIBEE;
		}
		set
		{
			APBMLPDIBEE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DGBLGNAIPBO
	{
		get
		{
			return CPJKJJEJMDD;
		}
		set
		{
			CPJKJJEJMDD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IDHNKHMOEHN => IHHBEMMENOH;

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
	public RepeatedField<int> BCNGBLJHDJB => JLMBBAFLIGP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LAPDNOAAILM => JLIBOCHGJIE;

	public uint GHKHJMKKOLO => AOPGIGPCOOF;

	public uint BLOAHHIKMME => LGCFOBMLIIB;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	public uint KNBHFLHNPHF => PDFPIEOBAOG;

	public uint JEINMBACCGA => GFDLNOHIOOF;

	public uint EIMPBHBOCKM => GNNMAIPDODC;

	public uint BDENABJEKFF => OJELAGDNJJK;

	public string CJBAGADCOEO => BKACCKAGBCL;

	public string JHFMGJPKHJA => DGBLGNAIPBO;

	public RepeatedField<uint> AKJFLNJEBCF => IDHNKHMOEHN;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public RepeatedField<int> KMOKPCDKONB => BCNGBLJHDJB;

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
				JLIBOCHGJIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AOPGIGPCOOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LGCFOBMLIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PDFPIEOBAOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GFDLNOHIOOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GNNMAIPDODC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OJELAGDNJJK = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				BKACCKAGBCL = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				DGBLGNAIPBO = NJLELAOLJLP.ReadString();
				break;
			case 96u:
			case 98u:
				IHHBEMMENOH.AddEntriesFrom(NJLELAOLJLP, NHAOMPPICKB);
				break;
			case 104u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
			case 114u:
				JLMBBAFLIGP.AddEntriesFrom(NJLELAOLJLP, JDJIAHKFKKA);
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
		if (JLIBOCHGJIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JLIBOCHGJIE);
		}
		if (AOPGIGPCOOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AOPGIGPCOOF);
		}
		if (LGCFOBMLIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LGCFOBMLIIB);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
		if (PDFPIEOBAOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PDFPIEOBAOG);
		}
		if (GFDLNOHIOOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GFDLNOHIOOF);
		}
		if (GNNMAIPDODC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GNNMAIPDODC);
		}
		if (OJELAGDNJJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OJELAGDNJJK);
		}
		if (BKACCKAGBCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BKACCKAGBCL);
		}
		if (DGBLGNAIPBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(DGBLGNAIPBO);
		}
		IHHBEMMENOH.WriteTo(PIDKCNDGKEF, NHAOMPPICKB);
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		JLMBBAFLIGP.WriteTo(PIDKCNDGKEF, JDJIAHKFKKA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKMMKJBBGOL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JLIBOCHGJIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLIBOCHGJIE);
		}
		if (AOPGIGPCOOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOPGIGPCOOF);
		}
		if (LGCFOBMLIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGCFOBMLIIB);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
		}
		if (PDFPIEOBAOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDFPIEOBAOG);
		}
		if (GFDLNOHIOOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFDLNOHIOOF);
		}
		if (GNNMAIPDODC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNNMAIPDODC);
		}
		if (OJELAGDNJJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJELAGDNJJK);
		}
		if (BKACCKAGBCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKACCKAGBCL);
		}
		if (DGBLGNAIPBO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGBLGNAIPBO);
		}
		num += IHHBEMMENOH.CalculateSize(NHAOMPPICKB);
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		return num + JLMBBAFLIGP.CalculateSize(JDJIAHKFKKA);
	}

	[DebuggerNonUserCode]
	public LKMMKJBBGOL Clone()
	{
		return new LKMMKJBBGOL(this);
	}

	[DebuggerNonUserCode]
	public LKMMKJBBGOL(LKMMKJBBGOL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DJDIBEDOBJN = FAGMGGJEEDO.DJDIBEDOBJN;
		KCFNMIDEEBE = FAGMGGJEEDO.KCFNMIDEEBE;
		FMFCHCGLGNO = FAGMGGJEEDO.FMFCHCGLGNO;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
		LOONDJKNCNF = FAGMGGJEEDO.LOONDJKNCNF;
		NKGGBLJEGKC = FAGMGGJEEDO.NKGGBLJEGKC;
		DABBNEPCNOC = FAGMGGJEEDO.DABBNEPCNOC;
		POBNLNIJDGP = FAGMGGJEEDO.POBNLNIJDGP;
		APBMLPDIBEE = FAGMGGJEEDO.APBMLPDIBEE;
		CPJKJJEJMDD = FAGMGGJEEDO.CPJKJJEJMDD;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH.Clone();
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		JLMBBAFLIGP = FAGMGGJEEDO.JLMBBAFLIGP.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LKMMKJBBGOL FAGMGGJEEDO)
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
		if (JLIBOCHGJIE != FAGMGGJEEDO.JLIBOCHGJIE)
		{
			return false;
		}
		if (AOPGIGPCOOF != FAGMGGJEEDO.AOPGIGPCOOF)
		{
			return false;
		}
		if (LGCFOBMLIIB != FAGMGGJEEDO.LGCFOBMLIIB)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		if (PDFPIEOBAOG != FAGMGGJEEDO.PDFPIEOBAOG)
		{
			return false;
		}
		if (GFDLNOHIOOF != FAGMGGJEEDO.GFDLNOHIOOF)
		{
			return false;
		}
		if (GNNMAIPDODC != FAGMGGJEEDO.GNNMAIPDODC)
		{
			return false;
		}
		if (OJELAGDNJJK != FAGMGGJEEDO.OJELAGDNJJK)
		{
			return false;
		}
		if (BKACCKAGBCL != FAGMGGJEEDO.BKACCKAGBCL)
		{
			return false;
		}
		if (DGBLGNAIPBO != FAGMGGJEEDO.DGBLGNAIPBO)
		{
			return false;
		}
		if (!IHHBEMMENOH.Equals(FAGMGGJEEDO.IHHBEMMENOH))
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!JLMBBAFLIGP.Equals(FAGMGGJEEDO.JLMBBAFLIGP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKMMKJBBGOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JLIBOCHGJIE != 0)
			{
				JLIBOCHGJIE = FAGMGGJEEDO.JLIBOCHGJIE;
			}
			if (FAGMGGJEEDO.AOPGIGPCOOF != 0)
			{
				AOPGIGPCOOF = FAGMGGJEEDO.AOPGIGPCOOF;
			}
			if (FAGMGGJEEDO.LGCFOBMLIIB != 0)
			{
				LGCFOBMLIIB = FAGMGGJEEDO.LGCFOBMLIIB;
			}
			if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
			{
				AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
			}
			if (FAGMGGJEEDO.PDFPIEOBAOG != 0)
			{
				PDFPIEOBAOG = FAGMGGJEEDO.PDFPIEOBAOG;
			}
			if (FAGMGGJEEDO.GFDLNOHIOOF != 0)
			{
				GFDLNOHIOOF = FAGMGGJEEDO.GFDLNOHIOOF;
			}
			if (FAGMGGJEEDO.GNNMAIPDODC != 0)
			{
				GNNMAIPDODC = FAGMGGJEEDO.GNNMAIPDODC;
			}
			if (FAGMGGJEEDO.OJELAGDNJJK != 0)
			{
				OJELAGDNJJK = FAGMGGJEEDO.OJELAGDNJJK;
			}
			if (FAGMGGJEEDO.BKACCKAGBCL.Length != 0)
			{
				BKACCKAGBCL = FAGMGGJEEDO.BKACCKAGBCL;
			}
			if (FAGMGGJEEDO.DGBLGNAIPBO.Length != 0)
			{
				DGBLGNAIPBO = FAGMGGJEEDO.DGBLGNAIPBO;
			}
			IHHBEMMENOH.Add(FAGMGGJEEDO.IHHBEMMENOH);
			if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
			JLMBBAFLIGP.Add(FAGMGGJEEDO.JLMBBAFLIGP);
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
		if (JLIBOCHGJIE != 0)
		{
			num ^= JLIBOCHGJIE.GetHashCode();
		}
		if (AOPGIGPCOOF != 0)
		{
			num ^= AOPGIGPCOOF.GetHashCode();
		}
		if (LGCFOBMLIIB != 0)
		{
			num ^= LGCFOBMLIIB.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (PDFPIEOBAOG != 0)
		{
			num ^= PDFPIEOBAOG.GetHashCode();
		}
		if (GFDLNOHIOOF != 0)
		{
			num ^= GFDLNOHIOOF.GetHashCode();
		}
		if (GNNMAIPDODC != 0)
		{
			num ^= GNNMAIPDODC.GetHashCode();
		}
		if (OJELAGDNJJK != 0)
		{
			num ^= OJELAGDNJJK.GetHashCode();
		}
		if (BKACCKAGBCL.Length != 0)
		{
			num ^= BKACCKAGBCL.GetHashCode();
		}
		if (DGBLGNAIPBO.Length != 0)
		{
			num ^= DGBLGNAIPBO.GetHashCode();
		}
		num ^= IHHBEMMENOH.GetHashCode();
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		return num ^ JLMBBAFLIGP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LKMMKJBBGOL()
	{
	}
}
