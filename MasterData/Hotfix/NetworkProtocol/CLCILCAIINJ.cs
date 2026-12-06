using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CLCILCAIINJ : IMessage<CLCILCAIINJ>, IMessage, IEquatable<CLCILCAIINJ>, IDeepCloneable<CLCILCAIINJ>, IBufferMessage
{
	private static readonly MessageParser<CLCILCAIINJ> MMNJJHHIGGP = new MessageParser<CLCILCAIINJ>(() => new CLCILCAIINJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KBPELJNJJAG = 1;

	private uint IJDLMIEELBO;

	public const int GAEPEOOIOLN = 2;

	private uint GIEINEJLKOF;

	public const int DLDDCGHAGAN = 3;

	private uint NHOJKCCIGOM;

	public const int BFEHJOALNGB = 4;

	private uint PMLHLBJENOI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CLCILCAIINJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(184);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLCILCAIINJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLCILCAIINJ Clone()
	{
		return new CLCILCAIINJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLCILCAIINJ()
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
	public void MergeFrom(CLCILCAIINJ FAGMGGJEEDO)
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
	public bool Equals(CLCILCAIINJ FAGMGGJEEDO)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLCILCAIINJ(CLCILCAIINJ FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
}
