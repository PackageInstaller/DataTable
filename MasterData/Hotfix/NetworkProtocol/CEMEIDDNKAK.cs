using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CEMEIDDNKAK : IMessage<CEMEIDDNKAK>, IMessage, IEquatable<CEMEIDDNKAK>, IDeepCloneable<CEMEIDDNKAK>, IBufferMessage
{
	private static readonly MessageParser<CEMEIDDNKAK> MMNJJHHIGGP = new MessageParser<CEMEIDDNKAK>(() => new CEMEIDDNKAK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FILAPEDCHHM = 4;

	private static readonly FieldCodec<uint> GCJEHILPBOO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AAIBPHIEJCO = new RepeatedField<uint>();

	public const int NKNMHLACOHC = 6;

	private double AACEGJBIMID;

	public const int AAHBJBGMHJE = 7;

	private uint GDNCBGOLJLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CEMEIDDNKAK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AGNPPFAKKBI => AAIBPHIEJCO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double JNMBCMFDCOD
	{
		get
		{
			return AACEGJBIMID;
		}
		set
		{
			AACEGJBIMID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJOABHBFOCO
	{
		get
		{
			return GDNCBGOLJLA;
		}
		set
		{
			GDNCBGOLJLA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEMEIDDNKAK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEMEIDDNKAK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEMEIDDNKAK Clone()
	{
		return new CEMEIDDNKAK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CEMEIDDNKAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AAIBPHIEJCO.Add(FAGMGGJEEDO.AAIBPHIEJCO);
			if (FAGMGGJEEDO.JNMBCMFDCOD != 0.0)
			{
				JNMBCMFDCOD = FAGMGGJEEDO.JNMBCMFDCOD;
			}
			if (FAGMGGJEEDO.BJOABHBFOCO != 0)
			{
				BJOABHBFOCO = FAGMGGJEEDO.BJOABHBFOCO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AAIBPHIEJCO.GetHashCode();
		if (JNMBCMFDCOD != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(JNMBCMFDCOD);
		}
		if (BJOABHBFOCO != 0)
		{
			num ^= BJOABHBFOCO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CEMEIDDNKAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AAIBPHIEJCO.Equals(FAGMGGJEEDO.AAIBPHIEJCO))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(JNMBCMFDCOD, FAGMGGJEEDO.JNMBCMFDCOD))
		{
			return false;
		}
		if (BJOABHBFOCO != FAGMGGJEEDO.BJOABHBFOCO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEMEIDDNKAK(CEMEIDDNKAK FAGMGGJEEDO)
		: this()
	{
		AAIBPHIEJCO = FAGMGGJEEDO.AAIBPHIEJCO.Clone();
		AACEGJBIMID = FAGMGGJEEDO.AACEGJBIMID;
		GDNCBGOLJLA = FAGMGGJEEDO.GDNCBGOLJLA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 32u:
			case 34u:
				AAIBPHIEJCO.AddEntriesFrom(ref NJLELAOLJLP, GCJEHILPBOO);
				break;
			case 49u:
				JNMBCMFDCOD = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				BJOABHBFOCO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AAIBPHIEJCO.CalculateSize(GCJEHILPBOO);
		if (JNMBCMFDCOD != 0.0)
		{
			num += 9;
		}
		if (BJOABHBFOCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJOABHBFOCO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AAIBPHIEJCO.WriteTo(ref PIDKCNDGKEF, GCJEHILPBOO);
		if (JNMBCMFDCOD != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(JNMBCMFDCOD);
		}
		if (BJOABHBFOCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BJOABHBFOCO);
		}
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
}
