using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HCMAGIHJBIN : IMessage<HCMAGIHJBIN>, IMessage, IEquatable<HCMAGIHJBIN>, IDeepCloneable<HCMAGIHJBIN>, IBufferMessage
{
	private static readonly MessageParser<HCMAGIHJBIN> MMNJJHHIGGP = new MessageParser<HCMAGIHJBIN>(() => new HCMAGIHJBIN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EGJDCGCOOFD = 3;

	private uint KPLCKDANNOL;

	public const int AIPMPKFPEDG = 4;

	private ulong JCAIAPCJLCG;

	public const int PACHANKPABN = 6;

	private static readonly FieldCodec<ulong> BPFJKLEMKOJ = FieldCodec.ForUInt64(50u);

	private readonly RepeatedField<ulong> POCAIDLMDID = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HCMAGIHJBIN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KEEJGEGMCIC
	{
		get
		{
			return KPLCKDANNOL;
		}
		set
		{
			KPLCKDANNOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MEFFHLHPJIC
	{
		get
		{
			return JCAIAPCJLCG;
		}
		set
		{
			JCAIAPCJLCG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> JGDNLJIIALN => POCAIDLMDID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KEEJGEGMCIC != 0)
		{
			num ^= KEEJGEGMCIC.GetHashCode();
		}
		if (MEFFHLHPJIC != 0L)
		{
			num ^= MEFFHLHPJIC.GetHashCode();
		}
		num ^= POCAIDLMDID.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 24u:
				KEEJGEGMCIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MEFFHLHPJIC = NJLELAOLJLP.ReadUInt64();
				break;
			case 48u:
			case 50u:
				POCAIDLMDID.AddEntriesFrom(ref NJLELAOLJLP, BPFJKLEMKOJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KEEJGEGMCIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEEJGEGMCIC);
		}
		if (MEFFHLHPJIC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MEFFHLHPJIC);
		}
		num += POCAIDLMDID.CalculateSize(BPFJKLEMKOJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCMAGIHJBIN(HCMAGIHJBIN FAGMGGJEEDO)
		: this()
	{
		KPLCKDANNOL = FAGMGGJEEDO.KPLCKDANNOL;
		JCAIAPCJLCG = FAGMGGJEEDO.JCAIAPCJLCG;
		POCAIDLMDID = FAGMGGJEEDO.POCAIDLMDID.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KEEJGEGMCIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KEEJGEGMCIC);
		}
		if (MEFFHLHPJIC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(MEFFHLHPJIC);
		}
		POCAIDLMDID.WriteTo(ref PIDKCNDGKEF, BPFJKLEMKOJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCMAGIHJBIN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCMAGIHJBIN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HCMAGIHJBIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KEEJGEGMCIC != 0)
			{
				KEEJGEGMCIC = FAGMGGJEEDO.KEEJGEGMCIC;
			}
			if (FAGMGGJEEDO.MEFFHLHPJIC != 0L)
			{
				MEFFHLHPJIC = FAGMGGJEEDO.MEFFHLHPJIC;
			}
			POCAIDLMDID.Add(FAGMGGJEEDO.POCAIDLMDID);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCMAGIHJBIN Clone()
	{
		return new HCMAGIHJBIN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HCMAGIHJBIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KEEJGEGMCIC != FAGMGGJEEDO.KEEJGEGMCIC)
		{
			return false;
		}
		if (MEFFHLHPJIC != FAGMGGJEEDO.MEFFHLHPJIC)
		{
			return false;
		}
		if (!POCAIDLMDID.Equals(FAGMGGJEEDO.POCAIDLMDID))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
