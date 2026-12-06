using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OEDPFLCFPHB : IMessage<OEDPFLCFPHB>, IMessage, IEquatable<OEDPFLCFPHB>, IDeepCloneable<OEDPFLCFPHB>, IBufferMessage
{
	private static readonly MessageParser<OEDPFLCFPHB> MMNJJHHIGGP = new MessageParser<OEDPFLCFPHB>(() => new OEDPFLCFPHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFFKMDNFIBN = 1;

	private static readonly FieldCodec<CBNCEAHOBMJ> AFAHOKMMKID = FieldCodec.ForMessage(10u, CBNCEAHOBMJ.IDHIIDONIOL);

	private readonly RepeatedField<CBNCEAHOBMJ> AILMACHBHLC = new RepeatedField<CBNCEAHOBMJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OEDPFLCFPHB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CBNCEAHOBMJ> FDADICAIGDD => AILMACHBHLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OEDPFLCFPHB FAGMGGJEEDO)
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
	public void MergeFrom(OEDPFLCFPHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEDPFLCFPHB(OEDPFLCFPHB FAGMGGJEEDO)
		: this()
	{
		AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public OEDPFLCFPHB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEDPFLCFPHB Clone()
	{
		return new OEDPFLCFPHB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEDPFLCFPHB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
