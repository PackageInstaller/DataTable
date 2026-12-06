using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JGEGFEPOJHO : IMessage<JGEGFEPOJHO>, IMessage, IEquatable<JGEGFEPOJHO>, IDeepCloneable<JGEGFEPOJHO>, IBufferMessage
{
	private static readonly MessageParser<JGEGFEPOJHO> MMNJJHHIGGP = new MessageParser<JGEGFEPOJHO>(() => new JGEGFEPOJHO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFGCIKJNLPI = 1;

	private static readonly FieldCodec<NJNAFEPJMCE> HMCGEJNAABO = FieldCodec.ForMessage(10u, NJNAFEPJMCE.IDHIIDONIOL);

	private readonly RepeatedField<NJNAFEPJMCE> ACBHBCGNDHA = new RepeatedField<NJNAFEPJMCE>();

	public const int MAKLPKILEOB = 4;

	private uint LFKEBBHNCGG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JGEGFEPOJHO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(33);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NJNAFEPJMCE> LHDJKGFILEN => ACBHBCGNDHA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JFDEKLMNGEM
	{
		get
		{
			return LFKEBBHNCGG;
		}
		set
		{
			LFKEBBHNCGG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ACBHBCGNDHA.WriteTo(ref PIDKCNDGKEF, HMCGEJNAABO);
		if (JFDEKLMNGEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JFDEKLMNGEM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGEGFEPOJHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ACBHBCGNDHA.Add(FAGMGGJEEDO.ACBHBCGNDHA);
			if (FAGMGGJEEDO.JFDEKLMNGEM != 0)
			{
				JFDEKLMNGEM = FAGMGGJEEDO.JFDEKLMNGEM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGEGFEPOJHO(JGEGFEPOJHO FAGMGGJEEDO)
		: this()
	{
		ACBHBCGNDHA = FAGMGGJEEDO.ACBHBCGNDHA.Clone();
		LFKEBBHNCGG = FAGMGGJEEDO.LFKEBBHNCGG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		num ^= ACBHBCGNDHA.GetHashCode();
		if (JFDEKLMNGEM != 0)
		{
			num ^= JFDEKLMNGEM.GetHashCode();
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ACBHBCGNDHA.CalculateSize(HMCGEJNAABO);
		if (JFDEKLMNGEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDEKLMNGEM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JGEGFEPOJHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ACBHBCGNDHA.Equals(FAGMGGJEEDO.ACBHBCGNDHA))
		{
			return false;
		}
		if (JFDEKLMNGEM != FAGMGGJEEDO.JFDEKLMNGEM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGEGFEPOJHO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGEGFEPOJHO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGEGFEPOJHO Clone()
	{
		return new JGEGFEPOJHO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 10u:
				ACBHBCGNDHA.AddEntriesFrom(ref NJLELAOLJLP, HMCGEJNAABO);
				break;
			case 32u:
				JFDEKLMNGEM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
