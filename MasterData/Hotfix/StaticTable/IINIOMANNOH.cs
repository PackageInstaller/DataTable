using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IINIOMANNOH : FNJFJGIKAEC, IMessage<IINIOMANNOH>, IMessage, IEquatable<IINIOMANNOH>, IDeepCloneable<IINIOMANNOH>
{
	private static readonly MessageParser<IINIOMANNOH> MMNJJHHIGGP = new MessageParser<IINIOMANNOH>(() => new IINIOMANNOH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HJGAMILCFKD = 2;

	private uint PHKICILMGIO;

	public const int JJPCGMOCPEN = 3;

	private uint HHBILMIFPBH;

	public const int EHMGDBJBADD = 4;

	private long LEGHPOFNCCE;

	public const int HFHNEBICPML = 5;

	private long ILNECKEJFMM;

	public const int ADPNKPMOJBA = 6;

	private uint NCMPPBGHBLJ;

	public const int BPFCMEFHFGJ = 7;

	private uint DLMNKINBMJI;

	public const int JHNJFCMJIKN = 8;

	private JPKBLHJDOAI GCDMMIDBJLN;

	public const int PJNPFHKINAM = 9;

	private string CALCKIFOEJB = "";

	public const int OLGJGAJKACK = 10;

	private uint PEFFFNMKJGM;

	[DebuggerNonUserCode]
	public static MessageParser<IINIOMANNOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaRecommendReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = value;
		}
	}

	[DebuggerNonUserCode]
	public long MACDBCOMCLN
	{
		get
		{
			return LEGHPOFNCCE;
		}
		set
		{
			LEGHPOFNCCE = value;
		}
	}

	[DebuggerNonUserCode]
	public long LKHOJFPFBAF
	{
		get
		{
			return ILNECKEJFMM;
		}
		set
		{
			ILNECKEJFMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGMNCHKBDNF
	{
		get
		{
			return DLMNKINBMJI;
		}
		set
		{
			DLMNKINBMJI = value;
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
	public string PBGLFJNLPFF
	{
		get
		{
			return CALCKIFOEJB;
		}
		set
		{
			CALCKIFOEJB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IMKJPLHFMDL
	{
		get
		{
			return PEFFFNMKJGM;
		}
		set
		{
			PEFFFNMKJGM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint NKLOIHCAJOG => PPGDKONNEKJ;

	public long MOJBCELMCFH => MACDBCOMCLN;

	public long FAGLEFNDPLG => LKHOJFPFBAF;

	public uint LEEOJJADBJO => KEAADGMADJC;

	public uint ANOBDMMNHPM => OGMNCHKBDNF;

	public JPKBLHJDOAI CBLNILEIJLA => ACBLJAEGJOH;

	public string EMMPJKLAHGJ => PBGLFJNLPFF;

	public uint ALMFHFHDLOH => IMKJPLHFMDL;

	[DebuggerNonUserCode]
	public IINIOMANNOH Clone()
	{
		return new IINIOMANNOH(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IINIOMANNOH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (PPGDKONNEKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPGDKONNEKJ);
		}
		if (MACDBCOMCLN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LKHOJFPFBAF);
		}
		if (KEAADGMADJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEAADGMADJC);
		}
		if (OGMNCHKBDNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGMNCHKBDNF);
		}
		if (GCDMMIDBJLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACBLJAEGJOH);
		}
		if (PBGLFJNLPFF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PBGLFJNLPFF);
		}
		if (IMKJPLHFMDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMKJPLHFMDL);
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
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MACDBCOMCLN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				LKHOJFPFBAF = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				KEAADGMADJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OGMNCHKBDNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (GCDMMIDBJLN == null)
				{
					GCDMMIDBJLN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GCDMMIDBJLN);
				break;
			case 74u:
				PBGLFJNLPFF = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				IMKJPLHFMDL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IINIOMANNOH(IINIOMANNOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		LEGHPOFNCCE = FAGMGGJEEDO.LEGHPOFNCCE;
		ILNECKEJFMM = FAGMGGJEEDO.ILNECKEJFMM;
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
		DLMNKINBMJI = FAGMGGJEEDO.DLMNKINBMJI;
		ACBLJAEGJOH = ((FAGMGGJEEDO.GCDMMIDBJLN != null) ? FAGMGGJEEDO.ACBLJAEGJOH.Clone() : null);
		CALCKIFOEJB = FAGMGGJEEDO.CALCKIFOEJB;
		PEFFFNMKJGM = FAGMGGJEEDO.PEFFFNMKJGM;
	}

	[DebuggerNonUserCode]
	public bool Equals(IINIOMANNOH FAGMGGJEEDO)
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
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (MACDBCOMCLN != FAGMGGJEEDO.MACDBCOMCLN)
		{
			return false;
		}
		if (LKHOJFPFBAF != FAGMGGJEEDO.LKHOJFPFBAF)
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
		{
			return false;
		}
		if (OGMNCHKBDNF != FAGMGGJEEDO.OGMNCHKBDNF)
		{
			return false;
		}
		if (!object.Equals(ACBLJAEGJOH, FAGMGGJEEDO.ACBLJAEGJOH))
		{
			return false;
		}
		if (PBGLFJNLPFF != FAGMGGJEEDO.PBGLFJNLPFF)
		{
			return false;
		}
		if (IMKJPLHFMDL != FAGMGGJEEDO.IMKJPLHFMDL)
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
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (PPGDKONNEKJ != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (MACDBCOMCLN != 0L)
		{
			num ^= MACDBCOMCLN.GetHashCode();
		}
		if (LKHOJFPFBAF != 0L)
		{
			num ^= LKHOJFPFBAF.GetHashCode();
		}
		if (KEAADGMADJC != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		if (OGMNCHKBDNF != 0)
		{
			num ^= OGMNCHKBDNF.GetHashCode();
		}
		if (GCDMMIDBJLN != null)
		{
			num ^= ACBLJAEGJOH.GetHashCode();
		}
		if (PBGLFJNLPFF.Length != 0)
		{
			num ^= PBGLFJNLPFF.GetHashCode();
		}
		if (IMKJPLHFMDL != 0)
		{
			num ^= IMKJPLHFMDL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IINIOMANNOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
		{
			NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
		}
		if (FAGMGGJEEDO.PPGDKONNEKJ != 0)
		{
			PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
		}
		if (FAGMGGJEEDO.MACDBCOMCLN != 0L)
		{
			MACDBCOMCLN = FAGMGGJEEDO.MACDBCOMCLN;
		}
		if (FAGMGGJEEDO.LKHOJFPFBAF != 0L)
		{
			LKHOJFPFBAF = FAGMGGJEEDO.LKHOJFPFBAF;
		}
		if (FAGMGGJEEDO.KEAADGMADJC != 0)
		{
			KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
		}
		if (FAGMGGJEEDO.OGMNCHKBDNF != 0)
		{
			OGMNCHKBDNF = FAGMGGJEEDO.OGMNCHKBDNF;
		}
		if (FAGMGGJEEDO.GCDMMIDBJLN != null)
		{
			if (GCDMMIDBJLN == null)
			{
				GCDMMIDBJLN = new JPKBLHJDOAI();
			}
			ACBLJAEGJOH.MergeFrom(FAGMGGJEEDO.ACBLJAEGJOH);
		}
		if (FAGMGGJEEDO.PBGLFJNLPFF.Length != 0)
		{
			PBGLFJNLPFF = FAGMGGJEEDO.PBGLFJNLPFF;
		}
		if (FAGMGGJEEDO.IMKJPLHFMDL != 0)
		{
			IMKJPLHFMDL = FAGMGGJEEDO.IMKJPLHFMDL;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IINIOMANNOH);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (PPGDKONNEKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PPGDKONNEKJ);
		}
		if (MACDBCOMCLN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(LKHOJFPFBAF);
		}
		if (KEAADGMADJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KEAADGMADJC);
		}
		if (OGMNCHKBDNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OGMNCHKBDNF);
		}
		if (GCDMMIDBJLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ACBLJAEGJOH);
		}
		if (PBGLFJNLPFF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(PBGLFJNLPFF);
		}
		if (IMKJPLHFMDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IMKJPLHFMDL);
		}
	}
}
