using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ICBOHNNNDAG : IMessage<ICBOHNNNDAG>, IMessage, IEquatable<ICBOHNNNDAG>, IDeepCloneable<ICBOHNNNDAG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ICBOHNNNDAG> MMNJJHHIGGP = new MessageParser<ICBOHNNNDAG>(() => new ICBOHNNNDAG());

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

	public const int KIGPAFEMIAK = 6;

	private static readonly FieldCodec<uint> FKMKOCMDIHN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> AFHFKMCFNHF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ICBOHNNNDAG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(115);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OFECINKCBKB => HPCCOAGJIJL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BGKNPFPIBKK => IEDFHNFAAJA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CAINCBCHJDP => BDCFPCDAFGG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EPCGPDFAONL => AFHFKMCFNHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		num += AFHFKMCFNHF.CalculateSize(FKMKOCMDIHN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICBOHNNNDAG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICBOHNNNDAG Clone()
	{
		return new ICBOHNNNDAG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICBOHNNNDAG FAGMGGJEEDO)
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
		if (!AFHFKMCFNHF.Equals(FAGMGGJEEDO.AFHFKMCFNHF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICBOHNNNDAG FAGMGGJEEDO)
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
			AFHFKMCFNHF.Add(FAGMGGJEEDO.AFHFKMCFNHF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			case 50u:
				AFHFKMCFNHF.AddEntriesFrom(ref NJLELAOLJLP, FKMKOCMDIHN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		num ^= AFHFKMCFNHF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29126u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICBOHNNNDAG(ICBOHNNNDAG FAGMGGJEEDO)
		: this()
	{
		IKPGAJCPPOG = FAGMGGJEEDO.IKPGAJCPPOG;
		ABJCENBIBJF = FAGMGGJEEDO.ABJCENBIBJF;
		HPCCOAGJIJL = FAGMGGJEEDO.HPCCOAGJIJL.Clone();
		IEDFHNFAAJA = FAGMGGJEEDO.IEDFHNFAAJA.Clone();
		BDCFPCDAFGG = FAGMGGJEEDO.BDCFPCDAFGG.Clone();
		AFHFKMCFNHF = FAGMGGJEEDO.AFHFKMCFNHF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		AFHFKMCFNHF.WriteTo(ref PIDKCNDGKEF, FKMKOCMDIHN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICBOHNNNDAG);
	}
}
