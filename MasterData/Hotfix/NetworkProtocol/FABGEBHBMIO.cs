using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FABGEBHBMIO : IMessage<FABGEBHBMIO>, IMessage, IEquatable<FABGEBHBMIO>, IDeepCloneable<FABGEBHBMIO>, IBufferMessage
{
	private static readonly MessageParser<FABGEBHBMIO> MMNJJHHIGGP = new MessageParser<FABGEBHBMIO>(() => new FABGEBHBMIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JAKGCPPDEKM = 1;

	private static readonly FieldCodec<IFOIECNOJOA> ABBGDHOIOIM = FieldCodec.ForMessage(10u, IFOIECNOJOA.IDHIIDONIOL);

	private readonly RepeatedField<IFOIECNOJOA> JEEEEHNIMLB = new RepeatedField<IFOIECNOJOA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FABGEBHBMIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IFOIECNOJOA> IBPMKGLKAGO => JEEEEHNIMLB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FABGEBHBMIO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FABGEBHBMIO FAGMGGJEEDO)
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
	public void MergeFrom(FABGEBHBMIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JEEEEHNIMLB.Add(FAGMGGJEEDO.JEEEEHNIMLB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JEEEEHNIMLB.WriteTo(ref PIDKCNDGKEF, ABBGDHOIOIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FABGEBHBMIO Clone()
	{
		return new FABGEBHBMIO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FABGEBHBMIO(FABGEBHBMIO FAGMGGJEEDO)
		: this()
	{
		JEEEEHNIMLB = FAGMGGJEEDO.JEEEEHNIMLB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FABGEBHBMIO);
	}
}
