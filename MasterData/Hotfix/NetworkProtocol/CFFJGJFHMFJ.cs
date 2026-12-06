using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CFFJGJFHMFJ : IMessage<CFFJGJFHMFJ>, IMessage, IEquatable<CFFJGJFHMFJ>, IDeepCloneable<CFFJGJFHMFJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CFFJGJFHMFJ> MMNJJHHIGGP = new MessageParser<CFFJGJFHMFJ>(() => new CFFJGJFHMFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EGBMIKAICMN = 1;

	private ulong DDALEGIBMPF;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int FNEKBPPEKPG = 3;

	private uint KCBKDKKLJIJ;

	public const int MBKDANLEPDK = 4;

	private GJDLNEPIBDK GCMIOPOCHGH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CFFJGJFHMFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PracticeBossReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong JKOMPEJJNBC
	{
		get
		{
			return DDALEGIBMPF;
		}
		set
		{
			DDALEGIBMPF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OINLJGAIAHL
	{
		get
		{
			return KCBKDKKLJIJ;
		}
		set
		{
			KCBKDKKLJIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJDLNEPIBDK NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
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
	public bool Equals(CFFJGJFHMFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JKOMPEJJNBC != FAGMGGJEEDO.JKOMPEJJNBC)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (OINLJGAIAHL != FAGMGGJEEDO.OINLJGAIAHL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				JKOMPEJJNBC = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OINLJGAIAHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLCEOGLCJCH = (GJDLNEPIBDK)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23302u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CFFJGJFHMFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JKOMPEJJNBC != 0L)
			{
				JKOMPEJJNBC = FAGMGGJEEDO.JKOMPEJJNBC;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.OINLJGAIAHL != 0)
			{
				OINLJGAIAHL = FAGMGGJEEDO.OINLJGAIAHL;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != GJDLNEPIBDK.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JKOMPEJJNBC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKOMPEJJNBC);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (OINLJGAIAHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OINLJGAIAHL);
		}
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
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
		if (JKOMPEJJNBC != 0L)
		{
			num ^= JKOMPEJJNBC.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (OINLJGAIAHL != 0)
		{
			num ^= OINLJGAIAHL.GetHashCode();
		}
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JKOMPEJJNBC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(JKOMPEJJNBC);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OINLJGAIAHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OINLJGAIAHL);
		}
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFFJGJFHMFJ(CFFJGJFHMFJ FAGMGGJEEDO)
		: this()
	{
		DDALEGIBMPF = FAGMGGJEEDO.DDALEGIBMPF;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KCBKDKKLJIJ = FAGMGGJEEDO.KCBKDKKLJIJ;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFFJGJFHMFJ()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFFJGJFHMFJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFFJGJFHMFJ Clone()
	{
		return new CFFJGJFHMFJ(this);
	}
}
