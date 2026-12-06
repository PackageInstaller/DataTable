using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IMKFNFAEEDL : IMessage<IMKFNFAEEDL>, IMessage, IEquatable<IMKFNFAEEDL>, IDeepCloneable<IMKFNFAEEDL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IMKFNFAEEDL> MMNJJHHIGGP = new MessageParser<IMKFNFAEEDL>(() => new IMKFNFAEEDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JOCOHHHLLGG = 1;

	private static readonly FieldCodec<uint> KMBFICMEIIC = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> KBMCCGJFONJ = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IMKFNFAEEDL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OODBOBCKLFP => KBMCCGJFONJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMKFNFAEEDL Clone()
	{
		return new IMKFNFAEEDL(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10463u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IMKFNFAEEDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KBMCCGJFONJ.Equals(FAGMGGJEEDO.KBMCCGJFONJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				KBMCCGJFONJ.AddEntriesFrom(ref NJLELAOLJLP, KMBFICMEIIC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMKFNFAEEDL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KBMCCGJFONJ.WriteTo(ref PIDKCNDGKEF, KMBFICMEIIC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IMKFNFAEEDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KBMCCGJFONJ.Add(FAGMGGJEEDO.KBMCCGJFONJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KBMCCGJFONJ.CalculateSize(KMBFICMEIIC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KBMCCGJFONJ.GetHashCode();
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
		return Equals(FAGMGGJEEDO as IMKFNFAEEDL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMKFNFAEEDL(IMKFNFAEEDL FAGMGGJEEDO)
		: this()
	{
		KBMCCGJFONJ = FAGMGGJEEDO.KBMCCGJFONJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
