using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BKKOENHAECH : IMessage<BKKOENHAECH>, IMessage, IEquatable<BKKOENHAECH>, IDeepCloneable<BKKOENHAECH>, IBufferMessage
{
	private static readonly MessageParser<BKKOENHAECH> MMNJJHHIGGP = new MessageParser<BKKOENHAECH>(() => new BKKOENHAECH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IADJHCMFLKN = 1;

	private static readonly FieldCodec<uint> MBFJHIJFHLF = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> DCCDMBIHFAA = new RepeatedField<uint>();

	public const int DKIJFLMALHK = 2;

	private static readonly FieldCodec<uint> HPJPEJDHDHE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BGFJFLLFLHF = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BKKOENHAECH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(194);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ICIODDHNOAH => DCCDMBIHFAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KAPIFDKOLIE => BGFJFLLFLHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DCCDMBIHFAA.WriteTo(ref PIDKCNDGKEF, MBFJHIJFHLF);
		BGFJFLLFLHF.WriteTo(ref PIDKCNDGKEF, HPJPEJDHDHE);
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
		num ^= DCCDMBIHFAA.GetHashCode();
		num ^= BGFJFLLFLHF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKKOENHAECH()
	{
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
			case 10u:
				DCCDMBIHFAA.AddEntriesFrom(ref NJLELAOLJLP, MBFJHIJFHLF);
				break;
			case 16u:
			case 18u:
				BGFJFLLFLHF.AddEntriesFrom(ref NJLELAOLJLP, HPJPEJDHDHE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKKOENHAECH Clone()
	{
		return new BKKOENHAECH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DCCDMBIHFAA.CalculateSize(MBFJHIJFHLF);
		num += BGFJFLLFLHF.CalculateSize(HPJPEJDHDHE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKKOENHAECH(BKKOENHAECH FAGMGGJEEDO)
		: this()
	{
		DCCDMBIHFAA = FAGMGGJEEDO.DCCDMBIHFAA.Clone();
		BGFJFLLFLHF = FAGMGGJEEDO.BGFJFLLFLHF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BKKOENHAECH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DCCDMBIHFAA.Equals(FAGMGGJEEDO.DCCDMBIHFAA))
		{
			return false;
		}
		if (!BGFJFLLFLHF.Equals(FAGMGGJEEDO.BGFJFLLFLHF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BKKOENHAECH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DCCDMBIHFAA.Add(FAGMGGJEEDO.DCCDMBIHFAA);
			BGFJFLLFLHF.Add(FAGMGGJEEDO.BGFJFLLFLHF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKKOENHAECH);
	}
}
