using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNAJAEAPPEK : FNJFJGIKAEC, IMessage<LNAJAEAPPEK>, IMessage, IEquatable<LNAJAEAPPEK>, IDeepCloneable<LNAJAEAPPEK>
{
	private static readonly MessageParser<LNAJAEAPPEK> MMNJJHHIGGP = new MessageParser<LNAJAEAPPEK>(() => new LNAJAEAPPEK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EJLBHCCEEBH = 2;

	private int JILJJIIHPNB;

	public const int CELFLGKGALI = 3;

	private int IOEILDFOHKK;

	public const int CLKHNAKFJAE = 4;

	private int DNJOEILFOBP;

	public const int CBJJDNCOCED = 5;

	private int LACJCFIKBLP;

	public const int OEPBIKMLKAK = 6;

	private int JKPKPMFDDBG;

	public const int DOBGJKHIKPB = 7;

	private int HOHEKBOBHFF;

	public const int OGFPOJMPIDO = 8;

	private int AFNOFGMOPHL;

	public const int JNJMMLIPGFI = 9;

	private int OLCBHJKGDIL;

	public const int MPINIGGLILO = 10;

	private int POMKJALIOHF;

	public const int PHFEGDKNJFK = 11;

	private int JOFJMDDDCFN;

	public const int EBCKOFGANAB = 12;

	private int OKGCBPNABKK;

	public const int JMJJOHJCOFE = 13;

	private int ONCGAAGEPDD;

	[DebuggerNonUserCode]
	public static MessageParser<LNAJAEAPPEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpPointsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NODGKDHCAOA
	{
		get
		{
			return JILJJIIHPNB;
		}
		set
		{
			JILJJIIHPNB = value;
		}
	}

	[DebuggerNonUserCode]
	public int OCMDOOKHJJB
	{
		get
		{
			return IOEILDFOHKK;
		}
		set
		{
			IOEILDFOHKK = value;
		}
	}

	[DebuggerNonUserCode]
	public int NCNKMCGIMHB
	{
		get
		{
			return DNJOEILFOBP;
		}
		set
		{
			DNJOEILFOBP = value;
		}
	}

	[DebuggerNonUserCode]
	public int AEKEKGGGDHF
	{
		get
		{
			return LACJCFIKBLP;
		}
		set
		{
			LACJCFIKBLP = value;
		}
	}

	[DebuggerNonUserCode]
	public int IKBCFLJJHCJ
	{
		get
		{
			return JKPKPMFDDBG;
		}
		set
		{
			JKPKPMFDDBG = value;
		}
	}

	[DebuggerNonUserCode]
	public int OFMJHGCNJJE
	{
		get
		{
			return HOHEKBOBHFF;
		}
		set
		{
			HOHEKBOBHFF = value;
		}
	}

	[DebuggerNonUserCode]
	public int EGCFCAEMPAC
	{
		get
		{
			return AFNOFGMOPHL;
		}
		set
		{
			AFNOFGMOPHL = value;
		}
	}

	[DebuggerNonUserCode]
	public int ICIGOCFDMNB
	{
		get
		{
			return OLCBHJKGDIL;
		}
		set
		{
			OLCBHJKGDIL = value;
		}
	}

	[DebuggerNonUserCode]
	public int GJPIMKCDAAM
	{
		get
		{
			return POMKJALIOHF;
		}
		set
		{
			POMKJALIOHF = value;
		}
	}

	[DebuggerNonUserCode]
	public int CLAPJHLAAIM
	{
		get
		{
			return JOFJMDDDCFN;
		}
		set
		{
			JOFJMDDDCFN = value;
		}
	}

	[DebuggerNonUserCode]
	public int HBJAOOLDDJG
	{
		get
		{
			return OKGCBPNABKK;
		}
		set
		{
			OKGCBPNABKK = value;
		}
	}

	[DebuggerNonUserCode]
	public int LPGMLAPBDII
	{
		get
		{
			return ONCGAAGEPDD;
		}
		set
		{
			ONCGAAGEPDD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int KLADBCMJAJL => NODGKDHCAOA;

	public int IDIOKGKOIBD => OCMDOOKHJJB;

	public int DHACGLOFGIG => NCNKMCGIMHB;

	public int AAFPFGHBEPC => AEKEKGGGDHF;

	public int FMCJECANMKJ => IKBCFLJJHCJ;

	public int JCGDGDOHCOE => OFMJHGCNJJE;

	public int OPJBOFMPFCA => EGCFCAEMPAC;

	public int FFCJJHHHHPN => ICIGOCFDMNB;

	public int AEPMMDLBEPI => GJPIMKCDAAM;

	public int EJGINPJJMOG => CLAPJHLAAIM;

	public int NHOCODDICBN => HBJAOOLDDJG;

	public int CJPAEHAPNLL => LPGMLAPBDII;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NODGKDHCAOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NODGKDHCAOA);
		}
		if (OCMDOOKHJJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OCMDOOKHJJB);
		}
		if (NCNKMCGIMHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NCNKMCGIMHB);
		}
		if (AEKEKGGGDHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AEKEKGGGDHF);
		}
		if (IKBCFLJJHCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IKBCFLJJHCJ);
		}
		if (OFMJHGCNJJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OFMJHGCNJJE);
		}
		if (EGCFCAEMPAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EGCFCAEMPAC);
		}
		if (ICIGOCFDMNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ICIGOCFDMNB);
		}
		if (GJPIMKCDAAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GJPIMKCDAAM);
		}
		if (CLAPJHLAAIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CLAPJHLAAIM);
		}
		if (HBJAOOLDDJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HBJAOOLDDJG);
		}
		if (LPGMLAPBDII != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LPGMLAPBDII);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LNAJAEAPPEK()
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
				NODGKDHCAOA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				OCMDOOKHJJB = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				NCNKMCGIMHB = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				AEKEKGGGDHF = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				IKBCFLJJHCJ = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				OFMJHGCNJJE = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				EGCFCAEMPAC = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				ICIGOCFDMNB = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				GJPIMKCDAAM = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				CLAPJHLAAIM = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				HBJAOOLDDJG = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				LPGMLAPBDII = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NODGKDHCAOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NODGKDHCAOA);
		}
		if (OCMDOOKHJJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OCMDOOKHJJB);
		}
		if (NCNKMCGIMHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(NCNKMCGIMHB);
		}
		if (AEKEKGGGDHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(AEKEKGGGDHF);
		}
		if (IKBCFLJJHCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(IKBCFLJJHCJ);
		}
		if (OFMJHGCNJJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(OFMJHGCNJJE);
		}
		if (EGCFCAEMPAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(EGCFCAEMPAC);
		}
		if (ICIGOCFDMNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(ICIGOCFDMNB);
		}
		if (GJPIMKCDAAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(GJPIMKCDAAM);
		}
		if (CLAPJHLAAIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(CLAPJHLAAIM);
		}
		if (HBJAOOLDDJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(HBJAOOLDDJG);
		}
		if (LPGMLAPBDII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(LPGMLAPBDII);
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
		if (NODGKDHCAOA != 0)
		{
			num ^= NODGKDHCAOA.GetHashCode();
		}
		if (OCMDOOKHJJB != 0)
		{
			num ^= OCMDOOKHJJB.GetHashCode();
		}
		if (NCNKMCGIMHB != 0)
		{
			num ^= NCNKMCGIMHB.GetHashCode();
		}
		if (AEKEKGGGDHF != 0)
		{
			num ^= AEKEKGGGDHF.GetHashCode();
		}
		if (IKBCFLJJHCJ != 0)
		{
			num ^= IKBCFLJJHCJ.GetHashCode();
		}
		if (OFMJHGCNJJE != 0)
		{
			num ^= OFMJHGCNJJE.GetHashCode();
		}
		if (EGCFCAEMPAC != 0)
		{
			num ^= EGCFCAEMPAC.GetHashCode();
		}
		if (ICIGOCFDMNB != 0)
		{
			num ^= ICIGOCFDMNB.GetHashCode();
		}
		if (GJPIMKCDAAM != 0)
		{
			num ^= GJPIMKCDAAM.GetHashCode();
		}
		if (CLAPJHLAAIM != 0)
		{
			num ^= CLAPJHLAAIM.GetHashCode();
		}
		if (HBJAOOLDDJG != 0)
		{
			num ^= HBJAOOLDDJG.GetHashCode();
		}
		if (LPGMLAPBDII != 0)
		{
			num ^= LPGMLAPBDII.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LNAJAEAPPEK(LNAJAEAPPEK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JILJJIIHPNB = FAGMGGJEEDO.JILJJIIHPNB;
		IOEILDFOHKK = FAGMGGJEEDO.IOEILDFOHKK;
		DNJOEILFOBP = FAGMGGJEEDO.DNJOEILFOBP;
		LACJCFIKBLP = FAGMGGJEEDO.LACJCFIKBLP;
		JKPKPMFDDBG = FAGMGGJEEDO.JKPKPMFDDBG;
		HOHEKBOBHFF = FAGMGGJEEDO.HOHEKBOBHFF;
		AFNOFGMOPHL = FAGMGGJEEDO.AFNOFGMOPHL;
		OLCBHJKGDIL = FAGMGGJEEDO.OLCBHJKGDIL;
		POMKJALIOHF = FAGMGGJEEDO.POMKJALIOHF;
		JOFJMDDDCFN = FAGMGGJEEDO.JOFJMDDDCFN;
		OKGCBPNABKK = FAGMGGJEEDO.OKGCBPNABKK;
		ONCGAAGEPDD = FAGMGGJEEDO.ONCGAAGEPDD;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNAJAEAPPEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NODGKDHCAOA != 0)
			{
				NODGKDHCAOA = FAGMGGJEEDO.NODGKDHCAOA;
			}
			if (FAGMGGJEEDO.OCMDOOKHJJB != 0)
			{
				OCMDOOKHJJB = FAGMGGJEEDO.OCMDOOKHJJB;
			}
			if (FAGMGGJEEDO.NCNKMCGIMHB != 0)
			{
				NCNKMCGIMHB = FAGMGGJEEDO.NCNKMCGIMHB;
			}
			if (FAGMGGJEEDO.AEKEKGGGDHF != 0)
			{
				AEKEKGGGDHF = FAGMGGJEEDO.AEKEKGGGDHF;
			}
			if (FAGMGGJEEDO.IKBCFLJJHCJ != 0)
			{
				IKBCFLJJHCJ = FAGMGGJEEDO.IKBCFLJJHCJ;
			}
			if (FAGMGGJEEDO.OFMJHGCNJJE != 0)
			{
				OFMJHGCNJJE = FAGMGGJEEDO.OFMJHGCNJJE;
			}
			if (FAGMGGJEEDO.EGCFCAEMPAC != 0)
			{
				EGCFCAEMPAC = FAGMGGJEEDO.EGCFCAEMPAC;
			}
			if (FAGMGGJEEDO.ICIGOCFDMNB != 0)
			{
				ICIGOCFDMNB = FAGMGGJEEDO.ICIGOCFDMNB;
			}
			if (FAGMGGJEEDO.GJPIMKCDAAM != 0)
			{
				GJPIMKCDAAM = FAGMGGJEEDO.GJPIMKCDAAM;
			}
			if (FAGMGGJEEDO.CLAPJHLAAIM != 0)
			{
				CLAPJHLAAIM = FAGMGGJEEDO.CLAPJHLAAIM;
			}
			if (FAGMGGJEEDO.HBJAOOLDDJG != 0)
			{
				HBJAOOLDDJG = FAGMGGJEEDO.HBJAOOLDDJG;
			}
			if (FAGMGGJEEDO.LPGMLAPBDII != 0)
			{
				LPGMLAPBDII = FAGMGGJEEDO.LPGMLAPBDII;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNAJAEAPPEK);
	}

	[DebuggerNonUserCode]
	public bool Equals(LNAJAEAPPEK FAGMGGJEEDO)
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
		if (NODGKDHCAOA != FAGMGGJEEDO.NODGKDHCAOA)
		{
			return false;
		}
		if (OCMDOOKHJJB != FAGMGGJEEDO.OCMDOOKHJJB)
		{
			return false;
		}
		if (NCNKMCGIMHB != FAGMGGJEEDO.NCNKMCGIMHB)
		{
			return false;
		}
		if (AEKEKGGGDHF != FAGMGGJEEDO.AEKEKGGGDHF)
		{
			return false;
		}
		if (IKBCFLJJHCJ != FAGMGGJEEDO.IKBCFLJJHCJ)
		{
			return false;
		}
		if (OFMJHGCNJJE != FAGMGGJEEDO.OFMJHGCNJJE)
		{
			return false;
		}
		if (EGCFCAEMPAC != FAGMGGJEEDO.EGCFCAEMPAC)
		{
			return false;
		}
		if (ICIGOCFDMNB != FAGMGGJEEDO.ICIGOCFDMNB)
		{
			return false;
		}
		if (GJPIMKCDAAM != FAGMGGJEEDO.GJPIMKCDAAM)
		{
			return false;
		}
		if (CLAPJHLAAIM != FAGMGGJEEDO.CLAPJHLAAIM)
		{
			return false;
		}
		if (HBJAOOLDDJG != FAGMGGJEEDO.HBJAOOLDDJG)
		{
			return false;
		}
		if (LPGMLAPBDII != FAGMGGJEEDO.LPGMLAPBDII)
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

	[DebuggerNonUserCode]
	public LNAJAEAPPEK Clone()
	{
		return new LNAJAEAPPEK(this);
	}
}
