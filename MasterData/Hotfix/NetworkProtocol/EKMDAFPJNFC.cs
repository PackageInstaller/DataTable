using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EKMDAFPJNFC : IMessage<EKMDAFPJNFC>, IMessage, IEquatable<EKMDAFPJNFC>, IDeepCloneable<EKMDAFPJNFC>, IBufferMessage
{
	private static readonly MessageParser<EKMDAFPJNFC> MMNJJHHIGGP = new MessageParser<EKMDAFPJNFC>(() => new EKMDAFPJNFC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EKMDAFPJNFC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ICMPFBFOLNH => GKHJLJCGEJG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ODFNLHLADIC => GPMFGEBBMIE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MJIKNOAJBJG => OFEFOGGIKNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MOAOKKHEJPD => IHAJDCLGLDF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ECFHAPCIIDG => LLBJGCMHGNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DJGHNDKLBGN => DPJCEFBNKIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EKMDAFPJNFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= GKHJLJCGEJG.GetHashCode();
		num ^= GPMFGEBBMIE.GetHashCode();
		num ^= OFEFOGGIKNI.GetHashCode();
		num ^= IHAJDCLGLDF.GetHashCode();
		num ^= LLBJGCMHGNB.GetHashCode();
		num ^= DPJCEFBNKIO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKMDAFPJNFC Clone()
	{
		return new EKMDAFPJNFC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				GKHJLJCGEJG.AddEntriesFrom(ref NJLELAOLJLP, ECJMJEGEDKJ);
				break;
			case 24u:
			case 26u:
				GPMFGEBBMIE.AddEntriesFrom(ref NJLELAOLJLP, BONILOAAOPC);
				break;
			case 32u:
			case 34u:
				OFEFOGGIKNI.AddEntriesFrom(ref NJLELAOLJLP, HINKIFOFLLB);
				break;
			case 40u:
			case 42u:
				IHAJDCLGLDF.AddEntriesFrom(ref NJLELAOLJLP, CFCOPAMPFAL);
				break;
			case 48u:
			case 50u:
				LLBJGCMHGNB.AddEntriesFrom(ref NJLELAOLJLP, JHBLMIFFJLP);
				break;
			case 56u:
			case 58u:
				DPJCEFBNKIO.AddEntriesFrom(ref NJLELAOLJLP, EBFJDJNKLKJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += GKHJLJCGEJG.CalculateSize(ECJMJEGEDKJ);
		num += GPMFGEBBMIE.CalculateSize(BONILOAAOPC);
		num += OFEFOGGIKNI.CalculateSize(HINKIFOFLLB);
		num += IHAJDCLGLDF.CalculateSize(CFCOPAMPFAL);
		num += LLBJGCMHGNB.CalculateSize(JHBLMIFFJLP);
		num += DPJCEFBNKIO.CalculateSize(EBFJDJNKLKJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		GKHJLJCGEJG.WriteTo(ref PIDKCNDGKEF, ECJMJEGEDKJ);
		GPMFGEBBMIE.WriteTo(ref PIDKCNDGKEF, BONILOAAOPC);
		OFEFOGGIKNI.WriteTo(ref PIDKCNDGKEF, HINKIFOFLLB);
		IHAJDCLGLDF.WriteTo(ref PIDKCNDGKEF, CFCOPAMPFAL);
		LLBJGCMHGNB.WriteTo(ref PIDKCNDGKEF, JHBLMIFFJLP);
		DPJCEFBNKIO.WriteTo(ref PIDKCNDGKEF, EBFJDJNKLKJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EKMDAFPJNFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			GKHJLJCGEJG.Add(FAGMGGJEEDO.GKHJLJCGEJG);
			GPMFGEBBMIE.Add(FAGMGGJEEDO.GPMFGEBBMIE);
			OFEFOGGIKNI.Add(FAGMGGJEEDO.OFEFOGGIKNI);
			IHAJDCLGLDF.Add(FAGMGGJEEDO.IHAJDCLGLDF);
			LLBJGCMHGNB.Add(FAGMGGJEEDO.LLBJGCMHGNB);
			DPJCEFBNKIO.Add(FAGMGGJEEDO.DPJCEFBNKIO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKMDAFPJNFC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKMDAFPJNFC(EKMDAFPJNFC FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		GKHJLJCGEJG = FAGMGGJEEDO.GKHJLJCGEJG.Clone();
		GPMFGEBBMIE = FAGMGGJEEDO.GPMFGEBBMIE.Clone();
		OFEFOGGIKNI = FAGMGGJEEDO.OFEFOGGIKNI.Clone();
		IHAJDCLGLDF = FAGMGGJEEDO.IHAJDCLGLDF.Clone();
		LLBJGCMHGNB = FAGMGGJEEDO.LLBJGCMHGNB.Clone();
		DPJCEFBNKIO = FAGMGGJEEDO.DPJCEFBNKIO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKMDAFPJNFC);
	}
}
