using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKEDHCHFELN : FNJFJGIKAEC, IMessage<MKEDHCHFELN>, IMessage, IEquatable<MKEDHCHFELN>, IDeepCloneable<MKEDHCHFELN>
{
	private static readonly MessageParser<MKEDHCHFELN> MMNJJHHIGGP = new MessageParser<MKEDHCHFELN>(() => new MKEDHCHFELN());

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

	[DebuggerNonUserCode]
	public static MessageParser<MKEDHCHFELN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzCarModeReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> CANAPEBJCLG => ICMPFBFOLNH;

	public RepeatedField<uint> DLDOEMBLAMD => ODFNLHLADIC;

	public RepeatedField<uint> ECGHCMKBNAP => MJIKNOAJBJG;

	public RepeatedField<uint> PEOMDIHIEGP => MOAOKKHEJPD;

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
		GKHJLJCGEJG.WriteTo(PIDKCNDGKEF, ECJMJEGEDKJ);
		GPMFGEBBMIE.WriteTo(PIDKCNDGKEF, BONILOAAOPC);
		OFEFOGGIKNI.WriteTo(PIDKCNDGKEF, HINKIFOFLLB);
		IHAJDCLGLDF.WriteTo(PIDKCNDGKEF, CFCOPAMPFAL);
	}

	[DebuggerNonUserCode]
	public MKEDHCHFELN(MKEDHCHFELN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GKHJLJCGEJG = FAGMGGJEEDO.GKHJLJCGEJG.Clone();
		GPMFGEBBMIE = FAGMGGJEEDO.GPMFGEBBMIE.Clone();
		OFEFOGGIKNI = FAGMGGJEEDO.OFEFOGGIKNI.Clone();
		IHAJDCLGLDF = FAGMGGJEEDO.IHAJDCLGLDF.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKEDHCHFELN FAGMGGJEEDO)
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
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKEDHCHFELN);
	}

	[DebuggerNonUserCode]
	public bool Equals(MKEDHCHFELN FAGMGGJEEDO)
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
		return true;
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
		return num + IHAJDCLGLDF.CalculateSize(CFCOPAMPFAL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MKEDHCHFELN Clone()
	{
		return new MKEDHCHFELN(this);
	}

	[DebuggerNonUserCode]
	public MKEDHCHFELN()
	{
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
		return num ^ IHAJDCLGLDF.GetHashCode();
	}
}
