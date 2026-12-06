using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ELGJGAFLCOJ : IMessage<ELGJGAFLCOJ>, IMessage, IEquatable<ELGJGAFLCOJ>, IDeepCloneable<ELGJGAFLCOJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ELGJGAFLCOJ> MMNJJHHIGGP = new MessageParser<ELGJGAFLCOJ>(() => new ELGJGAFLCOJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int MPKIHENHNJL = 2;

	private uint MDLNFMENDOM;

	public const int BIDPJDLEPGD = 3;

	private uint NGFFPLMCNAA;

	public const int IFDGBIKAIDP = 4;

	private uint ECGNGHNHPJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ELGJGAFLCOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(120);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public uint FAPKFNKKECK
	{
		get
		{
			return MDLNFMENDOM;
		}
		set
		{
			MDLNFMENDOM = value;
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
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (FAPKFNKKECK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAPKFNKKECK);
		}
		if (IPPIIGEJLDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPPIIGEJLDF);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELGJGAFLCOJ Clone()
	{
		return new ELGJGAFLCOJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 29203u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ELGJGAFLCOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.FAPKFNKKECK != 0)
			{
				FAPKFNKKECK = FAGMGGJEEDO.FAPKFNKKECK;
			}
			if (FAGMGGJEEDO.IPPIIGEJLDF != 0)
			{
				IPPIIGEJLDF = FAGMGGJEEDO.IPPIIGEJLDF;
			}
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ELGJGAFLCOJ FAGMGGJEEDO)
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
		if (FAPKFNKKECK != FAGMGGJEEDO.FAPKFNKKECK)
		{
			return false;
		}
		if (IPPIIGEJLDF != FAGMGGJEEDO.IPPIIGEJLDF)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELGJGAFLCOJ()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELGJGAFLCOJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ELGJGAFLCOJ(ELGJGAFLCOJ FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MDLNFMENDOM = FAGMGGJEEDO.MDLNFMENDOM;
		NGFFPLMCNAA = FAGMGGJEEDO.NGFFPLMCNAA;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (FAPKFNKKECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FAPKFNKKECK);
		}
		if (IPPIIGEJLDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IPPIIGEJLDF);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FAPKFNKKECK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IPPIIGEJLDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (FAPKFNKKECK != 0)
		{
			num ^= FAPKFNKKECK.GetHashCode();
		}
		if (IPPIIGEJLDF != 0)
		{
			num ^= IPPIIGEJLDF.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
