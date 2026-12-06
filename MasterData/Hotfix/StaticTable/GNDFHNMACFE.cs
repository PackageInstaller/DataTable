using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GNDFHNMACFE : FNJFJGIKAEC, IMessage<GNDFHNMACFE>, IMessage, IEquatable<GNDFHNMACFE>, IDeepCloneable<GNDFHNMACFE>
{
	private static readonly MessageParser<GNDFHNMACFE> MMNJJHHIGGP = new MessageParser<GNDFHNMACFE>(() => new GNDFHNMACFE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int MFBAEANNGKP = 3;

	private uint DHFJODMNLNE;

	public const int EIHOHCNDJHB = 4;

	private uint GBODOGFAFJB;

	public const int DGPKEELLJDD = 5;

	private uint LGBAFCGGLFB;

	public const int NPNGJMILLNL = 6;

	private uint DOBBPIKHNKI;

	public const int GDKHBOOJABM = 7;

	private uint AGOIOPCCHFG;

	public const int LHPKFLBLGMC = 8;

	private uint IDFJHDEDKOM;

	public const int LHJBCCHLLHB = 9;

	private uint OABFILPBLDD;

	public const int FCJDELAKHDE = 10;

	private uint MLBDNILPDKI;

	public const int NAENLGDNIPE = 11;

	private uint IPFLEIFCCHE;

	[DebuggerNonUserCode]
	public static MessageParser<GNDFHNMACFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCustomizeUnitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JBLBFFFHNML
	{
		get
		{
			return DHFJODMNLNE;
		}
		set
		{
			DHFJODMNLNE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCKHOFNNFKF
	{
		get
		{
			return GBODOGFAFJB;
		}
		set
		{
			GBODOGFAFJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLKIFCHFEGF
	{
		get
		{
			return LGBAFCGGLFB;
		}
		set
		{
			LGBAFCGGLFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBACMPFMIBK
	{
		get
		{
			return DOBBPIKHNKI;
		}
		set
		{
			DOBBPIKHNKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LLPAGCDGMIK
	{
		get
		{
			return IDFJHDEDKOM;
		}
		set
		{
			IDFJHDEDKOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGMGGKHICJH
	{
		get
		{
			return MLBDNILPDKI;
		}
		set
		{
			MLBDNILPDKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PBGDMJPOJNL
	{
		get
		{
			return IPFLEIFCCHE;
		}
		set
		{
			IPFLEIFCCHE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint NMELFILMEOH => JBLBFFFHNML;

	public uint PBCFEEFJDCB => CCKHOFNNFKF;

	public uint GLGFNHBIBNJ => NLKIFCHFEGF;

	public uint EKFNAFDCLEP => MBACMPFMIBK;

	public uint DFEOLOMNKLF => FNLEFMLEHNK;

	public uint KAMKMABBHKA => LLPAGCDGMIK;

	public uint DCNCKLOKFJM => BFNMHCFDELN;

	public uint BBOKPLCGEDH => OGMGGKHICJH;

	public uint FBIBGPDJFPE => PBGDMJPOJNL;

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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JBLBFFFHNML = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CCKHOFNNFKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NLKIFCHFEGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MBACMPFMIBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LLPAGCDGMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OGMGGKHICJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				PBGDMJPOJNL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GNDFHNMACFE FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (JBLBFFFHNML != FAGMGGJEEDO.JBLBFFFHNML)
		{
			return false;
		}
		if (CCKHOFNNFKF != FAGMGGJEEDO.CCKHOFNNFKF)
		{
			return false;
		}
		if (NLKIFCHFEGF != FAGMGGJEEDO.NLKIFCHFEGF)
		{
			return false;
		}
		if (MBACMPFMIBK != FAGMGGJEEDO.MBACMPFMIBK)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (LLPAGCDGMIK != FAGMGGJEEDO.LLPAGCDGMIK)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (OGMGGKHICJH != FAGMGGJEEDO.OGMGGKHICJH)
		{
			return false;
		}
		if (PBGDMJPOJNL != FAGMGGJEEDO.PBGDMJPOJNL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNDFHNMACFE);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GNDFHNMACFE Clone()
	{
		return new GNDFHNMACFE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (JBLBFFFHNML != 0)
		{
			num ^= JBLBFFFHNML.GetHashCode();
		}
		if (CCKHOFNNFKF != 0)
		{
			num ^= CCKHOFNNFKF.GetHashCode();
		}
		if (NLKIFCHFEGF != 0)
		{
			num ^= NLKIFCHFEGF.GetHashCode();
		}
		if (MBACMPFMIBK != 0)
		{
			num ^= MBACMPFMIBK.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (LLPAGCDGMIK != 0)
		{
			num ^= LLPAGCDGMIK.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (OGMGGKHICJH != 0)
		{
			num ^= OGMGGKHICJH.GetHashCode();
		}
		if (PBGDMJPOJNL != 0)
		{
			num ^= PBGDMJPOJNL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (JBLBFFFHNML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JBLBFFFHNML);
		}
		if (CCKHOFNNFKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CCKHOFNNFKF);
		}
		if (NLKIFCHFEGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLKIFCHFEGF);
		}
		if (MBACMPFMIBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MBACMPFMIBK);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (LLPAGCDGMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LLPAGCDGMIK);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (OGMGGKHICJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OGMGGKHICJH);
		}
		if (PBGDMJPOJNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PBGDMJPOJNL);
		}
	}

	[DebuggerNonUserCode]
	public GNDFHNMACFE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNDFHNMACFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.JBLBFFFHNML != 0)
			{
				JBLBFFFHNML = FAGMGGJEEDO.JBLBFFFHNML;
			}
			if (FAGMGGJEEDO.CCKHOFNNFKF != 0)
			{
				CCKHOFNNFKF = FAGMGGJEEDO.CCKHOFNNFKF;
			}
			if (FAGMGGJEEDO.NLKIFCHFEGF != 0)
			{
				NLKIFCHFEGF = FAGMGGJEEDO.NLKIFCHFEGF;
			}
			if (FAGMGGJEEDO.MBACMPFMIBK != 0)
			{
				MBACMPFMIBK = FAGMGGJEEDO.MBACMPFMIBK;
			}
			if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
			{
				FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
			}
			if (FAGMGGJEEDO.LLPAGCDGMIK != 0)
			{
				LLPAGCDGMIK = FAGMGGJEEDO.LLPAGCDGMIK;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.OGMGGKHICJH != 0)
			{
				OGMGGKHICJH = FAGMGGJEEDO.OGMGGKHICJH;
			}
			if (FAGMGGJEEDO.PBGDMJPOJNL != 0)
			{
				PBGDMJPOJNL = FAGMGGJEEDO.PBGDMJPOJNL;
			}
		}
	}

	[DebuggerNonUserCode]
	public GNDFHNMACFE(GNDFHNMACFE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		DHFJODMNLNE = FAGMGGJEEDO.DHFJODMNLNE;
		GBODOGFAFJB = FAGMGGJEEDO.GBODOGFAFJB;
		LGBAFCGGLFB = FAGMGGJEEDO.LGBAFCGGLFB;
		DOBBPIKHNKI = FAGMGGJEEDO.DOBBPIKHNKI;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		IDFJHDEDKOM = FAGMGGJEEDO.IDFJHDEDKOM;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		MLBDNILPDKI = FAGMGGJEEDO.MLBDNILPDKI;
		IPFLEIFCCHE = FAGMGGJEEDO.IPFLEIFCCHE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (JBLBFFFHNML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBLBFFFHNML);
		}
		if (CCKHOFNNFKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCKHOFNNFKF);
		}
		if (NLKIFCHFEGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLKIFCHFEGF);
		}
		if (MBACMPFMIBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBACMPFMIBK);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (LLPAGCDGMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLPAGCDGMIK);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (OGMGGKHICJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGMGGKHICJH);
		}
		if (PBGDMJPOJNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBGDMJPOJNL);
		}
		return num;
	}
}
