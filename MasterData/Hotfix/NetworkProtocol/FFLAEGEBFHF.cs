using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FFLAEGEBFHF : IMessage<FFLAEGEBFHF>, IMessage, IEquatable<FFLAEGEBFHF>, IDeepCloneable<FFLAEGEBFHF>, IBufferMessage
{
	private static readonly MessageParser<FFLAEGEBFHF> MMNJJHHIGGP = new MessageParser<FFLAEGEBFHF>(() => new FFLAEGEBFHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MDBKFLAGHAG = 1;

	private uint FOGEJNKKAOO;

	public const int ODIEHIADGMA = 2;

	private uint EAKBONDPAIC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FFLAEGEBFHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FFPILAODNNC
	{
		get
		{
			return FOGEJNKKAOO;
		}
		set
		{
			FOGEJNKKAOO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CAPFJNDIMAF
	{
		get
		{
			return EAKBONDPAIC;
		}
		set
		{
			EAKBONDPAIC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFLAEGEBFHF()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (FFPILAODNNC != 0)
		{
			num ^= FFPILAODNNC.GetHashCode();
		}
		if (CAPFJNDIMAF != 0)
		{
			num ^= CAPFJNDIMAF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FFLAEGEBFHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FFPILAODNNC != 0)
			{
				FFPILAODNNC = FAGMGGJEEDO.FFPILAODNNC;
			}
			if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
			{
				CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public FFLAEGEBFHF(FFLAEGEBFHF FAGMGGJEEDO)
		: this()
	{
		FOGEJNKKAOO = FAGMGGJEEDO.FOGEJNKKAOO;
		EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FFPILAODNNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFPILAODNNC);
		}
		if (CAPFJNDIMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FFPILAODNNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FFPILAODNNC);
		}
		if (CAPFJNDIMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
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
				FFPILAODNNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FFLAEGEBFHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FFPILAODNNC != FAGMGGJEEDO.FFPILAODNNC)
		{
			return false;
		}
		if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFLAEGEBFHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFLAEGEBFHF Clone()
	{
		return new FFLAEGEBFHF(this);
	}
}
