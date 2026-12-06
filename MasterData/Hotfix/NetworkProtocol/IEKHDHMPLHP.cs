using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IEKHDHMPLHP : IMessage<IEKHDHMPLHP>, IMessage, IEquatable<IEKHDHMPLHP>, IDeepCloneable<IEKHDHMPLHP>, IBufferMessage
{
	private static readonly MessageParser<IEKHDHMPLHP> MMNJJHHIGGP = new MessageParser<IEKHDHMPLHP>(() => new IEKHDHMPLHP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AADALKBCCJD = 1;

	private int KHNHDEONIHH;

	public const int EMMJLNJIEFH = 2;

	private int FLMIIMDIKLE;

	public const int ODMIMLAGMOJ = 3;

	private int DHJDPGLNBDH;

	public const int JGDBDOOPGJN = 4;

	private int DNPGNHKLDAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IEKHDHMPLHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PFLIGICDMCP
	{
		get
		{
			return KHNHDEONIHH;
		}
		set
		{
			KHNHDEONIHH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PNMJLDNDKMG
	{
		get
		{
			return FLMIIMDIKLE;
		}
		set
		{
			FLMIIMDIKLE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PDAELJDCAJG
	{
		get
		{
			return DHJDPGLNBDH;
		}
		set
		{
			DHJDPGLNBDH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int EJJHKBHIGPH
	{
		get
		{
			return DNPGNHKLDAD;
		}
		set
		{
			DNPGNHKLDAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFLIGICDMCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PFLIGICDMCP);
		}
		if (PNMJLDNDKMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNMJLDNDKMG);
		}
		if (PDAELJDCAJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PDAELJDCAJG);
		}
		if (EJJHKBHIGPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EJJHKBHIGPH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFLIGICDMCP != 0)
		{
			num ^= PFLIGICDMCP.GetHashCode();
		}
		if (PNMJLDNDKMG != 0)
		{
			num ^= PNMJLDNDKMG.GetHashCode();
		}
		if (PDAELJDCAJG != 0)
		{
			num ^= PDAELJDCAJG.GetHashCode();
		}
		if (EJJHKBHIGPH != 0)
		{
			num ^= EJJHKBHIGPH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEKHDHMPLHP(IEKHDHMPLHP FAGMGGJEEDO)
		: this()
	{
		KHNHDEONIHH = FAGMGGJEEDO.KHNHDEONIHH;
		FLMIIMDIKLE = FAGMGGJEEDO.FLMIIMDIKLE;
		DHJDPGLNBDH = FAGMGGJEEDO.DHJDPGLNBDH;
		DNPGNHKLDAD = FAGMGGJEEDO.DNPGNHKLDAD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEKHDHMPLHP Clone()
	{
		return new IEKHDHMPLHP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFLIGICDMCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(PFLIGICDMCP);
		}
		if (PNMJLDNDKMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(PNMJLDNDKMG);
		}
		if (PDAELJDCAJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PDAELJDCAJG);
		}
		if (EJJHKBHIGPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(EJJHKBHIGPH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IEKHDHMPLHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFLIGICDMCP != 0)
			{
				PFLIGICDMCP = FAGMGGJEEDO.PFLIGICDMCP;
			}
			if (FAGMGGJEEDO.PNMJLDNDKMG != 0)
			{
				PNMJLDNDKMG = FAGMGGJEEDO.PNMJLDNDKMG;
			}
			if (FAGMGGJEEDO.PDAELJDCAJG != 0)
			{
				PDAELJDCAJG = FAGMGGJEEDO.PDAELJDCAJG;
			}
			if (FAGMGGJEEDO.EJJHKBHIGPH != 0)
			{
				EJJHKBHIGPH = FAGMGGJEEDO.EJJHKBHIGPH;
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
	public IEKHDHMPLHP()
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
	public bool Equals(IEKHDHMPLHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFLIGICDMCP != FAGMGGJEEDO.PFLIGICDMCP)
		{
			return false;
		}
		if (PNMJLDNDKMG != FAGMGGJEEDO.PNMJLDNDKMG)
		{
			return false;
		}
		if (PDAELJDCAJG != FAGMGGJEEDO.PDAELJDCAJG)
		{
			return false;
		}
		if (EJJHKBHIGPH != FAGMGGJEEDO.EJJHKBHIGPH)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEKHDHMPLHP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				PFLIGICDMCP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				PNMJLDNDKMG = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				PDAELJDCAJG = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				EJJHKBHIGPH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
