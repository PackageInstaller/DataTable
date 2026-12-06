using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBMALMHFNOH : FNJFJGIKAEC, IMessage<HBMALMHFNOH>, IMessage, IEquatable<HBMALMHFNOH>, IDeepCloneable<HBMALMHFNOH>
{
	private static readonly MessageParser<HBMALMHFNOH> MMNJJHHIGGP = new MessageParser<HBMALMHFNOH>(() => new HBMALMHFNOH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private JKAHBMPACIL GCMIOPOCHGH;

	public const int JDLDKLKNKOC = 3;

	private uint JHKDLEKAJKO;

	public const int GGOECJMOCLC = 4;

	private string BIEBIKNGKIC = "";

	public const int KDHNMEAAAAD = 5;

	private string LMAJIOFDFPE = "";

	public const int JKCIAHJPLLN = 6;

	private uint KIADBIEGABC;

	public const int GIJFGLDIMEF = 7;

	private uint BDLJIDGKGPJ;

	public const int JELOKNAMLKP = 8;

	private static readonly FieldCodec<uint> PELAAGOBGAB = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> JNKPGIMBBOI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HBMALMHFNOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActionTimelineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JKAHBMPACIL NLCEOGLCJCH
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
	public string BJPHPFFLPPA
	{
		get
		{
			return LMAJIOFDFPE;
		}
		set
		{
			LMAJIOFDFPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HLFDHLLEMHH
	{
		get
		{
			return KIADBIEGABC;
		}
		set
		{
			KIADBIEGABC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIBBBJCAJJP
	{
		get
		{
			return BDLJIDGKGPJ;
		}
		set
		{
			BDLJIDGKGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJPEHPBPKOM => JNKPGIMBBOI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JKAHBMPACIL PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LKLPMOHMOJM => CCOJLPCHDJC;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string JOKHGFMKLHL => BJPHPFFLPPA;

	public uint DFJFBJGALMI => HLFDHLLEMHH;

	public uint CEHDLIFIBBH => OIBBBJCAJJP;

	public RepeatedField<uint> JCEIECIHNLE => BJPEHPBPKOM;

	[DebuggerNonUserCode]
	public HBMALMHFNOH()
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
		if (NLCEOGLCJCH != JKAHBMPACIL.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (CCOJLPCHDJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCOJLPCHDJC);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPHPFFLPPA);
		}
		if (HLFDHLLEMHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLFDHLLEMHH);
		}
		if (OIBBBJCAJJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIBBBJCAJJP);
		}
		return num + JNKPGIMBBOI.CalculateSize(PELAAGOBGAB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != JKAHBMPACIL.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (CCOJLPCHDJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CCOJLPCHDJC);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BJPHPFFLPPA);
		}
		if (HLFDHLLEMHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HLFDHLLEMHH);
		}
		if (OIBBBJCAJJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIBBBJCAJJP);
		}
		JNKPGIMBBOI.WriteTo(PIDKCNDGKEF, PELAAGOBGAB);
	}

	[DebuggerNonUserCode]
	public bool Equals(HBMALMHFNOH FAGMGGJEEDO)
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
		if (CCOJLPCHDJC != FAGMGGJEEDO.CCOJLPCHDJC)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (BJPHPFFLPPA != FAGMGGJEEDO.BJPHPFFLPPA)
		{
			return false;
		}
		if (HLFDHLLEMHH != FAGMGGJEEDO.HLFDHLLEMHH)
		{
			return false;
		}
		if (OIBBBJCAJJP != FAGMGGJEEDO.OIBBBJCAJJP)
		{
			return false;
		}
		if (!JNKPGIMBBOI.Equals(FAGMGGJEEDO.JNKPGIMBBOI))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HBMALMHFNOH(HBMALMHFNOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LMAJIOFDFPE = FAGMGGJEEDO.LMAJIOFDFPE;
		KIADBIEGABC = FAGMGGJEEDO.KIADBIEGABC;
		BDLJIDGKGPJ = FAGMGGJEEDO.BDLJIDGKGPJ;
		JNKPGIMBBOI = FAGMGGJEEDO.JNKPGIMBBOI.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBMALMHFNOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != JKAHBMPACIL.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.CCOJLPCHDJC != 0)
			{
				CCOJLPCHDJC = FAGMGGJEEDO.CCOJLPCHDJC;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.BJPHPFFLPPA.Length != 0)
			{
				BJPHPFFLPPA = FAGMGGJEEDO.BJPHPFFLPPA;
			}
			if (FAGMGGJEEDO.HLFDHLLEMHH != 0)
			{
				HLFDHLLEMHH = FAGMGGJEEDO.HLFDHLLEMHH;
			}
			if (FAGMGGJEEDO.OIBBBJCAJJP != 0)
			{
				OIBBBJCAJJP = FAGMGGJEEDO.OIBBBJCAJJP;
			}
			JNKPGIMBBOI.Add(FAGMGGJEEDO.JNKPGIMBBOI);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBMALMHFNOH);
	}

	[DebuggerNonUserCode]
	public HBMALMHFNOH Clone()
	{
		return new HBMALMHFNOH(this);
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
				GCMIOPOCHGH = (JKAHBMPACIL)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				CCOJLPCHDJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BJPHPFFLPPA = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				HLFDHLLEMHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OIBBBJCAJJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				JNKPGIMBBOI.AddEntriesFrom(NJLELAOLJLP, PELAAGOBGAB);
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
		if (NLCEOGLCJCH != JKAHBMPACIL.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (CCOJLPCHDJC != 0)
		{
			num ^= CCOJLPCHDJC.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num ^= BJPHPFFLPPA.GetHashCode();
		}
		if (HLFDHLLEMHH != 0)
		{
			num ^= HLFDHLLEMHH.GetHashCode();
		}
		if (OIBBBJCAJJP != 0)
		{
			num ^= OIBBBJCAJJP.GetHashCode();
		}
		return num ^ JNKPGIMBBOI.GetHashCode();
	}
}
