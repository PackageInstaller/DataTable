using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JIAOALCLLJN : IMessage<JIAOALCLLJN>, IMessage, IEquatable<JIAOALCLLJN>, IDeepCloneable<JIAOALCLLJN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JIAOALCLLJN> MMNJJHHIGGP = new MessageParser<JIAOALCLLJN>(() => new JIAOALCLLJN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKJFCEJJKOE = 1;

	private static readonly FieldCodec<MDIANKNDDDP> CONPMALBFPH = FieldCodec.ForMessage(10u, MDIANKNDDDP.IDHIIDONIOL);

	private readonly RepeatedField<MDIANKNDDDP> JBNJBGNPMJM = new RepeatedField<MDIANKNDDDP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JIAOALCLLJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MDIANKNDDDP> MHFGCKIMCNB => JBNJBGNPMJM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIAOALCLLJN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JIAOALCLLJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JBNJBGNPMJM.Equals(FAGMGGJEEDO.JBNJBGNPMJM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10523u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIAOALCLLJN Clone()
	{
		return new JIAOALCLLJN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JIAOALCLLJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JBNJBGNPMJM.Add(FAGMGGJEEDO.JBNJBGNPMJM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JBNJBGNPMJM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JBNJBGNPMJM.CalculateSize(CONPMALBFPH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIAOALCLLJN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JIAOALCLLJN(JIAOALCLLJN FAGMGGJEEDO)
		: this()
	{
		JBNJBGNPMJM = FAGMGGJEEDO.JBNJBGNPMJM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JBNJBGNPMJM.WriteTo(ref PIDKCNDGKEF, CONPMALBFPH);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JBNJBGNPMJM.AddEntriesFrom(ref NJLELAOLJLP, CONPMALBFPH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
