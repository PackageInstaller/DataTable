using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MPLFHNKFOIA : IMessage<MPLFHNKFOIA>, IMessage, IEquatable<MPLFHNKFOIA>, IDeepCloneable<MPLFHNKFOIA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MPLFHNKFOIA> MMNJJHHIGGP = new MessageParser<MPLFHNKFOIA>(() => new MPLFHNKFOIA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HCLOOIFOJMF = 1;

	private EIMLCDNCGCF IIEGEGGLEOC;

	public const int AJPMIAIJOMI = 2;

	private long AFBACGGHECN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MPLFHNKFOIA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIMLCDNCGCF MMCNOFGHDEP
	{
		get
		{
			return IIEGEGGLEOC;
		}
		set
		{
			IIEGEGGLEOC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public long PKMGFHIGOMJ
	{
		get
		{
			return AFBACGGHECN;
		}
		set
		{
			AFBACGGHECN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPLFHNKFOIA);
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
			case 10u:
				if (IIEGEGGLEOC == null)
				{
					MMCNOFGHDEP = new EIMLCDNCGCF();
				}
				NJLELAOLJLP.ReadMessage(MMCNOFGHDEP);
				break;
			case 16u:
				PKMGFHIGOMJ = NJLELAOLJLP.ReadInt64();
				break;
			}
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
	public MPLFHNKFOIA()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IIEGEGGLEOC != null)
		{
			num ^= MMCNOFGHDEP.GetHashCode();
		}
		if (PKMGFHIGOMJ != 0L)
		{
			num ^= PKMGFHIGOMJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12332u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPLFHNKFOIA Clone()
	{
		return new MPLFHNKFOIA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MPLFHNKFOIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IIEGEGGLEOC != null)
		{
			if (IIEGEGGLEOC == null)
			{
				MMCNOFGHDEP = new EIMLCDNCGCF();
			}
			MMCNOFGHDEP.MergeFrom(FAGMGGJEEDO.MMCNOFGHDEP);
		}
		if (FAGMGGJEEDO.PKMGFHIGOMJ != 0L)
		{
			PKMGFHIGOMJ = FAGMGGJEEDO.PKMGFHIGOMJ;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MPLFHNKFOIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MMCNOFGHDEP, FAGMGGJEEDO.MMCNOFGHDEP))
		{
			return false;
		}
		if (PKMGFHIGOMJ != FAGMGGJEEDO.PKMGFHIGOMJ)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IIEGEGGLEOC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMCNOFGHDEP);
		}
		if (PKMGFHIGOMJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PKMGFHIGOMJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPLFHNKFOIA(MPLFHNKFOIA FAGMGGJEEDO)
		: this()
	{
		IIEGEGGLEOC = ((FAGMGGJEEDO.IIEGEGGLEOC != null) ? FAGMGGJEEDO.IIEGEGGLEOC.Clone() : null);
		AFBACGGHECN = FAGMGGJEEDO.AFBACGGHECN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IIEGEGGLEOC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MMCNOFGHDEP);
		}
		if (PKMGFHIGOMJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(PKMGFHIGOMJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
