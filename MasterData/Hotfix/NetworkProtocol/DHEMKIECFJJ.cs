using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DHEMKIECFJJ : IMessage<DHEMKIECFJJ>, IMessage, IEquatable<DHEMKIECFJJ>, IDeepCloneable<DHEMKIECFJJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DHEMKIECFJJ> MMNJJHHIGGP = new MessageParser<DHEMKIECFJJ>(() => new DHEMKIECFJJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CDJDGFICLKB = 1;

	private uint DODDBMOHJEM;

	public const int OCKGNFDNJHP = 2;

	private uint KMEPBMOJCCM;

	public const int BGOOFFBANPG = 3;

	private IICFMOKGCIN NIBHLBCHMEJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DHEMKIECFJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JGHOMMNALCB
	{
		get
		{
			return KMEPBMOJCCM;
		}
		set
		{
			KMEPBMOJCCM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IICFMOKGCIN DCPKOHGAGFB
	{
		get
		{
			return NIBHLBCHMEJ;
		}
		set
		{
			NIBHLBCHMEJ = value;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		if (JGHOMMNALCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
		}
		if (NIBHLBCHMEJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DCPKOHGAGFB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHEMKIECFJJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DHEMKIECFJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
		{
			LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
		}
		if (FAGMGGJEEDO.JGHOMMNALCB != 0)
		{
			JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
		}
		if (FAGMGGJEEDO.NIBHLBCHMEJ != null)
		{
			if (NIBHLBCHMEJ == null)
			{
				DCPKOHGAGFB = new IICFMOKGCIN();
			}
			DCPKOHGAGFB.MergeFrom(FAGMGGJEEDO.DCPKOHGAGFB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHEMKIECFJJ(DHEMKIECFJJ FAGMGGJEEDO)
		: this()
	{
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
		NIBHLBCHMEJ = ((FAGMGGJEEDO.NIBHLBCHMEJ != null) ? FAGMGGJEEDO.NIBHLBCHMEJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHEMKIECFJJ Clone()
	{
		return new DHEMKIECFJJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHEMKIECFJJ()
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
	public int CalculateSize()
	{
		int num = 0;
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		if (JGHOMMNALCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
		}
		if (NIBHLBCHMEJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DCPKOHGAGFB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DHEMKIECFJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
		{
			return false;
		}
		if (!object.Equals(DCPKOHGAGFB, FAGMGGJEEDO.DCPKOHGAGFB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10511u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NIBHLBCHMEJ == null)
				{
					DCPKOHGAGFB = new IICFMOKGCIN();
				}
				NJLELAOLJLP.ReadMessage(DCPKOHGAGFB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		if (JGHOMMNALCB != 0)
		{
			num ^= JGHOMMNALCB.GetHashCode();
		}
		if (NIBHLBCHMEJ != null)
		{
			num ^= DCPKOHGAGFB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
