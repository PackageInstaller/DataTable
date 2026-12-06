using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KFLCBAMJMHJ : IMessage<KFLCBAMJMHJ>, IMessage, IEquatable<KFLCBAMJMHJ>, IDeepCloneable<KFLCBAMJMHJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KFLCBAMJMHJ> MMNJJHHIGGP = new MessageParser<KFLCBAMJMHJ>(() => new KFLCBAMJMHJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ACEKOHLKMPL = 1;

	private NAOAHBBNKCH CHELOKAHLCO;

	public const int DNKMCCHGODJ = 2;

	private long PKFEACDPDDM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KFLCBAMJMHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NAOAHBBNKCH NLKELDIMKGH
	{
		get
		{
			return CHELOKAHLCO;
		}
		set
		{
			CHELOKAHLCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AJONANNJJLE
	{
		get
		{
			return PKFEACDPDDM;
		}
		set
		{
			PKFEACDPDDM = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (CHELOKAHLCO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLKELDIMKGH);
		}
		if (AJONANNJJLE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AJONANNJJLE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFLCBAMJMHJ()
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
		return Equals(FAGMGGJEEDO as KFLCBAMJMHJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CHELOKAHLCO != null)
		{
			num ^= NLKELDIMKGH.GetHashCode();
		}
		if (AJONANNJJLE != 0L)
		{
			num ^= AJONANNJJLE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFLCBAMJMHJ(KFLCBAMJMHJ FAGMGGJEEDO)
		: this()
	{
		CHELOKAHLCO = ((FAGMGGJEEDO.CHELOKAHLCO != null) ? FAGMGGJEEDO.CHELOKAHLCO.Clone() : null);
		PKFEACDPDDM = FAGMGGJEEDO.PKFEACDPDDM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CHELOKAHLCO != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NLKELDIMKGH);
		}
		if (AJONANNJJLE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(AJONANNJJLE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFLCBAMJMHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NLKELDIMKGH, FAGMGGJEEDO.NLKELDIMKGH))
		{
			return false;
		}
		if (AJONANNJJLE != FAGMGGJEEDO.AJONANNJJLE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFLCBAMJMHJ Clone()
	{
		return new KFLCBAMJMHJ(this);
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
				if (CHELOKAHLCO == null)
				{
					NLKELDIMKGH = new NAOAHBBNKCH();
				}
				NJLELAOLJLP.ReadMessage(NLKELDIMKGH);
				break;
			case 16u:
				AJONANNJJLE = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20702u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KFLCBAMJMHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CHELOKAHLCO != null)
		{
			if (CHELOKAHLCO == null)
			{
				NLKELDIMKGH = new NAOAHBBNKCH();
			}
			NLKELDIMKGH.MergeFrom(FAGMGGJEEDO.NLKELDIMKGH);
		}
		if (FAGMGGJEEDO.AJONANNJJLE != 0L)
		{
			AJONANNJJLE = FAGMGGJEEDO.AJONANNJJLE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
