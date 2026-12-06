using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ODPMLLBDDLN : IMessage<ODPMLLBDDLN>, IMessage, IEquatable<ODPMLLBDDLN>, IDeepCloneable<ODPMLLBDDLN>, IBufferMessage
{
	private static readonly MessageParser<ODPMLLBDDLN> MMNJJHHIGGP = new MessageParser<ODPMLLBDDLN>(() => new ODPMLLBDDLN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DGKFGMBHAKN = 1;

	private uint NMODLCLKJMJ;

	public const int GDBGPOGNOOF = 2;

	private uint BJFLOIHCNNL;

	public const int KLDAEONMIKI = 3;

	private uint FOECECLBFJO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ODPMLLBDDLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPCLHAAFECG
	{
		get
		{
			return NMODLCLKJMJ;
		}
		set
		{
			NMODLCLKJMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IGPGLOINOCD
	{
		get
		{
			return BJFLOIHCNNL;
		}
		set
		{
			BJFLOIHCNNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PNGLGDFLNCF
	{
		get
		{
			return FOECECLBFJO;
		}
		set
		{
			FOECECLBFJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODPMLLBDDLN Clone()
	{
		return new ODPMLLBDDLN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ODPMLLBDDLN(ODPMLLBDDLN FAGMGGJEEDO)
		: this()
	{
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		BJFLOIHCNNL = FAGMGGJEEDO.BJFLOIHCNNL;
		FOECECLBFJO = FAGMGGJEEDO.FOECECLBFJO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		if (IGPGLOINOCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IGPGLOINOCD);
		}
		if (PNGLGDFLNCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PNGLGDFLNCF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IGPGLOINOCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PNGLGDFLNCF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		if (IGPGLOINOCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGPGLOINOCD);
		}
		if (PNGLGDFLNCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNGLGDFLNCF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ODPMLLBDDLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			if (FAGMGGJEEDO.IGPGLOINOCD != 0)
			{
				IGPGLOINOCD = FAGMGGJEEDO.IGPGLOINOCD;
			}
			if (FAGMGGJEEDO.PNGLGDFLNCF != 0)
			{
				PNGLGDFLNCF = FAGMGGJEEDO.PNGLGDFLNCF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODPMLLBDDLN()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		if (IGPGLOINOCD != 0)
		{
			num ^= IGPGLOINOCD.GetHashCode();
		}
		if (PNGLGDFLNCF != 0)
		{
			num ^= PNGLGDFLNCF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODPMLLBDDLN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ODPMLLBDDLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (IGPGLOINOCD != FAGMGGJEEDO.IGPGLOINOCD)
		{
			return false;
		}
		if (PNGLGDFLNCF != FAGMGGJEEDO.PNGLGDFLNCF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
