using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KKHJAKNHOIC : FNJFJGIKAEC, IMessage<KKHJAKNHOIC>, IMessage, IEquatable<KKHJAKNHOIC>, IDeepCloneable<KKHJAKNHOIC>
{
	private static readonly MessageParser<KKHJAKNHOIC> MMNJJHHIGGP = new MessageParser<KKHJAKNHOIC>(() => new KKHJAKNHOIC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int IICKFJMAJPL = 3;

	private string LBCLLGCEHPF = "";

	public const int AEAAAPBOIMA = 4;

	private string COFCHHGFBJP = "";

	public const int OPCOIBMPIIH = 5;

	private uint FHJCBNKIKBD;

	[DebuggerNonUserCode]
	public static MessageParser<KKHJAKNHOIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaTypeListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AFJLOHMOHKB
	{
		get
		{
			return COFCHHGFBJP;
		}
		set
		{
			COFCHHGFBJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NFHBIMLPHPG
	{
		get
		{
			return FHJCBNKIKBD;
		}
		set
		{
			FHJCBNKIKBD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public string BDIEBJOKKBI => AFJLOHMOHKB;

	public uint DHGNJLHHIJN => NFHBIMLPHPG;

	[DebuggerNonUserCode]
	public KKHJAKNHOIC(KKHJAKNHOIC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		COFCHHGFBJP = FAGMGGJEEDO.COFCHHGFBJP;
		FHJCBNKIKBD = FAGMGGJEEDO.FHJCBNKIKBD;
	}

	[DebuggerNonUserCode]
	public KKHJAKNHOIC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKHJAKNHOIC);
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
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (AFJLOHMOHKB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFJLOHMOHKB);
		}
		if (NFHBIMLPHPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFHBIMLPHPG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KKHJAKNHOIC Clone()
	{
		return new KKHJAKNHOIC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KKHJAKNHOIC FAGMGGJEEDO)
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
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (AFJLOHMOHKB != FAGMGGJEEDO.AFJLOHMOHKB)
		{
			return false;
		}
		if (NFHBIMLPHPG != FAGMGGJEEDO.NFHBIMLPHPG)
		{
			return false;
		}
		return true;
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
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				AFJLOHMOHKB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NFHBIMLPHPG = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (AFJLOHMOHKB.Length != 0)
		{
			num ^= AFJLOHMOHKB.GetHashCode();
		}
		if (NFHBIMLPHPG != 0)
		{
			num ^= NFHBIMLPHPG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKHJAKNHOIC FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
			{
				IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
			}
			if (FAGMGGJEEDO.AFJLOHMOHKB.Length != 0)
			{
				AFJLOHMOHKB = FAGMGGJEEDO.AFJLOHMOHKB;
			}
			if (FAGMGGJEEDO.NFHBIMLPHPG != 0)
			{
				NFHBIMLPHPG = FAGMGGJEEDO.NFHBIMLPHPG;
			}
		}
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
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (AFJLOHMOHKB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AFJLOHMOHKB);
		}
		if (NFHBIMLPHPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NFHBIMLPHPG);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
