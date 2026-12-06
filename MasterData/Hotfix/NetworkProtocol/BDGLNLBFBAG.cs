using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BDGLNLBFBAG : IMessage<BDGLNLBFBAG>, IMessage, IEquatable<BDGLNLBFBAG>, IDeepCloneable<BDGLNLBFBAG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BDGLNLBFBAG> MMNJJHHIGGP = new MessageParser<BDGLNLBFBAG>(() => new BDGLNLBFBAG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int IOOCMHBMJEL = 2;

	private bool FOEGIIEEGDA;

	public const int FGPCBNNPHIA = 3;

	private uint JHALNLGCLGJ;

	public const int GKJFHEMLJOI = 4;

	private uint IAIBKIHKDID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BDGLNLBFBAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KOIIOBGODOE
	{
		get
		{
			return FOEGIIEEGDA;
		}
		set
		{
			FOEGIIEEGDA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPGNGBOPEAB
	{
		get
		{
			return JHALNLGCLGJ;
		}
		set
		{
			JHALNLGCLGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BADNHLIGBMF
	{
		get
		{
			return IAIBKIHKDID;
		}
		set
		{
			IAIBKIHKDID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BDGLNLBFBAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.KOIIOBGODOE)
			{
				KOIIOBGODOE = FAGMGGJEEDO.KOIIOBGODOE;
			}
			if (FAGMGGJEEDO.KPGNGBOPEAB != 0)
			{
				KPGNGBOPEAB = FAGMGGJEEDO.KPGNGBOPEAB;
			}
			if (FAGMGGJEEDO.BADNHLIGBMF != 0)
			{
				BADNHLIGBMF = FAGMGGJEEDO.BADNHLIGBMF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDGLNLBFBAG Clone()
	{
		return new BDGLNLBFBAG(this);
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KOIIOBGODOE = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				KPGNGBOPEAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BADNHLIGBMF = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (KOIIOBGODOE)
		{
			num ^= KOIIOBGODOE.GetHashCode();
		}
		if (KPGNGBOPEAB != 0)
		{
			num ^= KPGNGBOPEAB.GetHashCode();
		}
		if (BADNHLIGBMF != 0)
		{
			num ^= BADNHLIGBMF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BDGLNLBFBAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (KOIIOBGODOE != FAGMGGJEEDO.KOIIOBGODOE)
		{
			return false;
		}
		if (KPGNGBOPEAB != FAGMGGJEEDO.KPGNGBOPEAB)
		{
			return false;
		}
		if (BADNHLIGBMF != FAGMGGJEEDO.BADNHLIGBMF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29600u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDGLNLBFBAG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (KOIIOBGODOE)
		{
			num += 2;
		}
		if (KPGNGBOPEAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BADNHLIGBMF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (KOIIOBGODOE)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(KOIIOBGODOE);
		}
		if (KPGNGBOPEAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BADNHLIGBMF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BDGLNLBFBAG(BDGLNLBFBAG FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		FOEGIIEEGDA = FAGMGGJEEDO.FOEGIIEEGDA;
		JHALNLGCLGJ = FAGMGGJEEDO.JHALNLGCLGJ;
		IAIBKIHKDID = FAGMGGJEEDO.IAIBKIHKDID;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDGLNLBFBAG()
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
}
