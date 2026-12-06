using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KLLBGKCCJIB : IMessage<KLLBGKCCJIB>, IMessage, IEquatable<KLLBGKCCJIB>, IDeepCloneable<KLLBGKCCJIB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KLLBGKCCJIB> MMNJJHHIGGP = new MessageParser<KLLBGKCCJIB>(() => new KLLBGKCCJIB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int IMGFFPKILGE = 3;

	private static readonly MapField<uint, uint>.Codec FLJIEFBLGNC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> JHIFIPAMONN = new MapField<uint, uint>();

	public const int EKEEJGFPMLL = 4;

	private static readonly MapField<uint, uint>.Codec ENGMLEAJLJH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> LOEFMACIKHG = new MapField<uint, uint>();

	public const int KCHOHIOIEMK = 5;

	private uint JNGMPMPOBIA;

	public const int NKFAFMFLEEP = 6;

	private static readonly MapField<uint, uint>.Codec EGPLJCGILJC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> CKABFGPNHFF = new MapField<uint, uint>();

	public const int HGFJKGALHEN = 7;

	private static readonly FieldCodec<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> DGDGHMPIHJC = FieldCodec.ForMessage(58u, LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM.IDHIIDONIOL);

	private readonly RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> PNIEGDFLHHF = new RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM>();

	public const int IEEMICKHDMJ = 8;

	private static readonly FieldCodec<KAFNHLIEPJL> ANGJBNGDHEL = FieldCodec.ForMessage(66u, KAFNHLIEPJL.IDHIIDONIOL);

	private readonly RepeatedField<KAFNHLIEPJL> AMMPLKDAENA = new RepeatedField<KAFNHLIEPJL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KLLBGKCCJIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(141);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CDAMBBCNFED => JHIFIPAMONN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> MLEMPDOAFLA => LOEFMACIKHG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CPNDFIDKOMJ
	{
		get
		{
			return JNGMPMPOBIA;
		}
		set
		{
			JNGMPMPOBIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OLGAJHEJIHC => CKABFGPNHFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LHLOIAGEOLL.PIENEKOAFEK.DKFHMMAGIKM> GKCKMEJAGEH => PNIEGDFLHHF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KAFNHLIEPJL> JIJOKOJKNCG => AMMPLKDAENA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLLBGKCCJIB Clone()
	{
		return new KLLBGKCCJIB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLLBGKCCJIB(KLLBGKCCJIB FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JHIFIPAMONN = FAGMGGJEEDO.JHIFIPAMONN.Clone();
		LOEFMACIKHG = FAGMGGJEEDO.LOEFMACIKHG.Clone();
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
		CKABFGPNHFF = FAGMGGJEEDO.CKABFGPNHFF.Clone();
		PNIEGDFLHHF = FAGMGGJEEDO.PNIEGDFLHHF.Clone();
		AMMPLKDAENA = FAGMGGJEEDO.AMMPLKDAENA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KLLBGKCCJIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!CDAMBBCNFED.Equals(FAGMGGJEEDO.CDAMBBCNFED))
		{
			return false;
		}
		if (!MLEMPDOAFLA.Equals(FAGMGGJEEDO.MLEMPDOAFLA))
		{
			return false;
		}
		if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
		{
			return false;
		}
		if (!OLGAJHEJIHC.Equals(FAGMGGJEEDO.OLGAJHEJIHC))
		{
			return false;
		}
		if (!PNIEGDFLHHF.Equals(FAGMGGJEEDO.PNIEGDFLHHF))
		{
			return false;
		}
		if (!AMMPLKDAENA.Equals(FAGMGGJEEDO.AMMPLKDAENA))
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JHIFIPAMONN.AddEntriesFrom(ref NJLELAOLJLP, FLJIEFBLGNC);
				break;
			case 34u:
				LOEFMACIKHG.AddEntriesFrom(ref NJLELAOLJLP, ENGMLEAJLJH);
				break;
			case 40u:
				CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				CKABFGPNHFF.AddEntriesFrom(ref NJLELAOLJLP, EGPLJCGILJC);
				break;
			case 58u:
				PNIEGDFLHHF.AddEntriesFrom(ref NJLELAOLJLP, DGDGHMPIHJC);
				break;
			case 66u:
				AMMPLKDAENA.AddEntriesFrom(ref NJLELAOLJLP, ANGJBNGDHEL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		JHIFIPAMONN.WriteTo(ref PIDKCNDGKEF, FLJIEFBLGNC);
		LOEFMACIKHG.WriteTo(ref PIDKCNDGKEF, ENGMLEAJLJH);
		if (CPNDFIDKOMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
		}
		CKABFGPNHFF.WriteTo(ref PIDKCNDGKEF, EGPLJCGILJC);
		PNIEGDFLHHF.WriteTo(ref PIDKCNDGKEF, DGDGHMPIHJC);
		AMMPLKDAENA.WriteTo(ref PIDKCNDGKEF, ANGJBNGDHEL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= CDAMBBCNFED.GetHashCode();
		num ^= MLEMPDOAFLA.GetHashCode();
		if (CPNDFIDKOMJ != 0)
		{
			num ^= CPNDFIDKOMJ.GetHashCode();
		}
		num ^= OLGAJHEJIHC.GetHashCode();
		num ^= PNIEGDFLHHF.GetHashCode();
		num ^= AMMPLKDAENA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += JHIFIPAMONN.CalculateSize(FLJIEFBLGNC);
		num += LOEFMACIKHG.CalculateSize(ENGMLEAJLJH);
		if (CPNDFIDKOMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
		}
		num += CKABFGPNHFF.CalculateSize(EGPLJCGILJC);
		num += PNIEGDFLHHF.CalculateSize(DGDGHMPIHJC);
		num += AMMPLKDAENA.CalculateSize(ANGJBNGDHEL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 29224u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KLLBGKCCJIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			JHIFIPAMONN.Add(FAGMGGJEEDO.JHIFIPAMONN);
			LOEFMACIKHG.Add(FAGMGGJEEDO.LOEFMACIKHG);
			if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
			{
				CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
			}
			CKABFGPNHFF.Add(FAGMGGJEEDO.CKABFGPNHFF);
			PNIEGDFLHHF.Add(FAGMGGJEEDO.PNIEGDFLHHF);
			AMMPLKDAENA.Add(FAGMGGJEEDO.AMMPLKDAENA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLLBGKCCJIB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLLBGKCCJIB()
	{
	}
}
