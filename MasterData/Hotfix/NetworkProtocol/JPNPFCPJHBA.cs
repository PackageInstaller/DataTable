using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JPNPFCPJHBA : IMessage<JPNPFCPJHBA>, IMessage, IEquatable<JPNPFCPJHBA>, IDeepCloneable<JPNPFCPJHBA>, IBufferMessage
{
	private static readonly MessageParser<JPNPFCPJHBA> MMNJJHHIGGP = new MessageParser<JPNPFCPJHBA>(() => new JPNPFCPJHBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KBPELJNJJAG = 1;

	private uint IJDLMIEELBO;

	public const int GAEPEOOIOLN = 2;

	private uint GIEINEJLKOF;

	public const int DLDDCGHAGAN = 3;

	private uint NHOJKCCIGOM;

	public const int BFEHJOALNGB = 4;

	private uint PMLHLBJENOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JPNPFCPJHBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(133);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCAEGHIJGNK
	{
		get
		{
			return IJDLMIEELBO;
		}
		set
		{
			IJDLMIEELBO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JNJIPIJILLL
	{
		get
		{
			return GIEINEJLKOF;
		}
		set
		{
			GIEINEJLKOF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ININOAPLPDN
	{
		get
		{
			return NHOJKCCIGOM;
		}
		set
		{
			NHOJKCCIGOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JJOINAECAGN
	{
		get
		{
			return PMLHLBJENOI;
		}
		set
		{
			PMLHLBJENOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JPNPFCPJHBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MCAEGHIJGNK != 0)
			{
				MCAEGHIJGNK = FAGMGGJEEDO.MCAEGHIJGNK;
			}
			if (FAGMGGJEEDO.JNJIPIJILLL != 0)
			{
				JNJIPIJILLL = FAGMGGJEEDO.JNJIPIJILLL;
			}
			if (FAGMGGJEEDO.ININOAPLPDN != 0)
			{
				ININOAPLPDN = FAGMGGJEEDO.ININOAPLPDN;
			}
			if (FAGMGGJEEDO.JJOINAECAGN != 0)
			{
				JJOINAECAGN = FAGMGGJEEDO.JJOINAECAGN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPNPFCPJHBA(JPNPFCPJHBA FAGMGGJEEDO)
		: this()
	{
		IJDLMIEELBO = FAGMGGJEEDO.IJDLMIEELBO;
		GIEINEJLKOF = FAGMGGJEEDO.GIEINEJLKOF;
		NHOJKCCIGOM = FAGMGGJEEDO.NHOJKCCIGOM;
		PMLHLBJENOI = FAGMGGJEEDO.PMLHLBJENOI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPNPFCPJHBA Clone()
	{
		return new JPNPFCPJHBA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPNPFCPJHBA()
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
		return Equals(FAGMGGJEEDO as JPNPFCPJHBA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCAEGHIJGNK != 0)
		{
			num ^= MCAEGHIJGNK.GetHashCode();
		}
		if (JNJIPIJILLL != 0)
		{
			num ^= JNJIPIJILLL.GetHashCode();
		}
		if (ININOAPLPDN != 0)
		{
			num ^= ININOAPLPDN.GetHashCode();
		}
		if (JJOINAECAGN != 0)
		{
			num ^= JJOINAECAGN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				MCAEGHIJGNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JNJIPIJILLL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ININOAPLPDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JJOINAECAGN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MCAEGHIJGNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCAEGHIJGNK);
		}
		if (JNJIPIJILLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JNJIPIJILLL);
		}
		if (ININOAPLPDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ININOAPLPDN);
		}
		if (JJOINAECAGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JJOINAECAGN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MCAEGHIJGNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCAEGHIJGNK);
		}
		if (JNJIPIJILLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNJIPIJILLL);
		}
		if (ININOAPLPDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ININOAPLPDN);
		}
		if (JJOINAECAGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJOINAECAGN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPNPFCPJHBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCAEGHIJGNK != FAGMGGJEEDO.MCAEGHIJGNK)
		{
			return false;
		}
		if (JNJIPIJILLL != FAGMGGJEEDO.JNJIPIJILLL)
		{
			return false;
		}
		if (ININOAPLPDN != FAGMGGJEEDO.ININOAPLPDN)
		{
			return false;
		}
		if (JJOINAECAGN != FAGMGGJEEDO.JJOINAECAGN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
