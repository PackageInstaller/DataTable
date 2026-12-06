using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DDKEDKPKKHO : IMessage<DDKEDKPKKHO>, IMessage, IEquatable<DDKEDKPKKHO>, IDeepCloneable<DDKEDKPKKHO>, IBufferMessage
{
	private static readonly MessageParser<DDKEDKPKKHO> MMNJJHHIGGP = new MessageParser<DDKEDKPKKHO>(() => new DDKEDKPKKHO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ODMOGAHAJKG = 1;

	private uint NBDAKMCKLJI;

	public const int FPALKJOPLLN = 2;

	private static readonly MapField<uint, uint>.Codec PJLHAOCPFPJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> ALOLBLOMDDM = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DDKEDKPKKHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOOIMHAIDBI
	{
		get
		{
			return NBDAKMCKLJI;
		}
		set
		{
			NBDAKMCKLJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> HKHOICDFLJH => ALOLBLOMDDM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DDKEDKPKKHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOOIMHAIDBI != 0)
			{
				BOOIMHAIDBI = FAGMGGJEEDO.BOOIMHAIDBI;
			}
			ALOLBLOMDDM.Add(FAGMGGJEEDO.ALOLBLOMDDM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDKEDKPKKHO Clone()
	{
		return new DDKEDKPKKHO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDKEDKPKKHO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOOIMHAIDBI != 0)
		{
			num ^= BOOIMHAIDBI.GetHashCode();
		}
		num ^= HKHOICDFLJH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DDKEDKPKKHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOOIMHAIDBI != FAGMGGJEEDO.BOOIMHAIDBI)
		{
			return false;
		}
		if (!HKHOICDFLJH.Equals(FAGMGGJEEDO.HKHOICDFLJH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BOOIMHAIDBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOOIMHAIDBI);
		}
		num += ALOLBLOMDDM.CalculateSize(PJLHAOCPFPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDKEDKPKKHO(DDKEDKPKKHO FAGMGGJEEDO)
		: this()
	{
		NBDAKMCKLJI = FAGMGGJEEDO.NBDAKMCKLJI;
		ALOLBLOMDDM = FAGMGGJEEDO.ALOLBLOMDDM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDKEDKPKKHO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOOIMHAIDBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOOIMHAIDBI);
		}
		ALOLBLOMDDM.WriteTo(ref PIDKCNDGKEF, PJLHAOCPFPJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				BOOIMHAIDBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				ALOLBLOMDDM.AddEntriesFrom(ref NJLELAOLJLP, PJLHAOCPFPJ);
				break;
			}
		}
	}
}
