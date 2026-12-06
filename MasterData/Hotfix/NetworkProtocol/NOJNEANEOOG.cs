using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class NOJNEANEOOG : IMessage<NOJNEANEOOG>, IMessage, IEquatable<NOJNEANEOOG>, IDeepCloneable<NOJNEANEOOG>, IBufferMessage
{
	private static readonly MessageParser<NOJNEANEOOG> MMNJJHHIGGP = new MessageParser<NOJNEANEOOG>(() => new NOJNEANEOOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IFKOGAKKBGP = 1;

	private static readonly MapField<uint, HFDAOKCOLPA>.Codec JCAFMFJBKPP = new MapField<uint, HFDAOKCOLPA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HFDAOKCOLPA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HFDAOKCOLPA> CGJJAHMDPDC = new MapField<uint, HFDAOKCOLPA>();

	public const int PEJNJJPDIPM = 2;

	private static readonly MapField<uint, LNLCIDBDMBI>.Codec BDBNLLDNGKE = new MapField<uint, LNLCIDBDMBI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LNLCIDBDMBI.IDHIIDONIOL), 18u);

	private readonly MapField<uint, LNLCIDBDMBI> BELIDGNBNBG = new MapField<uint, LNLCIDBDMBI>();

	public const int EAIGAGALFIG = 3;

	private static readonly MapField<uint, ABGNLNMNCAN>.Codec NAMNBHOKOGH = new MapField<uint, ABGNLNMNCAN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, ABGNLNMNCAN.IDHIIDONIOL), 26u);

	private readonly MapField<uint, ABGNLNMNCAN> EGGBODLJDGP = new MapField<uint, ABGNLNMNCAN>();

	public const int HNDHJOKPPDM = 4;

	private static readonly MapField<uint, bool>.Codec DDBABPKJFAO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> KKFOBLHFEGL = new MapField<uint, bool>();

	public const int CBDOLPMDMBL = 5;

	private static readonly MapField<uint, uint>.Codec MJIHJOMELIO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> FDMGNBGPNKB = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NOJNEANEOOG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HFDAOKCOLPA> DFCOJOAMFPL => CGJJAHMDPDC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LNLCIDBDMBI> CHDJOFOIANE => BELIDGNBNBG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, ABGNLNMNCAN> LIIBKPEGOJL => EGGBODLJDGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> LOJDLMJMNGA => KKFOBLHFEGL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> LNACJKKBFCK => FDMGNBGPNKB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NOJNEANEOOG(NOJNEANEOOG FAGMGGJEEDO)
		: this()
	{
		CGJJAHMDPDC = FAGMGGJEEDO.CGJJAHMDPDC.Clone();
		BELIDGNBNBG = FAGMGGJEEDO.BELIDGNBNBG.Clone();
		EGGBODLJDGP = FAGMGGJEEDO.EGGBODLJDGP.Clone();
		KKFOBLHFEGL = FAGMGGJEEDO.KKFOBLHFEGL.Clone();
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NOJNEANEOOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DFCOJOAMFPL.Equals(FAGMGGJEEDO.DFCOJOAMFPL))
		{
			return false;
		}
		if (!CHDJOFOIANE.Equals(FAGMGGJEEDO.CHDJOFOIANE))
		{
			return false;
		}
		if (!LIIBKPEGOJL.Equals(FAGMGGJEEDO.LIIBKPEGOJL))
		{
			return false;
		}
		if (!LOJDLMJMNGA.Equals(FAGMGGJEEDO.LOJDLMJMNGA))
		{
			return false;
		}
		if (!LNACJKKBFCK.Equals(FAGMGGJEEDO.LNACJKKBFCK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NOJNEANEOOG()
	{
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
		num += CGJJAHMDPDC.CalculateSize(JCAFMFJBKPP);
		num += BELIDGNBNBG.CalculateSize(BDBNLLDNGKE);
		num += EGGBODLJDGP.CalculateSize(NAMNBHOKOGH);
		num += KKFOBLHFEGL.CalculateSize(DDBABPKJFAO);
		num += FDMGNBGPNKB.CalculateSize(MJIHJOMELIO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NOJNEANEOOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CGJJAHMDPDC.Add(FAGMGGJEEDO.CGJJAHMDPDC);
			BELIDGNBNBG.Add(FAGMGGJEEDO.BELIDGNBNBG);
			EGGBODLJDGP.Add(FAGMGGJEEDO.EGGBODLJDGP);
			KKFOBLHFEGL.Add(FAGMGGJEEDO.KKFOBLHFEGL);
			FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOJNEANEOOG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DFCOJOAMFPL.GetHashCode();
		num ^= CHDJOFOIANE.GetHashCode();
		num ^= LIIBKPEGOJL.GetHashCode();
		num ^= LOJDLMJMNGA.GetHashCode();
		num ^= LNACJKKBFCK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				CGJJAHMDPDC.AddEntriesFrom(ref NJLELAOLJLP, JCAFMFJBKPP);
				break;
			case 18u:
				BELIDGNBNBG.AddEntriesFrom(ref NJLELAOLJLP, BDBNLLDNGKE);
				break;
			case 26u:
				EGGBODLJDGP.AddEntriesFrom(ref NJLELAOLJLP, NAMNBHOKOGH);
				break;
			case 34u:
				KKFOBLHFEGL.AddEntriesFrom(ref NJLELAOLJLP, DDBABPKJFAO);
				break;
			case 42u:
				FDMGNBGPNKB.AddEntriesFrom(ref NJLELAOLJLP, MJIHJOMELIO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CGJJAHMDPDC.WriteTo(ref PIDKCNDGKEF, JCAFMFJBKPP);
		BELIDGNBNBG.WriteTo(ref PIDKCNDGKEF, BDBNLLDNGKE);
		EGGBODLJDGP.WriteTo(ref PIDKCNDGKEF, NAMNBHOKOGH);
		KKFOBLHFEGL.WriteTo(ref PIDKCNDGKEF, DDBABPKJFAO);
		FDMGNBGPNKB.WriteTo(ref PIDKCNDGKEF, MJIHJOMELIO);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NOJNEANEOOG Clone()
	{
		return new NOJNEANEOOG(this);
	}
}
