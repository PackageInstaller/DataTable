using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JMIECDLGBGF : IMessage<JMIECDLGBGF>, IMessage, IEquatable<JMIECDLGBGF>, IDeepCloneable<JMIECDLGBGF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JMIECDLGBGF> MMNJJHHIGGP = new MessageParser<JMIECDLGBGF>(() => new JMIECDLGBGF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLPHHLANONE = 1;

	private uint HHGPMCPFEOL;

	public const int JBIMHAHLCNA = 2;

	private bool IBFMALMCJMP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JMIECDLGBGF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(123);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BOFKDBPIFIF
	{
		get
		{
			return IBFMALMCJMP;
		}
		set
		{
			IBFMALMCJMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFFKJPBFJEF != 0)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (BOFKDBPIFIF)
		{
			num ^= BOFKDBPIFIF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMIECDLGBGF()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMIECDLGBGF);
	}

	public uint KGGCAEPMFHB()
	{
		return 29137u;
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
				NFFKJPBFJEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BOFKDBPIFIF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFFKJPBFJEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NFFKJPBFJEF);
		}
		if (BOFKDBPIFIF)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(BOFKDBPIFIF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMIECDLGBGF(JMIECDLGBGF FAGMGGJEEDO)
		: this()
	{
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		IBFMALMCJMP = FAGMGGJEEDO.IBFMALMCJMP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMIECDLGBGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (BOFKDBPIFIF != FAGMGGJEEDO.BOFKDBPIFIF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NFFKJPBFJEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFKJPBFJEF);
		}
		if (BOFKDBPIFIF)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JMIECDLGBGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NFFKJPBFJEF != 0)
			{
				NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
			}
			if (FAGMGGJEEDO.BOFKDBPIFIF)
			{
				BOFKDBPIFIF = FAGMGGJEEDO.BOFKDBPIFIF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMIECDLGBGF Clone()
	{
		return new JMIECDLGBGF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
