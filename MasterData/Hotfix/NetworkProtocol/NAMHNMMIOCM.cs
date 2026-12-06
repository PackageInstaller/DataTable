using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NAMHNMMIOCM : IMessage<NAMHNMMIOCM>, IMessage, IEquatable<NAMHNMMIOCM>, IDeepCloneable<NAMHNMMIOCM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NAMHNMMIOCM> MMNJJHHIGGP = new MessageParser<NAMHNMMIOCM>(() => new NAMHNMMIOCM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ACKJICCBIIE = 1;

	private uint AAKBLGINDPN;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int IDDDHOIHOJJ = 3;

	private bool JOJAMBBNKKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NAMHNMMIOCM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GMAAODLDPNI
	{
		get
		{
			return JOJAMBBNKKG;
		}
		set
		{
			JOJAMBBNKKG = value;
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
	public NAMHNMMIOCM(NAMHNMMIOCM FAGMGGJEEDO)
		: this()
	{
		AAKBLGINDPN = FAGMGGJEEDO.AAKBLGINDPN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JOJAMBBNKKG = FAGMGGJEEDO.JOJAMBBNKKG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				OIICIOBFDIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GMAAODLDPNI = NJLELAOLJLP.ReadBool();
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
	public void MergeFrom(NAMHNMMIOCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIICIOBFDIN != 0)
			{
				OIICIOBFDIN = FAGMGGJEEDO.OIICIOBFDIN;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GMAAODLDPNI)
			{
				GMAAODLDPNI = FAGMGGJEEDO.GMAAODLDPNI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAMHNMMIOCM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIICIOBFDIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIICIOBFDIN);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GMAAODLDPNI)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (OIICIOBFDIN != 0)
		{
			num ^= OIICIOBFDIN.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GMAAODLDPNI)
		{
			num ^= GMAAODLDPNI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NAMHNMMIOCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIICIOBFDIN != FAGMGGJEEDO.OIICIOBFDIN)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (GMAAODLDPNI != FAGMGGJEEDO.GMAAODLDPNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 22068u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAMHNMMIOCM Clone()
	{
		return new NAMHNMMIOCM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAMHNMMIOCM()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIICIOBFDIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIICIOBFDIN);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GMAAODLDPNI)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(GMAAODLDPNI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
