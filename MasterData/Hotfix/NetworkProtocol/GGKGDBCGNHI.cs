using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GGKGDBCGNHI : IMessage<GGKGDBCGNHI>, IMessage, IEquatable<GGKGDBCGNHI>, IDeepCloneable<GGKGDBCGNHI>, IBufferMessage
{
	private static readonly MessageParser<GGKGDBCGNHI> MMNJJHHIGGP = new MessageParser<GGKGDBCGNHI>(() => new GGKGDBCGNHI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HLBAODPAFKL = 1;

	private long BKCOGPJPJMM;

	public const int MFNLPDFJGKF = 2;

	private OIHDMGBIGKO.GFPDACPDPFI.BDKLILNEDAP HNNJFBKCIKD;

	public const int LAJALFJENKH = 3;

	private long PIHDDFKBLJN;

	public const int OFKJFHPCGIK = 4;

	private uint FLNBBFMKILD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GGKGDBCGNHI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RankReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIHDMGBIGKO.GFPDACPDPFI.BDKLILNEDAP BNPFPFMGHMC
	{
		get
		{
			return HNNJFBKCIKD;
		}
		set
		{
			HNNJFBKCIKD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HLONONMPEDJ
	{
		get
		{
			return FLNBBFMKILD;
		}
		set
		{
			FLNBBFMKILD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGKGDBCGNHI()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGKGDBCGNHI(GGKGDBCGNHI FAGMGGJEEDO)
		: this()
	{
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		HNNJFBKCIKD = ((FAGMGGJEEDO.HNNJFBKCIKD != null) ? FAGMGGJEEDO.HNNJFBKCIKD.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGKGDBCGNHI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (HNNJFBKCIKD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BNPFPFMGHMC);
		}
		if (IILPPJKCLIO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IILPPJKCLIO);
		}
		if (HLONONMPEDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLONONMPEDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGKGDBCGNHI Clone()
	{
		return new GGKGDBCGNHI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (HNNJFBKCIKD != null)
		{
			num ^= BNPFPFMGHMC.GetHashCode();
		}
		if (IILPPJKCLIO != 0L)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (HLONONMPEDJ != 0)
		{
			num ^= HLONONMPEDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GGKGDBCGNHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
		{
			PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
		}
		if (FAGMGGJEEDO.HNNJFBKCIKD != null)
		{
			if (HNNJFBKCIKD == null)
			{
				BNPFPFMGHMC = new OIHDMGBIGKO.GFPDACPDPFI.BDKLILNEDAP();
			}
			BNPFPFMGHMC.MergeFrom(FAGMGGJEEDO.BNPFPFMGHMC);
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0L)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.HLONONMPEDJ != 0)
		{
			HLONONMPEDJ = FAGMGGJEEDO.HLONONMPEDJ;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (HNNJFBKCIKD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BNPFPFMGHMC);
		}
		if (IILPPJKCLIO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(IILPPJKCLIO);
		}
		if (HLONONMPEDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HLONONMPEDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GGKGDBCGNHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (!object.Equals(BNPFPFMGHMC, FAGMGGJEEDO.BNPFPFMGHMC))
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (HLONONMPEDJ != FAGMGGJEEDO.HLONONMPEDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (HNNJFBKCIKD == null)
				{
					BNPFPFMGHMC = new OIHDMGBIGKO.GFPDACPDPFI.BDKLILNEDAP();
				}
				NJLELAOLJLP.ReadMessage(BNPFPFMGHMC);
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				HLONONMPEDJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
