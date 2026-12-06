using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DCOPJKFLJHO : FNJFJGIKAEC, IMessage<DCOPJKFLJHO>, IMessage, IEquatable<DCOPJKFLJHO>, IDeepCloneable<DCOPJKFLJHO>
{
	private static readonly MessageParser<DCOPJKFLJHO> MMNJJHHIGGP = new MessageParser<DCOPJKFLJHO>(() => new DCOPJKFLJHO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BOMGLGBMLPA = 2;

	private uint AIEHODBEMOF;

	public const int GDMCDEHCMHJ = 3;

	private uint HEBBBGBDJHK;

	public const int FMHINCCKKGH = 4;

	private uint FBHILOGOOAP;

	public const int MLGGJLNGCBE = 5;

	private uint MHAOJEJGENI;

	public const int MACMHBNHJHP = 6;

	private static readonly FieldCodec<uint> EHOBMAPHCLN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> MHNMBPNKJEA = new RepeatedField<uint>();

	public const int IKNNOOAKEED = 7;

	private uint ELHNAMJENGA;

	public const int BKPOGAFAPFN = 8;

	private uint DKEFPEIPMBJ;

	public const int OJDFLMCEENO = 9;

	private int FGOBOBDPDEL;

	public const int EBICGFHFPBK = 10;

	private int ADMGCCIGPCN;

	public const int EJFJOCNIPFK = 11;

	private int JJKCEACIDMC;

	public const int OJLEDBDIMAK = 12;

	private uint OPDOMGMMLKB;

	public const int ECOAJENNBIH = 13;

	private uint ONHDNDKBDDD;

	public const int CEOHDNHCGFO = 14;

	private uint FAJCBBLKHJP;

	public const int NLBAPNBJBOC = 15;

	private uint PCLCCKAPCKK;

	public const int BGEKACFJOMH = 16;

	private uint ENIJJOCDHKD;

	[DebuggerNonUserCode]
	public static MessageParser<DCOPJKFLJHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneHeroBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DJLFLNLHILK
	{
		get
		{
			return AIEHODBEMOF;
		}
		set
		{
			AIEHODBEMOF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ONGACGBOMPF
	{
		get
		{
			return HEBBBGBDJHK;
		}
		set
		{
			HEBBBGBDJHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DOPAIIKEEFF
	{
		get
		{
			return FBHILOGOOAP;
		}
		set
		{
			FBHILOGOOAP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KBHMMAECKOB
	{
		get
		{
			return MHAOJEJGENI;
		}
		set
		{
			MHAOJEJGENI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EKONEFPNCHA => MHNMBPNKJEA;

	[DebuggerNonUserCode]
	public uint HBHFKCHJGOK
	{
		get
		{
			return ELHNAMJENGA;
		}
		set
		{
			ELHNAMJENGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPHPELMBJHN
	{
		get
		{
			return DKEFPEIPMBJ;
		}
		set
		{
			DKEFPEIPMBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DKOKMDDHOHP
	{
		get
		{
			return FGOBOBDPDEL;
		}
		set
		{
			FGOBOBDPDEL = value;
		}
	}

	[DebuggerNonUserCode]
	public int JONBFLIDIBL
	{
		get
		{
			return ADMGCCIGPCN;
		}
		set
		{
			ADMGCCIGPCN = value;
		}
	}

	[DebuggerNonUserCode]
	public int OFCBBEGFPPL
	{
		get
		{
			return JJKCEACIDMC;
		}
		set
		{
			JJKCEACIDMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGECIELOILC
	{
		get
		{
			return OPDOMGMMLKB;
		}
		set
		{
			OPDOMGMMLKB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJIMFMFLPLB
	{
		get
		{
			return ONHDNDKBDDD;
		}
		set
		{
			ONHDNDKBDDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICLGLCHJGHK
	{
		get
		{
			return FAJCBBLKHJP;
		}
		set
		{
			FAJCBBLKHJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HCHLLGCAFPC
	{
		get
		{
			return PCLCCKAPCKK;
		}
		set
		{
			PCLCCKAPCKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMCICPGOCCG
	{
		get
		{
			return ENIJJOCDHKD;
		}
		set
		{
			ENIJJOCDHKD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DMLJBKCGEJO => DJLFLNLHILK;

	public uint GILHLPKMOLG => ONGACGBOMPF;

	public uint JNGKCDMACEK => DOPAIIKEEFF;

	public uint OMDAJJBFJHM => KBHMMAECKOB;

	public RepeatedField<uint> COOBHGPIKBJ => EKONEFPNCHA;

	public uint BOEJAMKHIJG => HBHFKCHJGOK;

	public uint BLILAGHICJK => MPHPELMBJHN;

	public int CABGGLAHHDK => DKOKMDDHOHP;

	public int PHGKFMBDIDK => JONBFLIDIBL;

	public int ECGKDKPGJCP => OFCBBEGFPPL;

	public uint EMIHMPLOEGB => MGECIELOILC;

	public uint JMHEAEBKHDA => FJIMFMFLPLB;

	public uint OIBIGIIJMID => ICLGLCHJGHK;

	public uint HFPNGJFOMIB => HCHLLGCAFPC;

	public uint FJFIEJMGIJD => JMCICPGOCCG;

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
				DJLFLNLHILK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ONGACGBOMPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DOPAIIKEEFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KBHMMAECKOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				MHNMBPNKJEA.AddEntriesFrom(NJLELAOLJLP, EHOBMAPHCLN);
				break;
			case 56u:
				HBHFKCHJGOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MPHPELMBJHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DKOKMDDHOHP = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				JONBFLIDIBL = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				OFCBBEGFPPL = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				MGECIELOILC = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				FJIMFMFLPLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				ICLGLCHJGHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				HCHLLGCAFPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				JMCICPGOCCG = NJLELAOLJLP.ReadUInt32();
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
	public bool Equals(DCOPJKFLJHO FAGMGGJEEDO)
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
		if (DJLFLNLHILK != FAGMGGJEEDO.DJLFLNLHILK)
		{
			return false;
		}
		if (ONGACGBOMPF != FAGMGGJEEDO.ONGACGBOMPF)
		{
			return false;
		}
		if (DOPAIIKEEFF != FAGMGGJEEDO.DOPAIIKEEFF)
		{
			return false;
		}
		if (KBHMMAECKOB != FAGMGGJEEDO.KBHMMAECKOB)
		{
			return false;
		}
		if (!MHNMBPNKJEA.Equals(FAGMGGJEEDO.MHNMBPNKJEA))
		{
			return false;
		}
		if (HBHFKCHJGOK != FAGMGGJEEDO.HBHFKCHJGOK)
		{
			return false;
		}
		if (MPHPELMBJHN != FAGMGGJEEDO.MPHPELMBJHN)
		{
			return false;
		}
		if (DKOKMDDHOHP != FAGMGGJEEDO.DKOKMDDHOHP)
		{
			return false;
		}
		if (JONBFLIDIBL != FAGMGGJEEDO.JONBFLIDIBL)
		{
			return false;
		}
		if (OFCBBEGFPPL != FAGMGGJEEDO.OFCBBEGFPPL)
		{
			return false;
		}
		if (MGECIELOILC != FAGMGGJEEDO.MGECIELOILC)
		{
			return false;
		}
		if (FJIMFMFLPLB != FAGMGGJEEDO.FJIMFMFLPLB)
		{
			return false;
		}
		if (ICLGLCHJGHK != FAGMGGJEEDO.ICLGLCHJGHK)
		{
			return false;
		}
		if (HCHLLGCAFPC != FAGMGGJEEDO.HCHLLGCAFPC)
		{
			return false;
		}
		if (JMCICPGOCCG != FAGMGGJEEDO.JMCICPGOCCG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DCOPJKFLJHO(DCOPJKFLJHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AIEHODBEMOF = FAGMGGJEEDO.AIEHODBEMOF;
		HEBBBGBDJHK = FAGMGGJEEDO.HEBBBGBDJHK;
		FBHILOGOOAP = FAGMGGJEEDO.FBHILOGOOAP;
		MHAOJEJGENI = FAGMGGJEEDO.MHAOJEJGENI;
		MHNMBPNKJEA = FAGMGGJEEDO.MHNMBPNKJEA.Clone();
		ELHNAMJENGA = FAGMGGJEEDO.ELHNAMJENGA;
		DKEFPEIPMBJ = FAGMGGJEEDO.DKEFPEIPMBJ;
		FGOBOBDPDEL = FAGMGGJEEDO.FGOBOBDPDEL;
		ADMGCCIGPCN = FAGMGGJEEDO.ADMGCCIGPCN;
		JJKCEACIDMC = FAGMGGJEEDO.JJKCEACIDMC;
		OPDOMGMMLKB = FAGMGGJEEDO.OPDOMGMMLKB;
		ONHDNDKBDDD = FAGMGGJEEDO.ONHDNDKBDDD;
		FAJCBBLKHJP = FAGMGGJEEDO.FAJCBBLKHJP;
		PCLCCKAPCKK = FAGMGGJEEDO.PCLCCKAPCKK;
		ENIJJOCDHKD = FAGMGGJEEDO.ENIJJOCDHKD;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DJLFLNLHILK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DJLFLNLHILK);
		}
		if (ONGACGBOMPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ONGACGBOMPF);
		}
		if (DOPAIIKEEFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DOPAIIKEEFF);
		}
		if (KBHMMAECKOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KBHMMAECKOB);
		}
		MHNMBPNKJEA.WriteTo(PIDKCNDGKEF, EHOBMAPHCLN);
		if (HBHFKCHJGOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HBHFKCHJGOK);
		}
		if (MPHPELMBJHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MPHPELMBJHN);
		}
		if (DKOKMDDHOHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(DKOKMDDHOHP);
		}
		if (JONBFLIDIBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(JONBFLIDIBL);
		}
		if (OFCBBEGFPPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(OFCBBEGFPPL);
		}
		if (MGECIELOILC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(MGECIELOILC);
		}
		if (FJIMFMFLPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(FJIMFMFLPLB);
		}
		if (ICLGLCHJGHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(ICLGLCHJGHK);
		}
		if (HCHLLGCAFPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(HCHLLGCAFPC);
		}
		if (JMCICPGOCCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(JMCICPGOCCG);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCOPJKFLJHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DJLFLNLHILK != 0)
			{
				DJLFLNLHILK = FAGMGGJEEDO.DJLFLNLHILK;
			}
			if (FAGMGGJEEDO.ONGACGBOMPF != 0)
			{
				ONGACGBOMPF = FAGMGGJEEDO.ONGACGBOMPF;
			}
			if (FAGMGGJEEDO.DOPAIIKEEFF != 0)
			{
				DOPAIIKEEFF = FAGMGGJEEDO.DOPAIIKEEFF;
			}
			if (FAGMGGJEEDO.KBHMMAECKOB != 0)
			{
				KBHMMAECKOB = FAGMGGJEEDO.KBHMMAECKOB;
			}
			MHNMBPNKJEA.Add(FAGMGGJEEDO.MHNMBPNKJEA);
			if (FAGMGGJEEDO.HBHFKCHJGOK != 0)
			{
				HBHFKCHJGOK = FAGMGGJEEDO.HBHFKCHJGOK;
			}
			if (FAGMGGJEEDO.MPHPELMBJHN != 0)
			{
				MPHPELMBJHN = FAGMGGJEEDO.MPHPELMBJHN;
			}
			if (FAGMGGJEEDO.DKOKMDDHOHP != 0)
			{
				DKOKMDDHOHP = FAGMGGJEEDO.DKOKMDDHOHP;
			}
			if (FAGMGGJEEDO.JONBFLIDIBL != 0)
			{
				JONBFLIDIBL = FAGMGGJEEDO.JONBFLIDIBL;
			}
			if (FAGMGGJEEDO.OFCBBEGFPPL != 0)
			{
				OFCBBEGFPPL = FAGMGGJEEDO.OFCBBEGFPPL;
			}
			if (FAGMGGJEEDO.MGECIELOILC != 0)
			{
				MGECIELOILC = FAGMGGJEEDO.MGECIELOILC;
			}
			if (FAGMGGJEEDO.FJIMFMFLPLB != 0)
			{
				FJIMFMFLPLB = FAGMGGJEEDO.FJIMFMFLPLB;
			}
			if (FAGMGGJEEDO.ICLGLCHJGHK != 0)
			{
				ICLGLCHJGHK = FAGMGGJEEDO.ICLGLCHJGHK;
			}
			if (FAGMGGJEEDO.HCHLLGCAFPC != 0)
			{
				HCHLLGCAFPC = FAGMGGJEEDO.HCHLLGCAFPC;
			}
			if (FAGMGGJEEDO.JMCICPGOCCG != 0)
			{
				JMCICPGOCCG = FAGMGGJEEDO.JMCICPGOCCG;
			}
		}
	}

	[DebuggerNonUserCode]
	public DCOPJKFLJHO Clone()
	{
		return new DCOPJKFLJHO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DJLFLNLHILK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJLFLNLHILK);
		}
		if (ONGACGBOMPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONGACGBOMPF);
		}
		if (DOPAIIKEEFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOPAIIKEEFF);
		}
		if (KBHMMAECKOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBHMMAECKOB);
		}
		num += MHNMBPNKJEA.CalculateSize(EHOBMAPHCLN);
		if (HBHFKCHJGOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBHFKCHJGOK);
		}
		if (MPHPELMBJHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPHPELMBJHN);
		}
		if (DKOKMDDHOHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DKOKMDDHOHP);
		}
		if (JONBFLIDIBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JONBFLIDIBL);
		}
		if (OFCBBEGFPPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OFCBBEGFPPL);
		}
		if (MGECIELOILC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGECIELOILC);
		}
		if (FJIMFMFLPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJIMFMFLPLB);
		}
		if (ICLGLCHJGHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICLGLCHJGHK);
		}
		if (HCHLLGCAFPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCHLLGCAFPC);
		}
		if (JMCICPGOCCG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JMCICPGOCCG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DCOPJKFLJHO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCOPJKFLJHO);
	}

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
		if (DJLFLNLHILK != 0)
		{
			num ^= DJLFLNLHILK.GetHashCode();
		}
		if (ONGACGBOMPF != 0)
		{
			num ^= ONGACGBOMPF.GetHashCode();
		}
		if (DOPAIIKEEFF != 0)
		{
			num ^= DOPAIIKEEFF.GetHashCode();
		}
		if (KBHMMAECKOB != 0)
		{
			num ^= KBHMMAECKOB.GetHashCode();
		}
		num ^= MHNMBPNKJEA.GetHashCode();
		if (HBHFKCHJGOK != 0)
		{
			num ^= HBHFKCHJGOK.GetHashCode();
		}
		if (MPHPELMBJHN != 0)
		{
			num ^= MPHPELMBJHN.GetHashCode();
		}
		if (DKOKMDDHOHP != 0)
		{
			num ^= DKOKMDDHOHP.GetHashCode();
		}
		if (JONBFLIDIBL != 0)
		{
			num ^= JONBFLIDIBL.GetHashCode();
		}
		if (OFCBBEGFPPL != 0)
		{
			num ^= OFCBBEGFPPL.GetHashCode();
		}
		if (MGECIELOILC != 0)
		{
			num ^= MGECIELOILC.GetHashCode();
		}
		if (FJIMFMFLPLB != 0)
		{
			num ^= FJIMFMFLPLB.GetHashCode();
		}
		if (ICLGLCHJGHK != 0)
		{
			num ^= ICLGLCHJGHK.GetHashCode();
		}
		if (HCHLLGCAFPC != 0)
		{
			num ^= HCHLLGCAFPC.GetHashCode();
		}
		if (JMCICPGOCCG != 0)
		{
			num ^= JMCICPGOCCG.GetHashCode();
		}
		return num;
	}
}
