using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HFHPHJBLEJG : IMessage<HFHPHJBLEJG>, IMessage, IEquatable<HFHPHJBLEJG>, IDeepCloneable<HFHPHJBLEJG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HFHPHJBLEJG> MMNJJHHIGGP = new MessageParser<HFHPHJBLEJG>(() => new HFHPHJBLEJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HCLOOIFOJMF = 1;

	private EIMLCDNCGCF IIEGEGGLEOC;

	public const int AJPMIAIJOMI = 2;

	private long AFBACGGHECN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFHPHJBLEJG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		return Equals(FAGMGGJEEDO as HFHPHJBLEJG);
	}

	public uint KGGCAEPMFHB()
	{
		return 12301u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFHPHJBLEJG()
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
	public void MergeFrom(HFHPHJBLEJG FAGMGGJEEDO)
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
	public HFHPHJBLEJG(HFHPHJBLEJG FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HFHPHJBLEJG FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFHPHJBLEJG Clone()
	{
		return new HFHPHJBLEJG(this);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
