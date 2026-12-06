using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LDDLNEKIENA : IMessage<LDDLNEKIENA>, IMessage, IEquatable<LDDLNEKIENA>, IDeepCloneable<LDDLNEKIENA>, IBufferMessage
{
	private static readonly MessageParser<LDDLNEKIENA> MMNJJHHIGGP = new MessageParser<LDDLNEKIENA>(() => new LDDLNEKIENA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMMEHNFNKFM = 1;

	private uint BFFCAJPHALA;

	public const int JJFHAMCBNBA = 3;

	private static readonly FieldCodec<FCCBPBKGKCN> GNHJNGNFIJH = FieldCodec.ForMessage(26u, FCCBPBKGKCN.IDHIIDONIOL);

	private readonly RepeatedField<FCCBPBKGKCN> JDLPEGOMGBB = new RepeatedField<FCCBPBKGKCN>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LDDLNEKIENA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HDEKOGOEOCI
	{
		get
		{
			return BFFCAJPHALA;
		}
		set
		{
			BFFCAJPHALA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FCCBPBKGKCN> MLHAJDCDKGI => JDLPEGOMGBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LDDLNEKIENA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HDEKOGOEOCI != 0)
			{
				HDEKOGOEOCI = FAGMGGJEEDO.HDEKOGOEOCI;
			}
			JDLPEGOMGBB.Add(FAGMGGJEEDO.JDLPEGOMGBB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LDDLNEKIENA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HDEKOGOEOCI != FAGMGGJEEDO.HDEKOGOEOCI)
		{
			return false;
		}
		if (!JDLPEGOMGBB.Equals(FAGMGGJEEDO.JDLPEGOMGBB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HDEKOGOEOCI != 0)
		{
			num ^= HDEKOGOEOCI.GetHashCode();
		}
		num ^= JDLPEGOMGBB.GetHashCode();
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
		return Equals(FAGMGGJEEDO as LDDLNEKIENA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDDLNEKIENA(LDDLNEKIENA FAGMGGJEEDO)
		: this()
	{
		BFFCAJPHALA = FAGMGGJEEDO.BFFCAJPHALA;
		JDLPEGOMGBB = FAGMGGJEEDO.JDLPEGOMGBB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HDEKOGOEOCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDEKOGOEOCI);
		}
		num += JDLPEGOMGBB.CalculateSize(GNHJNGNFIJH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				HDEKOGOEOCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JDLPEGOMGBB.AddEntriesFrom(ref NJLELAOLJLP, GNHJNGNFIJH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HDEKOGOEOCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HDEKOGOEOCI);
		}
		JDLPEGOMGBB.WriteTo(ref PIDKCNDGKEF, GNHJNGNFIJH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDDLNEKIENA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDDLNEKIENA Clone()
	{
		return new LDDLNEKIENA(this);
	}
}
