using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PMEECNPJFAJ : FNJFJGIKAEC, IMessage<PMEECNPJFAJ>, IMessage, IEquatable<PMEECNPJFAJ>, IDeepCloneable<PMEECNPJFAJ>
{
	private static readonly MessageParser<PMEECNPJFAJ> MMNJJHHIGGP = new MessageParser<PMEECNPJFAJ>(() => new PMEECNPJFAJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private HBBJNLLIFLC GCMIOPOCHGH;

	public const int KAEGOBFBOMG = 3;

	private string FMCFHMIDPOK = "";

	public const int KHIGKHDHCAP = 4;

	private string POJGNMENGOC = "";

	public const int DDLHADLLCMD = 5;

	private string INHMCNAOGHF = "";

	public const int BODNLMKJDPB = 6;

	private string KLKEILHIPFG = "";

	public const int NDPPICHAEKK = 7;

	private uint KIBNFGKOAOJ;

	[DebuggerNonUserCode]
	public static MessageParser<PMEECNPJFAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkTutorialTimingReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HBBJNLLIFLC NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string AMAJBINKHEM
	{
		get
		{
			return FMCFHMIDPOK;
		}
		set
		{
			FMCFHMIDPOK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ILAJAHACPGP
	{
		get
		{
			return POJGNMENGOC;
		}
		set
		{
			POJGNMENGOC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KKPDICHONCN
	{
		get
		{
			return INHMCNAOGHF;
		}
		set
		{
			INHMCNAOGHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JHJNGDOBKJB
	{
		get
		{
			return KLKEILHIPFG;
		}
		set
		{
			KLKEILHIPFG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IOJADFCPLFE
	{
		get
		{
			return KIBNFGKOAOJ;
		}
		set
		{
			KIBNFGKOAOJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public HBBJNLLIFLC PAPJDGEPNMB => NLCEOGLCJCH;

	public string NEMIIEPFPBB => AMAJBINKHEM;

	public string GAPLJIICKME => ILAJAHACPGP;

	public string FKJPPEBBIIH => KKPDICHONCN;

	public string EIBECFPNDHI => JHJNGDOBKJB;

	public uint GBJLGEMMPIN => IOJADFCPLFE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != HBBJNLLIFLC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (AMAJBINKHEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAJBINKHEM);
		}
		if (ILAJAHACPGP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ILAJAHACPGP);
		}
		if (KKPDICHONCN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KKPDICHONCN);
		}
		if (JHJNGDOBKJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHJNGDOBKJB);
		}
		if (IOJADFCPLFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOJADFCPLFE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PMEECNPJFAJ()
	{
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
				GCMIOPOCHGH = (HBBJNLLIFLC)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				AMAJBINKHEM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				ILAJAHACPGP = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KKPDICHONCN = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				JHJNGDOBKJB = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				IOJADFCPLFE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMEECNPJFAJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != HBBJNLLIFLC.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (AMAJBINKHEM.Length != 0)
		{
			num ^= AMAJBINKHEM.GetHashCode();
		}
		if (ILAJAHACPGP.Length != 0)
		{
			num ^= ILAJAHACPGP.GetHashCode();
		}
		if (KKPDICHONCN.Length != 0)
		{
			num ^= KKPDICHONCN.GetHashCode();
		}
		if (JHJNGDOBKJB.Length != 0)
		{
			num ^= JHJNGDOBKJB.GetHashCode();
		}
		if (IOJADFCPLFE != 0)
		{
			num ^= IOJADFCPLFE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PMEECNPJFAJ Clone()
	{
		return new PMEECNPJFAJ(this);
	}

	[DebuggerNonUserCode]
	public PMEECNPJFAJ(PMEECNPJFAJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FMCFHMIDPOK = FAGMGGJEEDO.FMCFHMIDPOK;
		POJGNMENGOC = FAGMGGJEEDO.POJGNMENGOC;
		INHMCNAOGHF = FAGMGGJEEDO.INHMCNAOGHF;
		KLKEILHIPFG = FAGMGGJEEDO.KLKEILHIPFG;
		KIBNFGKOAOJ = FAGMGGJEEDO.KIBNFGKOAOJ;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != HBBJNLLIFLC.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (AMAJBINKHEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AMAJBINKHEM);
		}
		if (ILAJAHACPGP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ILAJAHACPGP);
		}
		if (KKPDICHONCN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KKPDICHONCN);
		}
		if (JHJNGDOBKJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JHJNGDOBKJB);
		}
		if (IOJADFCPLFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IOJADFCPLFE);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PMEECNPJFAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != HBBJNLLIFLC.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.AMAJBINKHEM.Length != 0)
			{
				AMAJBINKHEM = FAGMGGJEEDO.AMAJBINKHEM;
			}
			if (FAGMGGJEEDO.ILAJAHACPGP.Length != 0)
			{
				ILAJAHACPGP = FAGMGGJEEDO.ILAJAHACPGP;
			}
			if (FAGMGGJEEDO.KKPDICHONCN.Length != 0)
			{
				KKPDICHONCN = FAGMGGJEEDO.KKPDICHONCN;
			}
			if (FAGMGGJEEDO.JHJNGDOBKJB.Length != 0)
			{
				JHJNGDOBKJB = FAGMGGJEEDO.JHJNGDOBKJB;
			}
			if (FAGMGGJEEDO.IOJADFCPLFE != 0)
			{
				IOJADFCPLFE = FAGMGGJEEDO.IOJADFCPLFE;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PMEECNPJFAJ FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (AMAJBINKHEM != FAGMGGJEEDO.AMAJBINKHEM)
		{
			return false;
		}
		if (ILAJAHACPGP != FAGMGGJEEDO.ILAJAHACPGP)
		{
			return false;
		}
		if (KKPDICHONCN != FAGMGGJEEDO.KKPDICHONCN)
		{
			return false;
		}
		if (JHJNGDOBKJB != FAGMGGJEEDO.JHJNGDOBKJB)
		{
			return false;
		}
		if (IOJADFCPLFE != FAGMGGJEEDO.IOJADFCPLFE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
