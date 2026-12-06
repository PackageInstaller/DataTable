using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BKNEBEBFAHF : IMessage<BKNEBEBFAHF>, IMessage, IEquatable<BKNEBEBFAHF>, IDeepCloneable<BKNEBEBFAHF>, IBufferMessage
{
	private static readonly MessageParser<BKNEBEBFAHF> MMNJJHHIGGP = new MessageParser<BKNEBEBFAHF>(() => new BKNEBEBFAHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NGOLLNJFKOL = 1;

	private uint DGEDELFKBCI;

	public const int PLLAOGDGAGO = 2;

	private int NCCJOGGCPKG;

	public const int JDJEEBHNLOL = 3;

	private int NGFHLKBNPCD;

	public const int IFLFNFHCBPM = 4;

	private bool JELCHDAEKEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BKNEBEBFAHF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NOFKPMHGELM
	{
		get
		{
			return DGEDELFKBCI;
		}
		set
		{
			DGEDELFKBCI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IDHPFBOAFPG
	{
		get
		{
			return NCCJOGGCPKG;
		}
		set
		{
			NCCJOGGCPKG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IGGCGCNCHBD
	{
		get
		{
			return NGFHLKBNPCD;
		}
		set
		{
			NGFHLKBNPCD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IDKEEJMGNBA
	{
		get
		{
			return JELCHDAEKEM;
		}
		set
		{
			JELCHDAEKEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKNEBEBFAHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BKNEBEBFAHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NOFKPMHGELM != FAGMGGJEEDO.NOFKPMHGELM)
		{
			return false;
		}
		if (IDHPFBOAFPG != FAGMGGJEEDO.IDHPFBOAFPG)
		{
			return false;
		}
		if (IGGCGCNCHBD != FAGMGGJEEDO.IGGCGCNCHBD)
		{
			return false;
		}
		if (IDKEEJMGNBA != FAGMGGJEEDO.IDKEEJMGNBA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKNEBEBFAHF(BKNEBEBFAHF FAGMGGJEEDO)
		: this()
	{
		DGEDELFKBCI = FAGMGGJEEDO.DGEDELFKBCI;
		NCCJOGGCPKG = FAGMGGJEEDO.NCCJOGGCPKG;
		NGFHLKBNPCD = FAGMGGJEEDO.NGFHLKBNPCD;
		JELCHDAEKEM = FAGMGGJEEDO.JELCHDAEKEM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NOFKPMHGELM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOFKPMHGELM);
		}
		if (IDHPFBOAFPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDHPFBOAFPG);
		}
		if (IGGCGCNCHBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IGGCGCNCHBD);
		}
		if (IDKEEJMGNBA)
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
	public BKNEBEBFAHF Clone()
	{
		return new BKNEBEBFAHF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NOFKPMHGELM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NOFKPMHGELM);
		}
		if (IDHPFBOAFPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IDHPFBOAFPG);
		}
		if (IGGCGCNCHBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IGGCGCNCHBD);
		}
		if (IDKEEJMGNBA)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(IDKEEJMGNBA);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				NOFKPMHGELM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IDHPFBOAFPG = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				IGGCGCNCHBD = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				IDKEEJMGNBA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKNEBEBFAHF()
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
		if (NOFKPMHGELM != 0)
		{
			num ^= NOFKPMHGELM.GetHashCode();
		}
		if (IDHPFBOAFPG != 0)
		{
			num ^= IDHPFBOAFPG.GetHashCode();
		}
		if (IGGCGCNCHBD != 0)
		{
			num ^= IGGCGCNCHBD.GetHashCode();
		}
		if (IDKEEJMGNBA)
		{
			num ^= IDKEEJMGNBA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BKNEBEBFAHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NOFKPMHGELM != 0)
			{
				NOFKPMHGELM = FAGMGGJEEDO.NOFKPMHGELM;
			}
			if (FAGMGGJEEDO.IDHPFBOAFPG != 0)
			{
				IDHPFBOAFPG = FAGMGGJEEDO.IDHPFBOAFPG;
			}
			if (FAGMGGJEEDO.IGGCGCNCHBD != 0)
			{
				IGGCGCNCHBD = FAGMGGJEEDO.IGGCGCNCHBD;
			}
			if (FAGMGGJEEDO.IDKEEJMGNBA)
			{
				IDKEEJMGNBA = FAGMGGJEEDO.IDKEEJMGNBA;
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
}
