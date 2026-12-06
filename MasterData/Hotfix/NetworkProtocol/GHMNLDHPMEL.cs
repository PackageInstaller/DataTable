using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GHMNLDHPMEL : IMessage<GHMNLDHPMEL>, IMessage, IEquatable<GHMNLDHPMEL>, IDeepCloneable<GHMNLDHPMEL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GHMNLDHPMEL> MMNJJHHIGGP = new MessageParser<GHMNLDHPMEL>(() => new GHMNLDHPMEL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DNGFLOKMLED = 1;

	private static readonly FieldCodec<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> CAFADIKIAIE = FieldCodec.ForMessage(10u, HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO.IDHIIDONIOL);

	private readonly RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> ENLFDGAGGGD = new RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();

	public const int OKMLHDAHKMB = 2;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int AHNILDDFOBB = 3;

	private static readonly FieldCodec<OHKNLEMCBDI> BIGMFKDIBJB = FieldCodec.ForMessage(26u, OHKNLEMCBDI.IDHIIDONIOL);

	private readonly RepeatedField<OHKNLEMCBDI> JGNCJIKMJNF = new RepeatedField<OHKNLEMCBDI>();

	public const int JLADHCGLJHE = 4;

	private static readonly FieldCodec<PGCEMCDNEJI> PABPCHMFNBF = FieldCodec.ForMessage(34u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> CHMFPCOPFHH = new RepeatedField<PGCEMCDNEJI>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHMNLDHPMEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(138);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> GOCDFGIIOJO => ENLFDGAGGGD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OHKNLEMCBDI> OOBBOHNBMHJ => JGNCJIKMJNF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PGCEMCDNEJI> OJAKCAPLHAF => CHMFPCOPFHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHMNLDHPMEL(GHMNLDHPMEL FAGMGGJEEDO)
		: this()
	{
		ENLFDGAGGGD = FAGMGGJEEDO.ENLFDGAGGGD.Clone();
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		JGNCJIKMJNF = FAGMGGJEEDO.JGNCJIKMJNF.Clone();
		CHMFPCOPFHH = FAGMGGJEEDO.CHMFPCOPFHH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHMNLDHPMEL Clone()
	{
		return new GHMNLDHPMEL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ENLFDGAGGGD.GetHashCode();
		num ^= CDLGLPAMBLK.GetHashCode();
		num ^= JGNCJIKMJNF.GetHashCode();
		num ^= CHMFPCOPFHH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHMNLDHPMEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ENLFDGAGGGD.Equals(FAGMGGJEEDO.ENLFDGAGGGD))
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!JGNCJIKMJNF.Equals(FAGMGGJEEDO.JGNCJIKMJNF))
		{
			return false;
		}
		if (!CHMFPCOPFHH.Equals(FAGMGGJEEDO.CHMFPCOPFHH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ENLFDGAGGGD.WriteTo(ref PIDKCNDGKEF, CAFADIKIAIE);
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		JGNCJIKMJNF.WriteTo(ref PIDKCNDGKEF, BIGMFKDIBJB);
		CHMFPCOPFHH.WriteTo(ref PIDKCNDGKEF, PABPCHMFNBF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 10u:
				ENLFDGAGGGD.AddEntriesFrom(ref NJLELAOLJLP, CAFADIKIAIE);
				break;
			case 18u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 26u:
				JGNCJIKMJNF.AddEntriesFrom(ref NJLELAOLJLP, BIGMFKDIBJB);
				break;
			case 34u:
				CHMFPCOPFHH.AddEntriesFrom(ref NJLELAOLJLP, PABPCHMFNBF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHMNLDHPMEL);
	}

	public uint KGGCAEPMFHB()
	{
		return 24013u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ENLFDGAGGGD.CalculateSize(CAFADIKIAIE);
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		num += JGNCJIKMJNF.CalculateSize(BIGMFKDIBJB);
		num += CHMFPCOPFHH.CalculateSize(PABPCHMFNBF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GHMNLDHPMEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ENLFDGAGGGD.Add(FAGMGGJEEDO.ENLFDGAGGGD);
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			JGNCJIKMJNF.Add(FAGMGGJEEDO.JGNCJIKMJNF);
			CHMFPCOPFHH.Add(FAGMGGJEEDO.CHMFPCOPFHH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public GHMNLDHPMEL()
	{
	}
}
