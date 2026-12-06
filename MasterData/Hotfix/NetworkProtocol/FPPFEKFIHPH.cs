using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FPPFEKFIHPH : IMessage<FPPFEKFIHPH>, IMessage, IEquatable<FPPFEKFIHPH>, IDeepCloneable<FPPFEKFIHPH>, IBufferMessage
{
	private static readonly MessageParser<FPPFEKFIHPH> MMNJJHHIGGP = new MessageParser<FPPFEKFIHPH>(() => new FPPFEKFIHPH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PCOHKLDAGIG = 1;

	private ulong MNJKIFFDCGF;

	public const int BMHEMPABHFJ = 2;

	private static readonly MapField<uint, uint>.Codec CAMJPBHONIC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> JJEMOLPEHOO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FPPFEKFIHPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> MFLEBDMJPEF => JJEMOLPEHOO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPPFEKFIHPH Clone()
	{
		return new FPPFEKFIHPH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPPFEKFIHPH(FPPFEKFIHPH FAGMGGJEEDO)
		: this()
	{
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		JJEMOLPEHOO = FAGMGGJEEDO.JJEMOLPEHOO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IAFJDOGNNLM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IAFJDOGNNLM);
		}
		num += JJEMOLPEHOO.CalculateSize(CAMJPBHONIC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IAFJDOGNNLM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IAFJDOGNNLM);
		}
		JJEMOLPEHOO.WriteTo(ref PIDKCNDGKEF, CAMJPBHONIC);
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
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				JJEMOLPEHOO.AddEntriesFrom(ref NJLELAOLJLP, CAMJPBHONIC);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPPFEKFIHPH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FPPFEKFIHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IAFJDOGNNLM != 0L)
			{
				IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
			}
			JJEMOLPEHOO.Add(FAGMGGJEEDO.JJEMOLPEHOO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IAFJDOGNNLM != 0L)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		num ^= MFLEBDMJPEF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FPPFEKFIHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (!MFLEBDMJPEF.Equals(FAGMGGJEEDO.MFLEBDMJPEF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPPFEKFIHPH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
