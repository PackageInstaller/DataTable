using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KKHINFCANAB : IMessage<KKHINFCANAB>, IMessage, IEquatable<KKHINFCANAB>, IDeepCloneable<KKHINFCANAB>, IBufferMessage
{
	private static readonly MessageParser<KKHINFCANAB> MMNJJHHIGGP = new MessageParser<KKHINFCANAB>(() => new KKHINFCANAB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OENOKOBPGNL = 1;

	private static readonly MapField<uint, bool>.Codec JNEBKDBPLPP = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> ICDABJGOCNJ = new MapField<uint, bool>();

	public const int GMKFCFBNDPL = 2;

	private static readonly FieldCodec<uint> BOGBAJDMNHD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJILKBJIGHH = new RepeatedField<uint>();

	public const int CLHJHCKMMIC = 3;

	private static readonly MapField<uint, bool>.Codec CPOGEDFACBM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> HOJEJAMOKAB = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KKHINFCANAB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(42);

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
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> HPONBIJIAEJ => HOJEJAMOKAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKHINFCANAB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKHINFCANAB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKHINFCANAB(KKHINFCANAB FAGMGGJEEDO)
		: this()
	{
		ICDABJGOCNJ = FAGMGGJEEDO.ICDABJGOCNJ.Clone();
		CJILKBJIGHH = FAGMGGJEEDO.CJILKBJIGHH.Clone();
		HOJEJAMOKAB = FAGMGGJEEDO.HOJEJAMOKAB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKHINFCANAB Clone()
	{
		return new KKHINFCANAB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KKHINFCANAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ICDABJGOCNJ.Add(FAGMGGJEEDO.ICDABJGOCNJ);
			CJILKBJIGHH.Add(FAGMGGJEEDO.CJILKBJIGHH);
			HOJEJAMOKAB.Add(FAGMGGJEEDO.HOJEJAMOKAB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			case 26u:
				HOJEJAMOKAB.AddEntriesFrom(ref NJLELAOLJLP, CPOGEDFACBM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KKHINFCANAB FAGMGGJEEDO)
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
		if (!HPONBIJIAEJ.Equals(FAGMGGJEEDO.HPONBIJIAEJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ICDABJGOCNJ.CalculateSize(JNEBKDBPLPP);
		num += CJILKBJIGHH.CalculateSize(BOGBAJDMNHD);
		num += HOJEJAMOKAB.CalculateSize(CPOGEDFACBM);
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
		ICDABJGOCNJ.WriteTo(ref PIDKCNDGKEF, JNEBKDBPLPP);
		CJILKBJIGHH.WriteTo(ref PIDKCNDGKEF, BOGBAJDMNHD);
		HOJEJAMOKAB.WriteTo(ref PIDKCNDGKEF, CPOGEDFACBM);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DKMGDGCJGDK.GetHashCode();
		num ^= CJILKBJIGHH.GetHashCode();
		num ^= HPONBIJIAEJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
