using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EPOJEHOHGLN : IMessage<EPOJEHOHGLN>, IMessage, IEquatable<EPOJEHOHGLN>, IDeepCloneable<EPOJEHOHGLN>, IBufferMessage
{
	private static readonly MessageParser<EPOJEHOHGLN> MMNJJHHIGGP = new MessageParser<EPOJEHOHGLN>(() => new EPOJEHOHGLN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ODMIMLAGMOJ = 1;

	private int DHJDPGLNBDH;

	public const int EMMJLNJIEFH = 2;

	private int FLMIIMDIKLE;

	public const int IMKHJDLJJOA = 3;

	private int AMHDGPMMEFH;

	public const int AKGPMPLOIDG = 4;

	private bool HJHCCIBCLNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EPOJEHOHGLN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DCECKGIEJDA
	{
		get
		{
			return HJHCCIBCLNB;
		}
		set
		{
			HJHCCIBCLNB = value;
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
				PDAELJDCAJG = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				PNMJLDNDKMG = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				DCECKGIEJDA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPOJEHOHGLN()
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
	public EPOJEHOHGLN(EPOJEHOHGLN FAGMGGJEEDO)
		: this()
	{
		DHJDPGLNBDH = FAGMGGJEEDO.DHJDPGLNBDH;
		FLMIIMDIKLE = FAGMGGJEEDO.FLMIIMDIKLE;
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		HJHCCIBCLNB = FAGMGGJEEDO.HJHCCIBCLNB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPOJEHOHGLN Clone()
	{
		return new EPOJEHOHGLN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PDAELJDCAJG != 0)
		{
			num ^= PDAELJDCAJG.GetHashCode();
		}
		if (PNMJLDNDKMG != 0)
		{
			num ^= PNMJLDNDKMG.GetHashCode();
		}
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (DCECKGIEJDA)
		{
			num ^= DCECKGIEJDA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PDAELJDCAJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PDAELJDCAJG);
		}
		if (PNMJLDNDKMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNMJLDNDKMG);
		}
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (DCECKGIEJDA)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EPOJEHOHGLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PDAELJDCAJG != 0)
			{
				PDAELJDCAJG = FAGMGGJEEDO.PDAELJDCAJG;
			}
			if (FAGMGGJEEDO.PNMJLDNDKMG != 0)
			{
				PNMJLDNDKMG = FAGMGGJEEDO.PNMJLDNDKMG;
			}
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			if (FAGMGGJEEDO.DCECKGIEJDA)
			{
				DCECKGIEJDA = FAGMGGJEEDO.DCECKGIEJDA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPOJEHOHGLN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PDAELJDCAJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(PDAELJDCAJG);
		}
		if (PNMJLDNDKMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(PNMJLDNDKMG);
		}
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (DCECKGIEJDA)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(DCECKGIEJDA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EPOJEHOHGLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PDAELJDCAJG != FAGMGGJEEDO.PDAELJDCAJG)
		{
			return false;
		}
		if (PNMJLDNDKMG != FAGMGGJEEDO.PNMJLDNDKMG)
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (DCECKGIEJDA != FAGMGGJEEDO.DCECKGIEJDA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
