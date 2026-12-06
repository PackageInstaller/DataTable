using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDPPMAONHIK : FNJFJGIKAEC, IMessage<KDPPMAONHIK>, IMessage, IEquatable<KDPPMAONHIK>, IDeepCloneable<KDPPMAONHIK>
{
	private static readonly MessageParser<KDPPMAONHIK> MMNJJHHIGGP = new MessageParser<KDPPMAONHIK>(() => new KDPPMAONHIK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OAHBOIHFGID = 2;

	private uint BICKHKBBNGF;

	public const int MBKDANLEPDK = 3;

	private BHDDFKCILOD GCMIOPOCHGH;

	public const int OJOLKBEMBJP = 4;

	private uint GNAGNPKFMEM;

	public const int KHJLDEGMBPK = 5;

	private uint NONADLJIBJH;

	public const int OKCODIBGLJM = 6;

	private static readonly MapField<uint, uint>.Codec NOBIMDNFCGC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LDNILODDKDN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KDPPMAONHIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueShopSellCofigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KCMEANHBLBM
	{
		get
		{
			return BICKHKBBNGF;
		}
		set
		{
			BICKHKBBNGF = value;
		}
	}

	[DebuggerNonUserCode]
	public BHDDFKCILOD NLCEOGLCJCH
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
	public uint HAELEBBACKP
	{
		get
		{
			return GNAGNPKFMEM;
		}
		set
		{
			GNAGNPKFMEM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NPDJFIGJMEE => LDNILODDKDN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FICDDKANKGH => KCMEANHBLBM;

	public BHDDFKCILOD PAPJDGEPNMB => NLCEOGLCJCH;

	public uint MKAFFBCEOII => HAELEBBACKP;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public MapField<uint, uint> IKNEALJEFCE => NPDJFIGJMEE;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KCMEANHBLBM != 0)
		{
			num ^= KCMEANHBLBM.GetHashCode();
		}
		if (NLCEOGLCJCH != BHDDFKCILOD.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (HAELEBBACKP != 0)
		{
			num ^= HAELEBBACKP.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		return num ^ NPDJFIGJMEE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KCMEANHBLBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCMEANHBLBM);
		}
		if (NLCEOGLCJCH != BHDDFKCILOD.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (HAELEBBACKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAELEBBACKP);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		return num + LDNILODDKDN.CalculateSize(NOBIMDNFCGC);
	}

	[DebuggerNonUserCode]
	public KDPPMAONHIK Clone()
	{
		return new KDPPMAONHIK(this);
	}

	[DebuggerNonUserCode]
	public KDPPMAONHIK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDPPMAONHIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KCMEANHBLBM != 0)
			{
				KCMEANHBLBM = FAGMGGJEEDO.KCMEANHBLBM;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != BHDDFKCILOD.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.HAELEBBACKP != 0)
			{
				HAELEBBACKP = FAGMGGJEEDO.HAELEBBACKP;
			}
			if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
			LDNILODDKDN.Add(FAGMGGJEEDO.LDNILODDKDN);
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
		return Equals(FAGMGGJEEDO as KDPPMAONHIK);
	}

	[DebuggerNonUserCode]
	public bool Equals(KDPPMAONHIK FAGMGGJEEDO)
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
		if (KCMEANHBLBM != FAGMGGJEEDO.KCMEANHBLBM)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (HAELEBBACKP != FAGMGGJEEDO.HAELEBBACKP)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!NPDJFIGJMEE.Equals(FAGMGGJEEDO.NPDJFIGJMEE))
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
				KCMEANHBLBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GCMIOPOCHGH = (BHDDFKCILOD)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				HAELEBBACKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				LDNILODDKDN.AddEntriesFrom(NJLELAOLJLP, NOBIMDNFCGC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KDPPMAONHIK(KDPPMAONHIK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BICKHKBBNGF = FAGMGGJEEDO.BICKHKBBNGF;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		GNAGNPKFMEM = FAGMGGJEEDO.GNAGNPKFMEM;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		LDNILODDKDN = FAGMGGJEEDO.LDNILODDKDN.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KCMEANHBLBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KCMEANHBLBM);
		}
		if (NLCEOGLCJCH != BHDDFKCILOD.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (HAELEBBACKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HAELEBBACKP);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		LDNILODDKDN.WriteTo(PIDKCNDGKEF, NOBIMDNFCGC);
	}
}
