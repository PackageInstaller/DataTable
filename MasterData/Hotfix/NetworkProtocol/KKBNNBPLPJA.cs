using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KKBNNBPLPJA : IMessage<KKBNNBPLPJA>, IMessage, IEquatable<KKBNNBPLPJA>, IDeepCloneable<KKBNNBPLPJA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KKBNNBPLPJA> MMNJJHHIGGP = new MessageParser<KKBNNBPLPJA>(() => new KKBNNBPLPJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int BIDPJDLEPGD = 2;

	private uint NGFFPLMCNAA;

	public const int AGDOGKBKGHO = 3;

	private uint LLGEMGBJGLP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KKBNNBPLPJA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(125);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IPPIIGEJLDF
	{
		get
		{
			return NGFFPLMCNAA;
		}
		set
		{
			NGFFPLMCNAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LALDGKHDFHG
	{
		get
		{
			return LLGEMGBJGLP;
		}
		set
		{
			LLGEMGBJGLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (IPPIIGEJLDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IPPIIGEJLDF);
		}
		if (LALDGKHDFHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LALDGKHDFHG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKBNNBPLPJA()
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

	public uint KGGCAEPMFHB()
	{
		return 29208u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKBNNBPLPJA(KKBNNBPLPJA FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		NGFFPLMCNAA = FAGMGGJEEDO.NGFFPLMCNAA;
		LLGEMGBJGLP = FAGMGGJEEDO.LLGEMGBJGLP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKBNNBPLPJA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (IPPIIGEJLDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPPIIGEJLDF);
		}
		if (LALDGKHDFHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LALDGKHDFHG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (IPPIIGEJLDF != 0)
		{
			num ^= IPPIIGEJLDF.GetHashCode();
		}
		if (LALDGKHDFHG != 0)
		{
			num ^= LALDGKHDFHG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KKBNNBPLPJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (IPPIIGEJLDF != FAGMGGJEEDO.IPPIIGEJLDF)
		{
			return false;
		}
		if (LALDGKHDFHG != FAGMGGJEEDO.LALDGKHDFHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KKBNNBPLPJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.IPPIIGEJLDF != 0)
			{
				IPPIIGEJLDF = FAGMGGJEEDO.IPPIIGEJLDF;
			}
			if (FAGMGGJEEDO.LALDGKHDFHG != 0)
			{
				LALDGKHDFHG = FAGMGGJEEDO.LALDGKHDFHG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IPPIIGEJLDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LALDGKHDFHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKBNNBPLPJA Clone()
	{
		return new KKBNNBPLPJA(this);
	}
}
