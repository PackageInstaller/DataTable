using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LJNAHEJKAKG : IMessage<LJNAHEJKAKG>, IMessage, IEquatable<LJNAHEJKAKG>, IDeepCloneable<LJNAHEJKAKG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LJNAHEJKAKG> MMNJJHHIGGP = new MessageParser<LJNAHEJKAKG>(() => new LJNAHEJKAKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DEEFGOIHKLB = 1;

	private static readonly FieldCodec<NHENHOACEKN> INLKLKMFJJP = FieldCodec.ForMessage(10u, NHENHOACEKN.IDHIIDONIOL);

	private readonly RepeatedField<NHENHOACEKN> EFBINNDHPMF = new RepeatedField<NHENHOACEKN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LJNAHEJKAKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RobotChatReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NHENHOACEKN> PBEDANCGDNC => EFBINNDHPMF;

	public uint KGGCAEPMFHB()
	{
		return 11717u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EFBINNDHPMF.WriteTo(ref PIDKCNDGKEF, INLKLKMFJJP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				EFBINNDHPMF.AddEntriesFrom(ref NJLELAOLJLP, INLKLKMFJJP);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EFBINNDHPMF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EFBINNDHPMF.CalculateSize(INLKLKMFJJP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJNAHEJKAKG(LJNAHEJKAKG FAGMGGJEEDO)
		: this()
	{
		EFBINNDHPMF = FAGMGGJEEDO.EFBINNDHPMF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJNAHEJKAKG Clone()
	{
		return new LJNAHEJKAKG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LJNAHEJKAKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EFBINNDHPMF.Equals(FAGMGGJEEDO.EFBINNDHPMF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJNAHEJKAKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LJNAHEJKAKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EFBINNDHPMF.Add(FAGMGGJEEDO.EFBINNDHPMF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJNAHEJKAKG()
	{
	}
}
