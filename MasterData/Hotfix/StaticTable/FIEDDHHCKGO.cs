using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FIEDDHHCKGO : FNJFJGIKAEC, IMessage<FIEDDHHCKGO>, IMessage, IEquatable<FIEDDHHCKGO>, IDeepCloneable<FIEDDHHCKGO>
{
	private static readonly MessageParser<FIEDDHHCKGO> MMNJJHHIGGP = new MessageParser<FIEDDHHCKGO>(() => new FIEDDHHCKGO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GPAHCEKJFDJ = 2;

	private static readonly FieldCodec<uint> DCGMHFEFHLL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KNKIHEFAGNA = new RepeatedField<uint>();

	public const int IKMAALEJAJO = 3;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	public const int DGGGMMDLHCE = 4;

	private uint NONMHGHFFIC;

	public const int KGIOBLPPIMB = 5;

	private uint GKMMOJBGELA;

	public const int OIOIAIJKDPD = 6;

	private uint PBIAOLFIJOP;

	public const int HNPGJLBJCIO = 7;

	private uint FDFLNENFINM;

	public const int MCJLPICMKHJ = 8;

	private uint NJNAACINLED;

	public const int GBCBKOANJMA = 9;

	private uint ADJJMDLKHDI;

	[DebuggerNonUserCode]
	public static MessageParser<FIEDDHHCKGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TreasureConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> PCILPNCKCPP => KNKIHEFAGNA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

	[DebuggerNonUserCode]
	public uint PCMMOEJPPCC
	{
		get
		{
			return NONMHGHFFIC;
		}
		set
		{
			NONMHGHFFIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLJJGAPPFFH
	{
		get
		{
			return GKMMOJBGELA;
		}
		set
		{
			GKMMOJBGELA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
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
	public uint HFPGCGCDJLJ
	{
		get
		{
			return NJNAACINLED;
		}
		set
		{
			NJNAACINLED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OEIIMCICMCB
	{
		get
		{
			return ADJJMDLKHDI;
		}
		set
		{
			ADJJMDLKHDI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> LDEGPPKONFJ => PCILPNCKCPP;

	public RepeatedField<uint> BGDKPFLMGCN => NCJEBBJBGDG;

	public uint BNMOFKOHMOO => PCMMOEJPPCC;

	public uint POHKEEJENDH => BLJJGAPPFFH;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint LJIKGLFJAPD => FDGIKCFGPLB;

	public uint FAFHJHCGOFD => HFPGCGCDJLJ;

	public uint ENGGGCDAGNA => OEIIMCICMCB;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KNKIHEFAGNA.WriteTo(PIDKCNDGKEF, DCGMHFEFHLL);
		FHNHHMKHFDL.WriteTo(PIDKCNDGKEF, LAEGAEBALGE);
		if (PCMMOEJPPCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PCMMOEJPPCC);
		}
		if (BLJJGAPPFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BLJJGAPPFFH);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (FDGIKCFGPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FDGIKCFGPLB);
		}
		if (HFPGCGCDJLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HFPGCGCDJLJ);
		}
		if (OEIIMCICMCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OEIIMCICMCB);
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
		num ^= KNKIHEFAGNA.GetHashCode();
		num ^= FHNHHMKHFDL.GetHashCode();
		if (PCMMOEJPPCC != 0)
		{
			num ^= PCMMOEJPPCC.GetHashCode();
		}
		if (BLJJGAPPFFH != 0)
		{
			num ^= BLJJGAPPFFH.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (FDGIKCFGPLB != 0)
		{
			num ^= FDGIKCFGPLB.GetHashCode();
		}
		if (HFPGCGCDJLJ != 0)
		{
			num ^= HFPGCGCDJLJ.GetHashCode();
		}
		if (OEIIMCICMCB != 0)
		{
			num ^= OEIIMCICMCB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FIEDDHHCKGO()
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
			case 18u:
				KNKIHEFAGNA.AddEntriesFrom(NJLELAOLJLP, DCGMHFEFHLL);
				break;
			case 24u:
			case 26u:
				FHNHHMKHFDL.AddEntriesFrom(NJLELAOLJLP, LAEGAEBALGE);
				break;
			case 32u:
				PCMMOEJPPCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BLJJGAPPFFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HFPGCGCDJLJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OEIIMCICMCB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FIEDDHHCKGO FAGMGGJEEDO)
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
		if (!KNKIHEFAGNA.Equals(FAGMGGJEEDO.KNKIHEFAGNA))
		{
			return false;
		}
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		if (PCMMOEJPPCC != FAGMGGJEEDO.PCMMOEJPPCC)
		{
			return false;
		}
		if (BLJJGAPPFFH != FAGMGGJEEDO.BLJJGAPPFFH)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
		{
			return false;
		}
		if (HFPGCGCDJLJ != FAGMGGJEEDO.HFPGCGCDJLJ)
		{
			return false;
		}
		if (OEIIMCICMCB != FAGMGGJEEDO.OEIIMCICMCB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FIEDDHHCKGO(FIEDDHHCKGO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA.Clone();
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
		NONMHGHFFIC = FAGMGGJEEDO.NONMHGHFFIC;
		GKMMOJBGELA = FAGMGGJEEDO.GKMMOJBGELA;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
		NJNAACINLED = FAGMGGJEEDO.NJNAACINLED;
		ADJJMDLKHDI = FAGMGGJEEDO.ADJJMDLKHDI;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIEDDHHCKGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KNKIHEFAGNA.Add(FAGMGGJEEDO.KNKIHEFAGNA);
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
			if (FAGMGGJEEDO.PCMMOEJPPCC != 0)
			{
				PCMMOEJPPCC = FAGMGGJEEDO.PCMMOEJPPCC;
			}
			if (FAGMGGJEEDO.BLJJGAPPFFH != 0)
			{
				BLJJGAPPFFH = FAGMGGJEEDO.BLJJGAPPFFH;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
			{
				FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
			}
			if (FAGMGGJEEDO.HFPGCGCDJLJ != 0)
			{
				HFPGCGCDJLJ = FAGMGGJEEDO.HFPGCGCDJLJ;
			}
			if (FAGMGGJEEDO.OEIIMCICMCB != 0)
			{
				OEIIMCICMCB = FAGMGGJEEDO.OEIIMCICMCB;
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
		num += KNKIHEFAGNA.CalculateSize(DCGMHFEFHLL);
		num += FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
		if (PCMMOEJPPCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMOEJPPCC);
		}
		if (BLJJGAPPFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLJJGAPPFFH);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (FDGIKCFGPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGIKCFGPLB);
		}
		if (HFPGCGCDJLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFPGCGCDJLJ);
		}
		if (OEIIMCICMCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEIIMCICMCB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FIEDDHHCKGO Clone()
	{
		return new FIEDDHHCKGO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIEDDHHCKGO);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
