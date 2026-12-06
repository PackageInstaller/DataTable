using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class OPJLDPFOHPD : IMessage<OPJLDPFOHPD>, IMessage, IEquatable<OPJLDPFOHPD>, IDeepCloneable<OPJLDPFOHPD>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JFEIKCAIDEH
	{
		public enum OMJIIAECNCI
		{
			[OriginalName("PvpHistoryInfoType_None")]
			None,
			[OriginalName("PvpHistoryInfoType_Brief")]
			Brief,
			[OriginalName("PvpHistoryInfoType_FullBrief")]
			FullBrief,
			[OriginalName("PvpHistoryInfoType_SingleFull")]
			SingleFull,
			[OriginalName("PvpHistoryInfoType_Full")]
			Full
		}
	}

	private static readonly MessageParser<OPJLDPFOHPD> MMNJJHHIGGP = new MessageParser<OPJLDPFOHPD>(() => new OPJLDPFOHPD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJNELKCKGMF = 1;

	private JFEIKCAIDEH.OMJIIAECNCI KHKHPEALFPI;

	public const int KEOIKNKOFNC = 2;

	private long FNPMLEMHJGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OPJLDPFOHPD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpHighReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFEIKCAIDEH.OMJIIAECNCI JIJLACDOEAI
	{
		get
		{
			return KHKHPEALFPI;
		}
		set
		{
			KHKHPEALFPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IEPCHPLIGJL
	{
		get
		{
			return FNPMLEMHJGL;
		}
		set
		{
			FNPMLEMHJGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIJLACDOEAI != JFEIKCAIDEH.OMJIIAECNCI.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)JIJLACDOEAI);
		}
		if (IEPCHPLIGJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(IEPCHPLIGJL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OPJLDPFOHPD()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OPJLDPFOHPD Clone()
	{
		return new OPJLDPFOHPD(this);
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
		if (JIJLACDOEAI != JFEIKCAIDEH.OMJIIAECNCI.None)
		{
			num ^= JIJLACDOEAI.GetHashCode();
		}
		if (IEPCHPLIGJL != 0L)
		{
			num ^= IEPCHPLIGJL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 20109u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OPJLDPFOHPD(OPJLDPFOHPD FAGMGGJEEDO)
		: this()
	{
		KHKHPEALFPI = FAGMGGJEEDO.KHKHPEALFPI;
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OPJLDPFOHPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JIJLACDOEAI != FAGMGGJEEDO.JIJLACDOEAI)
		{
			return false;
		}
		if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OPJLDPFOHPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JIJLACDOEAI != JFEIKCAIDEH.OMJIIAECNCI.None)
			{
				JIJLACDOEAI = FAGMGGJEEDO.JIJLACDOEAI;
			}
			if (FAGMGGJEEDO.IEPCHPLIGJL != 0L)
			{
				IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPJLDPFOHPD);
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
				JIJLACDOEAI = (JFEIKCAIDEH.OMJIIAECNCI)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				IEPCHPLIGJL = NJLELAOLJLP.ReadInt64();
				break;
			}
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
	public int CalculateSize()
	{
		int num = 0;
		if (JIJLACDOEAI != JFEIKCAIDEH.OMJIIAECNCI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JIJLACDOEAI);
		}
		if (IEPCHPLIGJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEPCHPLIGJL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
