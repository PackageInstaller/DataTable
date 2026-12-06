using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LPFMLLCAINB : IMessage<LPFMLLCAINB>, IMessage, IEquatable<LPFMLLCAINB>, IDeepCloneable<LPFMLLCAINB>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class MLEIFJFPIHL
	{
		public enum CAEHNNNCBHJ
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

	private static readonly MessageParser<LPFMLLCAINB> MMNJJHHIGGP = new MessageParser<LPFMLLCAINB>(() => new LPFMLLCAINB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJNELKCKGMF = 1;

	private MLEIFJFPIHL.CAEHNNNCBHJ KHKHPEALFPI;

	public const int KEOIKNKOFNC = 2;

	private long FNPMLEMHJGL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LPFMLLCAINB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLEIFJFPIHL.CAEHNNNCBHJ JIJLACDOEAI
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LPFMLLCAINB Clone()
	{
		return new LPFMLLCAINB(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11511u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LPFMLLCAINB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JIJLACDOEAI != MLEIFJFPIHL.CAEHNNNCBHJ.None)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIJLACDOEAI != MLEIFJFPIHL.CAEHNNNCBHJ.None)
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
				JIJLACDOEAI = (MLEIFJFPIHL.CAEHNNNCBHJ)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				IEPCHPLIGJL = NJLELAOLJLP.ReadInt64();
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
	public LPFMLLCAINB()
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
		return Equals(FAGMGGJEEDO as LPFMLLCAINB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JIJLACDOEAI != MLEIFJFPIHL.CAEHNNNCBHJ.None)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LPFMLLCAINB FAGMGGJEEDO)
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
	public LPFMLLCAINB(LPFMLLCAINB FAGMGGJEEDO)
		: this()
	{
		KHKHPEALFPI = FAGMGGJEEDO.KHKHPEALFPI;
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (JIJLACDOEAI != MLEIFJFPIHL.CAEHNNNCBHJ.None)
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
