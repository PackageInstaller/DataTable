using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DFBGHEMCPNG : IMessage<DFBGHEMCPNG>, IMessage, IEquatable<DFBGHEMCPNG>, IDeepCloneable<DFBGHEMCPNG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DFBGHEMCPNG> MMNJJHHIGGP = new MessageParser<DFBGHEMCPNG>(() => new DFBGHEMCPNG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LLOKNBBAKNK = 1;

	private static readonly MapField<uint, uint>.Codec KJBOPPGKOHE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> BCJCELOJGFB = new MapField<uint, uint>();

	public const int ALCGGJDBKAO = 2;

	private uint CCEANGHFOLH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFBGHEMCPNG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(144);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> LOICCCNFFCA => BCJCELOJGFB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JIHMJKMMILL
	{
		get
		{
			return CCEANGHFOLH;
		}
		set
		{
			CCEANGHFOLH = value;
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
				BCJCELOJGFB.AddEntriesFrom(ref NJLELAOLJLP, KJBOPPGKOHE);
				break;
			case 16u:
				JIHMJKMMILL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LOICCCNFFCA.GetHashCode();
		if (JIHMJKMMILL != 0)
		{
			num ^= JIHMJKMMILL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFBGHEMCPNG(DFBGHEMCPNG FAGMGGJEEDO)
		: this()
	{
		BCJCELOJGFB = FAGMGGJEEDO.BCJCELOJGFB.Clone();
		CCEANGHFOLH = FAGMGGJEEDO.CCEANGHFOLH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BCJCELOJGFB.CalculateSize(KJBOPPGKOHE);
		if (JIHMJKMMILL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIHMJKMMILL);
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DFBGHEMCPNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BCJCELOJGFB.Add(FAGMGGJEEDO.BCJCELOJGFB);
			if (FAGMGGJEEDO.JIHMJKMMILL != 0)
			{
				JIHMJKMMILL = FAGMGGJEEDO.JIHMJKMMILL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BCJCELOJGFB.WriteTo(ref PIDKCNDGKEF, KJBOPPGKOHE);
		if (JIHMJKMMILL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JIHMJKMMILL);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFBGHEMCPNG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFBGHEMCPNG Clone()
	{
		return new DFBGHEMCPNG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFBGHEMCPNG()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 29155u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DFBGHEMCPNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOICCCNFFCA.Equals(FAGMGGJEEDO.LOICCCNFFCA))
		{
			return false;
		}
		if (JIHMJKMMILL != FAGMGGJEEDO.JIHMJKMMILL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
