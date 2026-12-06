using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DPBKGPPDIGP : IMessage<DPBKGPPDIGP>, IMessage, IEquatable<DPBKGPPDIGP>, IDeepCloneable<DPBKGPPDIGP>, IBufferMessage
{
	private static readonly MessageParser<DPBKGPPDIGP> MMNJJHHIGGP = new MessageParser<DPBKGPPDIGP>(() => new DPBKGPPDIGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int IHLLJADILEB = 2;

	private long AILEBDJIAJL;

	public const int GDAODEJNMKL = 5;

	private uint LCAJMGGIGEK;

	public const int CALLOGMEJAD = 6;

	private bool CJEEPMBNOJK;

	public const int CBIGHFCAAJL = 7;

	private long MBHBOKDLEID;

	public const int KMMADONPIDB = 8;

	private long DFOLGNOIFKO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DPBKGPPDIGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatRoomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LPBBOMOBDHP
	{
		get
		{
			return AILEBDJIAJL;
		}
		set
		{
			AILEBDJIAJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LGIAFDGFPIH
	{
		get
		{
			return LCAJMGGIGEK;
		}
		set
		{
			LCAJMGGIGEK = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FJCKNDEFDKB
	{
		get
		{
			return CJEEPMBNOJK;
		}
		set
		{
			CJEEPMBNOJK = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GBKNODLEGBD
	{
		get
		{
			return MBHBOKDLEID;
		}
		set
		{
			MBHBOKDLEID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long NPPAEKNDMHB
	{
		get
		{
			return DFOLGNOIFKO;
		}
		set
		{
			DFOLGNOIFKO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DPBKGPPDIGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.LPBBOMOBDHP != 0L)
			{
				LPBBOMOBDHP = FAGMGGJEEDO.LPBBOMOBDHP;
			}
			if (FAGMGGJEEDO.LGIAFDGFPIH != 0)
			{
				LGIAFDGFPIH = FAGMGGJEEDO.LGIAFDGFPIH;
			}
			if (FAGMGGJEEDO.FJCKNDEFDKB)
			{
				FJCKNDEFDKB = FAGMGGJEEDO.FJCKNDEFDKB;
			}
			if (FAGMGGJEEDO.GBKNODLEGBD != 0L)
			{
				GBKNODLEGBD = FAGMGGJEEDO.GBKNODLEGBD;
			}
			if (FAGMGGJEEDO.NPPAEKNDMHB != 0L)
			{
				NPPAEKNDMHB = FAGMGGJEEDO.NPPAEKNDMHB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPBKGPPDIGP Clone()
	{
		return new DPBKGPPDIGP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (LPBBOMOBDHP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(LPBBOMOBDHP);
		}
		if (LGIAFDGFPIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LGIAFDGFPIH);
		}
		if (FJCKNDEFDKB)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(FJCKNDEFDKB);
		}
		if (GBKNODLEGBD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(GBKNODLEGBD);
		}
		if (NPPAEKNDMHB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(NPPAEKNDMHB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPBKGPPDIGP(DPBKGPPDIGP FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		AILEBDJIAJL = FAGMGGJEEDO.AILEBDJIAJL;
		LCAJMGGIGEK = FAGMGGJEEDO.LCAJMGGIGEK;
		CJEEPMBNOJK = FAGMGGJEEDO.CJEEPMBNOJK;
		MBHBOKDLEID = FAGMGGJEEDO.MBHBOKDLEID;
		DFOLGNOIFKO = FAGMGGJEEDO.DFOLGNOIFKO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (LPBBOMOBDHP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LPBBOMOBDHP);
		}
		if (LGIAFDGFPIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGIAFDGFPIH);
		}
		if (FJCKNDEFDKB)
		{
			num += 2;
		}
		if (GBKNODLEGBD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GBKNODLEGBD);
		}
		if (NPPAEKNDMHB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NPPAEKNDMHB);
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
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (LPBBOMOBDHP != 0L)
		{
			num ^= LPBBOMOBDHP.GetHashCode();
		}
		if (LGIAFDGFPIH != 0)
		{
			num ^= LGIAFDGFPIH.GetHashCode();
		}
		if (FJCKNDEFDKB)
		{
			num ^= FJCKNDEFDKB.GetHashCode();
		}
		if (GBKNODLEGBD != 0L)
		{
			num ^= GBKNODLEGBD.GetHashCode();
		}
		if (NPPAEKNDMHB != 0L)
		{
			num ^= NPPAEKNDMHB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				LPBBOMOBDHP = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				LGIAFDGFPIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FJCKNDEFDKB = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				GBKNODLEGBD = NJLELAOLJLP.ReadInt64();
				break;
			case 64u:
				NPPAEKNDMHB = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DPBKGPPDIGP FAGMGGJEEDO)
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
		if (LPBBOMOBDHP != FAGMGGJEEDO.LPBBOMOBDHP)
		{
			return false;
		}
		if (LGIAFDGFPIH != FAGMGGJEEDO.LGIAFDGFPIH)
		{
			return false;
		}
		if (FJCKNDEFDKB != FAGMGGJEEDO.FJCKNDEFDKB)
		{
			return false;
		}
		if (GBKNODLEGBD != FAGMGGJEEDO.GBKNODLEGBD)
		{
			return false;
		}
		if (NPPAEKNDMHB != FAGMGGJEEDO.NPPAEKNDMHB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPBKGPPDIGP()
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
		return Equals(FAGMGGJEEDO as DPBKGPPDIGP);
	}
}
