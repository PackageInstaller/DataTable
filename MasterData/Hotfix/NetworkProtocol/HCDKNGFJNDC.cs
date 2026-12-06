using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HCDKNGFJNDC : IMessage<HCDKNGFJNDC>, IMessage, IEquatable<HCDKNGFJNDC>, IDeepCloneable<HCDKNGFJNDC>, IBufferMessage
{
	private static readonly MessageParser<HCDKNGFJNDC> MMNJJHHIGGP = new MessageParser<HCDKNGFJNDC>(() => new HCDKNGFJNDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBIGIHIIIFG = 1;

	private uint ELAFFHHAAII;

	public const int AEIJNPHKLBF = 2;

	private uint NDDJECCJKKN;

	public const int CGFJNLJOGLE = 3;

	private int AFHEJLGIDKB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HCDKNGFJNDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ECMLJLBICPK.AJBGJDMNCDO.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCIDABHELCG
	{
		get
		{
			return ELAFFHHAAII;
		}
		set
		{
			ELAFFHHAAII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OCKOOAPFLKH
	{
		get
		{
			return NDDJECCJKKN;
		}
		set
		{
			NDDJECCJKKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ABJMHMEFHOE
	{
		get
		{
			return AFHEJLGIDKB;
		}
		set
		{
			AFHEJLGIDKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCDKNGFJNDC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public override int GetHashCode()
	{
		int num = 1;
		if (CCIDABHELCG != 0)
		{
			num ^= CCIDABHELCG.GetHashCode();
		}
		if (OCKOOAPFLKH != 0)
		{
			num ^= OCKOOAPFLKH.GetHashCode();
		}
		if (ABJMHMEFHOE != 0)
		{
			num ^= ABJMHMEFHOE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HCDKNGFJNDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CCIDABHELCG != FAGMGGJEEDO.CCIDABHELCG)
		{
			return false;
		}
		if (OCKOOAPFLKH != FAGMGGJEEDO.OCKOOAPFLKH)
		{
			return false;
		}
		if (ABJMHMEFHOE != FAGMGGJEEDO.ABJMHMEFHOE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCDKNGFJNDC Clone()
	{
		return new HCDKNGFJNDC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCDKNGFJNDC(HCDKNGFJNDC FAGMGGJEEDO)
		: this()
	{
		ELAFFHHAAII = FAGMGGJEEDO.ELAFFHHAAII;
		NDDJECCJKKN = FAGMGGJEEDO.NDDJECCJKKN;
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HCDKNGFJNDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CCIDABHELCG != 0)
			{
				CCIDABHELCG = FAGMGGJEEDO.CCIDABHELCG;
			}
			if (FAGMGGJEEDO.OCKOOAPFLKH != 0)
			{
				OCKOOAPFLKH = FAGMGGJEEDO.OCKOOAPFLKH;
			}
			if (FAGMGGJEEDO.ABJMHMEFHOE != 0)
			{
				ABJMHMEFHOE = FAGMGGJEEDO.ABJMHMEFHOE;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CCIDABHELCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCIDABHELCG);
		}
		if (OCKOOAPFLKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCKOOAPFLKH);
		}
		if (ABJMHMEFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ABJMHMEFHOE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCDKNGFJNDC);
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
				CCIDABHELCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OCKOOAPFLKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ABJMHMEFHOE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CCIDABHELCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CCIDABHELCG);
		}
		if (OCKOOAPFLKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OCKOOAPFLKH);
		}
		if (ABJMHMEFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ABJMHMEFHOE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
