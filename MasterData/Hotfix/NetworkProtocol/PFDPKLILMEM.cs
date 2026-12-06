using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PFDPKLILMEM : IMessage<PFDPKLILMEM>, IMessage, IEquatable<PFDPKLILMEM>, IDeepCloneable<PFDPKLILMEM>, IBufferMessage
{
	private static readonly MessageParser<PFDPKLILMEM> MMNJJHHIGGP = new MessageParser<PFDPKLILMEM>(() => new PFDPKLILMEM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IPLOCMKNBDH = 1;

	private static readonly MapField<uint, LIHEMPMDILF>.Codec INABFFBNALA = new MapField<uint, LIHEMPMDILF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LIHEMPMDILF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, LIHEMPMDILF> FBIKKLAIJBK = new MapField<uint, LIHEMPMDILF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PFDPKLILMEM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LIHEMPMDILF> GFAOHGIGEOA => FBIKKLAIJBK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFDPKLILMEM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PFDPKLILMEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FBIKKLAIJBK.Add(FAGMGGJEEDO.FBIKKLAIJBK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FBIKKLAIJBK.CalculateSize(INABFFBNALA);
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
		return Equals(FAGMGGJEEDO as PFDPKLILMEM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GFAOHGIGEOA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFDPKLILMEM Clone()
	{
		return new PFDPKLILMEM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PFDPKLILMEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GFAOHGIGEOA.Equals(FAGMGGJEEDO.GFAOHGIGEOA))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFDPKLILMEM(PFDPKLILMEM FAGMGGJEEDO)
		: this()
	{
		FBIKKLAIJBK = FAGMGGJEEDO.FBIKKLAIJBK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				FBIKKLAIJBK.AddEntriesFrom(ref NJLELAOLJLP, INABFFBNALA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FBIKKLAIJBK.WriteTo(ref PIDKCNDGKEF, INABFFBNALA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
