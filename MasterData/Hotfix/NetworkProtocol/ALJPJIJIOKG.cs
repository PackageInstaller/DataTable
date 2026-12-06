using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ALJPJIJIOKG : IMessage<ALJPJIJIOKG>, IMessage, IEquatable<ALJPJIJIOKG>, IDeepCloneable<ALJPJIJIOKG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ALJPJIJIOKG> MMNJJHHIGGP = new MessageParser<ALJPJIJIOKG>(() => new ALJPJIJIOKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MHJHGDPEBMF = 1;

	private uint COGJCHAANOM;

	public const int OGLAIJFCCMC = 2;

	private uint DKPKAHOMFFC;

	public const int DHEMFCDHAIH = 3;

	private uint AJEALKELCHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ALJPJIJIOKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GPDOBIMONDF
	{
		get
		{
			return COGJCHAANOM;
		}
		set
		{
			COGJCHAANOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KECIOGAOFLF
	{
		get
		{
			return AJEALKELCHH;
		}
		set
		{
			AJEALKELCHH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALJPJIJIOKG()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12195u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPDOBIMONDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPDOBIMONDF);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (KECIOGAOFLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KECIOGAOFLF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPDOBIMONDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GPDOBIMONDF);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (KECIOGAOFLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KECIOGAOFLF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPDOBIMONDF != 0)
		{
			num ^= GPDOBIMONDF.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (KECIOGAOFLF != 0)
		{
			num ^= KECIOGAOFLF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALJPJIJIOKG(ALJPJIJIOKG FAGMGGJEEDO)
		: this()
	{
		COGJCHAANOM = FAGMGGJEEDO.COGJCHAANOM;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		AJEALKELCHH = FAGMGGJEEDO.AJEALKELCHH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ALJPJIJIOKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPDOBIMONDF != 0)
			{
				GPDOBIMONDF = FAGMGGJEEDO.GPDOBIMONDF;
			}
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			if (FAGMGGJEEDO.KECIOGAOFLF != 0)
			{
				KECIOGAOFLF = FAGMGGJEEDO.KECIOGAOFLF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALJPJIJIOKG Clone()
	{
		return new ALJPJIJIOKG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ALJPJIJIOKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPDOBIMONDF != FAGMGGJEEDO.GPDOBIMONDF)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (KECIOGAOFLF != FAGMGGJEEDO.KECIOGAOFLF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPDOBIMONDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KECIOGAOFLF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALJPJIJIOKG);
	}
}
