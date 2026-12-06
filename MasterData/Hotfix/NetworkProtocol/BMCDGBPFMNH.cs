using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BMCDGBPFMNH : IMessage<BMCDGBPFMNH>, IMessage, IEquatable<BMCDGBPFMNH>, IDeepCloneable<BMCDGBPFMNH>, IBufferMessage
{
	private static readonly MessageParser<BMCDGBPFMNH> MMNJJHHIGGP = new MessageParser<BMCDGBPFMNH>(() => new BMCDGBPFMNH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MHHEGCDDPHC = 1;

	private uint IBCAACDAEEE;

	public const int EBKENPLFBIN = 2;

	private static readonly FieldCodec<uint> BNBNOIKIANM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JMIFLNNJLPI = new RepeatedField<uint>();

	public const int OMFDAELPFAI = 3;

	private static readonly MapField<uint, uint>.Codec AALLNABFLCG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> HMHFGKFBDOA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BMCDGBPFMNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BKGGEFEJHCM
	{
		get
		{
			return IBCAACDAEEE;
		}
		set
		{
			IBCAACDAEEE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KCAMJGOCJMB => JMIFLNNJLPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JHPOKIEFDAF => HMHFGKFBDOA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMCDGBPFMNH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMCDGBPFMNH(BMCDGBPFMNH FAGMGGJEEDO)
		: this()
	{
		IBCAACDAEEE = FAGMGGJEEDO.IBCAACDAEEE;
		JMIFLNNJLPI = FAGMGGJEEDO.JMIFLNNJLPI.Clone();
		HMHFGKFBDOA = FAGMGGJEEDO.HMHFGKFBDOA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BKGGEFEJHCM != 0)
		{
			num ^= BKGGEFEJHCM.GetHashCode();
		}
		num ^= JMIFLNNJLPI.GetHashCode();
		num ^= JHPOKIEFDAF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMCDGBPFMNH Clone()
	{
		return new BMCDGBPFMNH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BMCDGBPFMNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BKGGEFEJHCM != 0)
			{
				BKGGEFEJHCM = FAGMGGJEEDO.BKGGEFEJHCM;
			}
			JMIFLNNJLPI.Add(FAGMGGJEEDO.JMIFLNNJLPI);
			HMHFGKFBDOA.Add(FAGMGGJEEDO.HMHFGKFBDOA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BMCDGBPFMNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BKGGEFEJHCM != FAGMGGJEEDO.BKGGEFEJHCM)
		{
			return false;
		}
		if (!JMIFLNNJLPI.Equals(FAGMGGJEEDO.JMIFLNNJLPI))
		{
			return false;
		}
		if (!JHPOKIEFDAF.Equals(FAGMGGJEEDO.JHPOKIEFDAF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BKGGEFEJHCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JMIFLNNJLPI.AddEntriesFrom(ref NJLELAOLJLP, BNBNOIKIANM);
				break;
			case 26u:
				HMHFGKFBDOA.AddEntriesFrom(ref NJLELAOLJLP, AALLNABFLCG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BKGGEFEJHCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKGGEFEJHCM);
		}
		num += JMIFLNNJLPI.CalculateSize(BNBNOIKIANM);
		num += HMHFGKFBDOA.CalculateSize(AALLNABFLCG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BKGGEFEJHCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BKGGEFEJHCM);
		}
		JMIFLNNJLPI.WriteTo(ref PIDKCNDGKEF, BNBNOIKIANM);
		HMHFGKFBDOA.WriteTo(ref PIDKCNDGKEF, AALLNABFLCG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BMCDGBPFMNH()
	{
	}
}
