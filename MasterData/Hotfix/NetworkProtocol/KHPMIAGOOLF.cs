using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KHPMIAGOOLF : IMessage<KHPMIAGOOLF>, IMessage, IEquatable<KHPMIAGOOLF>, IDeepCloneable<KHPMIAGOOLF>, IBufferMessage
{
	private static readonly MessageParser<KHPMIAGOOLF> MMNJJHHIGGP = new MessageParser<KHPMIAGOOLF>(() => new KHPMIAGOOLF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFHDEMDBMND = 1;

	private int KJJLDKJIFII;

	public const int ALKHJHPDHDG = 2;

	private int CPAGMLEOAEA;

	public const int FKGMAICGFDG = 3;

	private bool GFNHMFABMOI;

	public const int CILCNCHBLJM = 4;

	private int NMOPCHBCJLJ;

	public const int JGHBGKBGFCP = 5;

	private uint DAAAJLHPLGJ;

	public const int BEDBMDFJJLK = 6;

	private bool JHCJFAHFGEG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KHPMIAGOOLF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GPAOPDMHHFH
	{
		get
		{
			return KJJLDKJIFII;
		}
		set
		{
			KJJLDKJIFII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EFIHLEPGFCE
	{
		get
		{
			return CPAGMLEOAEA;
		}
		set
		{
			CPAGMLEOAEA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IFLCLKNNEHP
	{
		get
		{
			return GFNHMFABMOI;
		}
		set
		{
			GFNHMFABMOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PLNFOFAIDNE
	{
		get
		{
			return NMOPCHBCJLJ;
		}
		set
		{
			NMOPCHBCJLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KDEFOCAEEFF
	{
		get
		{
			return DAAAJLHPLGJ;
		}
		set
		{
			DAAAJLHPLGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KHGGNLAKBJL
	{
		get
		{
			return JHCJFAHFGEG;
		}
		set
		{
			JHCJFAHFGEG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KHPMIAGOOLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPAOPDMHHFH != FAGMGGJEEDO.GPAOPDMHHFH)
		{
			return false;
		}
		if (EFIHLEPGFCE != FAGMGGJEEDO.EFIHLEPGFCE)
		{
			return false;
		}
		if (IFLCLKNNEHP != FAGMGGJEEDO.IFLCLKNNEHP)
		{
			return false;
		}
		if (PLNFOFAIDNE != FAGMGGJEEDO.PLNFOFAIDNE)
		{
			return false;
		}
		if (KDEFOCAEEFF != FAGMGGJEEDO.KDEFOCAEEFF)
		{
			return false;
		}
		if (KHGGNLAKBJL != FAGMGGJEEDO.KHGGNLAKBJL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KHPMIAGOOLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPAOPDMHHFH != 0)
			{
				GPAOPDMHHFH = FAGMGGJEEDO.GPAOPDMHHFH;
			}
			if (FAGMGGJEEDO.EFIHLEPGFCE != 0)
			{
				EFIHLEPGFCE = FAGMGGJEEDO.EFIHLEPGFCE;
			}
			if (FAGMGGJEEDO.IFLCLKNNEHP)
			{
				IFLCLKNNEHP = FAGMGGJEEDO.IFLCLKNNEHP;
			}
			if (FAGMGGJEEDO.PLNFOFAIDNE != 0)
			{
				PLNFOFAIDNE = FAGMGGJEEDO.PLNFOFAIDNE;
			}
			if (FAGMGGJEEDO.KDEFOCAEEFF != 0)
			{
				KDEFOCAEEFF = FAGMGGJEEDO.KDEFOCAEEFF;
			}
			if (FAGMGGJEEDO.KHGGNLAKBJL)
			{
				KHGGNLAKBJL = FAGMGGJEEDO.KHGGNLAKBJL;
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
	public int CalculateSize()
	{
		int num = 0;
		if (GPAOPDMHHFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GPAOPDMHHFH);
		}
		if (EFIHLEPGFCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EFIHLEPGFCE);
		}
		if (IFLCLKNNEHP)
		{
			num += 2;
		}
		if (PLNFOFAIDNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PLNFOFAIDNE);
		}
		if (KDEFOCAEEFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDEFOCAEEFF);
		}
		if (KHGGNLAKBJL)
		{
			num += 2;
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
		if (GPAOPDMHHFH != 0)
		{
			num ^= GPAOPDMHHFH.GetHashCode();
		}
		if (EFIHLEPGFCE != 0)
		{
			num ^= EFIHLEPGFCE.GetHashCode();
		}
		if (IFLCLKNNEHP)
		{
			num ^= IFLCLKNNEHP.GetHashCode();
		}
		if (PLNFOFAIDNE != 0)
		{
			num ^= PLNFOFAIDNE.GetHashCode();
		}
		if (KDEFOCAEEFF != 0)
		{
			num ^= KDEFOCAEEFF.GetHashCode();
		}
		if (KHGGNLAKBJL)
		{
			num ^= KHGGNLAKBJL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHPMIAGOOLF()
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
	public KHPMIAGOOLF(KHPMIAGOOLF FAGMGGJEEDO)
		: this()
	{
		KJJLDKJIFII = FAGMGGJEEDO.KJJLDKJIFII;
		CPAGMLEOAEA = FAGMGGJEEDO.CPAGMLEOAEA;
		GFNHMFABMOI = FAGMGGJEEDO.GFNHMFABMOI;
		NMOPCHBCJLJ = FAGMGGJEEDO.NMOPCHBCJLJ;
		DAAAJLHPLGJ = FAGMGGJEEDO.DAAAJLHPLGJ;
		JHCJFAHFGEG = FAGMGGJEEDO.JHCJFAHFGEG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPAOPDMHHFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(GPAOPDMHHFH);
		}
		if (EFIHLEPGFCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(EFIHLEPGFCE);
		}
		if (IFLCLKNNEHP)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IFLCLKNNEHP);
		}
		if (PLNFOFAIDNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(PLNFOFAIDNE);
		}
		if (KDEFOCAEEFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KDEFOCAEEFF);
		}
		if (KHGGNLAKBJL)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(KHGGNLAKBJL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public KHPMIAGOOLF Clone()
	{
		return new KHPMIAGOOLF(this);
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
				GPAOPDMHHFH = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				EFIHLEPGFCE = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				IFLCLKNNEHP = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				PLNFOFAIDNE = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				KDEFOCAEEFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KHGGNLAKBJL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHPMIAGOOLF);
	}
}
