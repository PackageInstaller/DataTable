using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class POHFNCMBCPE : IMessage<POHFNCMBCPE>, IMessage, IEquatable<POHFNCMBCPE>, IDeepCloneable<POHFNCMBCPE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<POHFNCMBCPE> MMNJJHHIGGP = new MessageParser<POHFNCMBCPE>(() => new POHFNCMBCPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOMLOFEHAPB = 1;

	private ulong FHNHJIAGHHC;

	public const int KCKONBBNMJN = 2;

	private uint OPMHAAHKKDB;

	public const int GBPDFNKLJCB = 3;

	private ulong NHLPFFPDGPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<POHFNCMBCPE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneGunReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DMNFLGOJGPC
	{
		get
		{
			return OPMHAAHKKDB;
		}
		set
		{
			OPMHAAHKKDB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong PEKKELHLIHP
	{
		get
		{
			return NHLPFFPDGPD;
		}
		set
		{
			NHLPFFPDGPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POHFNCMBCPE Clone()
	{
		return new POHFNCMBCPE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POHFNCMBCPE(POHFNCMBCPE FAGMGGJEEDO)
		: this()
	{
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		OPMHAAHKKDB = FAGMGGJEEDO.OPMHAAHKKDB;
		NHLPFFPDGPD = FAGMGGJEEDO.NHLPFFPDGPD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HOHEFNPLCLH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(HOHEFNPLCLH);
		}
		if (DMNFLGOJGPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DMNFLGOJGPC);
		}
		if (PEKKELHLIHP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(PEKKELHLIHP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HOHEFNPLCLH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HOHEFNPLCLH);
		}
		if (DMNFLGOJGPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMNFLGOJGPC);
		}
		if (PEKKELHLIHP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PEKKELHLIHP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				DMNFLGOJGPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PEKKELHLIHP = NJLELAOLJLP.ReadUInt64();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HOHEFNPLCLH != 0L)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (DMNFLGOJGPC != 0)
		{
			num ^= DMNFLGOJGPC.GetHashCode();
		}
		if (PEKKELHLIHP != 0L)
		{
			num ^= PEKKELHLIHP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POHFNCMBCPE()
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
	public bool Equals(POHFNCMBCPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (DMNFLGOJGPC != FAGMGGJEEDO.DMNFLGOJGPC)
		{
			return false;
		}
		if (PEKKELHLIHP != FAGMGGJEEDO.PEKKELHLIHP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21024u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POHFNCMBCPE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(POHFNCMBCPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HOHEFNPLCLH != 0L)
			{
				HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
			}
			if (FAGMGGJEEDO.DMNFLGOJGPC != 0)
			{
				DMNFLGOJGPC = FAGMGGJEEDO.DMNFLGOJGPC;
			}
			if (FAGMGGJEEDO.PEKKELHLIHP != 0L)
			{
				PEKKELHLIHP = FAGMGGJEEDO.PEKKELHLIHP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
