using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KBOGDEGEBKD : IMessage<KBOGDEGEBKD>, IMessage, IEquatable<KBOGDEGEBKD>, IDeepCloneable<KBOGDEGEBKD>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class BEMKHJMDHMI
	{
		public enum MAEJCCGCAGB
		{
			[OriginalName("All")]
			All,
			[OriginalName("GunRefresh")]
			GunRefresh,
			[OriginalName("MapRecord")]
			MapRecord,
			[OriginalName("QuestInfo")]
			QuestInfo,
			[OriginalName("RewardRecord")]
			RewardRecord
		}
	}

	private static readonly MessageParser<KBOGDEGEBKD> MMNJJHHIGGP = new MessageParser<KBOGDEGEBKD>(() => new KBOGDEGEBKD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJNELKCKGMF = 1;

	private BEMKHJMDHMI.MAEJCCGCAGB KHKHPEALFPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KBOGDEGEBKD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(131);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEMKHJMDHMI.MAEJCCGCAGB JIJLACDOEAI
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBOGDEGEBKD()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBOGDEGEBKD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JIJLACDOEAI = (BEMKHJMDHMI.MAEJCCGCAGB)NJLELAOLJLP.ReadEnum();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JIJLACDOEAI != BEMKHJMDHMI.MAEJCCGCAGB.All)
		{
			num ^= JIJLACDOEAI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIJLACDOEAI != BEMKHJMDHMI.MAEJCCGCAGB.All)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)JIJLACDOEAI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KBOGDEGEBKD FAGMGGJEEDO)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JIJLACDOEAI != BEMKHJMDHMI.MAEJCCGCAGB.All)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JIJLACDOEAI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBOGDEGEBKD Clone()
	{
		return new KBOGDEGEBKD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KBOGDEGEBKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JIJLACDOEAI != BEMKHJMDHMI.MAEJCCGCAGB.All)
			{
				JIJLACDOEAI = FAGMGGJEEDO.JIJLACDOEAI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 24004u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBOGDEGEBKD(KBOGDEGEBKD FAGMGGJEEDO)
		: this()
	{
		KHKHPEALFPI = FAGMGGJEEDO.KHKHPEALFPI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
