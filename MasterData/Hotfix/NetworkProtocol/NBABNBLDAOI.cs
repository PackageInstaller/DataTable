using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NBABNBLDAOI : IMessage<NBABNBLDAOI>, IMessage, IEquatable<NBABNBLDAOI>, IDeepCloneable<NBABNBLDAOI>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class GKMHPPIAPAM
	{
		public enum FBHPJDBFAHP
		{
			[OriginalName("Default")]
			Default,
			[OriginalName("NrtPvpAttack")]
			NrtPvpAttack,
			[OriginalName("NrtPvpDefend")]
			NrtPvpDefend
		}
	}

	private static readonly MessageParser<NBABNBLDAOI> MMNJJHHIGGP = new MessageParser<NBABNBLDAOI>(() => new NBABNBLDAOI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int AOFJAJIIAPO = 3;

	private bool KBLJCFIMKPJ;

	public const int CDJFEOCEKDA = 4;

	private GKMHPPIAPAM.FBHPJDBFAHP IICMJPHEJBK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NBABNBLDAOI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(39);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KOPEFMIMJMK
	{
		get
		{
			return KBLJCFIMKPJ;
		}
		set
		{
			KBLJCFIMKPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GKMHPPIAPAM.FBHPJDBFAHP LDOEJICGLLC
	{
		get
		{
			return IICMJPHEJBK;
		}
		set
		{
			IICMJPHEJBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBABNBLDAOI()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBABNBLDAOI);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KOPEFMIMJMK = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				LDOEJICGLLC = (GKMHPPIAPAM.FBHPJDBFAHP)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10300u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBABNBLDAOI(NBABNBLDAOI FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		KBLJCFIMKPJ = FAGMGGJEEDO.KBLJCFIMKPJ;
		IICMJPHEJBK = FAGMGGJEEDO.IICMJPHEJBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NBABNBLDAOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.KOPEFMIMJMK)
			{
				KOPEFMIMJMK = FAGMGGJEEDO.KOPEFMIMJMK;
			}
			if (FAGMGGJEEDO.LDOEJICGLLC != GKMHPPIAPAM.FBHPJDBFAHP.Default)
			{
				LDOEJICGLLC = FAGMGGJEEDO.LDOEJICGLLC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (KOPEFMIMJMK)
		{
			num += 2;
		}
		if (LDOEJICGLLC != GKMHPPIAPAM.FBHPJDBFAHP.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LDOEJICGLLC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (KOPEFMIMJMK)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(KOPEFMIMJMK);
		}
		if (LDOEJICGLLC != GKMHPPIAPAM.FBHPJDBFAHP.Default)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)LDOEJICGLLC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (KOPEFMIMJMK)
		{
			num ^= KOPEFMIMJMK.GetHashCode();
		}
		if (LDOEJICGLLC != GKMHPPIAPAM.FBHPJDBFAHP.Default)
		{
			num ^= LDOEJICGLLC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBABNBLDAOI Clone()
	{
		return new NBABNBLDAOI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NBABNBLDAOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (KOPEFMIMJMK != FAGMGGJEEDO.KOPEFMIMJMK)
		{
			return false;
		}
		if (LDOEJICGLLC != FAGMGGJEEDO.LDOEJICGLLC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
