using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AIBBIKEOIOJ : IMessage<AIBBIKEOIOJ>, IMessage, IEquatable<AIBBIKEOIOJ>, IDeepCloneable<AIBBIKEOIOJ>, IBufferMessage
{
	private static readonly MessageParser<AIBBIKEOIOJ> MMNJJHHIGGP = new MessageParser<AIBBIKEOIOJ>(() => new AIBBIKEOIOJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECIEKJGNKJC = 1;

	private uint PLBKMBPGKKC;

	public const int HLJMJENHKBK = 2;

	private static readonly FieldCodec<DOLMMFBECKG> PDEODCFAEOK = FieldCodec.ForMessage(18u, DOLMMFBECKG.IDHIIDONIOL);

	private readonly RepeatedField<DOLMMFBECKG> NHFJEOKPFPJ = new RepeatedField<DOLMMFBECKG>();

	public const int NKLGIOJLILH = 3;

	private static readonly FieldCodec<uint> GDDEMIJAJLL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AMICEACFCLL = new RepeatedField<uint>();

	public const int HCFDGODIDDL = 4;

	private static readonly FieldCodec<uint> GNPENHABDPG = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JKOIKMDNEPG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AIBBIKEOIOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityAmoTescoReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FKCGMDOLMEF
	{
		get
		{
			return PLBKMBPGKKC;
		}
		set
		{
			PLBKMBPGKKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DOLMMFBECKG> IDLLAADLCJF => NHFJEOKPFPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DGPDGEHILJA => AMICEACFCLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IAFGCNBFPMI => JKOIKMDNEPG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FKCGMDOLMEF != 0)
		{
			num ^= FKCGMDOLMEF.GetHashCode();
		}
		num ^= NHFJEOKPFPJ.GetHashCode();
		num ^= AMICEACFCLL.GetHashCode();
		num ^= JKOIKMDNEPG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FKCGMDOLMEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FKCGMDOLMEF);
		}
		NHFJEOKPFPJ.WriteTo(ref PIDKCNDGKEF, PDEODCFAEOK);
		AMICEACFCLL.WriteTo(ref PIDKCNDGKEF, GDDEMIJAJLL);
		JKOIKMDNEPG.WriteTo(ref PIDKCNDGKEF, GNPENHABDPG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIBBIKEOIOJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AIBBIKEOIOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FKCGMDOLMEF != FAGMGGJEEDO.FKCGMDOLMEF)
		{
			return false;
		}
		if (!NHFJEOKPFPJ.Equals(FAGMGGJEEDO.NHFJEOKPFPJ))
		{
			return false;
		}
		if (!AMICEACFCLL.Equals(FAGMGGJEEDO.AMICEACFCLL))
		{
			return false;
		}
		if (!JKOIKMDNEPG.Equals(FAGMGGJEEDO.JKOIKMDNEPG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIBBIKEOIOJ Clone()
	{
		return new AIBBIKEOIOJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AIBBIKEOIOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FKCGMDOLMEF != 0)
			{
				FKCGMDOLMEF = FAGMGGJEEDO.FKCGMDOLMEF;
			}
			NHFJEOKPFPJ.Add(FAGMGGJEEDO.NHFJEOKPFPJ);
			AMICEACFCLL.Add(FAGMGGJEEDO.AMICEACFCLL);
			JKOIKMDNEPG.Add(FAGMGGJEEDO.JKOIKMDNEPG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				FKCGMDOLMEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NHFJEOKPFPJ.AddEntriesFrom(ref NJLELAOLJLP, PDEODCFAEOK);
				break;
			case 24u:
			case 26u:
				AMICEACFCLL.AddEntriesFrom(ref NJLELAOLJLP, GDDEMIJAJLL);
				break;
			case 32u:
			case 34u:
				JKOIKMDNEPG.AddEntriesFrom(ref NJLELAOLJLP, GNPENHABDPG);
				break;
			}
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
	public int CalculateSize()
	{
		int num = 0;
		if (FKCGMDOLMEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCGMDOLMEF);
		}
		num += NHFJEOKPFPJ.CalculateSize(PDEODCFAEOK);
		num += AMICEACFCLL.CalculateSize(GDDEMIJAJLL);
		num += JKOIKMDNEPG.CalculateSize(GNPENHABDPG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AIBBIKEOIOJ(AIBBIKEOIOJ FAGMGGJEEDO)
		: this()
	{
		PLBKMBPGKKC = FAGMGGJEEDO.PLBKMBPGKKC;
		NHFJEOKPFPJ = FAGMGGJEEDO.NHFJEOKPFPJ.Clone();
		AMICEACFCLL = FAGMGGJEEDO.AMICEACFCLL.Clone();
		JKOIKMDNEPG = FAGMGGJEEDO.JKOIKMDNEPG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIBBIKEOIOJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
