using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JGGDICDAECD : IMessage<JGGDICDAECD>, IMessage, IEquatable<JGGDICDAECD>, IDeepCloneable<JGGDICDAECD>, IBufferMessage, DJNHOCIIBMF
{
	public enum NLFJIPNFCGP
	{
		None,
		Instruction,
		Macro
	}

	private static readonly MessageParser<JGGDICDAECD> MMNJJHHIGGP = new MessageParser<JGGDICDAECD>(() => new JGGDICDAECD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFIDDGKOIJC = 1;

	public const int GLLHNLGFADL = 2;

	private object OHFEHAPNGJM;

	private NLFJIPNFCGP CLNMPJFHLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGGDICDAECD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GmReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BJCJGFONDCH
	{
		get
		{
			if (CLNMPJFHLOM != NLFJIPNFCGP.Instruction)
			{
				return "";
			}
			return (string)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = ProtoPreconditions.CheckNotNull(value, "value");
			CLNMPJFHLOM = NLFJIPNFCGP.Instruction;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABNGALLPOIF
	{
		get
		{
			if (CLNMPJFHLOM != NLFJIPNFCGP.Macro)
			{
				return 0u;
			}
			return (uint)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = NLFJIPNFCGP.Macro;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLFJIPNFCGP OPDOCCMGEPB => CLNMPJFHLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGGDICDAECD(JGGDICDAECD FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case NLFJIPNFCGP.Instruction:
			BJCJGFONDCH = FAGMGGJEEDO.BJCJGFONDCH;
			break;
		case NLFJIPNFCGP.Macro:
			ABNGALLPOIF = FAGMGGJEEDO.ABNGALLPOIF;
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGGDICDAECD()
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
	public void MergeFrom(JGGDICDAECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			switch (FAGMGGJEEDO.OPDOCCMGEPB)
			{
			case NLFJIPNFCGP.Instruction:
				BJCJGFONDCH = FAGMGGJEEDO.BJCJGFONDCH;
				break;
			case NLFJIPNFCGP.Macro:
				ABNGALLPOIF = FAGMGGJEEDO.ABNGALLPOIF;
				break;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CLNMPJFHLOM == NLFJIPNFCGP.Instruction)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(BJCJGFONDCH);
		}
		if (CLNMPJFHLOM == NLFJIPNFCGP.Macro)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ABNGALLPOIF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CLNMPJFHLOM == NLFJIPNFCGP.Instruction)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJCJGFONDCH);
		}
		if (CLNMPJFHLOM == NLFJIPNFCGP.Macro)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABNGALLPOIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void LPPKEJLDFIF()
	{
		CLNMPJFHLOM = NLFJIPNFCGP.None;
		OHFEHAPNGJM = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BJCJGFONDCH = NJLELAOLJLP.ReadString();
				break;
			case 16u:
				ABNGALLPOIF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGGDICDAECD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGGDICDAECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJCJGFONDCH != FAGMGGJEEDO.BJCJGFONDCH)
		{
			return false;
		}
		if (ABNGALLPOIF != FAGMGGJEEDO.ABNGALLPOIF)
		{
			return false;
		}
		if (OPDOCCMGEPB != FAGMGGJEEDO.OPDOCCMGEPB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGGDICDAECD Clone()
	{
		return new JGGDICDAECD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CLNMPJFHLOM == NLFJIPNFCGP.Instruction)
		{
			num ^= BJCJGFONDCH.GetHashCode();
		}
		if (CLNMPJFHLOM == NLFJIPNFCGP.Macro)
		{
			num ^= ABNGALLPOIF.GetHashCode();
		}
		num ^= (int)CLNMPJFHLOM;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10055u;
	}
}
