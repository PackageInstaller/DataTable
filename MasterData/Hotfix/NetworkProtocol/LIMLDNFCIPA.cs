using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LIMLDNFCIPA : IMessage<LIMLDNFCIPA>, IMessage, IEquatable<LIMLDNFCIPA>, IDeepCloneable<LIMLDNFCIPA>, IBufferMessage
{
	private static readonly MessageParser<LIMLDNFCIPA> MMNJJHHIGGP = new MessageParser<LIMLDNFCIPA>(() => new LIMLDNFCIPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NCPNFIPGNKH = 1;

	private int GBOPPIAIPMP;

	public const int IKCHCLGKNKE = 2;

	private static readonly FieldCodec<int> HMEAIIKLPOB = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> LDIGNCEEAKF = new RepeatedField<int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LIMLDNFCIPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JBIKOJNGKIP
	{
		get
		{
			return GBOPPIAIPMP;
		}
		set
		{
			GBOPPIAIPMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> JPPLBGJJGFP => LDIGNCEEAKF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIMLDNFCIPA Clone()
	{
		return new LIMLDNFCIPA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIMLDNFCIPA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LIMLDNFCIPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JBIKOJNGKIP != 0)
			{
				JBIKOJNGKIP = FAGMGGJEEDO.JBIKOJNGKIP;
			}
			LDIGNCEEAKF.Add(FAGMGGJEEDO.LDIGNCEEAKF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LIMLDNFCIPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JBIKOJNGKIP != FAGMGGJEEDO.JBIKOJNGKIP)
		{
			return false;
		}
		if (!LDIGNCEEAKF.Equals(FAGMGGJEEDO.LDIGNCEEAKF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JBIKOJNGKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(JBIKOJNGKIP);
		}
		LDIGNCEEAKF.WriteTo(ref PIDKCNDGKEF, HMEAIIKLPOB);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				JBIKOJNGKIP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				LDIGNCEEAKF.AddEntriesFrom(ref NJLELAOLJLP, HMEAIIKLPOB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JBIKOJNGKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JBIKOJNGKIP);
		}
		num += LDIGNCEEAKF.CalculateSize(HMEAIIKLPOB);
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
		if (JBIKOJNGKIP != 0)
		{
			num ^= JBIKOJNGKIP.GetHashCode();
		}
		num ^= LDIGNCEEAKF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIMLDNFCIPA(LIMLDNFCIPA FAGMGGJEEDO)
		: this()
	{
		GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP;
		LDIGNCEEAKF = FAGMGGJEEDO.LDIGNCEEAKF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIMLDNFCIPA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
