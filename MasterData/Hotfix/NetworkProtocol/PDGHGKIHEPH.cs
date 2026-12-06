using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PDGHGKIHEPH : IMessage<PDGHGKIHEPH>, IMessage, IEquatable<PDGHGKIHEPH>, IDeepCloneable<PDGHGKIHEPH>, IBufferMessage
{
	private static readonly MessageParser<PDGHGKIHEPH> MMNJJHHIGGP = new MessageParser<PDGHGKIHEPH>(() => new PDGHGKIHEPH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BGDJNHAIAIF = 1;

	private static readonly MapField<ulong, DPBKGPPDIGP>.Codec KMOGIAFAHPP = new MapField<ulong, DPBKGPPDIGP>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, DPBKGPPDIGP.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, DPBKGPPDIGP> JDFNJLNCPPH = new MapField<ulong, DPBKGPPDIGP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PDGHGKIHEPH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatRoomReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, DPBKGPPDIGP> MAIGBCOPHLC => JDFNJLNCPPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PDGHGKIHEPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MAIGBCOPHLC.Equals(FAGMGGJEEDO.MAIGBCOPHLC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JDFNJLNCPPH.WriteTo(ref PIDKCNDGKEF, KMOGIAFAHPP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PDGHGKIHEPH(PDGHGKIHEPH FAGMGGJEEDO)
		: this()
	{
		JDFNJLNCPPH = FAGMGGJEEDO.JDFNJLNCPPH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				JDFNJLNCPPH.AddEntriesFrom(ref NJLELAOLJLP, KMOGIAFAHPP);
			}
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
	public int CalculateSize()
	{
		int num = 0;
		num += JDFNJLNCPPH.CalculateSize(KMOGIAFAHPP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PDGHGKIHEPH Clone()
	{
		return new PDGHGKIHEPH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDGHGKIHEPH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PDGHGKIHEPH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PDGHGKIHEPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JDFNJLNCPPH.Add(FAGMGGJEEDO.JDFNJLNCPPH);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MAIGBCOPHLC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
