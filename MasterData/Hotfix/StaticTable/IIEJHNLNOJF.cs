using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IIEJHNLNOJF : FNJFJGIKAEC, IMessage<IIEJHNLNOJF>, IMessage, IEquatable<IIEJHNLNOJF>, IDeepCloneable<IIEJHNLNOJF>
{
	private static readonly MessageParser<IIEJHNLNOJF> MMNJJHHIGGP = new MessageParser<IIEJHNLNOJF>(() => new IIEJHNLNOJF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BCCCNNDHBPN = 2;

	private static readonly FieldCodec<uint> ECJMJEGEDKJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GKHJLJCGEJG = new RepeatedField<uint>();

	public const int JDGNAHCIKDH = 3;

	private static readonly FieldCodec<uint> BONILOAAOPC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GPMFGEBBMIE = new RepeatedField<uint>();

	public const int AHICDACKGHJ = 4;

	private static readonly FieldCodec<uint> HINKIFOFLLB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OFEFOGGIKNI = new RepeatedField<uint>();

	public const int AIINEOEONPC = 5;

	private static readonly FieldCodec<uint> CFCOPAMPFAL = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IHAJDCLGLDF = new RepeatedField<uint>();

	public const int IOACPGGBLHF = 6;

	private static readonly FieldCodec<uint> JHBLMIFFJLP = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LLBJGCMHGNB = new RepeatedField<uint>();

	public const int NMKOGHOCEHL = 7;

	private static readonly FieldCodec<uint> EBFJDJNKLKJ = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> DPJCEFBNKIO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IIEJHNLNOJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzQuestModeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> ICMPFBFOLNH => GKHJLJCGEJG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ODFNLHLADIC => GPMFGEBBMIE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MJIKNOAJBJG => OFEFOGGIKNI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MOAOKKHEJPD => IHAJDCLGLDF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ECFHAPCIIDG => LLBJGCMHGNB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DJGHNDKLBGN => DPJCEFBNKIO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> CANAPEBJCLG => ICMPFBFOLNH;

	public RepeatedField<uint> DLDOEMBLAMD => ODFNLHLADIC;

	public RepeatedField<uint> ECGHCMKBNAP => MJIKNOAJBJG;

	public RepeatedField<uint> PEOMDIHIEGP => MOAOKKHEJPD;

	public RepeatedField<uint> PGCNANBKCEM => ECFHAPCIIDG;

	public RepeatedField<uint> LDFHMONBDLF => DJGHNDKLBGN;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IIEJHNLNOJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			GKHJLJCGEJG.Add(FAGMGGJEEDO.GKHJLJCGEJG);
			GPMFGEBBMIE.Add(FAGMGGJEEDO.GPMFGEBBMIE);
			OFEFOGGIKNI.Add(FAGMGGJEEDO.OFEFOGGIKNI);
			IHAJDCLGLDF.Add(FAGMGGJEEDO.IHAJDCLGLDF);
			LLBJGCMHGNB.Add(FAGMGGJEEDO.LLBJGCMHGNB);
			DPJCEFBNKIO.Add(FAGMGGJEEDO.DPJCEFBNKIO);
		}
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
				GKHJLJCGEJG.AddEntriesFrom(NJLELAOLJLP, ECJMJEGEDKJ);
				break;
			case 24u:
			case 26u:
				GPMFGEBBMIE.AddEntriesFrom(NJLELAOLJLP, BONILOAAOPC);
				break;
			case 32u:
			case 34u:
				OFEFOGGIKNI.AddEntriesFrom(NJLELAOLJLP, HINKIFOFLLB);
				break;
			case 40u:
			case 42u:
				IHAJDCLGLDF.AddEntriesFrom(NJLELAOLJLP, CFCOPAMPFAL);
				break;
			case 48u:
			case 50u:
				LLBJGCMHGNB.AddEntriesFrom(NJLELAOLJLP, JHBLMIFFJLP);
				break;
			case 56u:
			case 58u:
				DPJCEFBNKIO.AddEntriesFrom(NJLELAOLJLP, EBFJDJNKLKJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IIEJHNLNOJF);
	}

	[DebuggerNonUserCode]
	public IIEJHNLNOJF Clone()
	{
		return new IIEJHNLNOJF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GKHJLJCGEJG.WriteTo(PIDKCNDGKEF, ECJMJEGEDKJ);
		GPMFGEBBMIE.WriteTo(PIDKCNDGKEF, BONILOAAOPC);
		OFEFOGGIKNI.WriteTo(PIDKCNDGKEF, HINKIFOFLLB);
		IHAJDCLGLDF.WriteTo(PIDKCNDGKEF, CFCOPAMPFAL);
		LLBJGCMHGNB.WriteTo(PIDKCNDGKEF, JHBLMIFFJLP);
		DPJCEFBNKIO.WriteTo(PIDKCNDGKEF, EBFJDJNKLKJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += GKHJLJCGEJG.CalculateSize(ECJMJEGEDKJ);
		num += GPMFGEBBMIE.CalculateSize(BONILOAAOPC);
		num += OFEFOGGIKNI.CalculateSize(HINKIFOFLLB);
		num += IHAJDCLGLDF.CalculateSize(CFCOPAMPFAL);
		num += LLBJGCMHGNB.CalculateSize(JHBLMIFFJLP);
		return num + DPJCEFBNKIO.CalculateSize(EBFJDJNKLKJ);
	}

	[DebuggerNonUserCode]
	public IIEJHNLNOJF(IIEJHNLNOJF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GKHJLJCGEJG = FAGMGGJEEDO.GKHJLJCGEJG.Clone();
		GPMFGEBBMIE = FAGMGGJEEDO.GPMFGEBBMIE.Clone();
		OFEFOGGIKNI = FAGMGGJEEDO.OFEFOGGIKNI.Clone();
		IHAJDCLGLDF = FAGMGGJEEDO.IHAJDCLGLDF.Clone();
		LLBJGCMHGNB = FAGMGGJEEDO.LLBJGCMHGNB.Clone();
		DPJCEFBNKIO = FAGMGGJEEDO.DPJCEFBNKIO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= GKHJLJCGEJG.GetHashCode();
		num ^= GPMFGEBBMIE.GetHashCode();
		num ^= OFEFOGGIKNI.GetHashCode();
		num ^= IHAJDCLGLDF.GetHashCode();
		num ^= LLBJGCMHGNB.GetHashCode();
		return num ^ DPJCEFBNKIO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IIEJHNLNOJF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IIEJHNLNOJF FAGMGGJEEDO)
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
		if (!GKHJLJCGEJG.Equals(FAGMGGJEEDO.GKHJLJCGEJG))
		{
			return false;
		}
		if (!GPMFGEBBMIE.Equals(FAGMGGJEEDO.GPMFGEBBMIE))
		{
			return false;
		}
		if (!OFEFOGGIKNI.Equals(FAGMGGJEEDO.OFEFOGGIKNI))
		{
			return false;
		}
		if (!IHAJDCLGLDF.Equals(FAGMGGJEEDO.IHAJDCLGLDF))
		{
			return false;
		}
		if (!LLBJGCMHGNB.Equals(FAGMGGJEEDO.LLBJGCMHGNB))
		{
			return false;
		}
		if (!DPJCEFBNKIO.Equals(FAGMGGJEEDO.DPJCEFBNKIO))
		{
			return false;
		}
		return true;
	}
}
