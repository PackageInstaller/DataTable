using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BDOFBOBIKAP : IMessage<BDOFBOBIKAP>, IMessage, IEquatable<BDOFBOBIKAP>, IDeepCloneable<BDOFBOBIKAP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BDOFBOBIKAP> MMNJJHHIGGP = new MessageParser<BDOFBOBIKAP>(() => new BDOFBOBIKAP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOMFEELIAMI = 1;

	private static readonly MapField<uint, FGCFFBEKBKG>.Codec DFDOJLNOMEC = new MapField<uint, FGCFFBEKBKG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FGCFFBEKBKG.IDHIIDONIOL), 10u);

	private readonly MapField<uint, FGCFFBEKBKG> JOAMJMMGLNE = new MapField<uint, FGCFFBEKBKG>();

	public const int LOCMOCGIOHA = 3;

	private FLCDGBIOPLE HKIFKEJBCBM;

	public const int JHENGFHOPDN = 2;

	private static readonly FieldCodec<bool> HGBEIBHKAPK = FieldCodec.ForBool(18u);

	private readonly RepeatedField<bool> EIKIEKDJDIN = new RepeatedField<bool>();

	public const int KKOMPCNADMC = 4;

	private static readonly MapField<uint, uint>.Codec GJBOIBHLCMH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> GBMIEMFFMLF = new MapField<uint, uint>();

	public const int PNECKGGNCDF = 6;

	private static readonly MapField<uint, uint>.Codec GGEJPMDIHML = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> PFLAEFBHHFB = new MapField<uint, uint>();

	public const int FBLPAFFGIAA = 7;

	private uint OEILNAJJNAK;

	public const int AELMFDGCHON = 8;

	private static readonly MapField<uint, IECBCGLGBGM>.Codec BBPPFJFCGNC = new MapField<uint, IECBCGLGBGM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IECBCGLGBGM.IDHIIDONIOL), 66u);

	private readonly MapField<uint, IECBCGLGBGM> MIFFOJEBOFJ = new MapField<uint, IECBCGLGBGM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BDOFBOBIKAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, FGCFFBEKBKG> DPKKCNDIHKI => JOAMJMMGLNE;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public FLCDGBIOPLE HMNKDBFJBOF
	{
		get
		{
			return HKIFKEJBCBM;
		}
		set
		{
			HKIFKEJBCBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<bool> NOIONHMEMJM => EIKIEKDJDIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JEOOIECEMAO => GBMIEMFFMLF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> IEFCFMELAHH => PFLAEFBHHFB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PEOLAACDBOE
	{
		get
		{
			return OEILNAJJNAK;
		}
		set
		{
			OEILNAJJNAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IECBCGLGBGM> GAPDFJLGBDC => MIFFOJEBOFJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BDOFBOBIKAP Clone()
	{
		return new BDOFBOBIKAP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BDOFBOBIKAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		JOAMJMMGLNE.Add(FAGMGGJEEDO.JOAMJMMGLNE);
		if (FAGMGGJEEDO.HKIFKEJBCBM != null)
		{
			if (HKIFKEJBCBM == null)
			{
				HMNKDBFJBOF = new FLCDGBIOPLE();
			}
			HMNKDBFJBOF.MergeFrom(FAGMGGJEEDO.HMNKDBFJBOF);
		}
		EIKIEKDJDIN.Add(FAGMGGJEEDO.EIKIEKDJDIN);
		GBMIEMFFMLF.Add(FAGMGGJEEDO.GBMIEMFFMLF);
		PFLAEFBHHFB.Add(FAGMGGJEEDO.PFLAEFBHHFB);
		if (FAGMGGJEEDO.PEOLAACDBOE != 0)
		{
			PEOLAACDBOE = FAGMGGJEEDO.PEOLAACDBOE;
		}
		MIFFOJEBOFJ.Add(FAGMGGJEEDO.MIFFOJEBOFJ);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDOFBOBIKAP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DPKKCNDIHKI.GetHashCode();
		if (HKIFKEJBCBM != null)
		{
			num ^= HMNKDBFJBOF.GetHashCode();
		}
		num ^= EIKIEKDJDIN.GetHashCode();
		num ^= JEOOIECEMAO.GetHashCode();
		num ^= IEFCFMELAHH.GetHashCode();
		if (PEOLAACDBOE != 0)
		{
			num ^= PEOLAACDBOE.GetHashCode();
		}
		num ^= GAPDFJLGBDC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BDOFBOBIKAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DPKKCNDIHKI.Equals(FAGMGGJEEDO.DPKKCNDIHKI))
		{
			return false;
		}
		if (!object.Equals(HMNKDBFJBOF, FAGMGGJEEDO.HMNKDBFJBOF))
		{
			return false;
		}
		if (!EIKIEKDJDIN.Equals(FAGMGGJEEDO.EIKIEKDJDIN))
		{
			return false;
		}
		if (!JEOOIECEMAO.Equals(FAGMGGJEEDO.JEOOIECEMAO))
		{
			return false;
		}
		if (!IEFCFMELAHH.Equals(FAGMGGJEEDO.IEFCFMELAHH))
		{
			return false;
		}
		if (PEOLAACDBOE != FAGMGGJEEDO.PEOLAACDBOE)
		{
			return false;
		}
		if (!GAPDFJLGBDC.Equals(FAGMGGJEEDO.GAPDFJLGBDC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDOFBOBIKAP(BDOFBOBIKAP FAGMGGJEEDO)
		: this()
	{
		JOAMJMMGLNE = FAGMGGJEEDO.JOAMJMMGLNE.Clone();
		HKIFKEJBCBM = ((FAGMGGJEEDO.HKIFKEJBCBM != null) ? FAGMGGJEEDO.HKIFKEJBCBM.Clone() : null);
		EIKIEKDJDIN = FAGMGGJEEDO.EIKIEKDJDIN.Clone();
		GBMIEMFFMLF = FAGMGGJEEDO.GBMIEMFFMLF.Clone();
		PFLAEFBHHFB = FAGMGGJEEDO.PFLAEFBHHFB.Clone();
		OEILNAJJNAK = FAGMGGJEEDO.OEILNAJJNAK;
		MIFFOJEBOFJ = FAGMGGJEEDO.MIFFOJEBOFJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JOAMJMMGLNE.WriteTo(ref PIDKCNDGKEF, DFDOJLNOMEC);
		EIKIEKDJDIN.WriteTo(ref PIDKCNDGKEF, HGBEIBHKAPK);
		if (HKIFKEJBCBM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HMNKDBFJBOF);
		}
		GBMIEMFFMLF.WriteTo(ref PIDKCNDGKEF, GJBOIBHLCMH);
		PFLAEFBHHFB.WriteTo(ref PIDKCNDGKEF, GGEJPMDIHML);
		if (PEOLAACDBOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PEOLAACDBOE);
		}
		MIFFOJEBOFJ.WriteTo(ref PIDKCNDGKEF, BBPPFJFCGNC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10102u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JOAMJMMGLNE.CalculateSize(DFDOJLNOMEC);
		if (HKIFKEJBCBM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HMNKDBFJBOF);
		}
		num += EIKIEKDJDIN.CalculateSize(HGBEIBHKAPK);
		num += GBMIEMFFMLF.CalculateSize(GJBOIBHLCMH);
		num += PFLAEFBHHFB.CalculateSize(GGEJPMDIHML);
		if (PEOLAACDBOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEOLAACDBOE);
		}
		num += MIFFOJEBOFJ.CalculateSize(BBPPFJFCGNC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
				JOAMJMMGLNE.AddEntriesFrom(ref NJLELAOLJLP, DFDOJLNOMEC);
				break;
			case 16u:
			case 18u:
				EIKIEKDJDIN.AddEntriesFrom(ref NJLELAOLJLP, HGBEIBHKAPK);
				break;
			case 26u:
				if (HKIFKEJBCBM == null)
				{
					HMNKDBFJBOF = new FLCDGBIOPLE();
				}
				NJLELAOLJLP.ReadMessage(HMNKDBFJBOF);
				break;
			case 34u:
				GBMIEMFFMLF.AddEntriesFrom(ref NJLELAOLJLP, GJBOIBHLCMH);
				break;
			case 50u:
				PFLAEFBHHFB.AddEntriesFrom(ref NJLELAOLJLP, GGEJPMDIHML);
				break;
			case 56u:
				PEOLAACDBOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				MIFFOJEBOFJ.AddEntriesFrom(ref NJLELAOLJLP, BBPPFJFCGNC);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDOFBOBIKAP);
	}
}
