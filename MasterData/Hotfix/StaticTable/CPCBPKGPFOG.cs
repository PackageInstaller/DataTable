using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CPCBPKGPFOG : FNJFJGIKAEC, IMessage<CPCBPKGPFOG>, IMessage, IEquatable<CPCBPKGPFOG>, IDeepCloneable<CPCBPKGPFOG>
{
	private static readonly MessageParser<CPCBPKGPFOG> MMNJJHHIGGP = new MessageParser<CPCBPKGPFOG>(() => new CPCBPKGPFOG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JHNJFCMJIKN = 2;

	private JPKBLHJDOAI GCDMMIDBJLN;

	public const int HFOIACJFGAE = 3;

	private uint DNKBBOCLHPM;

	public const int GGJNJFGBHCJ = 4;

	private uint ECJLAJJKJHC;

	public const int FAFOAGGBKMB = 5;

	private int HMAHGKIPHBK;

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int NJDEIOOJMFH = 7;

	private string PNPIOCLPHAB = "";

	public const int IIKELDLOOFM = 8;

	private uint IHHBEMMENOH;

	public const int ACPIEBFJAGP = 9;

	private uint MNBFJCMJNNG;

	public const int BGEDPJDNBBC = 10;

	private uint OMBLCNEPKII;

	[DebuggerNonUserCode]
	public static MessageParser<CPCBPKGPFOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ACBLJAEGJOH
	{
		get
		{
			return GCDMMIDBJLN;
		}
		set
		{
			GCDMMIDBJLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JNEEAFJHIFN
	{
		get
		{
			return DNKBBOCLHPM;
		}
		set
		{
			DNKBBOCLHPM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHIPNOKFKMC
	{
		get
		{
			return ECJLAJJKJHC;
		}
		set
		{
			ECJLAJJKJHC = value;
		}
	}

	[DebuggerNonUserCode]
	public int BNJPPDJMIJA
	{
		get
		{
			return HMAHGKIPHBK;
		}
		set
		{
			HMAHGKIPHBK = value;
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
	public string BHCLGMLKKGF
	{
		get
		{
			return PNPIOCLPHAB;
		}
		set
		{
			PNPIOCLPHAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHLDFIDOIKP
	{
		get
		{
			return MNBFJCMJNNG;
		}
		set
		{
			MNBFJCMJNNG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBEABMKBIIJ
	{
		get
		{
			return OMBLCNEPKII;
		}
		set
		{
			OMBLCNEPKII = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI CBLNILEIJLA => ACBLJAEGJOH;

	public uint EPKOKPLGNFI => JNEEAFJHIFN;

	public uint GCANBMFJJIN => LHIPNOKFKMC;

	public int JBLOGINNHDA => BNJPPDJMIJA;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string OFCGONAHHGK => BHCLGMLKKGF;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint HNDCGHFLFGA => DHLDFIDOIKP;

	public uint NMKKMGLDMHE => GBEABMKBIIJ;

	[DebuggerNonUserCode]
	public CPCBPKGPFOG(CPCBPKGPFOG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ACBLJAEGJOH = ((FAGMGGJEEDO.GCDMMIDBJLN != null) ? FAGMGGJEEDO.ACBLJAEGJOH.Clone() : null);
		DNKBBOCLHPM = FAGMGGJEEDO.DNKBBOCLHPM;
		ECJLAJJKJHC = FAGMGGJEEDO.ECJLAJJKJHC;
		HMAHGKIPHBK = FAGMGGJEEDO.HMAHGKIPHBK;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		PNPIOCLPHAB = FAGMGGJEEDO.PNPIOCLPHAB;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		MNBFJCMJNNG = FAGMGGJEEDO.MNBFJCMJNNG;
		OMBLCNEPKII = FAGMGGJEEDO.OMBLCNEPKII;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPCBPKGPFOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GCDMMIDBJLN != null)
		{
			if (GCDMMIDBJLN == null)
			{
				GCDMMIDBJLN = new JPKBLHJDOAI();
			}
			ACBLJAEGJOH.MergeFrom(FAGMGGJEEDO.ACBLJAEGJOH);
		}
		if (FAGMGGJEEDO.JNEEAFJHIFN != 0)
		{
			JNEEAFJHIFN = FAGMGGJEEDO.JNEEAFJHIFN;
		}
		if (FAGMGGJEEDO.LHIPNOKFKMC != 0)
		{
			LHIPNOKFKMC = FAGMGGJEEDO.LHIPNOKFKMC;
		}
		if (FAGMGGJEEDO.BNJPPDJMIJA != 0)
		{
			BNJPPDJMIJA = FAGMGGJEEDO.BNJPPDJMIJA;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.BHCLGMLKKGF.Length != 0)
		{
			BHCLGMLKKGF = FAGMGGJEEDO.BHCLGMLKKGF;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.DHLDFIDOIKP != 0)
		{
			DHLDFIDOIKP = FAGMGGJEEDO.DHLDFIDOIKP;
		}
		if (FAGMGGJEEDO.GBEABMKBIIJ != 0)
		{
			GBEABMKBIIJ = FAGMGGJEEDO.GBEABMKBIIJ;
		}
	}

	[DebuggerNonUserCode]
	public CPCBPKGPFOG Clone()
	{
		return new CPCBPKGPFOG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CPCBPKGPFOG FAGMGGJEEDO)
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
		if (!object.Equals(ACBLJAEGJOH, FAGMGGJEEDO.ACBLJAEGJOH))
		{
			return false;
		}
		if (JNEEAFJHIFN != FAGMGGJEEDO.JNEEAFJHIFN)
		{
			return false;
		}
		if (LHIPNOKFKMC != FAGMGGJEEDO.LHIPNOKFKMC)
		{
			return false;
		}
		if (BNJPPDJMIJA != FAGMGGJEEDO.BNJPPDJMIJA)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (BHCLGMLKKGF != FAGMGGJEEDO.BHCLGMLKKGF)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (DHLDFIDOIKP != FAGMGGJEEDO.DHLDFIDOIKP)
		{
			return false;
		}
		if (GBEABMKBIIJ != FAGMGGJEEDO.GBEABMKBIIJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GCDMMIDBJLN != null)
		{
			num ^= ACBLJAEGJOH.GetHashCode();
		}
		if (JNEEAFJHIFN != 0)
		{
			num ^= JNEEAFJHIFN.GetHashCode();
		}
		if (LHIPNOKFKMC != 0)
		{
			num ^= LHIPNOKFKMC.GetHashCode();
		}
		if (BNJPPDJMIJA != 0)
		{
			num ^= BNJPPDJMIJA.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num ^= BHCLGMLKKGF.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (DHLDFIDOIKP != 0)
		{
			num ^= DHLDFIDOIKP.GetHashCode();
		}
		if (GBEABMKBIIJ != 0)
		{
			num ^= GBEABMKBIIJ.GetHashCode();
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
			case 18u:
				if (GCDMMIDBJLN == null)
				{
					GCDMMIDBJLN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCDMMIDBJLN);
				break;
			case 24u:
				JNEEAFJHIFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LHIPNOKFKMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BNJPPDJMIJA = NJLELAOLJLP.ReadInt32();
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				BHCLGMLKKGF = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DHLDFIDOIKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				GBEABMKBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CPCBPKGPFOG()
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
		if (GCDMMIDBJLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ACBLJAEGJOH);
		}
		if (JNEEAFJHIFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JNEEAFJHIFN);
		}
		if (LHIPNOKFKMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LHIPNOKFKMC);
		}
		if (BNJPPDJMIJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(BNJPPDJMIJA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BHCLGMLKKGF);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (DHLDFIDOIKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DHLDFIDOIKP);
		}
		if (GBEABMKBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(GBEABMKBIIJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPCBPKGPFOG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GCDMMIDBJLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACBLJAEGJOH);
		}
		if (JNEEAFJHIFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNEEAFJHIFN);
		}
		if (LHIPNOKFKMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHIPNOKFKMC);
		}
		if (BNJPPDJMIJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BNJPPDJMIJA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHCLGMLKKGF);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (DHLDFIDOIKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHLDFIDOIKP);
		}
		if (GBEABMKBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBEABMKBIIJ);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
