using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KHODDFICOIP : FNJFJGIKAEC, IMessage<KHODDFICOIP>, IMessage, IEquatable<KHODDFICOIP>, IDeepCloneable<KHODDFICOIP>
{
	private static readonly MessageParser<KHODDFICOIP> MMNJJHHIGGP = new MessageParser<KHODDFICOIP>(() => new KHODDFICOIP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CHJLIEMIOEH = 2;

	private string GNNCFECACID = "";

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int APKAJNGMFAN = 4;

	private string AJILMAKEGNI = "";

	public const int HNPGJLBJCIO = 5;

	private uint FDFLNENFINM;

	public const int EHCJEDDNHIM = 6;

	private uint GAMCIGDJLMH;

	public const int HJGAMILCFKD = 7;

	private uint PHKICILMGIO;

	public const int DMAMOCFFHNG = 8;

	private uint LJAHOPKBEMB;

	[DebuggerNonUserCode]
	public static MessageParser<KHODDFICOIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StorePayReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FPLAAHCJOOB
	{
		get
		{
			return GNNCFECACID;
		}
		set
		{
			GNNCFECACID = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string LOBBEKICANH
	{
		get
		{
			return AJILMAKEGNI;
		}
		set
		{
			AJILMAKEGNI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FDGIKCFGPLB
	{
		get
		{
			return FDFLNENFINM;
		}
		set
		{
			FDFLNENFINM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLAOMMFCFLH
	{
		get
		{
			return GAMCIGDJLMH;
		}
		set
		{
			GAMCIGDJLMH = value;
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
	public uint JGBAHCIBOGF
	{
		get
		{
			return LJAHOPKBEMB;
		}
		set
		{
			LJAHOPKBEMB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LNBOMMMIEAB => FPLAAHCJOOB;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string KABIAOIHOKC => LOBBEKICANH;

	public uint LJIKGLFJAPD => FDGIKCFGPLB;

	public uint JDCDJDDKLOI => FLAOMMFCFLH;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint DCPBEECDLMM => JGBAHCIBOGF;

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
				FPLAAHCJOOB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				LOBBEKICANH = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FLAOMMFCFLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JGBAHCIBOGF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KHODDFICOIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FPLAAHCJOOB.Length != 0)
			{
				FPLAAHCJOOB = FAGMGGJEEDO.FPLAAHCJOOB;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.LOBBEKICANH.Length != 0)
			{
				LOBBEKICANH = FAGMGGJEEDO.LOBBEKICANH;
			}
			if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
			{
				FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
			}
			if (FAGMGGJEEDO.FLAOMMFCFLH != 0)
			{
				FLAOMMFCFLH = FAGMGGJEEDO.FLAOMMFCFLH;
			}
			if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
			{
				NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
			}
			if (FAGMGGJEEDO.JGBAHCIBOGF != 0)
			{
				JGBAHCIBOGF = FAGMGGJEEDO.JGBAHCIBOGF;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FPLAAHCJOOB.Length != 0)
		{
			num ^= FPLAAHCJOOB.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LOBBEKICANH.Length != 0)
		{
			num ^= LOBBEKICANH.GetHashCode();
		}
		if (FDGIKCFGPLB != 0)
		{
			num ^= FDGIKCFGPLB.GetHashCode();
		}
		if (FLAOMMFCFLH != 0)
		{
			num ^= FLAOMMFCFLH.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (JGBAHCIBOGF != 0)
		{
			num ^= JGBAHCIBOGF.GetHashCode();
		}
		return num;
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
		if (FPLAAHCJOOB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FPLAAHCJOOB);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (LOBBEKICANH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LOBBEKICANH);
		}
		if (FDGIKCFGPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGIKCFGPLB);
		}
		if (FLAOMMFCFLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLAOMMFCFLH);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (JGBAHCIBOGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGBAHCIBOGF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KHODDFICOIP(KHODDFICOIP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GNNCFECACID = FAGMGGJEEDO.GNNCFECACID;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		AJILMAKEGNI = FAGMGGJEEDO.AJILMAKEGNI;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
		GAMCIGDJLMH = FAGMGGJEEDO.GAMCIGDJLMH;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		LJAHOPKBEMB = FAGMGGJEEDO.LJAHOPKBEMB;
	}

	[DebuggerNonUserCode]
	public KHODDFICOIP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHODDFICOIP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FPLAAHCJOOB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FPLAAHCJOOB);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (LOBBEKICANH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(LOBBEKICANH);
		}
		if (FDGIKCFGPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FDGIKCFGPLB);
		}
		if (FLAOMMFCFLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FLAOMMFCFLH);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (JGBAHCIBOGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JGBAHCIBOGF);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KHODDFICOIP FAGMGGJEEDO)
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
		if (FPLAAHCJOOB != FAGMGGJEEDO.FPLAAHCJOOB)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (LOBBEKICANH != FAGMGGJEEDO.LOBBEKICANH)
		{
			return false;
		}
		if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
		{
			return false;
		}
		if (FLAOMMFCFLH != FAGMGGJEEDO.FLAOMMFCFLH)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (JGBAHCIBOGF != FAGMGGJEEDO.JGBAHCIBOGF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KHODDFICOIP Clone()
	{
		return new KHODDFICOIP(this);
	}
}
