using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KDIDIANJOBO : IMessage<KDIDIANJOBO>, IMessage, IEquatable<KDIDIANJOBO>, IDeepCloneable<KDIDIANJOBO>, IBufferMessage
{
	private static readonly MessageParser<KDIDIANJOBO> MMNJJHHIGGP = new MessageParser<KDIDIANJOBO>(() => new KDIDIANJOBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFLHKMKEIPJ = 1;

	private static readonly MapField<ulong, GLAALLKNIED>.Codec IJFIHBGAGNO = new MapField<ulong, GLAALLKNIED>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, GLAALLKNIED.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, GLAALLKNIED> NIHGCGJIOPB = new MapField<ulong, GLAALLKNIED>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KDIDIANJOBO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommonStatReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, GLAALLKNIED> NMDEIGADJOP => NIHGCGJIOPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KDIDIANJOBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NMDEIGADJOP.Equals(FAGMGGJEEDO.NMDEIGADJOP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NIHGCGJIOPB.WriteTo(ref PIDKCNDGKEF, IJFIHBGAGNO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NIHGCGJIOPB.CalculateSize(IJFIHBGAGNO);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDIDIANJOBO Clone()
	{
		return new KDIDIANJOBO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDIDIANJOBO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KDIDIANJOBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NIHGCGJIOPB.Add(FAGMGGJEEDO.NIHGCGJIOPB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDIDIANJOBO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDIDIANJOBO(KDIDIANJOBO FAGMGGJEEDO)
		: this()
	{
		NIHGCGJIOPB = FAGMGGJEEDO.NIHGCGJIOPB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NIHGCGJIOPB.AddEntriesFrom(ref NJLELAOLJLP, IJFIHBGAGNO);
			}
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NMDEIGADJOP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
