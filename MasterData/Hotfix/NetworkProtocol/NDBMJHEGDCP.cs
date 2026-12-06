using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NDBMJHEGDCP : IMessage<NDBMJHEGDCP>, IMessage, IEquatable<NDBMJHEGDCP>, IDeepCloneable<NDBMJHEGDCP>, IBufferMessage
{
	private static readonly MessageParser<NDBMJHEGDCP> MMNJJHHIGGP = new MessageParser<NDBMJHEGDCP>(() => new NDBMJHEGDCP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFMOJEEKDNC = 1;

	private int MJODKFCBKAG;

	public const int JJBBIOJPBBK = 2;

	private int OPDHKOFNCHP;

	public const int NBKMHPJBLOF = 3;

	private ulong PLCOAIDPKGI;

	public const int GHOAFMHCDDP = 4;

	private int DDBKHHJDGDC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NDBMJHEGDCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ODOFLNLEEJO
	{
		get
		{
			return MJODKFCBKAG;
		}
		set
		{
			MJODKFCBKAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CKANBPFNOLO
	{
		get
		{
			return OPDHKOFNCHP;
		}
		set
		{
			OPDHKOFNCHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GKEKLBEPFOE
	{
		get
		{
			return PLCOAIDPKGI;
		}
		set
		{
			PLCOAIDPKGI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int KJNNBHNBIJF
	{
		get
		{
			return DDBKHHJDGDC;
		}
		set
		{
			DDBKHHJDGDC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDBMJHEGDCP()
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
	public void MergeFrom(NDBMJHEGDCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ODOFLNLEEJO != 0)
			{
				ODOFLNLEEJO = FAGMGGJEEDO.ODOFLNLEEJO;
			}
			if (FAGMGGJEEDO.CKANBPFNOLO != 0)
			{
				CKANBPFNOLO = FAGMGGJEEDO.CKANBPFNOLO;
			}
			if (FAGMGGJEEDO.GKEKLBEPFOE != 0L)
			{
				GKEKLBEPFOE = FAGMGGJEEDO.GKEKLBEPFOE;
			}
			if (FAGMGGJEEDO.KJNNBHNBIJF != 0)
			{
				KJNNBHNBIJF = FAGMGGJEEDO.KJNNBHNBIJF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (ODOFLNLEEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ODOFLNLEEJO);
		}
		if (CKANBPFNOLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CKANBPFNOLO);
		}
		if (GKEKLBEPFOE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GKEKLBEPFOE);
		}
		if (KJNNBHNBIJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KJNNBHNBIJF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDBMJHEGDCP(NDBMJHEGDCP FAGMGGJEEDO)
		: this()
	{
		MJODKFCBKAG = FAGMGGJEEDO.MJODKFCBKAG;
		OPDHKOFNCHP = FAGMGGJEEDO.OPDHKOFNCHP;
		PLCOAIDPKGI = FAGMGGJEEDO.PLCOAIDPKGI;
		DDBKHHJDGDC = FAGMGGJEEDO.DDBKHHJDGDC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDBMJHEGDCP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ODOFLNLEEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(ODOFLNLEEJO);
		}
		if (CKANBPFNOLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(CKANBPFNOLO);
		}
		if (GKEKLBEPFOE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(GKEKLBEPFOE);
		}
		if (KJNNBHNBIJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KJNNBHNBIJF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ODOFLNLEEJO != 0)
		{
			num ^= ODOFLNLEEJO.GetHashCode();
		}
		if (CKANBPFNOLO != 0)
		{
			num ^= CKANBPFNOLO.GetHashCode();
		}
		if (GKEKLBEPFOE != 0L)
		{
			num ^= GKEKLBEPFOE.GetHashCode();
		}
		if (KJNNBHNBIJF != 0)
		{
			num ^= KJNNBHNBIJF.GetHashCode();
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
				ODOFLNLEEJO = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				CKANBPFNOLO = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				GKEKLBEPFOE = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				KJNNBHNBIJF = NJLELAOLJLP.ReadInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDBMJHEGDCP Clone()
	{
		return new NDBMJHEGDCP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NDBMJHEGDCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ODOFLNLEEJO != FAGMGGJEEDO.ODOFLNLEEJO)
		{
			return false;
		}
		if (CKANBPFNOLO != FAGMGGJEEDO.CKANBPFNOLO)
		{
			return false;
		}
		if (GKEKLBEPFOE != FAGMGGJEEDO.GKEKLBEPFOE)
		{
			return false;
		}
		if (KJNNBHNBIJF != FAGMGGJEEDO.KJNNBHNBIJF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
