using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GBFLNFOBJED : IMessage<GBFLNFOBJED>, IMessage, IEquatable<GBFLNFOBJED>, IDeepCloneable<GBFLNFOBJED>, IBufferMessage
{
	private static readonly MessageParser<GBFLNFOBJED> MMNJJHHIGGP = new MessageParser<GBFLNFOBJED>(() => new GBFLNFOBJED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DMGOIMAIGCE = 1;

	private HDGDBMJFBGE GJNPIGBGKIJ;

	public const int CCAGHMFNJHP = 4;

	private uint FEMBJDFMEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GBFLNFOBJED> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDGDBMJFBGE OAMJEAIBFKL
	{
		get
		{
			return GJNPIGBGKIJ;
		}
		set
		{
			GJNPIGBGKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HCJPPENCLFB
	{
		get
		{
			return FEMBJDFMEPH;
		}
		set
		{
			FEMBJDFMEPH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GJNPIGBGKIJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OAMJEAIBFKL);
		}
		if (HCJPPENCLFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HCJPPENCLFB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBFLNFOBJED(GBFLNFOBJED FAGMGGJEEDO)
		: this()
	{
		GJNPIGBGKIJ = ((FAGMGGJEEDO.GJNPIGBGKIJ != null) ? FAGMGGJEEDO.GJNPIGBGKIJ.Clone() : null);
		FEMBJDFMEPH = FAGMGGJEEDO.FEMBJDFMEPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GJNPIGBGKIJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(OAMJEAIBFKL);
		}
		if (HCJPPENCLFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HCJPPENCLFB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBFLNFOBJED Clone()
	{
		return new GBFLNFOBJED(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBFLNFOBJED);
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
			case 10u:
				if (GJNPIGBGKIJ == null)
				{
					OAMJEAIBFKL = new HDGDBMJFBGE();
				}
				NJLELAOLJLP.ReadMessage(OAMJEAIBFKL);
				break;
			case 32u:
				HCJPPENCLFB = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public bool Equals(GBFLNFOBJED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(OAMJEAIBFKL, FAGMGGJEEDO.OAMJEAIBFKL))
		{
			return false;
		}
		if (HCJPPENCLFB != FAGMGGJEEDO.HCJPPENCLFB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GJNPIGBGKIJ != null)
		{
			num ^= OAMJEAIBFKL.GetHashCode();
		}
		if (HCJPPENCLFB != 0)
		{
			num ^= HCJPPENCLFB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBFLNFOBJED()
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
	public void MergeFrom(GBFLNFOBJED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GJNPIGBGKIJ != null)
		{
			if (GJNPIGBGKIJ == null)
			{
				OAMJEAIBFKL = new HDGDBMJFBGE();
			}
			OAMJEAIBFKL.MergeFrom(FAGMGGJEEDO.OAMJEAIBFKL);
		}
		if (FAGMGGJEEDO.HCJPPENCLFB != 0)
		{
			HCJPPENCLFB = FAGMGGJEEDO.HCJPPENCLFB;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
