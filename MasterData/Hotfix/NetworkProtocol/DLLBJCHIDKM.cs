using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DLLBJCHIDKM : IMessage<DLLBJCHIDKM>, IMessage, IEquatable<DLLBJCHIDKM>, IDeepCloneable<DLLBJCHIDKM>, IBufferMessage
{
	private static readonly MessageParser<DLLBJCHIDKM> MMNJJHHIGGP = new MessageParser<DLLBJCHIDKM>(() => new DLLBJCHIDKM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PBHANGOPDPO = 1;

	private static readonly FieldCodec<uint> LPMJKLPCMKC = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> FBCANIIOPFD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DLLBJCHIDKM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DCDKMMAOHKO => FBCANIIOPFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DLLBJCHIDKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FBCANIIOPFD.Equals(FAGMGGJEEDO.FBCANIIOPFD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLLBJCHIDKM(DLLBJCHIDKM FAGMGGJEEDO)
		: this()
	{
		FBCANIIOPFD = FAGMGGJEEDO.FBCANIIOPFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FBCANIIOPFD.CalculateSize(LPMJKLPCMKC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLLBJCHIDKM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLLBJCHIDKM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLLBJCHIDKM Clone()
	{
		return new DLLBJCHIDKM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FBCANIIOPFD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				FBCANIIOPFD.AddEntriesFrom(ref NJLELAOLJLP, LPMJKLPCMKC);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DLLBJCHIDKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FBCANIIOPFD.Add(FAGMGGJEEDO.FBCANIIOPFD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FBCANIIOPFD.WriteTo(ref PIDKCNDGKEF, LPMJKLPCMKC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
