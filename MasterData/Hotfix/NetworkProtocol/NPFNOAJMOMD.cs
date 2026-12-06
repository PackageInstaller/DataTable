using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NPFNOAJMOMD : IMessage<NPFNOAJMOMD>, IMessage, IEquatable<NPFNOAJMOMD>, IDeepCloneable<NPFNOAJMOMD>, IBufferMessage
{
	private static readonly MessageParser<NPFNOAJMOMD> MMNJJHHIGGP = new MessageParser<NPFNOAJMOMD>(() => new NPFNOAJMOMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DOKKCLLNENG = 1;

	private uint HCDNKGKEDGB;

	public const int FDOOOPCAMMH = 2;

	private uint OFJAPPMFDFN;

	public const int NHKMFDKEJDP = 3;

	private uint MGGPOCJGKOE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NPFNOAJMOMD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EEOBDLFFDJB
	{
		get
		{
			return HCDNKGKEDGB;
		}
		set
		{
			HCDNKGKEDGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HADDDKNFCEL
	{
		get
		{
			return OFJAPPMFDFN;
		}
		set
		{
			OFJAPPMFDFN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PHHBAGMPKOE
	{
		get
		{
			return MGGPOCJGKOE;
		}
		set
		{
			MGGPOCJGKOE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPFNOAJMOMD()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NPFNOAJMOMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEOBDLFFDJB != FAGMGGJEEDO.EEOBDLFFDJB)
		{
			return false;
		}
		if (HADDDKNFCEL != FAGMGGJEEDO.HADDDKNFCEL)
		{
			return false;
		}
		if (PHHBAGMPKOE != FAGMGGJEEDO.PHHBAGMPKOE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEOBDLFFDJB != 0)
		{
			num ^= EEOBDLFFDJB.GetHashCode();
		}
		if (HADDDKNFCEL != 0)
		{
			num ^= HADDDKNFCEL.GetHashCode();
		}
		if (PHHBAGMPKOE != 0)
		{
			num ^= PHHBAGMPKOE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPFNOAJMOMD(NPFNOAJMOMD FAGMGGJEEDO)
		: this()
	{
		HCDNKGKEDGB = FAGMGGJEEDO.HCDNKGKEDGB;
		OFJAPPMFDFN = FAGMGGJEEDO.OFJAPPMFDFN;
		MGGPOCJGKOE = FAGMGGJEEDO.MGGPOCJGKOE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEOBDLFFDJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEOBDLFFDJB);
		}
		if (HADDDKNFCEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADDDKNFCEL);
		}
		if (PHHBAGMPKOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHHBAGMPKOE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NPFNOAJMOMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEOBDLFFDJB != 0)
			{
				EEOBDLFFDJB = FAGMGGJEEDO.EEOBDLFFDJB;
			}
			if (FAGMGGJEEDO.HADDDKNFCEL != 0)
			{
				HADDDKNFCEL = FAGMGGJEEDO.HADDDKNFCEL;
			}
			if (FAGMGGJEEDO.PHHBAGMPKOE != 0)
			{
				PHHBAGMPKOE = FAGMGGJEEDO.PHHBAGMPKOE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEOBDLFFDJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEOBDLFFDJB);
		}
		if (HADDDKNFCEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADDDKNFCEL);
		}
		if (PHHBAGMPKOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PHHBAGMPKOE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPFNOAJMOMD Clone()
	{
		return new NPFNOAJMOMD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPFNOAJMOMD);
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
				EEOBDLFFDJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADDDKNFCEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PHHBAGMPKOE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
