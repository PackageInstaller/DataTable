using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AOODLEDJNDD : IMessage<AOODLEDJNDD>, IMessage, IEquatable<AOODLEDJNDD>, IDeepCloneable<AOODLEDJNDD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AOODLEDJNDD> MMNJJHHIGGP = new MessageParser<AOODLEDJNDD>(() => new AOODLEDJNDD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJNELKCKGMF = 1;

	private KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB KHKHPEALFPI;

	public const int NLCFCDBLDOM = 2;

	private KKJJEMLFHDJ FJKEHPOJMMH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AOODLEDJNDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(132);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB JIJLACDOEAI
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
	public KKJJEMLFHDJ HOHOBPPBMGA
	{
		get
		{
			return FJKEHPOJMMH;
		}
		set
		{
			FJKEHPOJMMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOODLEDJNDD(AOODLEDJNDD FAGMGGJEEDO)
		: this()
	{
		KHKHPEALFPI = FAGMGGJEEDO.KHKHPEALFPI;
		FJKEHPOJMMH = ((FAGMGGJEEDO.FJKEHPOJMMH != null) ? FAGMGGJEEDO.FJKEHPOJMMH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JIJLACDOEAI != KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB.All)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JIJLACDOEAI);
		}
		if (FJKEHPOJMMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHOBPPBMGA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOODLEDJNDD Clone()
	{
		return new AOODLEDJNDD(this);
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
				JIJLACDOEAI = (KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				if (FJKEHPOJMMH == null)
				{
					HOHOBPPBMGA = new KKJJEMLFHDJ();
				}
				NJLELAOLJLP.ReadMessage(HOHOBPPBMGA);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOODLEDJNDD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JIJLACDOEAI != KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB.All)
		{
			num ^= JIJLACDOEAI.GetHashCode();
		}
		if (FJKEHPOJMMH != null)
		{
			num ^= HOHOBPPBMGA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 24005u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOODLEDJNDD()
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
	public void MergeFrom(AOODLEDJNDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JIJLACDOEAI != KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB.All)
		{
			JIJLACDOEAI = FAGMGGJEEDO.JIJLACDOEAI;
		}
		if (FAGMGGJEEDO.FJKEHPOJMMH != null)
		{
			if (FJKEHPOJMMH == null)
			{
				HOHOBPPBMGA = new KKJJEMLFHDJ();
			}
			HOHOBPPBMGA.MergeFrom(FAGMGGJEEDO.HOHOBPPBMGA);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AOODLEDJNDD FAGMGGJEEDO)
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
		if (!object.Equals(HOHOBPPBMGA, FAGMGGJEEDO.HOHOBPPBMGA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIJLACDOEAI != KBOGDEGEBKD.BEMKHJMDHMI.MAEJCCGCAGB.All)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)JIJLACDOEAI);
		}
		if (FJKEHPOJMMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HOHOBPPBMGA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
