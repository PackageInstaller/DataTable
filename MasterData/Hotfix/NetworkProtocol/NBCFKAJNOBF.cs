using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NBCFKAJNOBF : IMessage<NBCFKAJNOBF>, IMessage, IEquatable<NBCFKAJNOBF>, IDeepCloneable<NBCFKAJNOBF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NBCFKAJNOBF> MMNJJHHIGGP = new MessageParser<NBCFKAJNOBF>(() => new NBCFKAJNOBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OENOKOBPGNL = 1;

	private static readonly MapField<uint, bool>.Codec JNEBKDBPLPP = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> ICDABJGOCNJ = new MapField<uint, bool>();

	public const int GMKFCFBNDPL = 2;

	private static readonly FieldCodec<uint> BOGBAJDMNHD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJILKBJIGHH = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NBCFKAJNOBF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(105);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> DKMGDGCJGDK => ICDABJGOCNJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OJLGGELJIEA => CJILKBJIGHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCFKAJNOBF Clone()
	{
		return new NBCFKAJNOBF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCFKAJNOBF(NBCFKAJNOBF FAGMGGJEEDO)
		: this()
	{
		ICDABJGOCNJ = FAGMGGJEEDO.ICDABJGOCNJ.Clone();
		CJILKBJIGHH = FAGMGGJEEDO.CJILKBJIGHH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ICDABJGOCNJ.CalculateSize(JNEBKDBPLPP);
		num += CJILKBJIGHH.CalculateSize(BOGBAJDMNHD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DKMGDGCJGDK.GetHashCode();
		num ^= CJILKBJIGHH.GetHashCode();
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
	public NBCFKAJNOBF()
	{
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
				ICDABJGOCNJ.AddEntriesFrom(ref NJLELAOLJLP, JNEBKDBPLPP);
				break;
			case 16u:
			case 18u:
				CJILKBJIGHH.AddEntriesFrom(ref NJLELAOLJLP, BOGBAJDMNHD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ICDABJGOCNJ.WriteTo(ref PIDKCNDGKEF, JNEBKDBPLPP);
		CJILKBJIGHH.WriteTo(ref PIDKCNDGKEF, BOGBAJDMNHD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBCFKAJNOBF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NBCFKAJNOBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DKMGDGCJGDK.Equals(FAGMGGJEEDO.DKMGDGCJGDK))
		{
			return false;
		}
		if (!CJILKBJIGHH.Equals(FAGMGGJEEDO.CJILKBJIGHH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NBCFKAJNOBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ICDABJGOCNJ.Add(FAGMGGJEEDO.ICDABJGOCNJ);
			CJILKBJIGHH.Add(FAGMGGJEEDO.CJILKBJIGHH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29116u;
	}
}
