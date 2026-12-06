using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KCDIFBIOEOF : IMessage<KCDIFBIOEOF>, IMessage, IEquatable<KCDIFBIOEOF>, IDeepCloneable<KCDIFBIOEOF>, IBufferMessage
{
	private static readonly MessageParser<KCDIFBIOEOF> MMNJJHHIGGP = new MessageParser<KCDIFBIOEOF>(() => new KCDIFBIOEOF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ONJMPFGBKPE = 1;

	private static readonly FieldCodec<CLCENBPJDCN> CHEBBENFJOL = FieldCodec.ForMessage(10u, CLCENBPJDCN.IDHIIDONIOL);

	private readonly RepeatedField<CLCENBPJDCN> MEGPBCKPEAP = new RepeatedField<CLCENBPJDCN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KCDIFBIOEOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CLCENBPJDCN> BEFEMBCODGO => MEGPBCKPEAP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KCDIFBIOEOF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KCDIFBIOEOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MEGPBCKPEAP.Add(FAGMGGJEEDO.MEGPBCKPEAP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCDIFBIOEOF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCDIFBIOEOF Clone()
	{
		return new KCDIFBIOEOF(this);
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
				MEGPBCKPEAP.AddEntriesFrom(ref NJLELAOLJLP, CHEBBENFJOL);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MEGPBCKPEAP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KCDIFBIOEOF(KCDIFBIOEOF FAGMGGJEEDO)
		: this()
	{
		MEGPBCKPEAP = FAGMGGJEEDO.MEGPBCKPEAP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KCDIFBIOEOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MEGPBCKPEAP.Equals(FAGMGGJEEDO.MEGPBCKPEAP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MEGPBCKPEAP.WriteTo(ref PIDKCNDGKEF, CHEBBENFJOL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MEGPBCKPEAP.CalculateSize(CHEBBENFJOL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
}
