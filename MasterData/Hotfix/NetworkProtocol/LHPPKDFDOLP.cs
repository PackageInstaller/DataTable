using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHPPKDFDOLP : IMessage<LHPPKDFDOLP>, IMessage, IEquatable<LHPPKDFDOLP>, IDeepCloneable<LHPPKDFDOLP>, IBufferMessage
{
	private static readonly MessageParser<LHPPKDFDOLP> MMNJJHHIGGP = new MessageParser<LHPPKDFDOLP>(() => new LHPPKDFDOLP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOPHDPGKELC = 1;

	private OGKHNEOKCKH NEOAFFKAGNG;

	public const int FDELAJOIECE = 2;

	private MCKACCDGFAN BFPNPOCNICF;

	public const int LIMEMMDHFFK = 3;

	private static readonly MapField<uint, EGGDPBHKNPM>.Codec FMLBBGDJFCK = new MapField<uint, EGGDPBHKNPM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EGGDPBHKNPM.IDHIIDONIOL), 26u);

	private readonly MapField<uint, EGGDPBHKNPM> KAIFPOMCAAG = new MapField<uint, EGGDPBHKNPM>();

	public const int GEOFLHCPAIJ = 4;

	private static readonly MapField<uint, EDHAHGGNAJJ>.Codec NPIMGJLIJMA = new MapField<uint, EDHAHGGNAJJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EDHAHGGNAJJ.IDHIIDONIOL), 34u);

	private readonly MapField<uint, EDHAHGGNAJJ> HGGHOACDLEA = new MapField<uint, EDHAHGGNAJJ>();

	public const int PCOHKLDAGIG = 5;

	private CLOINCGNJLH MNJKIFFDCGF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LHPPKDFDOLP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGKHNEOKCKH GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCKACCDGFAN FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EGGDPBHKNPM> IHBBCFGAKCH => KAIFPOMCAAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EDHAHGGNAJJ> ICACDIOPCIC => HGGHOACDLEA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLOINCGNJLH IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LHPPKDFDOLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new OGKHNEOKCKH();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		if (FAGMGGJEEDO.BFPNPOCNICF != null)
		{
			if (BFPNPOCNICF == null)
			{
				FFAHJOPCPBL = new MCKACCDGFAN();
			}
			FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
		}
		KAIFPOMCAAG.Add(FAGMGGJEEDO.KAIFPOMCAAG);
		HGGHOACDLEA.Add(FAGMGGJEEDO.HGGHOACDLEA);
		if (FAGMGGJEEDO.IAFJDOGNNLM != CLOINCGNJLH.ExploreVersionNone)
		{
			IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new OGKHNEOKCKH();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			case 18u:
				if (BFPNPOCNICF == null)
				{
					FFAHJOPCPBL = new MCKACCDGFAN();
				}
				NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
				break;
			case 26u:
				KAIFPOMCAAG.AddEntriesFrom(ref NJLELAOLJLP, FMLBBGDJFCK);
				break;
			case 34u:
				HGGHOACDLEA.AddEntriesFrom(ref NJLELAOLJLP, NPIMGJLIJMA);
				break;
			case 40u:
				IAFJDOGNNLM = (CLOINCGNJLH)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHPPKDFDOLP(LHPPKDFDOLP FAGMGGJEEDO)
		: this()
	{
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
		KAIFPOMCAAG = FAGMGGJEEDO.KAIFPOMCAAG.Clone();
		HGGHOACDLEA = FAGMGGJEEDO.HGGHOACDLEA.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHPPKDFDOLP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHPPKDFDOLP Clone()
	{
		return new LHPPKDFDOLP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (BFPNPOCNICF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
		}
		KAIFPOMCAAG.WriteTo(ref PIDKCNDGKEF, FMLBBGDJFCK);
		HGGHOACDLEA.WriteTo(ref PIDKCNDGKEF, NPIMGJLIJMA);
		if (IAFJDOGNNLM != CLOINCGNJLH.ExploreVersionNone)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)IAFJDOGNNLM);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (BFPNPOCNICF != null)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		num ^= IHBBCFGAKCH.GetHashCode();
		num ^= ICACDIOPCIC.GetHashCode();
		if (IAFJDOGNNLM != CLOINCGNJLH.ExploreVersionNone)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHPPKDFDOLP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LHPPKDFDOLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
		{
			return false;
		}
		if (!IHBBCFGAKCH.Equals(FAGMGGJEEDO.IHBBCFGAKCH))
		{
			return false;
		}
		if (!ICACDIOPCIC.Equals(FAGMGGJEEDO.ICACDIOPCIC))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (BFPNPOCNICF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
		}
		num += KAIFPOMCAAG.CalculateSize(FMLBBGDJFCK);
		num += HGGHOACDLEA.CalculateSize(NPIMGJLIJMA);
		if (IAFJDOGNNLM != CLOINCGNJLH.ExploreVersionNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IAFJDOGNNLM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
