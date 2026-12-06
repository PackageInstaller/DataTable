using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IFHDGGGPGBP : IMessage<IFHDGGGPGBP>, IMessage, IEquatable<IFHDGGGPGBP>, IDeepCloneable<IFHDGGGPGBP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IFHDGGGPGBP> MMNJJHHIGGP = new MessageParser<IFHDGGGPGBP>(() => new IFHDGGGPGBP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANCKBDDLBAH = 1;

	private bool HCPDBCCPBPA;

	public const int ACKJICCBIIE = 2;

	private uint AAKBLGINDPN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IFHDGGGPGBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(35);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OIICIOBFDIN
	{
		get
		{
			return AAKBLGINDPN;
		}
		set
		{
			AAKBLGINDPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFHDGGGPGBP(IFHDGGGPGBP FAGMGGJEEDO)
		: this()
	{
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
		AAKBLGINDPN = FAGMGGJEEDO.AAKBLGINDPN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 22075u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IFHDGGGPGBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PGGIPMNNIKI)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
			if (FAGMGGJEEDO.OIICIOBFDIN != 0)
			{
				OIICIOBFDIN = FAGMGGJEEDO.OIICIOBFDIN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public IFHDGGGPGBP()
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
	public bool Equals(IFHDGGGPGBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
		{
			return false;
		}
		if (OIICIOBFDIN != FAGMGGJEEDO.OIICIOBFDIN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PGGIPMNNIKI)
		{
			num += 2;
		}
		if (OIICIOBFDIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIICIOBFDIN);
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
		if (PGGIPMNNIKI)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(PGGIPMNNIKI);
		}
		if (OIICIOBFDIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OIICIOBFDIN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				PGGIPMNNIKI = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				OIICIOBFDIN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFHDGGGPGBP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFHDGGGPGBP Clone()
	{
		return new IFHDGGGPGBP(this);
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
		if (PGGIPMNNIKI)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
		}
		if (OIICIOBFDIN != 0)
		{
			num ^= OIICIOBFDIN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
