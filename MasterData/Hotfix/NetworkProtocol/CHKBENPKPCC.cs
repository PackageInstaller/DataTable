using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CHKBENPKPCC : IMessage<CHKBENPKPCC>, IMessage, IEquatable<CHKBENPKPCC>, IDeepCloneable<CHKBENPKPCC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CHKBENPKPCC> MMNJJHHIGGP = new MessageParser<CHKBENPKPCC>(() => new CHKBENPKPCC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJEINLEGGCH = 1;

	private EMCBPBHKLKF LCMECKLNNCK;

	public const int AKKEFFMBFKG = 2;

	private uint PPGIDNMIKCH;

	public const int DDIJNHBNMIE = 3;

	private uint NECJGKJGDDP;

	public const int KAABEHBNFBM = 4;

	private FGFAMDNEEPK MLACDNBDHJI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CHKBENPKPCC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(61);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMCBPBHKLKF BGOBEEDFHOL
	{
		get
		{
			return LCMECKLNNCK;
		}
		set
		{
			LCMECKLNNCK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLLGIOPEADJ
	{
		get
		{
			return PPGIDNMIKCH;
		}
		set
		{
			PPGIDNMIKCH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DCJEEPFNCAC
	{
		get
		{
			return NECJGKJGDDP;
		}
		set
		{
			NECJGKJGDDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGFAMDNEEPK GGGKHFFLNAH
	{
		get
		{
			return MLACDNBDHJI;
		}
		set
		{
			MLACDNBDHJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LCMECKLNNCK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BGOBEEDFHOL);
		}
		if (BLLGIOPEADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLLGIOPEADJ);
		}
		if (DCJEEPFNCAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DCJEEPFNCAC);
		}
		if (MLACDNBDHJI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GGGKHFFLNAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 10u:
				if (LCMECKLNNCK == null)
				{
					BGOBEEDFHOL = new EMCBPBHKLKF();
				}
				NJLELAOLJLP.ReadMessage(BGOBEEDFHOL);
				break;
			case 16u:
				BLLGIOPEADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DCJEEPFNCAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (MLACDNBDHJI == null)
				{
					GGGKHFFLNAH = new FGFAMDNEEPK();
				}
				NJLELAOLJLP.ReadMessage(GGGKHFFLNAH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHKBENPKPCC Clone()
	{
		return new CHKBENPKPCC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LCMECKLNNCK != null)
		{
			num ^= BGOBEEDFHOL.GetHashCode();
		}
		if (BLLGIOPEADJ != 0)
		{
			num ^= BLLGIOPEADJ.GetHashCode();
		}
		if (DCJEEPFNCAC != 0)
		{
			num ^= DCJEEPFNCAC.GetHashCode();
		}
		if (MLACDNBDHJI != null)
		{
			num ^= GGGKHFFLNAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHKBENPKPCC()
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

	public uint KGGCAEPMFHB()
	{
		return 10338u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHKBENPKPCC(CHKBENPKPCC FAGMGGJEEDO)
		: this()
	{
		LCMECKLNNCK = ((FAGMGGJEEDO.LCMECKLNNCK != null) ? FAGMGGJEEDO.LCMECKLNNCK.Clone() : null);
		PPGIDNMIKCH = FAGMGGJEEDO.PPGIDNMIKCH;
		NECJGKJGDDP = FAGMGGJEEDO.NECJGKJGDDP;
		MLACDNBDHJI = ((FAGMGGJEEDO.MLACDNBDHJI != null) ? FAGMGGJEEDO.MLACDNBDHJI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CHKBENPKPCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LCMECKLNNCK != null)
		{
			if (LCMECKLNNCK == null)
			{
				BGOBEEDFHOL = new EMCBPBHKLKF();
			}
			BGOBEEDFHOL.MergeFrom(FAGMGGJEEDO.BGOBEEDFHOL);
		}
		if (FAGMGGJEEDO.BLLGIOPEADJ != 0)
		{
			BLLGIOPEADJ = FAGMGGJEEDO.BLLGIOPEADJ;
		}
		if (FAGMGGJEEDO.DCJEEPFNCAC != 0)
		{
			DCJEEPFNCAC = FAGMGGJEEDO.DCJEEPFNCAC;
		}
		if (FAGMGGJEEDO.MLACDNBDHJI != null)
		{
			if (MLACDNBDHJI == null)
			{
				GGGKHFFLNAH = new FGFAMDNEEPK();
			}
			GGGKHFFLNAH.MergeFrom(FAGMGGJEEDO.GGGKHFFLNAH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LCMECKLNNCK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BGOBEEDFHOL);
		}
		if (BLLGIOPEADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLGIOPEADJ);
		}
		if (DCJEEPFNCAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCJEEPFNCAC);
		}
		if (MLACDNBDHJI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GGGKHFFLNAH);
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
		return Equals(FAGMGGJEEDO as CHKBENPKPCC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CHKBENPKPCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BGOBEEDFHOL, FAGMGGJEEDO.BGOBEEDFHOL))
		{
			return false;
		}
		if (BLLGIOPEADJ != FAGMGGJEEDO.BLLGIOPEADJ)
		{
			return false;
		}
		if (DCJEEPFNCAC != FAGMGGJEEDO.DCJEEPFNCAC)
		{
			return false;
		}
		if (!object.Equals(GGGKHFFLNAH, FAGMGGJEEDO.GGGKHFFLNAH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
