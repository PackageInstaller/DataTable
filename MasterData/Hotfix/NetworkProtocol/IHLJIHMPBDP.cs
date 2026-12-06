using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IHLJIHMPBDP : IMessage<IHLJIHMPBDP>, IMessage, IEquatable<IHLJIHMPBDP>, IDeepCloneable<IHLJIHMPBDP>, IBufferMessage
{
	private static readonly MessageParser<IHLJIHMPBDP> MMNJJHHIGGP = new MessageParser<IHLJIHMPBDP>(() => new IHLJIHMPBDP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int APKMEDPAOPM = 1;

	private static readonly MapField<uint, bool>.Codec DOOCNGDCKEC = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> CKDPCLHKEHD = new MapField<uint, bool>();

	public const int CMBAHJFHLOA = 2;

	private static readonly MapField<uint, JIGMFPAHAEB>.Codec OIFLOAGECCO = new MapField<uint, JIGMFPAHAEB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JIGMFPAHAEB.IDHIIDONIOL), 18u);

	private readonly MapField<uint, JIGMFPAHAEB> LFMKAAPINIG = new MapField<uint, JIGMFPAHAEB>();

	public const int CGBPPCMPJLI = 3;

	private static readonly MapField<uint, bool>.Codec BGCFAGBMGPK = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> LCICKONCJJE = new MapField<uint, bool>();

	public const int BDMFIHBBOFC = 4;

	private static readonly MapField<uint, CFCCONJMGLE>.Codec DECJPGLCNJH = new MapField<uint, CFCCONJMGLE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CFCCONJMGLE.IDHIIDONIOL), 34u);

	private readonly MapField<uint, CFCCONJMGLE> MLCCOHPBFKA = new MapField<uint, CFCCONJMGLE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IHLJIHMPBDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> BODBIOPLFHN => CKDPCLHKEHD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JIGMFPAHAEB> FOAMPLJBCPH => LFMKAAPINIG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> BMPNJPBGDOI => LCICKONCJJE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CFCCONJMGLE> KDMNEBOEDAA => MLCCOHPBFKA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHLJIHMPBDP Clone()
	{
		return new IHLJIHMPBDP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IHLJIHMPBDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CKDPCLHKEHD.Add(FAGMGGJEEDO.CKDPCLHKEHD);
			LFMKAAPINIG.Add(FAGMGGJEEDO.LFMKAAPINIG);
			LCICKONCJJE.Add(FAGMGGJEEDO.LCICKONCJJE);
			MLCCOHPBFKA.Add(FAGMGGJEEDO.MLCCOHPBFKA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CKDPCLHKEHD.WriteTo(ref PIDKCNDGKEF, DOOCNGDCKEC);
		LFMKAAPINIG.WriteTo(ref PIDKCNDGKEF, OIFLOAGECCO);
		LCICKONCJJE.WriteTo(ref PIDKCNDGKEF, BGCFAGBMGPK);
		MLCCOHPBFKA.WriteTo(ref PIDKCNDGKEF, DECJPGLCNJH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHLJIHMPBDP(IHLJIHMPBDP FAGMGGJEEDO)
		: this()
	{
		CKDPCLHKEHD = FAGMGGJEEDO.CKDPCLHKEHD.Clone();
		LFMKAAPINIG = FAGMGGJEEDO.LFMKAAPINIG.Clone();
		LCICKONCJJE = FAGMGGJEEDO.LCICKONCJJE.Clone();
		MLCCOHPBFKA = FAGMGGJEEDO.MLCCOHPBFKA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHLJIHMPBDP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHLJIHMPBDP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IHLJIHMPBDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BODBIOPLFHN.Equals(FAGMGGJEEDO.BODBIOPLFHN))
		{
			return false;
		}
		if (!FOAMPLJBCPH.Equals(FAGMGGJEEDO.FOAMPLJBCPH))
		{
			return false;
		}
		if (!BMPNJPBGDOI.Equals(FAGMGGJEEDO.BMPNJPBGDOI))
		{
			return false;
		}
		if (!KDMNEBOEDAA.Equals(FAGMGGJEEDO.KDMNEBOEDAA))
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
			case 10u:
				CKDPCLHKEHD.AddEntriesFrom(ref NJLELAOLJLP, DOOCNGDCKEC);
				break;
			case 18u:
				LFMKAAPINIG.AddEntriesFrom(ref NJLELAOLJLP, OIFLOAGECCO);
				break;
			case 26u:
				LCICKONCJJE.AddEntriesFrom(ref NJLELAOLJLP, BGCFAGBMGPK);
				break;
			case 34u:
				MLCCOHPBFKA.AddEntriesFrom(ref NJLELAOLJLP, DECJPGLCNJH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CKDPCLHKEHD.CalculateSize(DOOCNGDCKEC);
		num += LFMKAAPINIG.CalculateSize(OIFLOAGECCO);
		num += LCICKONCJJE.CalculateSize(BGCFAGBMGPK);
		num += MLCCOHPBFKA.CalculateSize(DECJPGLCNJH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BODBIOPLFHN.GetHashCode();
		num ^= FOAMPLJBCPH.GetHashCode();
		num ^= BMPNJPBGDOI.GetHashCode();
		num ^= KDMNEBOEDAA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
