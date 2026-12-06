using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LMKNIICLHDF : IMessage<LMKNIICLHDF>, IMessage, IEquatable<LMKNIICLHDF>, IDeepCloneable<LMKNIICLHDF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LMKNIICLHDF> MMNJJHHIGGP = new MessageParser<LMKNIICLHDF>(() => new LMKNIICLHDF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BCAJLKMGHLM = 1;

	private static readonly FieldCodec<uint> JEOKHPHCNOO = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> OJFFCPCFPDD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LMKNIICLHDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AIIKPCNHKED => OJFFCPCFPDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LMKNIICLHDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OJFFCPCFPDD.Equals(FAGMGGJEEDO.OJFFCPCFPDD))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMKNIICLHDF()
	{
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
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				OJFFCPCFPDD.AddEntriesFrom(ref NJLELAOLJLP, JEOKHPHCNOO);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11043u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMKNIICLHDF Clone()
	{
		return new LMKNIICLHDF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMKNIICLHDF(LMKNIICLHDF FAGMGGJEEDO)
		: this()
	{
		OJFFCPCFPDD = FAGMGGJEEDO.OJFFCPCFPDD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OJFFCPCFPDD.WriteTo(ref PIDKCNDGKEF, JEOKHPHCNOO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMKNIICLHDF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OJFFCPCFPDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OJFFCPCFPDD.CalculateSize(JEOKHPHCNOO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LMKNIICLHDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OJFFCPCFPDD.Add(FAGMGGJEEDO.OJFFCPCFPDD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
