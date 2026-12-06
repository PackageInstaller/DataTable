using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KPGODAOFNGN : FNJFJGIKAEC, IMessage<KPGODAOFNGN>, IMessage, IEquatable<KPGODAOFNGN>, IDeepCloneable<KPGODAOFNGN>
{
	private static readonly MessageParser<KPGODAOFNGN> MMNJJHHIGGP = new MessageParser<KPGODAOFNGN>(() => new KPGODAOFNGN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FJANIBKDHBA = 2;

	private static readonly FieldCodec<int> JJDFBHLALIM = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> LGAFCMHCDBD = new RepeatedField<int>();

	public const int KCGCOLMJFHG = 3;

	private static readonly FieldCodec<int> OKNJFBNJLCI = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> EKDCACPMMNM = new RepeatedField<int>();

	public const int AGMJABOKMPD = 4;

	private static readonly FieldCodec<int> HBFFFPDMHFO = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> HPOOBBILFNL = new RepeatedField<int>();

	public const int PMBLGAMGKMI = 5;

	private static readonly FieldCodec<int> CMIODEPELML = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> LNBBHEJKPKL = new RepeatedField<int>();

	public const int JILMPIHPNEG = 6;

	private static readonly FieldCodec<int> EAMIKHACDMK = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> EJDHLFIOOMB = new RepeatedField<int>();

	public const int JGKDEPKAACH = 7;

	private static readonly FieldCodec<int> JJDHJODCOLM = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> JIIMIMHJLAF = new RepeatedField<int>();

	public const int MJLKMPILJLD = 8;

	private static readonly FieldCodec<int> MGFEJNCACNJ = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> ALBBIIFDEDN = new RepeatedField<int>();

	public const int FGCIJLPBOJG = 9;

	private static readonly FieldCodec<int> LGBKKOLABHL = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> BLIKFKDJGKL = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<KPGODAOFNGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneCarPropertyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> DHNANCGEEBB => LGAFCMHCDBD;

	[DebuggerNonUserCode]
	public RepeatedField<int> FDIDMMBKHOC => EKDCACPMMNM;

	[DebuggerNonUserCode]
	public RepeatedField<int> BOLNHJPCGLC => HPOOBBILFNL;

	[DebuggerNonUserCode]
	public RepeatedField<int> KKIHJCGCCBK => LNBBHEJKPKL;

	[DebuggerNonUserCode]
	public RepeatedField<int> OPAGPJNHFGA => EJDHLFIOOMB;

	[DebuggerNonUserCode]
	public RepeatedField<int> IKOBINILCFJ => JIIMIMHJLAF;

	[DebuggerNonUserCode]
	public RepeatedField<int> JJMFGOAMOHM => ALBBIIFDEDN;

	[DebuggerNonUserCode]
	public RepeatedField<int> GPPAHFPDDNJ => BLIKFKDJGKL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<int> GIONMELELNH => DHNANCGEEBB;

	public RepeatedField<int> AMCKGILHHPM => FDIDMMBKHOC;

	public RepeatedField<int> FEPEPHPEMFG => BOLNHJPCGLC;

	public RepeatedField<int> LMJECAOIHJO => KKIHJCGCCBK;

	public RepeatedField<int> CKBCBEBHFEM => OPAGPJNHFGA;

	public RepeatedField<int> NLBFPKKMHED => IKOBINILCFJ;

	public RepeatedField<int> KHEACKNJHBN => JJMFGOAMOHM;

	public RepeatedField<int> FKHCGEFNJHC => GPPAHFPDDNJ;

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
				LGAFCMHCDBD.AddEntriesFrom(NJLELAOLJLP, JJDFBHLALIM);
				break;
			case 24u:
			case 26u:
				EKDCACPMMNM.AddEntriesFrom(NJLELAOLJLP, OKNJFBNJLCI);
				break;
			case 32u:
			case 34u:
				HPOOBBILFNL.AddEntriesFrom(NJLELAOLJLP, HBFFFPDMHFO);
				break;
			case 40u:
			case 42u:
				LNBBHEJKPKL.AddEntriesFrom(NJLELAOLJLP, CMIODEPELML);
				break;
			case 48u:
			case 50u:
				EJDHLFIOOMB.AddEntriesFrom(NJLELAOLJLP, EAMIKHACDMK);
				break;
			case 56u:
			case 58u:
				JIIMIMHJLAF.AddEntriesFrom(NJLELAOLJLP, JJDHJODCOLM);
				break;
			case 64u:
			case 66u:
				ALBBIIFDEDN.AddEntriesFrom(NJLELAOLJLP, MGFEJNCACNJ);
				break;
			case 72u:
			case 74u:
				BLIKFKDJGKL.AddEntriesFrom(NJLELAOLJLP, LGBKKOLABHL);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KPGODAOFNGN Clone()
	{
		return new KPGODAOFNGN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPGODAOFNGN);
	}

	[DebuggerNonUserCode]
	public bool Equals(KPGODAOFNGN FAGMGGJEEDO)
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
		if (!LGAFCMHCDBD.Equals(FAGMGGJEEDO.LGAFCMHCDBD))
		{
			return false;
		}
		if (!EKDCACPMMNM.Equals(FAGMGGJEEDO.EKDCACPMMNM))
		{
			return false;
		}
		if (!HPOOBBILFNL.Equals(FAGMGGJEEDO.HPOOBBILFNL))
		{
			return false;
		}
		if (!LNBBHEJKPKL.Equals(FAGMGGJEEDO.LNBBHEJKPKL))
		{
			return false;
		}
		if (!EJDHLFIOOMB.Equals(FAGMGGJEEDO.EJDHLFIOOMB))
		{
			return false;
		}
		if (!JIIMIMHJLAF.Equals(FAGMGGJEEDO.JIIMIMHJLAF))
		{
			return false;
		}
		if (!ALBBIIFDEDN.Equals(FAGMGGJEEDO.ALBBIIFDEDN))
		{
			return false;
		}
		if (!BLIKFKDJGKL.Equals(FAGMGGJEEDO.BLIKFKDJGKL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KPGODAOFNGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			LGAFCMHCDBD.Add(FAGMGGJEEDO.LGAFCMHCDBD);
			EKDCACPMMNM.Add(FAGMGGJEEDO.EKDCACPMMNM);
			HPOOBBILFNL.Add(FAGMGGJEEDO.HPOOBBILFNL);
			LNBBHEJKPKL.Add(FAGMGGJEEDO.LNBBHEJKPKL);
			EJDHLFIOOMB.Add(FAGMGGJEEDO.EJDHLFIOOMB);
			JIIMIMHJLAF.Add(FAGMGGJEEDO.JIIMIMHJLAF);
			ALBBIIFDEDN.Add(FAGMGGJEEDO.ALBBIIFDEDN);
			BLIKFKDJGKL.Add(FAGMGGJEEDO.BLIKFKDJGKL);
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
		LGAFCMHCDBD.WriteTo(PIDKCNDGKEF, JJDFBHLALIM);
		EKDCACPMMNM.WriteTo(PIDKCNDGKEF, OKNJFBNJLCI);
		HPOOBBILFNL.WriteTo(PIDKCNDGKEF, HBFFFPDMHFO);
		LNBBHEJKPKL.WriteTo(PIDKCNDGKEF, CMIODEPELML);
		EJDHLFIOOMB.WriteTo(PIDKCNDGKEF, EAMIKHACDMK);
		JIIMIMHJLAF.WriteTo(PIDKCNDGKEF, JJDHJODCOLM);
		ALBBIIFDEDN.WriteTo(PIDKCNDGKEF, MGFEJNCACNJ);
		BLIKFKDJGKL.WriteTo(PIDKCNDGKEF, LGBKKOLABHL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= LGAFCMHCDBD.GetHashCode();
		num ^= EKDCACPMMNM.GetHashCode();
		num ^= HPOOBBILFNL.GetHashCode();
		num ^= LNBBHEJKPKL.GetHashCode();
		num ^= EJDHLFIOOMB.GetHashCode();
		num ^= JIIMIMHJLAF.GetHashCode();
		num ^= ALBBIIFDEDN.GetHashCode();
		return num ^ BLIKFKDJGKL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KPGODAOFNGN()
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
		num += LGAFCMHCDBD.CalculateSize(JJDFBHLALIM);
		num += EKDCACPMMNM.CalculateSize(OKNJFBNJLCI);
		num += HPOOBBILFNL.CalculateSize(HBFFFPDMHFO);
		num += LNBBHEJKPKL.CalculateSize(CMIODEPELML);
		num += EJDHLFIOOMB.CalculateSize(EAMIKHACDMK);
		num += JIIMIMHJLAF.CalculateSize(JJDHJODCOLM);
		num += ALBBIIFDEDN.CalculateSize(MGFEJNCACNJ);
		return num + BLIKFKDJGKL.CalculateSize(LGBKKOLABHL);
	}

	[DebuggerNonUserCode]
	public KPGODAOFNGN(KPGODAOFNGN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LGAFCMHCDBD = FAGMGGJEEDO.LGAFCMHCDBD.Clone();
		EKDCACPMMNM = FAGMGGJEEDO.EKDCACPMMNM.Clone();
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL.Clone();
		LNBBHEJKPKL = FAGMGGJEEDO.LNBBHEJKPKL.Clone();
		EJDHLFIOOMB = FAGMGGJEEDO.EJDHLFIOOMB.Clone();
		JIIMIMHJLAF = FAGMGGJEEDO.JIIMIMHJLAF.Clone();
		ALBBIIFDEDN = FAGMGGJEEDO.ALBBIIFDEDN.Clone();
		BLIKFKDJGKL = FAGMGGJEEDO.BLIKFKDJGKL.Clone();
	}
}
