using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PPNENCOFKBA : IMessage<PPNENCOFKBA>, IMessage, IEquatable<PPNENCOFKBA>, IDeepCloneable<PPNENCOFKBA>, IBufferMessage
{
	private static readonly MessageParser<PPNENCOFKBA> MMNJJHHIGGP = new MessageParser<PPNENCOFKBA>(() => new PPNENCOFKBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int LBFGLHDLFJN = 2;

	private int KPAODFBNDGJ;

	public const int LLMJCBECOLP = 3;

	private int EMCFGGHMOND;

	public const int HIPGAJNLLPJ = 4;

	private int KIIJCPOEOMK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PPNENCOFKBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LLBBONIKJLL
	{
		get
		{
			return KPAODFBNDGJ;
		}
		set
		{
			KPAODFBNDGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MAGCLDMIFFP
	{
		get
		{
			return KIIJCPOEOMK;
		}
		set
		{
			KIIJCPOEOMK = value;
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
			case 8u:
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				LLBBONIKJLL = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				MAGCLDMIFFP = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (LLBBONIKJLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LLBBONIKJLL);
		}
		if (BGNGHDPGLFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BGNGHDPGLFL);
		}
		if (MAGCLDMIFFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MAGCLDMIFFP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PPNENCOFKBA()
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
	public bool Equals(PPNENCOFKBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (LLBBONIKJLL != FAGMGGJEEDO.LLBBONIKJLL)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		if (MAGCLDMIFFP != FAGMGGJEEDO.MAGCLDMIFFP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPNENCOFKBA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PPNENCOFKBA Clone()
	{
		return new PPNENCOFKBA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (LLBBONIKJLL != 0)
		{
			num ^= LLBBONIKJLL.GetHashCode();
		}
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		if (MAGCLDMIFFP != 0)
		{
			num ^= MAGCLDMIFFP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PPNENCOFKBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.LLBBONIKJLL != 0)
			{
				LLBBONIKJLL = FAGMGGJEEDO.LLBBONIKJLL;
			}
			if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
			{
				BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
			}
			if (FAGMGGJEEDO.MAGCLDMIFFP != 0)
			{
				MAGCLDMIFFP = FAGMGGJEEDO.MAGCLDMIFFP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPNENCOFKBA(PPNENCOFKBA FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		KPAODFBNDGJ = FAGMGGJEEDO.KPAODFBNDGJ;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
		KIIJCPOEOMK = FAGMGGJEEDO.KIIJCPOEOMK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (LLBBONIKJLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(LLBBONIKJLL);
		}
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(BGNGHDPGLFL);
		}
		if (MAGCLDMIFFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(MAGCLDMIFFP);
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
}
