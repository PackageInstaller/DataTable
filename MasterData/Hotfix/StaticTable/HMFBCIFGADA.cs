using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HMFBCIFGADA : FNJFJGIKAEC, IMessage<HMFBCIFGADA>, IMessage, IEquatable<HMFBCIFGADA>, IDeepCloneable<HMFBCIFGADA>
{
	private static readonly MessageParser<HMFBCIFGADA> MMNJJHHIGGP = new MessageParser<HMFBCIFGADA>(() => new HMFBCIFGADA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int KKJHBHBHHGC = 3;

	private string EJANLFAKBLK = "";

	public const int MNCEEMAENCL = 4;

	private string EDDBOMOAGGE = "";

	public const int DPFHIFBOMON = 5;

	private uint MPDGFGNCCCF;

	public const int JDLDKLKNKOC = 6;

	private uint JHKDLEKAJKO;

	[DebuggerNonUserCode]
	public static MessageParser<HMFBCIFGADA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LngGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JHEKKJEKJGB
	{
		get
		{
			return EDDBOMOAGGE;
		}
		set
		{
			EDDBOMOAGGE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCOJLPCHDJC
	{
		get
		{
			return JHKDLEKAJKO;
		}
		set
		{
			JHKDLEKAJKO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string LCHEENAAGGA => OBMPCABEPHF;

	public string NGFPOGIGNEJ => JHEKKJEKJGB;

	public uint ALHBKKJKIEO => NDOJOCLFNJM;

	public uint LKLPMOHMOJM => CCOJLPCHDJC;

	[DebuggerNonUserCode]
	public bool Equals(HMFBCIFGADA FAGMGGJEEDO)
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
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (JHEKKJEKJGB != FAGMGGJEEDO.JHEKKJEKJGB)
		{
			return false;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (CCOJLPCHDJC != FAGMGGJEEDO.CCOJLPCHDJC)
		{
			return false;
		}
		return true;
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
		if (OBMPCABEPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OBMPCABEPHF);
		}
		if (JHEKKJEKJGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JHEKKJEKJGB);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (CCOJLPCHDJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CCOJLPCHDJC);
		}
	}

	[DebuggerNonUserCode]
	public HMFBCIFGADA Clone()
	{
		return new HMFBCIFGADA(this);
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
		if (OBMPCABEPHF.Length != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (JHEKKJEKJGB.Length != 0)
		{
			num ^= JHEKKJEKJGB.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (CCOJLPCHDJC != 0)
		{
			num ^= CCOJLPCHDJC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HMFBCIFGADA()
	{
	}

	[DebuggerNonUserCode]
	public HMFBCIFGADA(HMFBCIFGADA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		EDDBOMOAGGE = FAGMGGJEEDO.EDDBOMOAGGE;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMFBCIFGADA FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.OBMPCABEPHF.Length != 0)
			{
				OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
			}
			if (FAGMGGJEEDO.JHEKKJEKJGB.Length != 0)
			{
				JHEKKJEKJGB = FAGMGGJEEDO.JHEKKJEKJGB;
			}
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.CCOJLPCHDJC != 0)
			{
				CCOJLPCHDJC = FAGMGGJEEDO.CCOJLPCHDJC;
			}
		}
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
		if (OBMPCABEPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBMPCABEPHF);
		}
		if (JHEKKJEKJGB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHEKKJEKJGB);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (CCOJLPCHDJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCOJLPCHDJC);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OBMPCABEPHF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				JHEKKJEKJGB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CCOJLPCHDJC = NJLELAOLJLP.ReadUInt32();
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
		return Equals(FAGMGGJEEDO as HMFBCIFGADA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
