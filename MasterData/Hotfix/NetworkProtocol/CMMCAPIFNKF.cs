using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CMMCAPIFNKF : IMessage<CMMCAPIFNKF>, IMessage, IEquatable<CMMCAPIFNKF>, IDeepCloneable<CMMCAPIFNKF>, IBufferMessage
{
	private static readonly MessageParser<CMMCAPIFNKF> MMNJJHHIGGP = new MessageParser<CMMCAPIFNKF>(() => new CMMCAPIFNKF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHENOFOOOPB = 1;

	private static readonly FieldCodec<KOBCEEDIILF> MBKMKMHOEPJ = FieldCodec.ForMessage(10u, KOBCEEDIILF.IDHIIDONIOL);

	private readonly RepeatedField<KOBCEEDIILF> MCKHEFJFOON = new RepeatedField<KOBCEEDIILF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CMMCAPIFNKF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KOBCEEDIILF> LKPKHGMJABC => MCKHEFJFOON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CMMCAPIFNKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MCKHEFJFOON.Add(FAGMGGJEEDO.MCKHEFJFOON);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CMMCAPIFNKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MCKHEFJFOON.Equals(FAGMGGJEEDO.MCKHEFJFOON))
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
		num += MCKHEFJFOON.CalculateSize(MBKMKMHOEPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMMCAPIFNKF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMMCAPIFNKF(CMMCAPIFNKF FAGMGGJEEDO)
		: this()
	{
		MCKHEFJFOON = FAGMGGJEEDO.MCKHEFJFOON.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMMCAPIFNKF Clone()
	{
		return new CMMCAPIFNKF(this);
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
				MCKHEFJFOON.AddEntriesFrom(ref NJLELAOLJLP, MBKMKMHOEPJ);
			}
		}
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
		MCKHEFJFOON.WriteTo(ref PIDKCNDGKEF, MBKMKMHOEPJ);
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
		num ^= MCKHEFJFOON.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMMCAPIFNKF);
	}
}
