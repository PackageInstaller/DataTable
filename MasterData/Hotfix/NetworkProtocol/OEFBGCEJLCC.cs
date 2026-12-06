using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OEFBGCEJLCC : IMessage<OEFBGCEJLCC>, IMessage, IEquatable<OEFBGCEJLCC>, IDeepCloneable<OEFBGCEJLCC>, IBufferMessage
{
	private static readonly MessageParser<OEFBGCEJLCC> MMNJJHHIGGP = new MessageParser<OEFBGCEJLCC>(() => new OEFBGCEJLCC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ONLHHDMDDPL = 1;

	private static readonly MapField<uint, long>.Codec NPEHNLEKIHK = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 10u);

	private readonly MapField<uint, long> AFMBMPONJAA = new MapField<uint, long>();

	public const int LKOGKOHIKOL = 2;

	private static readonly MapField<uint, long>.Codec BJGOJHJDEDJ = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 18u);

	private readonly MapField<uint, long> AAMBJCCDHAK = new MapField<uint, long>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OEFBGCEJLCC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> PFKHHCLLGDN => AFMBMPONJAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, long> AHAJGMLIJFK => AAMBJCCDHAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OEFBGCEJLCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AFMBMPONJAA.Add(FAGMGGJEEDO.AFMBMPONJAA);
			AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AFMBMPONJAA.WriteTo(ref PIDKCNDGKEF, NPEHNLEKIHK);
		AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, BJGOJHJDEDJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEFBGCEJLCC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEFBGCEJLCC Clone()
	{
		return new OEFBGCEJLCC(this);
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
	public OEFBGCEJLCC(OEFBGCEJLCC FAGMGGJEEDO)
		: this()
	{
		AFMBMPONJAA = FAGMGGJEEDO.AFMBMPONJAA.Clone();
		AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OEFBGCEJLCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PFKHHCLLGDN.Equals(FAGMGGJEEDO.PFKHHCLLGDN))
		{
			return false;
		}
		if (!AHAJGMLIJFK.Equals(FAGMGGJEEDO.AHAJGMLIJFK))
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
			case 10u:
				AFMBMPONJAA.AddEntriesFrom(ref NJLELAOLJLP, NPEHNLEKIHK);
				break;
			case 18u:
				AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, BJGOJHJDEDJ);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AFMBMPONJAA.CalculateSize(NPEHNLEKIHK);
		num += AAMBJCCDHAK.CalculateSize(BJGOJHJDEDJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PFKHHCLLGDN.GetHashCode();
		num ^= AHAJGMLIJFK.GetHashCode();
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
		return Equals(FAGMGGJEEDO as OEFBGCEJLCC);
	}
}
