using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KDBLKHICBCK : IMessage<KDBLKHICBCK>, IMessage, IEquatable<KDBLKHICBCK>, IDeepCloneable<KDBLKHICBCK>, IBufferMessage
{
	private static readonly MessageParser<KDBLKHICBCK> MMNJJHHIGGP = new MessageParser<KDBLKHICBCK>(() => new KDBLKHICBCK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KADEALCILOG = 1;

	private DIBABHPEELG DECEIHBIIIP;

	public const int FGEAEPNKLPM = 2;

	private uint PMMOFOEGPKB;

	public const int AOKPPFCGCID = 3;

	private EFMLPFLINDH MBFAFAACOMD;

	public const int PDOMOGNOMGJ = 4;

	private uint EACDIIILGGL;

	public const int IPIGHIPHFHC = 5;

	private uint AHKLBIFCHOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KDBLKHICBCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(125);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DIBABHPEELG BMLEAEAAOPK
	{
		get
		{
			return DECEIHBIIIP;
		}
		set
		{
			DECEIHBIIIP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HIJHNIKPIGO
	{
		get
		{
			return PMMOFOEGPKB;
		}
		set
		{
			PMMOFOEGPKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EFMLPFLINDH OKFIDNJMIKI
	{
		get
		{
			return MBFAFAACOMD;
		}
		set
		{
			MBFAFAACOMD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AEMDKCEOGNN
	{
		get
		{
			return EACDIIILGGL;
		}
		set
		{
			EACDIIILGGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BKJKKDIIHBG
	{
		get
		{
			return AHKLBIFCHOM;
		}
		set
		{
			AHKLBIFCHOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BMLEAEAAOPK != DIBABHPEELG.OperateActivityTypeNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BMLEAEAAOPK);
		}
		if (HIJHNIKPIGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIJHNIKPIGO);
		}
		if (OKFIDNJMIKI != EFMLPFLINDH.OperateActivitySubTypeNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OKFIDNJMIKI);
		}
		if (AEMDKCEOGNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEMDKCEOGNN);
		}
		if (BKJKKDIIHBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKJKKDIIHBG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDBLKHICBCK(KDBLKHICBCK FAGMGGJEEDO)
		: this()
	{
		DECEIHBIIIP = FAGMGGJEEDO.DECEIHBIIIP;
		PMMOFOEGPKB = FAGMGGJEEDO.PMMOFOEGPKB;
		MBFAFAACOMD = FAGMGGJEEDO.MBFAFAACOMD;
		EACDIIILGGL = FAGMGGJEEDO.EACDIIILGGL;
		AHKLBIFCHOM = FAGMGGJEEDO.AHKLBIFCHOM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BMLEAEAAOPK = (DIBABHPEELG)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				HIJHNIKPIGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OKFIDNJMIKI = (EFMLPFLINDH)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				AEMDKCEOGNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BKJKKDIIHBG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BMLEAEAAOPK != DIBABHPEELG.OperateActivityTypeNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BMLEAEAAOPK);
		}
		if (HIJHNIKPIGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HIJHNIKPIGO);
		}
		if (OKFIDNJMIKI != EFMLPFLINDH.OperateActivitySubTypeNone)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)OKFIDNJMIKI);
		}
		if (AEMDKCEOGNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AEMDKCEOGNN);
		}
		if (BKJKKDIIHBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BKJKKDIIHBG);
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
	public KDBLKHICBCK()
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
	public KDBLKHICBCK Clone()
	{
		return new KDBLKHICBCK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDBLKHICBCK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KDBLKHICBCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BMLEAEAAOPK != FAGMGGJEEDO.BMLEAEAAOPK)
		{
			return false;
		}
		if (HIJHNIKPIGO != FAGMGGJEEDO.HIJHNIKPIGO)
		{
			return false;
		}
		if (OKFIDNJMIKI != FAGMGGJEEDO.OKFIDNJMIKI)
		{
			return false;
		}
		if (AEMDKCEOGNN != FAGMGGJEEDO.AEMDKCEOGNN)
		{
			return false;
		}
		if (BKJKKDIIHBG != FAGMGGJEEDO.BKJKKDIIHBG)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BMLEAEAAOPK != DIBABHPEELG.OperateActivityTypeNone)
		{
			num ^= BMLEAEAAOPK.GetHashCode();
		}
		if (HIJHNIKPIGO != 0)
		{
			num ^= HIJHNIKPIGO.GetHashCode();
		}
		if (OKFIDNJMIKI != EFMLPFLINDH.OperateActivitySubTypeNone)
		{
			num ^= OKFIDNJMIKI.GetHashCode();
		}
		if (AEMDKCEOGNN != 0)
		{
			num ^= AEMDKCEOGNN.GetHashCode();
		}
		if (BKJKKDIIHBG != 0)
		{
			num ^= BKJKKDIIHBG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KDBLKHICBCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BMLEAEAAOPK != DIBABHPEELG.OperateActivityTypeNone)
			{
				BMLEAEAAOPK = FAGMGGJEEDO.BMLEAEAAOPK;
			}
			if (FAGMGGJEEDO.HIJHNIKPIGO != 0)
			{
				HIJHNIKPIGO = FAGMGGJEEDO.HIJHNIKPIGO;
			}
			if (FAGMGGJEEDO.OKFIDNJMIKI != EFMLPFLINDH.OperateActivitySubTypeNone)
			{
				OKFIDNJMIKI = FAGMGGJEEDO.OKFIDNJMIKI;
			}
			if (FAGMGGJEEDO.AEMDKCEOGNN != 0)
			{
				AEMDKCEOGNN = FAGMGGJEEDO.AEMDKCEOGNN;
			}
			if (FAGMGGJEEDO.BKJKKDIIHBG != 0)
			{
				BKJKKDIIHBG = FAGMGGJEEDO.BKJKKDIIHBG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
