using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GCEHAIOGOMN : IMessage<GCEHAIOGOMN>, IMessage, IEquatable<GCEHAIOGOMN>, IDeepCloneable<GCEHAIOGOMN>, IBufferMessage
{
	private static readonly MessageParser<GCEHAIOGOMN> MMNJJHHIGGP = new MessageParser<GCEHAIOGOMN>(() => new GCEHAIOGOMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HANHMELMOAB = 1;

	private uint OGOGNEBEBMP;

	public const int ABPGPKGPBIC = 2;

	private static readonly FieldCodec<PGCEMCDNEJI> JAHFJNKMDPH = FieldCodec.ForMessage(18u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> ADLOPNMPGNH = new RepeatedField<PGCEMCDNEJI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GCEHAIOGOMN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FGEKFKPFBBB
	{
		get
		{
			return OGOGNEBEBMP;
		}
		set
		{
			OGOGNEBEBMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> HKHNLAKKMGC => ADLOPNMPGNH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCEHAIOGOMN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCEHAIOGOMN(GCEHAIOGOMN FAGMGGJEEDO)
		: this()
	{
		OGOGNEBEBMP = FAGMGGJEEDO.OGOGNEBEBMP;
		ADLOPNMPGNH = FAGMGGJEEDO.ADLOPNMPGNH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GCEHAIOGOMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGEKFKPFBBB != 0)
			{
				FGEKFKPFBBB = FAGMGGJEEDO.FGEKFKPFBBB;
			}
			ADLOPNMPGNH.Add(FAGMGGJEEDO.ADLOPNMPGNH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FGEKFKPFBBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FGEKFKPFBBB);
		}
		ADLOPNMPGNH.WriteTo(ref PIDKCNDGKEF, JAHFJNKMDPH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 8u:
				FGEKFKPFBBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				ADLOPNMPGNH.AddEntriesFrom(ref NJLELAOLJLP, JAHFJNKMDPH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FGEKFKPFBBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGEKFKPFBBB);
		}
		num += ADLOPNMPGNH.CalculateSize(JAHFJNKMDPH);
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
		return Equals(FAGMGGJEEDO as GCEHAIOGOMN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCEHAIOGOMN Clone()
	{
		return new GCEHAIOGOMN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FGEKFKPFBBB != 0)
		{
			num ^= FGEKFKPFBBB.GetHashCode();
		}
		num ^= ADLOPNMPGNH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GCEHAIOGOMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGEKFKPFBBB != FAGMGGJEEDO.FGEKFKPFBBB)
		{
			return false;
		}
		if (!ADLOPNMPGNH.Equals(FAGMGGJEEDO.ADLOPNMPGNH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
