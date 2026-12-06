using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOCIAAAKCLC : IMessage<JOCIAAAKCLC>, IMessage, IEquatable<JOCIAAAKCLC>, IDeepCloneable<JOCIAAAKCLC>, IBufferMessage
{
	public enum MLJLHFDPKKD
	{
		None,
		U64Record,
		U64RecordWithTime
	}

	private static readonly MessageParser<JOCIAAAKCLC> MMNJJHHIGGP = new MessageParser<JOCIAAAKCLC>(() => new JOCIAAAKCLC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJCDLEAGJAK = 1;

	public const int OPJLOPCNMGA = 2;

	private object HKHNKGNLHHN;

	private MLJLHFDPKKD ENLOGAAEMCI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JOCIAAAKCLC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommonStatReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDIDIANJOBO BJEOBFMHNGK
	{
		get
		{
			if (ENLOGAAEMCI != MLJLHFDPKKD.U64Record)
			{
				return null;
			}
			return (KDIDIANJOBO)HKHNKGNLHHN;
		}
		set
		{
			HKHNKGNLHHN = value;
			ENLOGAAEMCI = ((value != null) ? MLJLHFDPKKD.U64Record : MLJLHFDPKKD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKGKHIGKFDF EJBEGOBMLML
	{
		get
		{
			if (ENLOGAAEMCI != MLJLHFDPKKD.U64RecordWithTime)
			{
				return null;
			}
			return (LKGKHIGKFDF)HKHNKGNLHHN;
		}
		set
		{
			HKHNKGNLHHN = value;
			ENLOGAAEMCI = ((value != null) ? MLJLHFDPKKD.U64RecordWithTime : MLJLHFDPKKD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MLJLHFDPKKD NPENLGJFOJP => ENLOGAAEMCI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ENLOGAAEMCI == MLJLHFDPKKD.U64Record)
		{
			num ^= BJEOBFMHNGK.GetHashCode();
		}
		if (ENLOGAAEMCI == MLJLHFDPKKD.U64RecordWithTime)
		{
			num ^= EJBEGOBMLML.GetHashCode();
		}
		num ^= (int)ENLOGAAEMCI;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JOCIAAAKCLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BJEOBFMHNGK, FAGMGGJEEDO.BJEOBFMHNGK))
		{
			return false;
		}
		if (!object.Equals(EJBEGOBMLML, FAGMGGJEEDO.EJBEGOBMLML))
		{
			return false;
		}
		if (NPENLGJFOJP != FAGMGGJEEDO.NPENLGJFOJP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JOCIAAAKCLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.NPENLGJFOJP)
		{
		case MLJLHFDPKKD.U64Record:
			if (BJEOBFMHNGK == null)
			{
				BJEOBFMHNGK = new KDIDIANJOBO();
			}
			BJEOBFMHNGK.MergeFrom(FAGMGGJEEDO.BJEOBFMHNGK);
			break;
		case MLJLHFDPKKD.U64RecordWithTime:
			if (EJBEGOBMLML == null)
			{
				EJBEGOBMLML = new LKGKHIGKFDF();
			}
			EJBEGOBMLML.MergeFrom(FAGMGGJEEDO.EJBEGOBMLML);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOCIAAAKCLC(JOCIAAAKCLC FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.NPENLGJFOJP)
		{
		case MLJLHFDPKKD.U64Record:
			BJEOBFMHNGK = FAGMGGJEEDO.BJEOBFMHNGK.Clone();
			break;
		case MLJLHFDPKKD.U64RecordWithTime:
			EJBEGOBMLML = FAGMGGJEEDO.EJBEGOBMLML.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOCIAAAKCLC);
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
			case 10u:
			{
				KDIDIANJOBO kDIDIANJOBO = new KDIDIANJOBO();
				if (ENLOGAAEMCI == MLJLHFDPKKD.U64Record)
				{
					kDIDIANJOBO.MergeFrom(BJEOBFMHNGK);
				}
				NJLELAOLJLP.ReadMessage(kDIDIANJOBO);
				BJEOBFMHNGK = kDIDIANJOBO;
				break;
			}
			case 18u:
			{
				LKGKHIGKFDF lKGKHIGKFDF = new LKGKHIGKFDF();
				if (ENLOGAAEMCI == MLJLHFDPKKD.U64RecordWithTime)
				{
					lKGKHIGKFDF.MergeFrom(EJBEGOBMLML);
				}
				NJLELAOLJLP.ReadMessage(lKGKHIGKFDF);
				EJBEGOBMLML = lKGKHIGKFDF;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void KFBKIOHKFCO()
	{
		ENLOGAAEMCI = MLJLHFDPKKD.None;
		HKHNKGNLHHN = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOCIAAAKCLC Clone()
	{
		return new JOCIAAAKCLC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ENLOGAAEMCI == MLJLHFDPKKD.U64Record)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJEOBFMHNGK);
		}
		if (ENLOGAAEMCI == MLJLHFDPKKD.U64RecordWithTime)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EJBEGOBMLML);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ENLOGAAEMCI == MLJLHFDPKKD.U64Record)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BJEOBFMHNGK);
		}
		if (ENLOGAAEMCI == MLJLHFDPKKD.U64RecordWithTime)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EJBEGOBMLML);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOCIAAAKCLC()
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
}
