using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FNAIABLHJOB : IMessage<FNAIABLHJOB>, IMessage, IEquatable<FNAIABLHJOB>, IDeepCloneable<FNAIABLHJOB>, IBufferMessage
{
	private static readonly MessageParser<FNAIABLHJOB> MMNJJHHIGGP = new MessageParser<FNAIABLHJOB>(() => new FNAIABLHJOB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHJBHPEDAHE = 1;

	private static readonly FieldCodec<HJLOMHGHACH> AKNCPINLMCL = FieldCodec.ForMessage(10u, HJLOMHGHACH.IDHIIDONIOL);

	private readonly RepeatedField<HJLOMHGHACH> ANCJCPLAGEI = new RepeatedField<HJLOMHGHACH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FNAIABLHJOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(48);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HJLOMHGHACH> FOKAHGMECPF => ANCJCPLAGEI;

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
				ANCJCPLAGEI.AddEntriesFrom(ref NJLELAOLJLP, AKNCPINLMCL);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNAIABLHJOB Clone()
	{
		return new FNAIABLHJOB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FNAIABLHJOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ANCJCPLAGEI.Add(FAGMGGJEEDO.ANCJCPLAGEI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNAIABLHJOB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ANCJCPLAGEI.CalculateSize(AKNCPINLMCL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FNAIABLHJOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ANCJCPLAGEI.Equals(FAGMGGJEEDO.ANCJCPLAGEI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ANCJCPLAGEI.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNAIABLHJOB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNAIABLHJOB(FNAIABLHJOB FAGMGGJEEDO)
		: this()
	{
		ANCJCPLAGEI = FAGMGGJEEDO.ANCJCPLAGEI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ANCJCPLAGEI.WriteTo(ref PIDKCNDGKEF, AKNCPINLMCL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
