using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DCNFPICEGED : IMessage<DCNFPICEGED>, IMessage, IEquatable<DCNFPICEGED>, IDeepCloneable<DCNFPICEGED>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DCNFPICEGED> MMNJJHHIGGP = new MessageParser<DCNFPICEGED>(() => new DCNFPICEGED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KBCJEHBLHAK = 1;

	private uint DKDKIKMKAJP;

	public const int HNPGJLBJCIO = 2;

	private double FDFLNENFINM;

	public const int FPPCAPELEKH = 3;

	private uint LCNDKKKNKNI;

	public const int MHBPLCCONHF = 4;

	private static readonly FieldCodec<uint> GNJGNLMEAFC = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KLIFCMKELIA = new RepeatedField<uint>();

	public const int LMLMHCAMCGN = 5;

	private ulong INPIICKJEJN;

	public const int KGDGINNCFKO = 6;

	private uint DFBOOPMHEOA;

	public const int OKCEFEFAJHM = 7;

	private uint HJIJHLMCOFG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DCNFPICEGED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MHLBFDCIHJG
	{
		get
		{
			return DKDKIKMKAJP;
		}
		set
		{
			DKDKIKMKAJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public double FDGIKCFGPLB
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JEKFBHGMKAB
	{
		get
		{
			return LCNDKKKNKNI;
		}
		set
		{
			LCNDKKKNKNI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NHDHNPMPDPB => KLIFCMKELIA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AEOFEGLOJEC
	{
		get
		{
			return INPIICKJEJN;
		}
		set
		{
			INPIICKJEJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IDJKLDNOAAA
	{
		get
		{
			return DFBOOPMHEOA;
		}
		set
		{
			DFBOOPMHEOA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HGBCGAFFGLN
	{
		get
		{
			return HJIJHLMCOFG;
		}
		set
		{
			HJIJHLMCOFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MHLBFDCIHJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHLBFDCIHJG);
		}
		if (FDGIKCFGPLB != 0.0)
		{
			num += 9;
		}
		if (JEKFBHGMKAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEKFBHGMKAB);
		}
		num += KLIFCMKELIA.CalculateSize(GNJGNLMEAFC);
		if (AEOFEGLOJEC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AEOFEGLOJEC);
		}
		if (IDJKLDNOAAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDJKLDNOAAA);
		}
		if (HGBCGAFFGLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGBCGAFFGLN);
		}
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
				MHLBFDCIHJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 17u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadDouble();
				break;
			case 24u:
				JEKFBHGMKAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				KLIFCMKELIA.AddEntriesFrom(ref NJLELAOLJLP, GNJGNLMEAFC);
				break;
			case 40u:
				AEOFEGLOJEC = NJLELAOLJLP.ReadUInt64();
				break;
			case 48u:
				IDJKLDNOAAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HGBCGAFFGLN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MHLBFDCIHJG != 0)
		{
			num ^= MHLBFDCIHJG.GetHashCode();
		}
		if (FDGIKCFGPLB != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FDGIKCFGPLB);
		}
		if (JEKFBHGMKAB != 0)
		{
			num ^= JEKFBHGMKAB.GetHashCode();
		}
		num ^= KLIFCMKELIA.GetHashCode();
		if (AEOFEGLOJEC != 0L)
		{
			num ^= AEOFEGLOJEC.GetHashCode();
		}
		if (IDJKLDNOAAA != 0)
		{
			num ^= IDJKLDNOAAA.GetHashCode();
		}
		if (HGBCGAFFGLN != 0)
		{
			num ^= HGBCGAFFGLN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MHLBFDCIHJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MHLBFDCIHJG);
		}
		if (FDGIKCFGPLB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(FDGIKCFGPLB);
		}
		if (JEKFBHGMKAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JEKFBHGMKAB);
		}
		KLIFCMKELIA.WriteTo(ref PIDKCNDGKEF, GNJGNLMEAFC);
		if (AEOFEGLOJEC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(AEOFEGLOJEC);
		}
		if (IDJKLDNOAAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IDJKLDNOAAA);
		}
		if (HGBCGAFFGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HGBCGAFFGLN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DCNFPICEGED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MHLBFDCIHJG != FAGMGGJEEDO.MHLBFDCIHJG)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FDGIKCFGPLB, FAGMGGJEEDO.FDGIKCFGPLB))
		{
			return false;
		}
		if (JEKFBHGMKAB != FAGMGGJEEDO.JEKFBHGMKAB)
		{
			return false;
		}
		if (!KLIFCMKELIA.Equals(FAGMGGJEEDO.KLIFCMKELIA))
		{
			return false;
		}
		if (AEOFEGLOJEC != FAGMGGJEEDO.AEOFEGLOJEC)
		{
			return false;
		}
		if (IDJKLDNOAAA != FAGMGGJEEDO.IDJKLDNOAAA)
		{
			return false;
		}
		if (HGBCGAFFGLN != FAGMGGJEEDO.HGBCGAFFGLN)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DCNFPICEGED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MHLBFDCIHJG != 0)
			{
				MHLBFDCIHJG = FAGMGGJEEDO.MHLBFDCIHJG;
			}
			if (FAGMGGJEEDO.FDGIKCFGPLB != 0.0)
			{
				FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
			}
			if (FAGMGGJEEDO.JEKFBHGMKAB != 0)
			{
				JEKFBHGMKAB = FAGMGGJEEDO.JEKFBHGMKAB;
			}
			KLIFCMKELIA.Add(FAGMGGJEEDO.KLIFCMKELIA);
			if (FAGMGGJEEDO.AEOFEGLOJEC != 0L)
			{
				AEOFEGLOJEC = FAGMGGJEEDO.AEOFEGLOJEC;
			}
			if (FAGMGGJEEDO.IDJKLDNOAAA != 0)
			{
				IDJKLDNOAAA = FAGMGGJEEDO.IDJKLDNOAAA;
			}
			if (FAGMGGJEEDO.HGBCGAFFGLN != 0)
			{
				HGBCGAFFGLN = FAGMGGJEEDO.HGBCGAFFGLN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DCNFPICEGED Clone()
	{
		return new DCNFPICEGED(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCNFPICEGED(DCNFPICEGED FAGMGGJEEDO)
		: this()
	{
		DKDKIKMKAJP = FAGMGGJEEDO.DKDKIKMKAJP;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
		LCNDKKKNKNI = FAGMGGJEEDO.LCNDKKKNKNI;
		KLIFCMKELIA = FAGMGGJEEDO.KLIFCMKELIA.Clone();
		INPIICKJEJN = FAGMGGJEEDO.INPIICKJEJN;
		DFBOOPMHEOA = FAGMGGJEEDO.DFBOOPMHEOA;
		HJIJHLMCOFG = FAGMGGJEEDO.HJIJHLMCOFG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCNFPICEGED()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCNFPICEGED);
	}

	public uint KGGCAEPMFHB()
	{
		return 10502u;
	}
}
