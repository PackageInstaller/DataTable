using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EJKCNFMKHBE : IMessage<EJKCNFMKHBE>, IMessage, IEquatable<EJKCNFMKHBE>, IDeepCloneable<EJKCNFMKHBE>, IBufferMessage
{
	private static readonly MessageParser<EJKCNFMKHBE> MMNJJHHIGGP = new MessageParser<EJKCNFMKHBE>(() => new EJKCNFMKHBE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LJLDMHNGHNN = 1;

	private uint JJNCPFLBADM;

	public const int LICLHCNCJIB = 2;

	private uint DCGCPCBMHEK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EJKCNFMKHBE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(108);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HHBDAJIFJBD
	{
		get
		{
			return JJNCPFLBADM;
		}
		set
		{
			JJNCPFLBADM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PEKBCBLDENM
	{
		get
		{
			return DCGCPCBMHEK;
		}
		set
		{
			DCGCPCBMHEK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJKCNFMKHBE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HHBDAJIFJBD != 0)
		{
			num ^= HHBDAJIFJBD.GetHashCode();
		}
		if (PEKBCBLDENM != 0)
		{
			num ^= PEKBCBLDENM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				HHBDAJIFJBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PEKBCBLDENM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EJKCNFMKHBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HHBDAJIFJBD != 0)
			{
				HHBDAJIFJBD = FAGMGGJEEDO.HHBDAJIFJBD;
			}
			if (FAGMGGJEEDO.PEKBCBLDENM != 0)
			{
				PEKBCBLDENM = FAGMGGJEEDO.PEKBCBLDENM;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EJKCNFMKHBE()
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
	public EJKCNFMKHBE(EJKCNFMKHBE FAGMGGJEEDO)
		: this()
	{
		JJNCPFLBADM = FAGMGGJEEDO.JJNCPFLBADM;
		DCGCPCBMHEK = FAGMGGJEEDO.DCGCPCBMHEK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EJKCNFMKHBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HHBDAJIFJBD != FAGMGGJEEDO.HHBDAJIFJBD)
		{
			return false;
		}
		if (PEKBCBLDENM != FAGMGGJEEDO.PEKBCBLDENM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HHBDAJIFJBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHBDAJIFJBD);
		}
		if (PEKBCBLDENM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEKBCBLDENM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EJKCNFMKHBE Clone()
	{
		return new EJKCNFMKHBE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HHBDAJIFJBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HHBDAJIFJBD);
		}
		if (PEKBCBLDENM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PEKBCBLDENM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
