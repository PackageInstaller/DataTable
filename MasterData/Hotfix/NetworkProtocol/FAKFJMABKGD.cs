using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FAKFJMABKGD : IMessage<FAKFJMABKGD>, IMessage, IEquatable<FAKFJMABKGD>, IDeepCloneable<FAKFJMABKGD>, IBufferMessage
{
	private static readonly MessageParser<FAKFJMABKGD> MMNJJHHIGGP = new MessageParser<FAKFJMABKGD>(() => new FAKFJMABKGD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ADOMIMJPHNE = 1;

	private uint FOAMBMDHMOD;

	public const int HBFBKLIJLDL = 8;

	private uint NLIIPMBNOFJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FAKFJMABKGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LoungeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CIABAKDFDMN
	{
		get
		{
			return FOAMBMDHMOD;
		}
		set
		{
			FOAMBMDHMOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FEPEGPBNILB
	{
		get
		{
			return NLIIPMBNOFJ;
		}
		set
		{
			NLIIPMBNOFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAKFJMABKGD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAKFJMABKGD(FAKFJMABKGD FAGMGGJEEDO)
		: this()
	{
		FOAMBMDHMOD = FAGMGGJEEDO.FOAMBMDHMOD;
		NLIIPMBNOFJ = FAGMGGJEEDO.NLIIPMBNOFJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CIABAKDFDMN != 0)
		{
			num ^= CIABAKDFDMN.GetHashCode();
		}
		if (FEPEGPBNILB != 0)
		{
			num ^= FEPEGPBNILB.GetHashCode();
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
		if (CIABAKDFDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CIABAKDFDMN);
		}
		if (FEPEGPBNILB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FEPEGPBNILB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FAKFJMABKGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CIABAKDFDMN != 0)
			{
				CIABAKDFDMN = FAGMGGJEEDO.CIABAKDFDMN;
			}
			if (FAGMGGJEEDO.FEPEGPBNILB != 0)
			{
				FEPEGPBNILB = FAGMGGJEEDO.FEPEGPBNILB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FAKFJMABKGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CIABAKDFDMN != FAGMGGJEEDO.CIABAKDFDMN)
		{
			return false;
		}
		if (FEPEGPBNILB != FAGMGGJEEDO.FEPEGPBNILB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAKFJMABKGD()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAKFJMABKGD Clone()
	{
		return new FAKFJMABKGD(this);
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
				CIABAKDFDMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FEPEGPBNILB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (CIABAKDFDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIABAKDFDMN);
		}
		if (FEPEGPBNILB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEPEGPBNILB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
