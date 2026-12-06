using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KIDALFBFNJA : IMessage<KIDALFBFNJA>, IMessage, IEquatable<KIDALFBFNJA>, IDeepCloneable<KIDALFBFNJA>, IBufferMessage
{
	private static readonly MessageParser<KIDALFBFNJA> MMNJJHHIGGP = new MessageParser<KIDALFBFNJA>(() => new KIDALFBFNJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EPKNGJMKBEN = 1;

	private uint ADDCKAANHGM;

	public const int MOICLFBHNBA = 2;

	private static readonly MapField<uint, uint>.Codec LLFFGLOEILO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> LEBNBFGIMMP = new MapField<uint, uint>();

	public const int PGENFBPCJKP = 3;

	private uint GICKAJAFIAK;

	public const int PGDICCPJIMO = 4;

	private uint LEEGEFDPOFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KIDALFBFNJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GIODKEHBGBO
	{
		get
		{
			return ADDCKAANHGM;
		}
		set
		{
			ADDCKAANHGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JJFPIGFPCEK => LEBNBFGIMMP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FLCDILMBIFK
	{
		get
		{
			return GICKAJAFIAK;
		}
		set
		{
			GICKAJAFIAK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GIODKEHBGBO != 0)
		{
			num ^= GIODKEHBGBO.GetHashCode();
		}
		num ^= JJFPIGFPCEK.GetHashCode();
		if (FLCDILMBIFK != 0)
		{
			num ^= FLCDILMBIFK.GetHashCode();
		}
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KIDALFBFNJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GIODKEHBGBO != FAGMGGJEEDO.GIODKEHBGBO)
		{
			return false;
		}
		if (!JJFPIGFPCEK.Equals(FAGMGGJEEDO.JJFPIGFPCEK))
		{
			return false;
		}
		if (FLCDILMBIFK != FAGMGGJEEDO.FLCDILMBIFK)
		{
			return false;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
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
				GIODKEHBGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LEBNBFGIMMP.AddEntriesFrom(ref NJLELAOLJLP, LLFFGLOEILO);
				break;
			case 24u:
				FLCDILMBIFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public int CalculateSize()
	{
		int num = 0;
		if (GIODKEHBGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIODKEHBGBO);
		}
		num += LEBNBFGIMMP.CalculateSize(LLFFGLOEILO);
		if (FLCDILMBIFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLCDILMBIFK);
		}
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GIODKEHBGBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GIODKEHBGBO);
		}
		LEBNBFGIMMP.WriteTo(ref PIDKCNDGKEF, LLFFGLOEILO);
		if (FLCDILMBIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FLCDILMBIFK);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIDALFBFNJA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIDALFBFNJA Clone()
	{
		return new KIDALFBFNJA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIDALFBFNJA(KIDALFBFNJA FAGMGGJEEDO)
		: this()
	{
		ADDCKAANHGM = FAGMGGJEEDO.ADDCKAANHGM;
		LEBNBFGIMMP = FAGMGGJEEDO.LEBNBFGIMMP.Clone();
		GICKAJAFIAK = FAGMGGJEEDO.GICKAJAFIAK;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KIDALFBFNJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GIODKEHBGBO != 0)
			{
				GIODKEHBGBO = FAGMGGJEEDO.GIODKEHBGBO;
			}
			LEBNBFGIMMP.Add(FAGMGGJEEDO.LEBNBFGIMMP);
			if (FAGMGGJEEDO.FLCDILMBIFK != 0)
			{
				FLCDILMBIFK = FAGMGGJEEDO.FLCDILMBIFK;
			}
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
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
		return Equals(FAGMGGJEEDO as KIDALFBFNJA);
	}
}
