using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GGKFBLEKFKF : IMessage<GGKFBLEKFKF>, IMessage, IEquatable<GGKFBLEKFKF>, IDeepCloneable<GGKFBLEKFKF>, IBufferMessage
{
	private static readonly MessageParser<GGKFBLEKFKF> MMNJJHHIGGP = new MessageParser<GGKFBLEKFKF>(() => new GGKFBLEKFKF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHPJOHKJKLC = 1;

	private static readonly MapField<uint, KHNCJGKDEIH>.Codec PNOKKAPNHFI = new MapField<uint, KHNCJGKDEIH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KHNCJGKDEIH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KHNCJGKDEIH> APJKMEINPDP = new MapField<uint, KHNCJGKDEIH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GGKFBLEKFKF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RobotChatReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KHNCJGKDEIH> HEDMDHICBDL => APJKMEINPDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GGKFBLEKFKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HEDMDHICBDL.Equals(FAGMGGJEEDO.HEDMDHICBDL))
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				APJKMEINPDP.AddEntriesFrom(ref NJLELAOLJLP, PNOKKAPNHFI);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GGKFBLEKFKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			APJKMEINPDP.Add(FAGMGGJEEDO.APJKMEINPDP);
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
	public override string ToString()
	{
		return string.Empty;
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
		return Equals(FAGMGGJEEDO as GGKFBLEKFKF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGKFBLEKFKF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += APJKMEINPDP.CalculateSize(PNOKKAPNHFI);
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
		num ^= HEDMDHICBDL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		APJKMEINPDP.WriteTo(ref PIDKCNDGKEF, PNOKKAPNHFI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGKFBLEKFKF(GGKFBLEKFKF FAGMGGJEEDO)
		: this()
	{
		APJKMEINPDP = FAGMGGJEEDO.APJKMEINPDP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGKFBLEKFKF Clone()
	{
		return new GGKFBLEKFKF(this);
	}
}
