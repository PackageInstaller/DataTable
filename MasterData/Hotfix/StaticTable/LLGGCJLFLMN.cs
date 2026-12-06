using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLGGCJLFLMN : FNJFJGIKAEC, IMessage<LLGGCJLFLMN>, IMessage, IEquatable<LLGGCJLFLMN>, IDeepCloneable<LLGGCJLFLMN>
{
	private static readonly MessageParser<LLGGCJLFLMN> MMNJJHHIGGP = new MessageParser<LLGGCJLFLMN>(() => new LLGGCJLFLMN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int PKPPOMKNFFF = 3;

	private uint OPLGOHKIHLO;

	public const int JCPFIHABGJF = 4;

	private uint EBCFFIJJPBG;

	public const int IHNKNEGDJCK = 5;

	private uint CLEHIJJILOO;

	public const int LHHICAIONOG = 6;

	private uint COLIHBPJNGB;

	public const int JIHPDLFOEBK = 7;

	private uint BCJHFIKDPGL;

	public const int JGJBFHNHPBM = 8;

	private uint BEDEGMPKHKL;

	public const int LKFCJMMJNIH = 9;

	private string DINENIHJMPC = "";

	public const int BMLOBKLJLJF = 10;

	private string MPADDGADDJN = "";

	public const int HPLPBOEKOLJ = 11;

	private string PBCCIIGKJPA = "";

	[DebuggerNonUserCode]
	public static MessageParser<LLGGCJLFLMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OrderConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EJPFKIGEEMB
	{
		get
		{
			return OPLGOHKIHLO;
		}
		set
		{
			OPLGOHKIHLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNAAAGAHKOA
	{
		get
		{
			return CLEHIJJILOO;
		}
		set
		{
			CLEHIJJILOO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HJHMGAALBPF
	{
		get
		{
			return COLIHBPJNGB;
		}
		set
		{
			COLIHBPJNGB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MILLAPJIJBK
	{
		get
		{
			return BCJHFIKDPGL;
		}
		set
		{
			BCJHFIKDPGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LFMOOFKPNOD
	{
		get
		{
			return BEDEGMPKHKL;
		}
		set
		{
			BEDEGMPKHKL = value;
		}
	}

	[DebuggerNonUserCode]
	public string IGFNGOFGIFG
	{
		get
		{
			return DINENIHJMPC;
		}
		set
		{
			DINENIHJMPC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AFHHJEKFFCN
	{
		get
		{
			return MPADDGADDJN;
		}
		set
		{
			MPADDGADDJN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNOGFCKJNAK
	{
		get
		{
			return PBCCIIGKJPA;
		}
		set
		{
			PBCCIIGKJPA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint NKNBAJFDPFG => EJPFKIGEEMB;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	public uint OIPFNIDBHOP => KNAAAGAHKOA;

	public uint PMOGJEOCIDI => HJHMGAALBPF;

	public uint FGOCHCHMBGJ => MILLAPJIJBK;

	public uint OIHPJCIMIEF => LFMOOFKPNOD;

	public string CFOGAMNPDNB => IGFNGOFGIFG;

	public string EDMLDNEBBMD => AFHHJEKFFCN;

	public string GCIPJCMIOII => KNOGFCKJNAK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLGGCJLFLMN FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.EJPFKIGEEMB != 0)
			{
				EJPFKIGEEMB = FAGMGGJEEDO.EJPFKIGEEMB;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.KNAAAGAHKOA != 0)
			{
				KNAAAGAHKOA = FAGMGGJEEDO.KNAAAGAHKOA;
			}
			if (FAGMGGJEEDO.HJHMGAALBPF != 0)
			{
				HJHMGAALBPF = FAGMGGJEEDO.HJHMGAALBPF;
			}
			if (FAGMGGJEEDO.MILLAPJIJBK != 0)
			{
				MILLAPJIJBK = FAGMGGJEEDO.MILLAPJIJBK;
			}
			if (FAGMGGJEEDO.LFMOOFKPNOD != 0)
			{
				LFMOOFKPNOD = FAGMGGJEEDO.LFMOOFKPNOD;
			}
			if (FAGMGGJEEDO.IGFNGOFGIFG.Length != 0)
			{
				IGFNGOFGIFG = FAGMGGJEEDO.IGFNGOFGIFG;
			}
			if (FAGMGGJEEDO.AFHHJEKFFCN.Length != 0)
			{
				AFHHJEKFFCN = FAGMGGJEEDO.AFHHJEKFFCN;
			}
			if (FAGMGGJEEDO.KNOGFCKJNAK.Length != 0)
			{
				KNOGFCKJNAK = FAGMGGJEEDO.KNOGFCKJNAK;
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (EJPFKIGEEMB != 0)
		{
			num ^= EJPFKIGEEMB.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (KNAAAGAHKOA != 0)
		{
			num ^= KNAAAGAHKOA.GetHashCode();
		}
		if (HJHMGAALBPF != 0)
		{
			num ^= HJHMGAALBPF.GetHashCode();
		}
		if (MILLAPJIJBK != 0)
		{
			num ^= MILLAPJIJBK.GetHashCode();
		}
		if (LFMOOFKPNOD != 0)
		{
			num ^= LFMOOFKPNOD.GetHashCode();
		}
		if (IGFNGOFGIFG.Length != 0)
		{
			num ^= IGFNGOFGIFG.GetHashCode();
		}
		if (AFHHJEKFFCN.Length != 0)
		{
			num ^= AFHHJEKFFCN.GetHashCode();
		}
		if (KNOGFCKJNAK.Length != 0)
		{
			num ^= KNOGFCKJNAK.GetHashCode();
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
				EJPFKIGEEMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KNAAAGAHKOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HJHMGAALBPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MILLAPJIJBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LFMOOFKPNOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				IGFNGOFGIFG = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				AFHHJEKFFCN = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				KNOGFCKJNAK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LLGGCJLFLMN Clone()
	{
		return new LLGGCJLFLMN(this);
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
		if (EJPFKIGEEMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJPFKIGEEMB);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (KNAAAGAHKOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNAAAGAHKOA);
		}
		if (HJHMGAALBPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJHMGAALBPF);
		}
		if (MILLAPJIJBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MILLAPJIJBK);
		}
		if (LFMOOFKPNOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFMOOFKPNOD);
		}
		if (IGFNGOFGIFG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IGFNGOFGIFG);
		}
		if (AFHHJEKFFCN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFHHJEKFFCN);
		}
		if (KNOGFCKJNAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNOGFCKJNAK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LLGGCJLFLMN FAGMGGJEEDO)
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
		if (EJPFKIGEEMB != FAGMGGJEEDO.EJPFKIGEEMB)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (KNAAAGAHKOA != FAGMGGJEEDO.KNAAAGAHKOA)
		{
			return false;
		}
		if (HJHMGAALBPF != FAGMGGJEEDO.HJHMGAALBPF)
		{
			return false;
		}
		if (MILLAPJIJBK != FAGMGGJEEDO.MILLAPJIJBK)
		{
			return false;
		}
		if (LFMOOFKPNOD != FAGMGGJEEDO.LFMOOFKPNOD)
		{
			return false;
		}
		if (IGFNGOFGIFG != FAGMGGJEEDO.IGFNGOFGIFG)
		{
			return false;
		}
		if (AFHHJEKFFCN != FAGMGGJEEDO.AFHHJEKFFCN)
		{
			return false;
		}
		if (KNOGFCKJNAK != FAGMGGJEEDO.KNOGFCKJNAK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LLGGCJLFLMN(LLGGCJLFLMN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OPLGOHKIHLO = FAGMGGJEEDO.OPLGOHKIHLO;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		CLEHIJJILOO = FAGMGGJEEDO.CLEHIJJILOO;
		COLIHBPJNGB = FAGMGGJEEDO.COLIHBPJNGB;
		BCJHFIKDPGL = FAGMGGJEEDO.BCJHFIKDPGL;
		BEDEGMPKHKL = FAGMGGJEEDO.BEDEGMPKHKL;
		DINENIHJMPC = FAGMGGJEEDO.DINENIHJMPC;
		MPADDGADDJN = FAGMGGJEEDO.MPADDGADDJN;
		PBCCIIGKJPA = FAGMGGJEEDO.PBCCIIGKJPA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLGGCJLFLMN);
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
		if (EJPFKIGEEMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EJPFKIGEEMB);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (KNAAAGAHKOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KNAAAGAHKOA);
		}
		if (HJHMGAALBPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HJHMGAALBPF);
		}
		if (MILLAPJIJBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MILLAPJIJBK);
		}
		if (LFMOOFKPNOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LFMOOFKPNOD);
		}
		if (IGFNGOFGIFG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(IGFNGOFGIFG);
		}
		if (AFHHJEKFFCN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(AFHHJEKFFCN);
		}
		if (KNOGFCKJNAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(KNOGFCKJNAK);
		}
	}

	[DebuggerNonUserCode]
	public LLGGCJLFLMN()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
