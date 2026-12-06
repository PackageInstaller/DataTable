using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GBBAEOKNILL : IMessage<GBBAEOKNILL>, IMessage, IEquatable<GBBAEOKNILL>, IDeepCloneable<GBBAEOKNILL>, IBufferMessage
{
	private static readonly MessageParser<GBBAEOKNILL> MMNJJHHIGGP = new MessageParser<GBBAEOKNILL>(() => new GBBAEOKNILL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EIOEEPJIAOI = 1;

	private uint HPLLEPEKMHB;

	public const int CCAGHMFNJHP = 2;

	private uint FEMBJDFMEPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GBBAEOKNILL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CounterReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DMIOBCMDCGG
	{
		get
		{
			return HPLLEPEKMHB;
		}
		set
		{
			HPLLEPEKMHB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DMIOBCMDCGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DMIOBCMDCGG);
		}
		if (HCJPPENCLFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HCJPPENCLFB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBBAEOKNILL(GBBAEOKNILL FAGMGGJEEDO)
		: this()
	{
		HPLLEPEKMHB = FAGMGGJEEDO.HPLLEPEKMHB;
		FEMBJDFMEPH = FAGMGGJEEDO.FEMBJDFMEPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBBAEOKNILL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DMIOBCMDCGG != 0)
		{
			num ^= DMIOBCMDCGG.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBBAEOKNILL()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DMIOBCMDCGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMIOBCMDCGG);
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
				DMIOBCMDCGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HCJPPENCLFB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GBBAEOKNILL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DMIOBCMDCGG != FAGMGGJEEDO.DMIOBCMDCGG)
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
	public void MergeFrom(GBBAEOKNILL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DMIOBCMDCGG != 0)
			{
				DMIOBCMDCGG = FAGMGGJEEDO.DMIOBCMDCGG;
			}
			if (FAGMGGJEEDO.HCJPPENCLFB != 0)
			{
				HCJPPENCLFB = FAGMGGJEEDO.HCJPPENCLFB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBBAEOKNILL Clone()
	{
		return new GBBAEOKNILL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
}
