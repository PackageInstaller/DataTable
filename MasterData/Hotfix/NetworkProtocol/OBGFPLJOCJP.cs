using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OBGFPLJOCJP : IMessage<OBGFPLJOCJP>, IMessage, IEquatable<OBGFPLJOCJP>, IDeepCloneable<OBGFPLJOCJP>, IBufferMessage
{
	private static readonly MessageParser<OBGFPLJOCJP> MMNJJHHIGGP = new MessageParser<OBGFPLJOCJP>(() => new OBGFPLJOCJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LIMJGOOJELB = 1;

	private static readonly MapField<uint, uint>.Codec CDMHCMJEKGG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> BFMJDCHJIKG = new MapField<uint, uint>();

	public const int HCADNPFCBOA = 2;

	private static readonly MapField<long, uint>.Codec DHIAFGLDONF = new MapField<long, uint>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<long, uint> KJHDPMEKIEL = new MapField<long, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OBGFPLJOCJP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OAEKDPPHBAH => BFMJDCHJIKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, uint> NHPBMHOLNIJ => KJHDPMEKIEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBGFPLJOCJP Clone()
	{
		return new OBGFPLJOCJP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBGFPLJOCJP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BFMJDCHJIKG.CalculateSize(CDMHCMJEKGG);
		num += KJHDPMEKIEL.CalculateSize(DHIAFGLDONF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OBGFPLJOCJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OAEKDPPHBAH.Equals(FAGMGGJEEDO.OAEKDPPHBAH))
		{
			return false;
		}
		if (!NHPBMHOLNIJ.Equals(FAGMGGJEEDO.NHPBMHOLNIJ))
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
			case 10u:
				BFMJDCHJIKG.AddEntriesFrom(ref NJLELAOLJLP, CDMHCMJEKGG);
				break;
			case 18u:
				KJHDPMEKIEL.AddEntriesFrom(ref NJLELAOLJLP, DHIAFGLDONF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OBGFPLJOCJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BFMJDCHJIKG.Add(FAGMGGJEEDO.BFMJDCHJIKG);
			KJHDPMEKIEL.Add(FAGMGGJEEDO.KJHDPMEKIEL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OAEKDPPHBAH.GetHashCode();
		num ^= NHPBMHOLNIJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BFMJDCHJIKG.WriteTo(ref PIDKCNDGKEF, CDMHCMJEKGG);
		KJHDPMEKIEL.WriteTo(ref PIDKCNDGKEF, DHIAFGLDONF);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBGFPLJOCJP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBGFPLJOCJP(OBGFPLJOCJP FAGMGGJEEDO)
		: this()
	{
		BFMJDCHJIKG = FAGMGGJEEDO.BFMJDCHJIKG.Clone();
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
