using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PBFNANBHEOA : IMessage<PBFNANBHEOA>, IMessage, IEquatable<PBFNANBHEOA>, IDeepCloneable<PBFNANBHEOA>, IBufferMessage
{
	private static readonly MessageParser<PBFNANBHEOA> MMNJJHHIGGP = new MessageParser<PBFNANBHEOA>(() => new PBFNANBHEOA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFFKMDNFIBN = 1;

	private static readonly FieldCodec<GNKIPJANNLL> AFAHOKMMKID = FieldCodec.ForMessage(10u, GNKIPJANNLL.IDHIIDONIOL);

	private readonly RepeatedField<GNKIPJANNLL> AILMACHBHLC = new RepeatedField<GNKIPJANNLL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PBFNANBHEOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GNKIPJANNLL> FDADICAIGDD => AILMACHBHLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PBFNANBHEOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AILMACHBHLC.Equals(FAGMGGJEEDO.AILMACHBHLC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBFNANBHEOA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AILMACHBHLC.CalculateSize(AFAHOKMMKID);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PBFNANBHEOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AILMACHBHLC.WriteTo(ref PIDKCNDGKEF, AFAHOKMMKID);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBFNANBHEOA(PBFNANBHEOA FAGMGGJEEDO)
		: this()
	{
		AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBFNANBHEOA);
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
				AILMACHBHLC.AddEntriesFrom(ref NJLELAOLJLP, AFAHOKMMKID);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBFNANBHEOA Clone()
	{
		return new PBFNANBHEOA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AILMACHBHLC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
