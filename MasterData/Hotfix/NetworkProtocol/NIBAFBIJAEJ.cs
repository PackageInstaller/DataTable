using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NIBAFBIJAEJ : IMessage<NIBAFBIJAEJ>, IMessage, IEquatable<NIBAFBIJAEJ>, IDeepCloneable<NIBAFBIJAEJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NIBAFBIJAEJ> MMNJJHHIGGP = new MessageParser<NIBAFBIJAEJ>(() => new NIBAFBIJAEJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CINLPKNICMP = 1;

	private static readonly MapField<uint, GEAEPJCBPKE>.Codec MKFENIDBBPJ = new MapField<uint, GEAEPJCBPKE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GEAEPJCBPKE.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GEAEPJCBPKE> IFMDAHKOHLA = new MapField<uint, GEAEPJCBPKE>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIBAFBIJAEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GEAEPJCBPKE> HENIOGOGFOI => IFMDAHKOHLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IFMDAHKOHLA.CalculateSize(MKFENIDBBPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HENIOGOGFOI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12519u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IFMDAHKOHLA.WriteTo(ref PIDKCNDGKEF, MKFENIDBBPJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				IFMDAHKOHLA.AddEntriesFrom(ref NJLELAOLJLP, MKFENIDBBPJ);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NIBAFBIJAEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HENIOGOGFOI.Equals(FAGMGGJEEDO.HENIOGOGFOI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIBAFBIJAEJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIBAFBIJAEJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIBAFBIJAEJ Clone()
	{
		return new NIBAFBIJAEJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIBAFBIJAEJ(NIBAFBIJAEJ FAGMGGJEEDO)
		: this()
	{
		IFMDAHKOHLA = FAGMGGJEEDO.IFMDAHKOHLA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NIBAFBIJAEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IFMDAHKOHLA.Add(FAGMGGJEEDO.IFMDAHKOHLA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
