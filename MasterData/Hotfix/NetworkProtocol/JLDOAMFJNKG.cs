using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class JLDOAMFJNKG : IMessage<JLDOAMFJNKG>, IMessage, IEquatable<JLDOAMFJNKG>, IDeepCloneable<JLDOAMFJNKG>, IBufferMessage
{
	private static readonly MessageParser<JLDOAMFJNKG> MMNJJHHIGGP = new MessageParser<JLDOAMFJNKG>(() => new JLDOAMFJNKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FPKJGMFJIID = 1;

	private uint PJKNLKLMBEO;

	public const int BLPLAKFCNCO = 2;

	private static readonly MapField<uint, bool>.Codec BIJHLGEELCB = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> KLAGOBCNFDL = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JLDOAMFJNKG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JIPCCPADALL
	{
		get
		{
			return PJKNLKLMBEO;
		}
		set
		{
			PJKNLKLMBEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> EGBEIKFJMBO => KLAGOBCNFDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JLDOAMFJNKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JIPCCPADALL != FAGMGGJEEDO.JIPCCPADALL)
		{
			return false;
		}
		if (!EGBEIKFJMBO.Equals(FAGMGGJEEDO.EGBEIKFJMBO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIPCCPADALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JIPCCPADALL);
		}
		KLAGOBCNFDL.WriteTo(ref PIDKCNDGKEF, BIJHLGEELCB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public JLDOAMFJNKG Clone()
	{
		return new JLDOAMFJNKG(this);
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
			case 8u:
				JIPCCPADALL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KLAGOBCNFDL.AddEntriesFrom(ref NJLELAOLJLP, BIJHLGEELCB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLDOAMFJNKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JIPCCPADALL != 0)
		{
			num ^= JIPCCPADALL.GetHashCode();
		}
		num ^= EGBEIKFJMBO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLDOAMFJNKG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JIPCCPADALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCCPADALL);
		}
		num += KLAGOBCNFDL.CalculateSize(BIJHLGEELCB);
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
	public void MergeFrom(JLDOAMFJNKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JIPCCPADALL != 0)
			{
				JIPCCPADALL = FAGMGGJEEDO.JIPCCPADALL;
			}
			KLAGOBCNFDL.Add(FAGMGGJEEDO.KLAGOBCNFDL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLDOAMFJNKG(JLDOAMFJNKG FAGMGGJEEDO)
		: this()
	{
		PJKNLKLMBEO = FAGMGGJEEDO.PJKNLKLMBEO;
		KLAGOBCNFDL = FAGMGGJEEDO.KLAGOBCNFDL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
