using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GNKICKPIMLI : IMessage<GNKICKPIMLI>, IMessage, IEquatable<GNKICKPIMLI>, IDeepCloneable<GNKICKPIMLI>, IBufferMessage
{
	private static readonly MessageParser<GNKICKPIMLI> MMNJJHHIGGP = new MessageParser<GNKICKPIMLI>(() => new GNKICKPIMLI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECHIHMLDHEO = 1;

	private static readonly MapField<uint, DADENMGKFLC>.Codec MCMJDGCLDDI = new MapField<uint, DADENMGKFLC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DADENMGKFLC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DADENMGKFLC> CKHLJNBABHH = new MapField<uint, DADENMGKFLC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GNKICKPIMLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DADENMGKFLC> NAIBLNPMDLM => CKHLJNBABHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNKICKPIMLI Clone()
	{
		return new GNKICKPIMLI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GNKICKPIMLI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNKICKPIMLI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GNKICKPIMLI(GNKICKPIMLI FAGMGGJEEDO)
		: this()
	{
		CKHLJNBABHH = FAGMGGJEEDO.CKHLJNBABHH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CKHLJNBABHH.WriteTo(ref PIDKCNDGKEF, MCMJDGCLDDI);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GNKICKPIMLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CKHLJNBABHH.Add(FAGMGGJEEDO.CKHLJNBABHH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				CKHLJNBABHH.AddEntriesFrom(ref NJLELAOLJLP, MCMJDGCLDDI);
			}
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
		num ^= NAIBLNPMDLM.GetHashCode();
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
		num += CKHLJNBABHH.CalculateSize(MCMJDGCLDDI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GNKICKPIMLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NAIBLNPMDLM.Equals(FAGMGGJEEDO.NAIBLNPMDLM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
