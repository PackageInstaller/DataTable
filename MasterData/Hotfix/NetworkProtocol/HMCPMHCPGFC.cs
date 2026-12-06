using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HMCPMHCPGFC : IMessage<HMCPMHCPGFC>, IMessage, IEquatable<HMCPMHCPGFC>, IDeepCloneable<HMCPMHCPGFC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HMCPMHCPGFC> MMNJJHHIGGP = new MessageParser<HMCPMHCPGFC>(() => new HMCPMHCPGFC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFNEDOLDPOE = 1;

	private OOKAFHJKHIG JCJCNHJNLHA;

	public const int PLJEOCLHACP = 2;

	private bool OLDNAKMMHIL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HMCPMHCPGFC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOKAFHJKHIG BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool COLCLFFJDDI
	{
		get
		{
			return OLDNAKMMHIL;
		}
		set
		{
			OLDNAKMMHIL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMCPMHCPGFC()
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
	public HMCPMHCPGFC Clone()
	{
		return new HMCPMHCPGFC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMCPMHCPGFC(HMCPMHCPGFC FAGMGGJEEDO)
		: this()
	{
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		OLDNAKMMHIL = FAGMGGJEEDO.OLDNAKMMHIL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10471u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMCPMHCPGFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHCINKIEBB != OOKAFHJKHIG.None)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.COLCLFFJDDI)
			{
				COLCLFFJDDI = FAGMGGJEEDO.COLCLFFJDDI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHCINKIEBB != OOKAFHJKHIG.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BJHCINKIEBB);
		}
		if (COLCLFFJDDI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(COLCLFFJDDI);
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
				BJHCINKIEBB = (OOKAFHJKHIG)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				COLCLFFJDDI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHCINKIEBB != OOKAFHJKHIG.None)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (COLCLFFJDDI)
		{
			num ^= COLCLFFJDDI.GetHashCode();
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
		if (BJHCINKIEBB != OOKAFHJKHIG.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BJHCINKIEBB);
		}
		if (COLCLFFJDDI)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMCPMHCPGFC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HMCPMHCPGFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (COLCLFFJDDI != FAGMGGJEEDO.COLCLFFJDDI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
