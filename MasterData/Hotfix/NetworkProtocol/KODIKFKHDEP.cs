using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KODIKFKHDEP : IMessage<KODIKFKHDEP>, IMessage, IEquatable<KODIKFKHDEP>, IDeepCloneable<KODIKFKHDEP>, IBufferMessage
{
	private static readonly MessageParser<KODIKFKHDEP> MMNJJHHIGGP = new MessageParser<KODIKFKHDEP>(() => new KODIKFKHDEP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int BAMMLPEEBMM = 2;

	private int IPGBDGGIDJP;

	public const int PLCKEJNEAOJ = 3;

	private bool HGFFOGGHEJG;

	public const int NFINDHHDKFD = 4;

	private bool DPNKHNOLCEP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KODIKFKHDEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(35);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JHMIBOOBGDB
	{
		get
		{
			return IPGBDGGIDJP;
		}
		set
		{
			IPGBDGGIDJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FCNOILMJIOH
	{
		get
		{
			return HGFFOGGHEJG;
		}
		set
		{
			HGFFOGGHEJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OOKJGCHPGAP
	{
		get
		{
			return DPNKHNOLCEP;
		}
		set
		{
			DPNKHNOLCEP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KODIKFKHDEP(KODIKFKHDEP FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		IPGBDGGIDJP = FAGMGGJEEDO.IPGBDGGIDJP;
		HGFFOGGHEJG = FAGMGGJEEDO.HGFFOGGHEJG;
		DPNKHNOLCEP = FAGMGGJEEDO.DPNKHNOLCEP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KODIKFKHDEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (JHMIBOOBGDB != FAGMGGJEEDO.JHMIBOOBGDB)
		{
			return false;
		}
		if (FCNOILMJIOH != FAGMGGJEEDO.FCNOILMJIOH)
		{
			return false;
		}
		if (OOKJGCHPGAP != FAGMGGJEEDO.OOKJGCHPGAP)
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
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (JHMIBOOBGDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JHMIBOOBGDB);
		}
		if (FCNOILMJIOH)
		{
			num += 2;
		}
		if (OOKJGCHPGAP)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KODIKFKHDEP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (JHMIBOOBGDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(JHMIBOOBGDB);
		}
		if (FCNOILMJIOH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(FCNOILMJIOH);
		}
		if (OOKJGCHPGAP)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(OOKJGCHPGAP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KODIKFKHDEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.JHMIBOOBGDB != 0)
			{
				JHMIBOOBGDB = FAGMGGJEEDO.JHMIBOOBGDB;
			}
			if (FAGMGGJEEDO.FCNOILMJIOH)
			{
				FCNOILMJIOH = FAGMGGJEEDO.FCNOILMJIOH;
			}
			if (FAGMGGJEEDO.OOKJGCHPGAP)
			{
				OOKJGCHPGAP = FAGMGGJEEDO.OOKJGCHPGAP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				JHMIBOOBGDB = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				FCNOILMJIOH = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				OOKJGCHPGAP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KODIKFKHDEP Clone()
	{
		return new KODIKFKHDEP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KODIKFKHDEP()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (JHMIBOOBGDB != 0)
		{
			num ^= JHMIBOOBGDB.GetHashCode();
		}
		if (FCNOILMJIOH)
		{
			num ^= FCNOILMJIOH.GetHashCode();
		}
		if (OOKJGCHPGAP)
		{
			num ^= OOKJGCHPGAP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
