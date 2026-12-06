using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NFGJMEPCAGM : IMessage<NFGJMEPCAGM>, IMessage, IEquatable<NFGJMEPCAGM>, IDeepCloneable<NFGJMEPCAGM>, IBufferMessage
{
	private static readonly MessageParser<NFGJMEPCAGM> MMNJJHHIGGP = new MessageParser<NFGJMEPCAGM>(() => new NFGJMEPCAGM());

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

	public const int LMGFBKPENFB = 5;

	private static readonly FieldCodec<uint> KKHGENEHIHA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> JJFAPLAPDJE = new RepeatedField<uint>();

	public const int MAKJJGDPHFK = 6;

	private static readonly FieldCodec<uint> DLKBOFLBJGN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> PKCAFJPJOIM = new RepeatedField<uint>();

	public const int NMKOGHOCEHL = 7;

	private static readonly FieldCodec<uint> EBFJDJNKLKJ = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> DPJCEFBNKIO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NFGJMEPCAGM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ICMPFBFOLNH => GKHJLJCGEJG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ODFNLHLADIC => GPMFGEBBMIE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MJIKNOAJBJG => OFEFOGGIKNI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NCHOHCGGHAG => JJFAPLAPDJE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EPKEIMIIKMN => PKCAFJPJOIM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DJGHNDKLBGN => DPJCEFBNKIO;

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
		num ^= JJFAPLAPDJE.GetHashCode();
		num ^= PKCAFJPJOIM.GetHashCode();
		num ^= DPJCEFBNKIO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFGJMEPCAGM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFGJMEPCAGM Clone()
	{
		return new NFGJMEPCAGM(this);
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
		JJFAPLAPDJE.WriteTo(ref PIDKCNDGKEF, KKHGENEHIHA);
		PKCAFJPJOIM.WriteTo(ref PIDKCNDGKEF, DLKBOFLBJGN);
		DPJCEFBNKIO.WriteTo(ref PIDKCNDGKEF, EBFJDJNKLKJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NFGJMEPCAGM FAGMGGJEEDO)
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
		if (!JJFAPLAPDJE.Equals(FAGMGGJEEDO.JJFAPLAPDJE))
		{
			return false;
		}
		if (!PKCAFJPJOIM.Equals(FAGMGGJEEDO.PKCAFJPJOIM))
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFGJMEPCAGM(NFGJMEPCAGM FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		GKHJLJCGEJG = FAGMGGJEEDO.GKHJLJCGEJG.Clone();
		GPMFGEBBMIE = FAGMGGJEEDO.GPMFGEBBMIE.Clone();
		OFEFOGGIKNI = FAGMGGJEEDO.OFEFOGGIKNI.Clone();
		JJFAPLAPDJE = FAGMGGJEEDO.JJFAPLAPDJE.Clone();
		PKCAFJPJOIM = FAGMGGJEEDO.PKCAFJPJOIM.Clone();
		DPJCEFBNKIO = FAGMGGJEEDO.DPJCEFBNKIO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NFGJMEPCAGM FAGMGGJEEDO)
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
			JJFAPLAPDJE.Add(FAGMGGJEEDO.JJFAPLAPDJE);
			PKCAFJPJOIM.Add(FAGMGGJEEDO.PKCAFJPJOIM);
			DPJCEFBNKIO.Add(FAGMGGJEEDO.DPJCEFBNKIO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFGJMEPCAGM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		num += JJFAPLAPDJE.CalculateSize(KKHGENEHIHA);
		num += PKCAFJPJOIM.CalculateSize(DLKBOFLBJGN);
		num += DPJCEFBNKIO.CalculateSize(EBFJDJNKLKJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				JJFAPLAPDJE.AddEntriesFrom(ref NJLELAOLJLP, KKHGENEHIHA);
				break;
			case 48u:
			case 50u:
				PKCAFJPJOIM.AddEntriesFrom(ref NJLELAOLJLP, DLKBOFLBJGN);
				break;
			case 56u:
			case 58u:
				DPJCEFBNKIO.AddEntriesFrom(ref NJLELAOLJLP, EBFJDJNKLKJ);
				break;
			}
		}
	}
}
