using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EHICLMGCKJB : IMessage<EHICLMGCKJB>, IMessage, IEquatable<EHICLMGCKJB>, IDeepCloneable<EHICLMGCKJB>, IBufferMessage
{
	private static readonly MessageParser<EHICLMGCKJB> MMNJJHHIGGP = new MessageParser<EHICLMGCKJB>(() => new EHICLMGCKJB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JAKGCPPDEKM = 1;

	private static readonly FieldCodec<HJLOMHGHACH> ABBGDHOIOIM = FieldCodec.ForMessage(10u, HJLOMHGHACH.IDHIIDONIOL);

	private readonly RepeatedField<HJLOMHGHACH> JEEEEHNIMLB = new RepeatedField<HJLOMHGHACH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EHICLMGCKJB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HJLOMHGHACH> IBPMKGLKAGO => JEEEEHNIMLB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EHICLMGCKJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JEEEEHNIMLB.Add(FAGMGGJEEDO.JEEEEHNIMLB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EHICLMGCKJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JEEEEHNIMLB.Equals(FAGMGGJEEDO.JEEEEHNIMLB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHICLMGCKJB Clone()
	{
		return new EHICLMGCKJB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHICLMGCKJB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHICLMGCKJB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHICLMGCKJB(EHICLMGCKJB FAGMGGJEEDO)
		: this()
	{
		JEEEEHNIMLB = FAGMGGJEEDO.JEEEEHNIMLB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JEEEEHNIMLB.AddEntriesFrom(ref NJLELAOLJLP, ABBGDHOIOIM);
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JEEEEHNIMLB.WriteTo(ref PIDKCNDGKEF, ABBGDHOIOIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JEEEEHNIMLB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		num += JEEEEHNIMLB.CalculateSize(ABBGDHOIOIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
