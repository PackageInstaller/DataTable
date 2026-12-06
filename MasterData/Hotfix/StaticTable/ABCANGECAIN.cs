using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ABCANGECAIN : FNJFJGIKAEC, IMessage<ABCANGECAIN>, IMessage, IEquatable<ABCANGECAIN>, IDeepCloneable<ABCANGECAIN>
{
	private static readonly MessageParser<ABCANGECAIN> MMNJJHHIGGP = new MessageParser<ABCANGECAIN>(() => new ABCANGECAIN());

	public const int CIPMIFDHBIO = 1;

	private uint LKCIJJBKPOI;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int PKDADAJBNJD = 3;

	private uint ENBOLPPDMNA;

	public const int MMFPGCOOODP = 4;

	private static readonly FieldCodec<uint> MEHMLBKJAMF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> MKKIHECMPDN = new RepeatedField<uint>();

	public const int IGIJBPBOMPO = 5;

	private bool MNAGGCJDALA;

	public const int EMNNPPMCGNA = 6;

	private bool KNNMCIMCNFE;

	public const int PNOEEAHLJBK = 7;

	private bool FHNCEECGHHL;

	public const int JIDPBJNGAIB = 8;

	private string MICGPPGNAOG = "";

	public const int BLPCLJOMIFF = 9;

	private uint GOANGODKIFA;

	public const int HGDPAEDOMCG = 10;

	private uint NPLJLMHKGDE;

	public const int NHMBMFOCFBK = 11;

	private double HGFOKPFFAPN;

	public const int MDMOPCMHNHG = 12;

	private string GGJJCMNIADO = "";

	public const int LLHCFJGPGPN = 13;

	private string HBINKLABKIG = "";

	public const int JKKLPENFOCE = 14;

	private string NNEDCDMLBJK = "";

	public const int KKMBFJPJALD = 15;

	private static readonly FieldCodec<uint> JJCCJGJCFGF = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> PMNEJFPPNEK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ABCANGECAIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DromInteractReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CIGCKFPGGLN
	{
		get
		{
			return LKCIJJBKPOI;
		}
		set
		{
			LKCIJJBKPOI = value;
		}
	}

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
	public uint OIEDMLAKAGO
	{
		get
		{
			return ENBOLPPDMNA;
		}
		set
		{
			ENBOLPPDMNA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MENELMCCCIF => MKKIHECMPDN;

	[DebuggerNonUserCode]
	public bool ADDFODHGEGP
	{
		get
		{
			return MNAGGCJDALA;
		}
		set
		{
			MNAGGCJDALA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JPOCOLJJIHD
	{
		get
		{
			return KNNMCIMCNFE;
		}
		set
		{
			KNNMCIMCNFE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MDNIGKGBEHP
	{
		get
		{
			return FHNCEECGHHL;
		}
		set
		{
			FHNCEECGHHL = value;
		}
	}

	[DebuggerNonUserCode]
	public string OPDCFKDINGM
	{
		get
		{
			return MICGPPGNAOG;
		}
		set
		{
			MICGPPGNAOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JODMODJEBCG
	{
		get
		{
			return GOANGODKIFA;
		}
		set
		{
			GOANGODKIFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public double BCBBDLDHJBK
	{
		get
		{
			return HGFOKPFFAPN;
		}
		set
		{
			HGFOKPFFAPN = value;
		}
	}

	[DebuggerNonUserCode]
	public string GHPOHJKBHEJ
	{
		get
		{
			return GGJJCMNIADO;
		}
		set
		{
			GGJJCMNIADO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNJOJIPPCEP
	{
		get
		{
			return HBINKLABKIG;
		}
		set
		{
			HBINKLABKIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IPAOLFCEGBI
	{
		get
		{
			return NNEDCDMLBJK;
		}
		set
		{
			NNEDCDMLBJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CCBNFIFIEBC => PMNEJFPPNEK;

	public uint DAHPEOMBIBP => CIGCKFPGGLN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HPPOAIFKDBH => OIEDMLAKAGO;

	public RepeatedField<uint> GKOJBHNLDEI => MENELMCCCIF;

	public bool GHGCCFOPMOP => ADDFODHGEGP;

	public bool KKGCFGNFJLN => JPOCOLJJIHD;

	public bool INILDFHAHPI => MDNIGKGBEHP;

	public string GCMLKHLELJG => OPDCFKDINGM;

	public uint EJEAFLAIJLG => JODMODJEBCG;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public double BLNAOJMECEA => BCBBDLDHJBK;

	public string FPMDJCJLLFN => GHPOHJKBHEJ;

	public string EBPCPPNNFLF => KNJOJIPPCEP;

	public string INIDHDIFELN => IPAOLFCEGBI;

	public RepeatedField<uint> KDDKGNIMBPP => CCBNFIFIEBC;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CIGCKFPGGLN != 0)
		{
			num ^= CIGCKFPGGLN.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OIEDMLAKAGO != 0)
		{
			num ^= OIEDMLAKAGO.GetHashCode();
		}
		num ^= MKKIHECMPDN.GetHashCode();
		if (ADDFODHGEGP)
		{
			num ^= ADDFODHGEGP.GetHashCode();
		}
		if (JPOCOLJJIHD)
		{
			num ^= JPOCOLJJIHD.GetHashCode();
		}
		if (MDNIGKGBEHP)
		{
			num ^= MDNIGKGBEHP.GetHashCode();
		}
		if (OPDCFKDINGM.Length != 0)
		{
			num ^= OPDCFKDINGM.GetHashCode();
		}
		if (JODMODJEBCG != 0)
		{
			num ^= JODMODJEBCG.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (BCBBDLDHJBK != 0.0)
		{
			num ^= BCBBDLDHJBK.GetHashCode();
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			num ^= GHPOHJKBHEJ.GetHashCode();
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			num ^= KNJOJIPPCEP.GetHashCode();
		}
		if (IPAOLFCEGBI.Length != 0)
		{
			num ^= IPAOLFCEGBI.GetHashCode();
		}
		return num ^ PMNEJFPPNEK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CIGCKFPGGLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIGCKFPGGLN);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OIEDMLAKAGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIEDMLAKAGO);
		}
		num += MKKIHECMPDN.CalculateSize(MEHMLBKJAMF);
		if (ADDFODHGEGP)
		{
			num += 2;
		}
		if (JPOCOLJJIHD)
		{
			num += 2;
		}
		if (MDNIGKGBEHP)
		{
			num += 2;
		}
		if (OPDCFKDINGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPDCFKDINGM);
		}
		if (JODMODJEBCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODMODJEBCG);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (BCBBDLDHJBK != 0.0)
		{
			num += 9;
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHPOHJKBHEJ);
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNJOJIPPCEP);
		}
		if (IPAOLFCEGBI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IPAOLFCEGBI);
		}
		return num + PMNEJFPPNEK.CalculateSize(JJCCJGJCFGF);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABCANGECAIN);
	}

	[DebuggerNonUserCode]
	public bool Equals(ABCANGECAIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CIGCKFPGGLN != FAGMGGJEEDO.CIGCKFPGGLN)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (OIEDMLAKAGO != FAGMGGJEEDO.OIEDMLAKAGO)
		{
			return false;
		}
		if (!MKKIHECMPDN.Equals(FAGMGGJEEDO.MKKIHECMPDN))
		{
			return false;
		}
		if (ADDFODHGEGP != FAGMGGJEEDO.ADDFODHGEGP)
		{
			return false;
		}
		if (JPOCOLJJIHD != FAGMGGJEEDO.JPOCOLJJIHD)
		{
			return false;
		}
		if (MDNIGKGBEHP != FAGMGGJEEDO.MDNIGKGBEHP)
		{
			return false;
		}
		if (OPDCFKDINGM != FAGMGGJEEDO.OPDCFKDINGM)
		{
			return false;
		}
		if (JODMODJEBCG != FAGMGGJEEDO.JODMODJEBCG)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (BCBBDLDHJBK != FAGMGGJEEDO.BCBBDLDHJBK)
		{
			return false;
		}
		if (GHPOHJKBHEJ != FAGMGGJEEDO.GHPOHJKBHEJ)
		{
			return false;
		}
		if (KNJOJIPPCEP != FAGMGGJEEDO.KNJOJIPPCEP)
		{
			return false;
		}
		if (IPAOLFCEGBI != FAGMGGJEEDO.IPAOLFCEGBI)
		{
			return false;
		}
		if (!PMNEJFPPNEK.Equals(FAGMGGJEEDO.PMNEJFPPNEK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ABCANGECAIN Clone()
	{
		return new ABCANGECAIN(this);
	}

	[DebuggerNonUserCode]
	public ABCANGECAIN(ABCANGECAIN FAGMGGJEEDO)
		: this()
	{
		LKCIJJBKPOI = FAGMGGJEEDO.LKCIJJBKPOI;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ENBOLPPDMNA = FAGMGGJEEDO.ENBOLPPDMNA;
		MKKIHECMPDN = FAGMGGJEEDO.MKKIHECMPDN.Clone();
		MNAGGCJDALA = FAGMGGJEEDO.MNAGGCJDALA;
		KNNMCIMCNFE = FAGMGGJEEDO.KNNMCIMCNFE;
		FHNCEECGHHL = FAGMGGJEEDO.FHNCEECGHHL;
		MICGPPGNAOG = FAGMGGJEEDO.MICGPPGNAOG;
		GOANGODKIFA = FAGMGGJEEDO.GOANGODKIFA;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		HGFOKPFFAPN = FAGMGGJEEDO.HGFOKPFFAPN;
		GGJJCMNIADO = FAGMGGJEEDO.GGJJCMNIADO;
		HBINKLABKIG = FAGMGGJEEDO.HBINKLABKIG;
		NNEDCDMLBJK = FAGMGGJEEDO.NNEDCDMLBJK;
		PMNEJFPPNEK = FAGMGGJEEDO.PMNEJFPPNEK.Clone();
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
				CIGCKFPGGLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OIEDMLAKAGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				MKKIHECMPDN.AddEntriesFrom(NJLELAOLJLP, MEHMLBKJAMF);
				break;
			case 40u:
				ADDFODHGEGP = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				JPOCOLJJIHD = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				MDNIGKGBEHP = NJLELAOLJLP.ReadBool();
				break;
			case 66u:
				OPDCFKDINGM = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				JODMODJEBCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 89u:
				BCBBDLDHJBK = NJLELAOLJLP.ReadDouble();
				break;
			case 98u:
				GHPOHJKBHEJ = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				KNJOJIPPCEP = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				IPAOLFCEGBI = NJLELAOLJLP.ReadString();
				break;
			case 120u:
			case 122u:
				PMNEJFPPNEK.AddEntriesFrom(NJLELAOLJLP, JJCCJGJCFGF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CIGCKFPGGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CIGCKFPGGLN);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OIEDMLAKAGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OIEDMLAKAGO);
		}
		MKKIHECMPDN.WriteTo(PIDKCNDGKEF, MEHMLBKJAMF);
		if (ADDFODHGEGP)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ADDFODHGEGP);
		}
		if (JPOCOLJJIHD)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(JPOCOLJJIHD);
		}
		if (MDNIGKGBEHP)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(MDNIGKGBEHP);
		}
		if (OPDCFKDINGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(OPDCFKDINGM);
		}
		if (JODMODJEBCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JODMODJEBCG);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (BCBBDLDHJBK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(89);
			PIDKCNDGKEF.WriteDouble(BCBBDLDHJBK);
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(GHPOHJKBHEJ);
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(KNJOJIPPCEP);
		}
		if (IPAOLFCEGBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(IPAOLFCEGBI);
		}
		PMNEJFPPNEK.WriteTo(PIDKCNDGKEF, JJCCJGJCFGF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABCANGECAIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CIGCKFPGGLN != 0)
			{
				CIGCKFPGGLN = FAGMGGJEEDO.CIGCKFPGGLN;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OIEDMLAKAGO != 0)
			{
				OIEDMLAKAGO = FAGMGGJEEDO.OIEDMLAKAGO;
			}
			MKKIHECMPDN.Add(FAGMGGJEEDO.MKKIHECMPDN);
			if (FAGMGGJEEDO.ADDFODHGEGP)
			{
				ADDFODHGEGP = FAGMGGJEEDO.ADDFODHGEGP;
			}
			if (FAGMGGJEEDO.JPOCOLJJIHD)
			{
				JPOCOLJJIHD = FAGMGGJEEDO.JPOCOLJJIHD;
			}
			if (FAGMGGJEEDO.MDNIGKGBEHP)
			{
				MDNIGKGBEHP = FAGMGGJEEDO.MDNIGKGBEHP;
			}
			if (FAGMGGJEEDO.OPDCFKDINGM.Length != 0)
			{
				OPDCFKDINGM = FAGMGGJEEDO.OPDCFKDINGM;
			}
			if (FAGMGGJEEDO.JODMODJEBCG != 0)
			{
				JODMODJEBCG = FAGMGGJEEDO.JODMODJEBCG;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.BCBBDLDHJBK != 0.0)
			{
				BCBBDLDHJBK = FAGMGGJEEDO.BCBBDLDHJBK;
			}
			if (FAGMGGJEEDO.GHPOHJKBHEJ.Length != 0)
			{
				GHPOHJKBHEJ = FAGMGGJEEDO.GHPOHJKBHEJ;
			}
			if (FAGMGGJEEDO.KNJOJIPPCEP.Length != 0)
			{
				KNJOJIPPCEP = FAGMGGJEEDO.KNJOJIPPCEP;
			}
			if (FAGMGGJEEDO.IPAOLFCEGBI.Length != 0)
			{
				IPAOLFCEGBI = FAGMGGJEEDO.IPAOLFCEGBI;
			}
			PMNEJFPPNEK.Add(FAGMGGJEEDO.PMNEJFPPNEK);
		}
	}

	public override long GetID()
	{
		return CIGCKFPGGLN;
	}

	[DebuggerNonUserCode]
	public ABCANGECAIN()
	{
	}
}
