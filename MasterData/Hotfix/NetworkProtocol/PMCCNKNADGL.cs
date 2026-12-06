using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMCCNKNADGL : IMessage<PMCCNKNADGL>, IMessage, IEquatable<PMCCNKNADGL>, IDeepCloneable<PMCCNKNADGL>, IBufferMessage
{
	private static readonly MessageParser<PMCCNKNADGL> MMNJJHHIGGP = new MessageParser<PMCCNKNADGL>(() => new PMCCNKNADGL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFOABDGCICB = 1;

	private uint HDOLADPABEB;

	public const int HGBKBAIEGAP = 2;

	private float BAGJGBBCAGK;

	public const int LHMLBDIBFMJ = 3;

	private bool FFGCPCKEGII;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PMCCNKNADGL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JEPIDDBKLIN
	{
		get
		{
			return HDOLADPABEB;
		}
		set
		{
			HDOLADPABEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float KNFNBBNAKGA
	{
		get
		{
			return BAGJGBBCAGK;
		}
		set
		{
			BAGJGBBCAGK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AMBCBKDMMPA
	{
		get
		{
			return FFGCPCKEGII;
		}
		set
		{
			FFGCPCKEGII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JEPIDDBKLIN != 0)
		{
			num ^= JEPIDDBKLIN.GetHashCode();
		}
		if (KNFNBBNAKGA != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KNFNBBNAKGA);
		}
		if (AMBCBKDMMPA)
		{
			num ^= AMBCBKDMMPA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMCCNKNADGL Clone()
	{
		return new PMCCNKNADGL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMCCNKNADGL(PMCCNKNADGL FAGMGGJEEDO)
		: this()
	{
		HDOLADPABEB = FAGMGGJEEDO.HDOLADPABEB;
		BAGJGBBCAGK = FAGMGGJEEDO.BAGJGBBCAGK;
		FFGCPCKEGII = FAGMGGJEEDO.FFGCPCKEGII;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PMCCNKNADGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JEPIDDBKLIN != 0)
			{
				JEPIDDBKLIN = FAGMGGJEEDO.JEPIDDBKLIN;
			}
			if (FAGMGGJEEDO.KNFNBBNAKGA != 0f)
			{
				KNFNBBNAKGA = FAGMGGJEEDO.KNFNBBNAKGA;
			}
			if (FAGMGGJEEDO.AMBCBKDMMPA)
			{
				AMBCBKDMMPA = FAGMGGJEEDO.AMBCBKDMMPA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JEPIDDBKLIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JEPIDDBKLIN);
		}
		if (KNFNBBNAKGA != 0f)
		{
			PIDKCNDGKEF.WriteRawTag(21);
			PIDKCNDGKEF.WriteFloat(KNFNBBNAKGA);
		}
		if (AMBCBKDMMPA)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(AMBCBKDMMPA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JEPIDDBKLIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEPIDDBKLIN);
		}
		if (KNFNBBNAKGA != 0f)
		{
			num += 5;
		}
		if (AMBCBKDMMPA)
		{
			num += 2;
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
		return Equals(FAGMGGJEEDO as PMCCNKNADGL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMCCNKNADGL()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PMCCNKNADGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JEPIDDBKLIN != FAGMGGJEEDO.JEPIDDBKLIN)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KNFNBBNAKGA, FAGMGGJEEDO.KNFNBBNAKGA))
		{
			return false;
		}
		if (AMBCBKDMMPA != FAGMGGJEEDO.AMBCBKDMMPA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				JEPIDDBKLIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 21u:
				KNFNBBNAKGA = NJLELAOLJLP.ReadFloat();
				break;
			case 24u:
				AMBCBKDMMPA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
