using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CNJJFKLELFG : IMessage<CNJJFKLELFG>, IMessage, IEquatable<CNJJFKLELFG>, IDeepCloneable<CNJJFKLELFG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CNJJFKLELFG> MMNJJHHIGGP = new MessageParser<CNJJFKLELFG>(() => new CNJJFKLELFG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CMDPJHFCFED = 1;

	private ulong CBDODHNBIMI;

	public const int PNKEKGFDOFI = 2;

	private LIPACBGJBON EPGFJHKJODJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CNJJFKLELFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JDIFBOCFHBG
	{
		get
		{
			return CBDODHNBIMI;
		}
		set
		{
			CBDODHNBIMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIPACBGJBON AHPPPHNPKEJ
	{
		get
		{
			return EPGFJHKJODJ;
		}
		set
		{
			EPGFJHKJODJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CNJJFKLELFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JDIFBOCFHBG != FAGMGGJEEDO.JDIFBOCFHBG)
		{
			return false;
		}
		if (AHPPPHNPKEJ != FAGMGGJEEDO.AHPPPHNPKEJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CNJJFKLELFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JDIFBOCFHBG != 0L)
			{
				JDIFBOCFHBG = FAGMGGJEEDO.JDIFBOCFHBG;
			}
			if (FAGMGGJEEDO.AHPPPHNPKEJ != LIPACBGJBON.JobNone)
			{
				AHPPPHNPKEJ = FAGMGGJEEDO.AHPPPHNPKEJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JDIFBOCFHBG != 0L)
		{
			num ^= JDIFBOCFHBG.GetHashCode();
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			num ^= AHPPPHNPKEJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNJJFKLELFG()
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
				JDIFBOCFHBG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				AHPPPHNPKEJ = (LIPACBGJBON)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNJJFKLELFG Clone()
	{
		return new CNJJFKLELFG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JDIFBOCFHBG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(JDIFBOCFHBG);
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)AHPPPHNPKEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21918u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JDIFBOCFHBG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JDIFBOCFHBG);
		}
		if (AHPPPHNPKEJ != LIPACBGJBON.JobNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AHPPPHNPKEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNJJFKLELFG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNJJFKLELFG(CNJJFKLELFG FAGMGGJEEDO)
		: this()
	{
		CBDODHNBIMI = FAGMGGJEEDO.CBDODHNBIMI;
		EPGFJHKJODJ = FAGMGGJEEDO.EPGFJHKJODJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
