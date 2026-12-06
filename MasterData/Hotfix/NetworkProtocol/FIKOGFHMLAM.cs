using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FIKOGFHMLAM : IMessage<FIKOGFHMLAM>, IMessage, IEquatable<FIKOGFHMLAM>, IDeepCloneable<FIKOGFHMLAM>, IBufferMessage
{
	private static readonly MessageParser<FIKOGFHMLAM> MMNJJHHIGGP = new MessageParser<FIKOGFHMLAM>(() => new FIKOGFHMLAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KEPFJOIMKKF = 1;

	private static readonly MapField<uint, NKLEGIEMJLB>.Codec FDFPEPACGAP = new MapField<uint, NKLEGIEMJLB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NKLEGIEMJLB.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NKLEGIEMJLB> MOGLNEODPEP = new MapField<uint, NKLEGIEMJLB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FIKOGFHMLAM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NoticeReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NKLEGIEMJLB> CKDEHKLDBMI => MOGLNEODPEP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FIKOGFHMLAM Clone()
	{
		return new FIKOGFHMLAM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIKOGFHMLAM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FIKOGFHMLAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CKDEHKLDBMI.Equals(FAGMGGJEEDO.CKDEHKLDBMI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MOGLNEODPEP.WriteTo(ref PIDKCNDGKEF, FDFPEPACGAP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MOGLNEODPEP.CalculateSize(FDFPEPACGAP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FIKOGFHMLAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MOGLNEODPEP.Add(FAGMGGJEEDO.MOGLNEODPEP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CKDEHKLDBMI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				MOGLNEODPEP.AddEntriesFrom(ref NJLELAOLJLP, FDFPEPACGAP);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIKOGFHMLAM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIKOGFHMLAM(FIKOGFHMLAM FAGMGGJEEDO)
		: this()
	{
		MOGLNEODPEP = FAGMGGJEEDO.MOGLNEODPEP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
