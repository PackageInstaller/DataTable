using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PNMCEJPFFAN : IMessage<PNMCEJPFFAN>, IMessage, IEquatable<PNMCEJPFFAN>, IDeepCloneable<PNMCEJPFFAN>, IBufferMessage
{
	private static readonly MessageParser<PNMCEJPFFAN> MMNJJHHIGGP = new MessageParser<PNMCEJPFFAN>(() => new PNMCEJPFFAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JEJOFPHOHPK = 1;

	private static readonly FieldCodec<LBLBDBAFGHJ> CDAAMHDFHCH = FieldCodec.ForMessage(10u, LBLBDBAFGHJ.IDHIIDONIOL);

	private readonly RepeatedField<LBLBDBAFGHJ> MKOEDNIJMPJ = new RepeatedField<LBLBDBAFGHJ>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PNMCEJPFFAN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LBLBDBAFGHJ> ALDJHHFBDJF => MKOEDNIJMPJ;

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
				MKOEDNIJMPJ.AddEntriesFrom(ref NJLELAOLJLP, CDAAMHDFHCH);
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
	public PNMCEJPFFAN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNMCEJPFFAN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MKOEDNIJMPJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PNMCEJPFFAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MKOEDNIJMPJ.Add(FAGMGGJEEDO.MKOEDNIJMPJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNMCEJPFFAN Clone()
	{
		return new PNMCEJPFFAN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MKOEDNIJMPJ.WriteTo(ref PIDKCNDGKEF, CDAAMHDFHCH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PNMCEJPFFAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MKOEDNIJMPJ.Equals(FAGMGGJEEDO.MKOEDNIJMPJ))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNMCEJPFFAN(PNMCEJPFFAN FAGMGGJEEDO)
		: this()
	{
		MKOEDNIJMPJ = FAGMGGJEEDO.MKOEDNIJMPJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MKOEDNIJMPJ.CalculateSize(CDAAMHDFHCH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
