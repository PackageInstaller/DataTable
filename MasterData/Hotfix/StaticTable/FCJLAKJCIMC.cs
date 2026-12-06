using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCJLAKJCIMC : FNJFJGIKAEC, IMessage<FCJLAKJCIMC>, IMessage, IEquatable<FCJLAKJCIMC>, IDeepCloneable<FCJLAKJCIMC>
{
	private static readonly MessageParser<FCJLAKJCIMC> MMNJJHHIGGP = new MessageParser<FCJLAKJCIMC>(() => new FCJLAKJCIMC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private JKAHBMPACIL GCMIOPOCHGH;

	public const int JDLDKLKNKOC = 3;

	private uint JHKDLEKAJKO;

	public const int GGOECJMOCLC = 4;

	private string BIEBIKNGKIC = "";

	public const int CHBGNCLIIPG = 5;

	private bool FAGICACLFGG;

	public const int PBHEIAHKNJD = 6;

	private string GNLIAMDGJOG = "";

	public const int GIJFGLDIMEF = 7;

	private uint BDLJIDGKGPJ;

	public const int JELOKNAMLKP = 8;

	private static readonly MapField<uint, uint>.Codec MAKOICJGGDE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> JNKPGIMBBOI = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FCJLAKJCIMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActionNpcReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool PHNNPEPJKEF
	{
		get
		{
			return FAGICACLFGG;
		}
		set
		{
			FAGICACLFGG = value;
		}
	}

	[DebuggerNonUserCode]
	public string LPKNPCOLKDJ
	{
		get
		{
			return GNLIAMDGJOG;
		}
		set
		{
			GNLIAMDGJOG = ProtoPreconditions.CheckNotNull(value, "value");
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
	public MapField<uint, uint> BJPEHPBPKOM => JNKPGIMBBOI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JKAHBMPACIL PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LKLPMOHMOJM => CCOJLPCHDJC;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public bool MPCKMCNKPOI => PHNNPEPJKEF;

	public string LJOKKHADJFE => LPKNPCOLKDJ;

	public uint CEHDLIFIBBH => OIBBBJCAJJP;

	public MapField<uint, uint> JCEIECIHNLE => BJPEHPBPKOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCJLAKJCIMC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCJLAKJCIMC FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.PHNNPEPJKEF)
			{
				PHNNPEPJKEF = FAGMGGJEEDO.PHNNPEPJKEF;
			}
			if (FAGMGGJEEDO.LPKNPCOLKDJ.Length != 0)
			{
				LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ;
			}
			if (FAGMGGJEEDO.OIBBBJCAJJP != 0)
			{
				OIBBBJCAJJP = FAGMGGJEEDO.OIBBBJCAJJP;
			}
			JNKPGIMBBOI.Add(FAGMGGJEEDO.JNKPGIMBBOI);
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
		if (PHNNPEPJKEF)
		{
			num += 2;
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPKNPCOLKDJ);
		}
		if (OIBBBJCAJJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIBBBJCAJJP);
		}
		return num + JNKPGIMBBOI.CalculateSize(MAKOICJGGDE);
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
		if (PHNNPEPJKEF)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(PHNNPEPJKEF);
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(LPKNPCOLKDJ);
		}
		if (OIBBBJCAJJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIBBBJCAJJP);
		}
		JNKPGIMBBOI.WriteTo(PIDKCNDGKEF, MAKOICJGGDE);
	}

	[DebuggerNonUserCode]
	public FCJLAKJCIMC Clone()
	{
		return new FCJLAKJCIMC(this);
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
		if (PHNNPEPJKEF)
		{
			num ^= PHNNPEPJKEF.GetHashCode();
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			num ^= LPKNPCOLKDJ.GetHashCode();
		}
		if (OIBBBJCAJJP != 0)
		{
			num ^= OIBBBJCAJJP.GetHashCode();
		}
		return num ^ BJPEHPBPKOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FCJLAKJCIMC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FCJLAKJCIMC FAGMGGJEEDO)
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
		if (PHNNPEPJKEF != FAGMGGJEEDO.PHNNPEPJKEF)
		{
			return false;
		}
		if (LPKNPCOLKDJ != FAGMGGJEEDO.LPKNPCOLKDJ)
		{
			return false;
		}
		if (OIBBBJCAJJP != FAGMGGJEEDO.OIBBBJCAJJP)
		{
			return false;
		}
		if (!BJPEHPBPKOM.Equals(FAGMGGJEEDO.BJPEHPBPKOM))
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
			case 16u:
				GCMIOPOCHGH = (JKAHBMPACIL)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				CCOJLPCHDJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				PHNNPEPJKEF = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				LPKNPCOLKDJ = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				OIBBBJCAJJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				JNKPGIMBBOI.AddEntriesFrom(NJLELAOLJLP, MAKOICJGGDE);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FCJLAKJCIMC(FCJLAKJCIMC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		FAGICACLFGG = FAGMGGJEEDO.FAGICACLFGG;
		GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG;
		BDLJIDGKGPJ = FAGMGGJEEDO.BDLJIDGKGPJ;
		JNKPGIMBBOI = FAGMGGJEEDO.JNKPGIMBBOI.Clone();
	}
}
