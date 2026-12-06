using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DLMEEOCOEFM : IMessage<DLMEEOCOEFM>, IMessage, IEquatable<DLMEEOCOEFM>, IDeepCloneable<DLMEEOCOEFM>, IBufferMessage
{
	private static readonly MessageParser<DLMEEOCOEFM> MMNJJHHIGGP = new MessageParser<DLMEEOCOEFM>(() => new DLMEEOCOEFM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CEAAFJFLLCB = 1;

	private static readonly FieldCodec<uint> MPADMBCMPIC = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GJPHIJDEOHO = new RepeatedField<uint>();

	public const int MICBEPIPLCI = 2;

	private long GHGHCPFLNHB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DLMEEOCOEFM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(59);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NAIGMAKKKDG => GJPHIJDEOHO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LHJFJJAMNIH
	{
		get
		{
			return GHGHCPFLNHB;
		}
		set
		{
			GHGHCPFLNHB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DLMEEOCOEFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GJPHIJDEOHO.Add(FAGMGGJEEDO.GJPHIJDEOHO);
			if (FAGMGGJEEDO.LHJFJJAMNIH != 0L)
			{
				LHJFJJAMNIH = FAGMGGJEEDO.LHJFJJAMNIH;
			}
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
	public DLMEEOCOEFM(DLMEEOCOEFM FAGMGGJEEDO)
		: this()
	{
		GJPHIJDEOHO = FAGMGGJEEDO.GJPHIJDEOHO.Clone();
		GHGHCPFLNHB = FAGMGGJEEDO.GHGHCPFLNHB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GJPHIJDEOHO.GetHashCode();
		if (LHJFJJAMNIH != 0L)
		{
			num ^= LHJFJJAMNIH.GetHashCode();
		}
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
		num += GJPHIJDEOHO.CalculateSize(MPADMBCMPIC);
		if (LHJFJJAMNIH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LHJFJJAMNIH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLMEEOCOEFM Clone()
	{
		return new DLMEEOCOEFM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
			case 10u:
				GJPHIJDEOHO.AddEntriesFrom(ref NJLELAOLJLP, MPADMBCMPIC);
				break;
			case 16u:
				LHJFJJAMNIH = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GJPHIJDEOHO.WriteTo(ref PIDKCNDGKEF, MPADMBCMPIC);
		if (LHJFJJAMNIH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(LHJFJJAMNIH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLMEEOCOEFM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLMEEOCOEFM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DLMEEOCOEFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GJPHIJDEOHO.Equals(FAGMGGJEEDO.GJPHIJDEOHO))
		{
			return false;
		}
		if (LHJFJJAMNIH != FAGMGGJEEDO.LHJFJJAMNIH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
