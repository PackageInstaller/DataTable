using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOMHMMAADOM : IMessage<OOMHMMAADOM>, IMessage, IEquatable<OOMHMMAADOM>, IDeepCloneable<OOMHMMAADOM>, IBufferMessage
{
	private static readonly MessageParser<OOMHMMAADOM> MMNJJHHIGGP = new MessageParser<OOMHMMAADOM>(() => new OOMHMMAADOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EDJHDOKJHNL = 1;

	private uint MNFFOKOJOHG;

	public const int GCNBJAFMHML = 2;

	private static readonly FieldCodec<uint> BOBDFDKAEIK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OHCAGDOGIBB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OOMHMMAADOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOOAPFJNKIE
	{
		get
		{
			return MNFFOKOJOHG;
		}
		set
		{
			MNFFOKOJOHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EKJCMIJMLDO => OHCAGDOGIBB;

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
	public int CalculateSize()
	{
		int num = 0;
		if (OOOAPFJNKIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOOAPFJNKIE);
		}
		num += OHCAGDOGIBB.CalculateSize(BOBDFDKAEIK);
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
		return Equals(FAGMGGJEEDO as OOMHMMAADOM);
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
				OOOAPFJNKIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OHCAGDOGIBB.AddEntriesFrom(ref NJLELAOLJLP, BOBDFDKAEIK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOMHMMAADOM Clone()
	{
		return new OOMHMMAADOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OOMHMMAADOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOOAPFJNKIE != FAGMGGJEEDO.OOOAPFJNKIE)
		{
			return false;
		}
		if (!OHCAGDOGIBB.Equals(FAGMGGJEEDO.OHCAGDOGIBB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OOMHMMAADOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOOAPFJNKIE != 0)
			{
				OOOAPFJNKIE = FAGMGGJEEDO.OOOAPFJNKIE;
			}
			OHCAGDOGIBB.Add(FAGMGGJEEDO.OHCAGDOGIBB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOMHMMAADOM(OOMHMMAADOM FAGMGGJEEDO)
		: this()
	{
		MNFFOKOJOHG = FAGMGGJEEDO.MNFFOKOJOHG;
		OHCAGDOGIBB = FAGMGGJEEDO.OHCAGDOGIBB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OOOAPFJNKIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOOAPFJNKIE);
		}
		OHCAGDOGIBB.WriteTo(ref PIDKCNDGKEF, BOBDFDKAEIK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOOAPFJNKIE != 0)
		{
			num ^= OOOAPFJNKIE.GetHashCode();
		}
		num ^= OHCAGDOGIBB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOMHMMAADOM()
	{
	}
}
