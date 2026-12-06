using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPBEDGODLJI : FNJFJGIKAEC, IMessage<PPBEDGODLJI>, IMessage, IEquatable<PPBEDGODLJI>, IDeepCloneable<PPBEDGODLJI>
{
	private static readonly MessageParser<PPBEDGODLJI> MMNJJHHIGGP = new MessageParser<PPBEDGODLJI>(() => new PPBEDGODLJI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int PPCBEEAOIHO = 3;

	private static readonly FieldCodec<uint> NHKPFBCOPFE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EPDBLNGFMCC = new RepeatedField<uint>();

	public const int GPHOFBMIKNL = 4;

	private static readonly FieldCodec<uint> MOJDJCEAICJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> IOLLFNAFPKL = new RepeatedField<uint>();

	public const int MPHHNBNKNNL = 5;

	private static readonly FieldCodec<uint> AMIMDMFAIJL = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> GKLIEFMHKKM = new RepeatedField<uint>();

	public const int MIOALBIOFPE = 6;

	private static readonly FieldCodec<uint> OALPIDDBJIH = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> BJLFAGPBCDD = new RepeatedField<uint>();

	public const int FKAJBNMIJID = 7;

	private static readonly FieldCodec<uint> NKEDNKGACPH = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> BCJPMEAFPNO = new RepeatedField<uint>();

	public const int KNCLEEMJGKM = 8;

	private static readonly FieldCodec<uint> CPEEKCCJJHO = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> DEIMCKKIPCN = new RepeatedField<uint>();

	public const int DNIHEBIGOPJ = 9;

	private static readonly FieldCodec<uint> OCCDNGODIKK = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> KNFEAGKOHAG = new RepeatedField<uint>();

	public const int HOHHEEBIEDD = 10;

	private static readonly FieldCodec<uint> MCBONHOOFOF = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> MACNOGLFJPI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PPBEDGODLJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleTowerReplaceSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PCMOEOAENIC => EPDBLNGFMCC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KEBODBMDLFK => IOLLFNAFPKL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MIMIHPJGACP => GKLIEFMHKKM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DNFIFHIEFFA => BJLFAGPBCDD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLEHEMFCOHD => BCJPMEAFPNO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NEFAOBDAPAA => DEIMCKKIPCN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MMOBDAIDCGK => KNFEAGKOHAG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PLKKBPIIGJG => MACNOGLFJPI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public RepeatedField<uint> CBBBOANKEJM => PCMOEOAENIC;

	public RepeatedField<uint> BMELCJGLLJJ => KEBODBMDLFK;

	public RepeatedField<uint> BOMHCDPMJLP => MIMIHPJGACP;

	public RepeatedField<uint> BLINAFAIFGH => DNFIFHIEFFA;

	public RepeatedField<uint> INACFAIKMOG => BLEHEMFCOHD;

	public RepeatedField<uint> PLNOIHCLDIL => NEFAOBDAPAA;

	public RepeatedField<uint> NAGELPLIGDI => MMOBDAIDCGK;

	public RepeatedField<uint> FAHOCGENOMC => PLKKBPIIGJG;

	[DebuggerNonUserCode]
	public bool Equals(PPBEDGODLJI FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!EPDBLNGFMCC.Equals(FAGMGGJEEDO.EPDBLNGFMCC))
		{
			return false;
		}
		if (!IOLLFNAFPKL.Equals(FAGMGGJEEDO.IOLLFNAFPKL))
		{
			return false;
		}
		if (!GKLIEFMHKKM.Equals(FAGMGGJEEDO.GKLIEFMHKKM))
		{
			return false;
		}
		if (!BJLFAGPBCDD.Equals(FAGMGGJEEDO.BJLFAGPBCDD))
		{
			return false;
		}
		if (!BCJPMEAFPNO.Equals(FAGMGGJEEDO.BCJPMEAFPNO))
		{
			return false;
		}
		if (!DEIMCKKIPCN.Equals(FAGMGGJEEDO.DEIMCKKIPCN))
		{
			return false;
		}
		if (!KNFEAGKOHAG.Equals(FAGMGGJEEDO.KNFEAGKOHAG))
		{
			return false;
		}
		if (!MACNOGLFJPI.Equals(FAGMGGJEEDO.MACNOGLFJPI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPBEDGODLJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			EPDBLNGFMCC.Add(FAGMGGJEEDO.EPDBLNGFMCC);
			IOLLFNAFPKL.Add(FAGMGGJEEDO.IOLLFNAFPKL);
			GKLIEFMHKKM.Add(FAGMGGJEEDO.GKLIEFMHKKM);
			BJLFAGPBCDD.Add(FAGMGGJEEDO.BJLFAGPBCDD);
			BCJPMEAFPNO.Add(FAGMGGJEEDO.BCJPMEAFPNO);
			DEIMCKKIPCN.Add(FAGMGGJEEDO.DEIMCKKIPCN);
			KNFEAGKOHAG.Add(FAGMGGJEEDO.KNFEAGKOHAG);
			MACNOGLFJPI.Add(FAGMGGJEEDO.MACNOGLFJPI);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPBEDGODLJI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += EPDBLNGFMCC.CalculateSize(NHKPFBCOPFE);
		num += IOLLFNAFPKL.CalculateSize(MOJDJCEAICJ);
		num += GKLIEFMHKKM.CalculateSize(AMIMDMFAIJL);
		num += BJLFAGPBCDD.CalculateSize(OALPIDDBJIH);
		num += BCJPMEAFPNO.CalculateSize(NKEDNKGACPH);
		num += DEIMCKKIPCN.CalculateSize(CPEEKCCJJHO);
		num += KNFEAGKOHAG.CalculateSize(OCCDNGODIKK);
		return num + MACNOGLFJPI.CalculateSize(MCBONHOOFOF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= EPDBLNGFMCC.GetHashCode();
		num ^= IOLLFNAFPKL.GetHashCode();
		num ^= GKLIEFMHKKM.GetHashCode();
		num ^= BJLFAGPBCDD.GetHashCode();
		num ^= BCJPMEAFPNO.GetHashCode();
		num ^= DEIMCKKIPCN.GetHashCode();
		num ^= KNFEAGKOHAG.GetHashCode();
		return num ^ MACNOGLFJPI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PPBEDGODLJI(PPBEDGODLJI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		EPDBLNGFMCC = FAGMGGJEEDO.EPDBLNGFMCC.Clone();
		IOLLFNAFPKL = FAGMGGJEEDO.IOLLFNAFPKL.Clone();
		GKLIEFMHKKM = FAGMGGJEEDO.GKLIEFMHKKM.Clone();
		BJLFAGPBCDD = FAGMGGJEEDO.BJLFAGPBCDD.Clone();
		BCJPMEAFPNO = FAGMGGJEEDO.BCJPMEAFPNO.Clone();
		DEIMCKKIPCN = FAGMGGJEEDO.DEIMCKKIPCN.Clone();
		KNFEAGKOHAG = FAGMGGJEEDO.KNFEAGKOHAG.Clone();
		MACNOGLFJPI = FAGMGGJEEDO.MACNOGLFJPI.Clone();
	}

	[DebuggerNonUserCode]
	public PPBEDGODLJI()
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				EPDBLNGFMCC.AddEntriesFrom(NJLELAOLJLP, NHKPFBCOPFE);
				break;
			case 32u:
			case 34u:
				IOLLFNAFPKL.AddEntriesFrom(NJLELAOLJLP, MOJDJCEAICJ);
				break;
			case 40u:
			case 42u:
				GKLIEFMHKKM.AddEntriesFrom(NJLELAOLJLP, AMIMDMFAIJL);
				break;
			case 48u:
			case 50u:
				BJLFAGPBCDD.AddEntriesFrom(NJLELAOLJLP, OALPIDDBJIH);
				break;
			case 56u:
			case 58u:
				BCJPMEAFPNO.AddEntriesFrom(NJLELAOLJLP, NKEDNKGACPH);
				break;
			case 64u:
			case 66u:
				DEIMCKKIPCN.AddEntriesFrom(NJLELAOLJLP, CPEEKCCJJHO);
				break;
			case 72u:
			case 74u:
				KNFEAGKOHAG.AddEntriesFrom(NJLELAOLJLP, OCCDNGODIKK);
				break;
			case 80u:
			case 82u:
				MACNOGLFJPI.AddEntriesFrom(NJLELAOLJLP, MCBONHOOFOF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PPBEDGODLJI Clone()
	{
		return new PPBEDGODLJI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		EPDBLNGFMCC.WriteTo(PIDKCNDGKEF, NHKPFBCOPFE);
		IOLLFNAFPKL.WriteTo(PIDKCNDGKEF, MOJDJCEAICJ);
		GKLIEFMHKKM.WriteTo(PIDKCNDGKEF, AMIMDMFAIJL);
		BJLFAGPBCDD.WriteTo(PIDKCNDGKEF, OALPIDDBJIH);
		BCJPMEAFPNO.WriteTo(PIDKCNDGKEF, NKEDNKGACPH);
		DEIMCKKIPCN.WriteTo(PIDKCNDGKEF, CPEEKCCJJHO);
		KNFEAGKOHAG.WriteTo(PIDKCNDGKEF, OCCDNGODIKK);
		MACNOGLFJPI.WriteTo(PIDKCNDGKEF, MCBONHOOFOF);
	}
}
