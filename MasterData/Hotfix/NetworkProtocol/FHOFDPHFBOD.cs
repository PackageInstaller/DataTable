using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FHOFDPHFBOD : IMessage<FHOFDPHFBOD>, IMessage, IEquatable<FHOFDPHFBOD>, IDeepCloneable<FHOFDPHFBOD>, IBufferMessage
{
	private static readonly MessageParser<FHOFDPHFBOD> MMNJJHHIGGP = new MessageParser<FHOFDPHFBOD>(() => new FHOFDPHFBOD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NKGBMAPMLFG = 1;

	private long HJJLLCMDBBH;

	public const int CCDFAEJLJFG = 2;

	private bool OOKMBMABKEE;

	public const int CIDEGMKMANF = 3;

	private bool PKOMBPCMKGN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FHOFDPHFBOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(59);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FEBELJIIFMC
	{
		get
		{
			return HJJLLCMDBBH;
		}
		set
		{
			HJJLLCMDBBH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AKKCILGJCMB
	{
		get
		{
			return OOKMBMABKEE;
		}
		set
		{
			OOKMBMABKEE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PADJHECFOCO
	{
		get
		{
			return PKOMBPCMKGN;
		}
		set
		{
			PKOMBPCMKGN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FEBELJIIFMC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(FEBELJIIFMC);
		}
		if (AKKCILGJCMB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(AKKCILGJCMB);
		}
		if (PADJHECFOCO)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PADJHECFOCO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHOFDPHFBOD);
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
				FEBELJIIFMC = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				AKKCILGJCMB = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				PADJHECFOCO = NJLELAOLJLP.ReadBool();
				break;
			}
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
	public void MergeFrom(FHOFDPHFBOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FEBELJIIFMC != 0L)
			{
				FEBELJIIFMC = FAGMGGJEEDO.FEBELJIIFMC;
			}
			if (FAGMGGJEEDO.AKKCILGJCMB)
			{
				AKKCILGJCMB = FAGMGGJEEDO.AKKCILGJCMB;
			}
			if (FAGMGGJEEDO.PADJHECFOCO)
			{
				PADJHECFOCO = FAGMGGJEEDO.PADJHECFOCO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHOFDPHFBOD Clone()
	{
		return new FHOFDPHFBOD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FEBELJIIFMC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FEBELJIIFMC);
		}
		if (AKKCILGJCMB)
		{
			num += 2;
		}
		if (PADJHECFOCO)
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
	public FHOFDPHFBOD(FHOFDPHFBOD FAGMGGJEEDO)
		: this()
	{
		HJJLLCMDBBH = FAGMGGJEEDO.HJJLLCMDBBH;
		OOKMBMABKEE = FAGMGGJEEDO.OOKMBMABKEE;
		PKOMBPCMKGN = FAGMGGJEEDO.PKOMBPCMKGN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHOFDPHFBOD()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FEBELJIIFMC != 0L)
		{
			num ^= FEBELJIIFMC.GetHashCode();
		}
		if (AKKCILGJCMB)
		{
			num ^= AKKCILGJCMB.GetHashCode();
		}
		if (PADJHECFOCO)
		{
			num ^= PADJHECFOCO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FHOFDPHFBOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FEBELJIIFMC != FAGMGGJEEDO.FEBELJIIFMC)
		{
			return false;
		}
		if (AKKCILGJCMB != FAGMGGJEEDO.AKKCILGJCMB)
		{
			return false;
		}
		if (PADJHECFOCO != FAGMGGJEEDO.PADJHECFOCO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
