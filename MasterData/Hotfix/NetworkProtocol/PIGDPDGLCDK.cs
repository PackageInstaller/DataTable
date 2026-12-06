using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PIGDPDGLCDK : IMessage<PIGDPDGLCDK>, IMessage, IEquatable<PIGDPDGLCDK>, IDeepCloneable<PIGDPDGLCDK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PIGDPDGLCDK> MMNJJHHIGGP = new MessageParser<PIGDPDGLCDK>(() => new PIGDPDGLCDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NCDDAGOKDCD = 1;

	private DGILLMKHKMP OIILPJNIJDF;

	public const int PJBPPLCEEKK = 2;

	private static readonly MapField<ulong, uint>.Codec BHNJPBJEHPL = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<ulong, uint> MKOIPHNHOHL = new MapField<ulong, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PIGDPDGLCDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGILLMKHKMP JFGFLKDIIEG
	{
		get
		{
			return OIILPJNIJDF;
		}
		set
		{
			OIILPJNIJDF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, uint> LOIGJGJHIAN => MKOIPHNHOHL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIILPJNIJDF != null)
		{
			num ^= JFGFLKDIIEG.GetHashCode();
		}
		num ^= LOIGJGJHIAN.GetHashCode();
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIILPJNIJDF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JFGFLKDIIEG);
		}
		MKOIPHNHOHL.WriteTo(ref PIDKCNDGKEF, BHNJPBJEHPL);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIGDPDGLCDK(PIGDPDGLCDK FAGMGGJEEDO)
		: this()
	{
		OIILPJNIJDF = ((FAGMGGJEEDO.OIILPJNIJDF != null) ? FAGMGGJEEDO.OIILPJNIJDF.Clone() : null);
		MKOIPHNHOHL = FAGMGGJEEDO.MKOIPHNHOHL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PIGDPDGLCDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JFGFLKDIIEG, FAGMGGJEEDO.JFGFLKDIIEG))
		{
			return false;
		}
		if (!LOIGJGJHIAN.Equals(FAGMGGJEEDO.LOIGJGJHIAN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIGDPDGLCDK Clone()
	{
		return new PIGDPDGLCDK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PIGDPDGLCDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OIILPJNIJDF != null)
		{
			if (OIILPJNIJDF == null)
			{
				JFGFLKDIIEG = new DGILLMKHKMP();
			}
			JFGFLKDIIEG.MergeFrom(FAGMGGJEEDO.JFGFLKDIIEG);
		}
		MKOIPHNHOHL.Add(FAGMGGJEEDO.MKOIPHNHOHL);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (OIILPJNIJDF == null)
				{
					JFGFLKDIIEG = new DGILLMKHKMP();
				}
				NJLELAOLJLP.ReadMessage(JFGFLKDIIEG);
				break;
			case 18u:
				MKOIPHNHOHL.AddEntriesFrom(ref NJLELAOLJLP, BHNJPBJEHPL);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22001u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIGDPDGLCDK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIILPJNIJDF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JFGFLKDIIEG);
		}
		num += MKOIPHNHOHL.CalculateSize(BHNJPBJEHPL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIGDPDGLCDK);
	}
}
