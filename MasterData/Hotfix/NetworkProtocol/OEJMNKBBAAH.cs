using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OEJMNKBBAAH : IMessage<OEJMNKBBAAH>, IMessage, IEquatable<OEJMNKBBAAH>, IDeepCloneable<OEJMNKBBAAH>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IKFBONMKGFC
	{
		public enum ECOPAOADMPD
		{
			[OriginalName("SourceNone")]
			None,
			[OriginalName("SourceFriend")]
			Friend,
			[OriginalName("SourceGuild")]
			Guild
		}
	}

	private static readonly MessageParser<OEJMNKBBAAH> MMNJJHHIGGP = new MessageParser<OEJMNKBBAAH>(() => new OEJMNKBBAAH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int POEHEIADFKL = 2;

	private IKFBONMKGFC.ECOPAOADMPD EAOJMAAMDBI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OEJMNKBBAAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(22);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IKFBONMKGFC.ECOPAOADMPD JIGEFNHJBBE
	{
		get
		{
			return EAOJMAAMDBI;
		}
		set
		{
			EAOJMAAMDBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (JIGEFNHJBBE != IKFBONMKGFC.ECOPAOADMPD.None)
		{
			num ^= JIGEFNHJBBE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				JIGEFNHJBBE = (IKFBONMKGFC.ECOPAOADMPD)NJLELAOLJLP.ReadEnum();
				break;
			}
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
	public OEJMNKBBAAH Clone()
	{
		return new OEJMNKBBAAH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (JIGEFNHJBBE != IKFBONMKGFC.ECOPAOADMPD.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JIGEFNHJBBE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEJMNKBBAAH()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEJMNKBBAAH(OEJMNKBBAAH FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		EAOJMAAMDBI = FAGMGGJEEDO.EAOJMAAMDBI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10428u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEJMNKBBAAH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (JIGEFNHJBBE != IKFBONMKGFC.ECOPAOADMPD.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)JIGEFNHJBBE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OEJMNKBBAAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.JIGEFNHJBBE != IKFBONMKGFC.ECOPAOADMPD.None)
			{
				JIGEFNHJBBE = FAGMGGJEEDO.JIGEFNHJBBE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OEJMNKBBAAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (JIGEFNHJBBE != FAGMGGJEEDO.JIGEFNHJBBE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
