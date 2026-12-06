using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOADCNAOJLM : IMessage<OOADCNAOJLM>, IMessage, IEquatable<OOADCNAOJLM>, IDeepCloneable<OOADCNAOJLM>, IBufferMessage
{
	private static readonly MessageParser<OOADCNAOJLM> MMNJJHHIGGP = new MessageParser<OOADCNAOJLM>(() => new OOADCNAOJLM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int OGLAIJFCCMC = 2;

	private static readonly FieldCodec<uint> KAHDFMEBKDE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DKPKAHOMFFC = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OOADCNAOJLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BJJDGJBHGNC => DKPKAHOMFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OOADCNAOJLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			DKPKAHOMFFC.Add(FAGMGGJEEDO.DKPKAHOMFFC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		num += DKPKAHOMFFC.CalculateSize(KAHDFMEBKDE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		DKPKAHOMFFC.WriteTo(ref PIDKCNDGKEF, KAHDFMEBKDE);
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
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		num ^= DKPKAHOMFFC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOADCNAOJLM(OOADCNAOJLM FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOADCNAOJLM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOADCNAOJLM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOADCNAOJLM Clone()
	{
		return new OOADCNAOJLM(this);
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				DKPKAHOMFFC.AddEntriesFrom(ref NJLELAOLJLP, KAHDFMEBKDE);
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
	public bool Equals(OOADCNAOJLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!DKPKAHOMFFC.Equals(FAGMGGJEEDO.DKPKAHOMFFC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
