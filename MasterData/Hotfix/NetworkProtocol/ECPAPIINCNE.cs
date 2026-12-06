using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ECPAPIINCNE : IMessage<ECPAPIINCNE>, IMessage, IEquatable<ECPAPIINCNE>, IDeepCloneable<ECPAPIINCNE>, IBufferMessage
{
	private static readonly MessageParser<ECPAPIINCNE> MMNJJHHIGGP = new MessageParser<ECPAPIINCNE>(() => new ECPAPIINCNE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JAKMNIPIOBC = 1;

	private static readonly FieldCodec<GBFPBLJIDCP> AKPHDJALOPN = FieldCodec.ForMessage(10u, GBFPBLJIDCP.IDHIIDONIOL);

	private readonly RepeatedField<GBFPBLJIDCP> BHEGPHHJNPP = new RepeatedField<GBFPBLJIDCP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ECPAPIINCNE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GBFPBLJIDCP> LGCHOCFKNFG => BHEGPHHJNPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECPAPIINCNE Clone()
	{
		return new ECPAPIINCNE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ECPAPIINCNE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BHEGPHHJNPP.Add(FAGMGGJEEDO.BHEGPHHJNPP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECPAPIINCNE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECPAPIINCNE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BHEGPHHJNPP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BHEGPHHJNPP.CalculateSize(AKPHDJALOPN);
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
		BHEGPHHJNPP.WriteTo(ref PIDKCNDGKEF, AKPHDJALOPN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECPAPIINCNE(ECPAPIINCNE FAGMGGJEEDO)
		: this()
	{
		BHEGPHHJNPP = FAGMGGJEEDO.BHEGPHHJNPP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				BHEGPHHJNPP.AddEntriesFrom(ref NJLELAOLJLP, AKPHDJALOPN);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ECPAPIINCNE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BHEGPHHJNPP.Equals(FAGMGGJEEDO.BHEGPHHJNPP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
