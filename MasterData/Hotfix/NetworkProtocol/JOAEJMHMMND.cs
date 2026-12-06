using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOAEJMHMMND : IMessage<JOAEJMHMMND>, IMessage, IEquatable<JOAEJMHMMND>, IDeepCloneable<JOAEJMHMMND>, IBufferMessage
{
	private static readonly MessageParser<JOAEJMHMMND> MMNJJHHIGGP = new MessageParser<JOAEJMHMMND>(() => new JOAEJMHMMND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IFFCPCFPFCN = 1;

	private uint IKPGAJCPPOG;

	public const int JAIPMFKJLHG = 2;

	private uint ABJCENBIBJF;

	public const int AODDIFFPMNO = 3;

	private static readonly MapField<uint, uint>.Codec EIKMCBEGNPM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> HPCCOAGJIJL = new MapField<uint, uint>();

	public const int DFJNNFGABII = 4;

	private static readonly MapField<uint, uint>.Codec ADGPGBJGMBE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> IEDFHNFAAJA = new MapField<uint, uint>();

	public const int BMCGLEMJKEM = 5;

	private static readonly FieldCodec<uint> KFDIMHAODAB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BDCFPCDAFGG = new RepeatedField<uint>();

	public const int EIOEJFIGONL = 6;

	private uint HPKOLLABNGA;

	public const int MHNHHBHCCFL = 7;

	private uint HKFMJKGLIGF;

	public const int PANLHOKHJBE = 8;

	private static readonly MapField<uint, uint>.Codec DFPDAEAEDFL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> HBOOKPPHBFJ = new MapField<uint, uint>();

	public const int KIGPAFEMIAK = 9;

	private static readonly FieldCodec<uint> FKMKOCMDIHN = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> AFHFKMCFNHF = new RepeatedField<uint>();

	public const int KGCFGABGMDK = 10;

	private static readonly MapField<uint, uint>.Codec HMHLODILJMK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 82u);

	private readonly MapField<uint, uint> BHJGIGNJAGC = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JOAEJMHMMND> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(40);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLAGPGFOOAC
	{
		get
		{
			return IKPGAJCPPOG;
		}
		set
		{
			IKPGAJCPPOG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KONOAELJELG
	{
		get
		{
			return ABJCENBIBJF;
		}
		set
		{
			ABJCENBIBJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OFECINKCBKB => HPCCOAGJIJL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BGKNPFPIBKK => IEDFHNFAAJA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CAINCBCHJDP => BDCFPCDAFGG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NNCNDJIMNNH
	{
		get
		{
			return HPKOLLABNGA;
		}
		set
		{
			HPKOLLABNGA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NLKACMJBENN
	{
		get
		{
			return HKFMJKGLIGF;
		}
		set
		{
			HKFMJKGLIGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> GBGHHPBAIIN => HBOOKPPHBFJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EPCGPDFAONL => AFHFKMCFNHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KOPLHEGCELJ => BHJGIGNJAGC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOAEJMHMMND(JOAEJMHMMND FAGMGGJEEDO)
		: this()
	{
		IKPGAJCPPOG = FAGMGGJEEDO.IKPGAJCPPOG;
		ABJCENBIBJF = FAGMGGJEEDO.ABJCENBIBJF;
		HPCCOAGJIJL = FAGMGGJEEDO.HPCCOAGJIJL.Clone();
		IEDFHNFAAJA = FAGMGGJEEDO.IEDFHNFAAJA.Clone();
		BDCFPCDAFGG = FAGMGGJEEDO.BDCFPCDAFGG.Clone();
		HPKOLLABNGA = FAGMGGJEEDO.HPKOLLABNGA;
		HKFMJKGLIGF = FAGMGGJEEDO.HKFMJKGLIGF;
		HBOOKPPHBFJ = FAGMGGJEEDO.HBOOKPPHBFJ.Clone();
		AFHFKMCFNHF = FAGMGGJEEDO.AFHFKMCFNHF.Clone();
		BHJGIGNJAGC = FAGMGGJEEDO.BHJGIGNJAGC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOAEJMHMMND()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DLAGPGFOOAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLAGPGFOOAC);
		}
		if (KONOAELJELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KONOAELJELG);
		}
		num += HPCCOAGJIJL.CalculateSize(EIKMCBEGNPM);
		num += IEDFHNFAAJA.CalculateSize(ADGPGBJGMBE);
		num += BDCFPCDAFGG.CalculateSize(KFDIMHAODAB);
		if (NNCNDJIMNNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNCNDJIMNNH);
		}
		if (NLKACMJBENN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLKACMJBENN);
		}
		num += HBOOKPPHBFJ.CalculateSize(DFPDAEAEDFL);
		num += AFHFKMCFNHF.CalculateSize(FKMKOCMDIHN);
		num += BHJGIGNJAGC.CalculateSize(HMHLODILJMK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOAEJMHMMND Clone()
	{
		return new JOAEJMHMMND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JOAEJMHMMND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DLAGPGFOOAC != FAGMGGJEEDO.DLAGPGFOOAC)
		{
			return false;
		}
		if (KONOAELJELG != FAGMGGJEEDO.KONOAELJELG)
		{
			return false;
		}
		if (!OFECINKCBKB.Equals(FAGMGGJEEDO.OFECINKCBKB))
		{
			return false;
		}
		if (!BGKNPFPIBKK.Equals(FAGMGGJEEDO.BGKNPFPIBKK))
		{
			return false;
		}
		if (!BDCFPCDAFGG.Equals(FAGMGGJEEDO.BDCFPCDAFGG))
		{
			return false;
		}
		if (NNCNDJIMNNH != FAGMGGJEEDO.NNCNDJIMNNH)
		{
			return false;
		}
		if (NLKACMJBENN != FAGMGGJEEDO.NLKACMJBENN)
		{
			return false;
		}
		if (!GBGHHPBAIIN.Equals(FAGMGGJEEDO.GBGHHPBAIIN))
		{
			return false;
		}
		if (!AFHFKMCFNHF.Equals(FAGMGGJEEDO.AFHFKMCFNHF))
		{
			return false;
		}
		if (!KOPLHEGCELJ.Equals(FAGMGGJEEDO.KOPLHEGCELJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				DLAGPGFOOAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KONOAELJELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HPCCOAGJIJL.AddEntriesFrom(ref NJLELAOLJLP, EIKMCBEGNPM);
				break;
			case 34u:
				IEDFHNFAAJA.AddEntriesFrom(ref NJLELAOLJLP, ADGPGBJGMBE);
				break;
			case 40u:
			case 42u:
				BDCFPCDAFGG.AddEntriesFrom(ref NJLELAOLJLP, KFDIMHAODAB);
				break;
			case 48u:
				NNCNDJIMNNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NLKACMJBENN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				HBOOKPPHBFJ.AddEntriesFrom(ref NJLELAOLJLP, DFPDAEAEDFL);
				break;
			case 72u:
			case 74u:
				AFHFKMCFNHF.AddEntriesFrom(ref NJLELAOLJLP, FKMKOCMDIHN);
				break;
			case 82u:
				BHJGIGNJAGC.AddEntriesFrom(ref NJLELAOLJLP, HMHLODILJMK);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DLAGPGFOOAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DLAGPGFOOAC);
		}
		if (KONOAELJELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KONOAELJELG);
		}
		HPCCOAGJIJL.WriteTo(ref PIDKCNDGKEF, EIKMCBEGNPM);
		IEDFHNFAAJA.WriteTo(ref PIDKCNDGKEF, ADGPGBJGMBE);
		BDCFPCDAFGG.WriteTo(ref PIDKCNDGKEF, KFDIMHAODAB);
		if (NNCNDJIMNNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NNCNDJIMNNH);
		}
		if (NLKACMJBENN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NLKACMJBENN);
		}
		HBOOKPPHBFJ.WriteTo(ref PIDKCNDGKEF, DFPDAEAEDFL);
		AFHFKMCFNHF.WriteTo(ref PIDKCNDGKEF, FKMKOCMDIHN);
		BHJGIGNJAGC.WriteTo(ref PIDKCNDGKEF, HMHLODILJMK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JOAEJMHMMND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DLAGPGFOOAC != 0)
			{
				DLAGPGFOOAC = FAGMGGJEEDO.DLAGPGFOOAC;
			}
			if (FAGMGGJEEDO.KONOAELJELG != 0)
			{
				KONOAELJELG = FAGMGGJEEDO.KONOAELJELG;
			}
			HPCCOAGJIJL.Add(FAGMGGJEEDO.HPCCOAGJIJL);
			IEDFHNFAAJA.Add(FAGMGGJEEDO.IEDFHNFAAJA);
			BDCFPCDAFGG.Add(FAGMGGJEEDO.BDCFPCDAFGG);
			if (FAGMGGJEEDO.NNCNDJIMNNH != 0)
			{
				NNCNDJIMNNH = FAGMGGJEEDO.NNCNDJIMNNH;
			}
			if (FAGMGGJEEDO.NLKACMJBENN != 0)
			{
				NLKACMJBENN = FAGMGGJEEDO.NLKACMJBENN;
			}
			HBOOKPPHBFJ.Add(FAGMGGJEEDO.HBOOKPPHBFJ);
			AFHFKMCFNHF.Add(FAGMGGJEEDO.AFHFKMCFNHF);
			BHJGIGNJAGC.Add(FAGMGGJEEDO.BHJGIGNJAGC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DLAGPGFOOAC != 0)
		{
			num ^= DLAGPGFOOAC.GetHashCode();
		}
		if (KONOAELJELG != 0)
		{
			num ^= KONOAELJELG.GetHashCode();
		}
		num ^= OFECINKCBKB.GetHashCode();
		num ^= BGKNPFPIBKK.GetHashCode();
		num ^= BDCFPCDAFGG.GetHashCode();
		if (NNCNDJIMNNH != 0)
		{
			num ^= NNCNDJIMNNH.GetHashCode();
		}
		if (NLKACMJBENN != 0)
		{
			num ^= NLKACMJBENN.GetHashCode();
		}
		num ^= GBGHHPBAIIN.GetHashCode();
		num ^= AFHFKMCFNHF.GetHashCode();
		num ^= KOPLHEGCELJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOAEJMHMMND);
	}
}
