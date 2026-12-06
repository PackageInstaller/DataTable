using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EGAONPKPNEH : IMessage<EGAONPKPNEH>, IMessage, IEquatable<EGAONPKPNEH>, IDeepCloneable<EGAONPKPNEH>, IBufferMessage, DJNHOCIIBMF
{
	public enum AEIEBAFOIBP
	{
		None,
		Instruction,
		Macro
	}

	private static readonly MessageParser<EGAONPKPNEH> MMNJJHHIGGP = new MessageParser<EGAONPKPNEH>(() => new EGAONPKPNEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFIDDGKOIJC = 1;

	public const int GLLHNLGFADL = 2;

	private object OHFEHAPNGJM;

	private AEIEBAFOIBP CLNMPJFHLOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EGAONPKPNEH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GmReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BJCJGFONDCH
	{
		get
		{
			if (CLNMPJFHLOM != AEIEBAFOIBP.Instruction)
			{
				return "";
			}
			return (string)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = ProtoPreconditions.CheckNotNull(value, "value");
			CLNMPJFHLOM = AEIEBAFOIBP.Instruction;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ABNGALLPOIF
	{
		get
		{
			if (CLNMPJFHLOM != AEIEBAFOIBP.Macro)
			{
				return 0u;
			}
			return (uint)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = AEIEBAFOIBP.Macro;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEIEBAFOIBP OPDOCCMGEPB => CLNMPJFHLOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CLNMPJFHLOM == AEIEBAFOIBP.Instruction)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJCJGFONDCH);
		}
		if (CLNMPJFHLOM == AEIEBAFOIBP.Macro)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABNGALLPOIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26041u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGAONPKPNEH Clone()
	{
		return new EGAONPKPNEH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGAONPKPNEH(EGAONPKPNEH FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case AEIEBAFOIBP.Instruction:
			BJCJGFONDCH = FAGMGGJEEDO.BJCJGFONDCH;
			break;
		case AEIEBAFOIBP.Macro:
			ABNGALLPOIF = FAGMGGJEEDO.ABNGALLPOIF;
			break;
		}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (CLNMPJFHLOM == AEIEBAFOIBP.Instruction)
		{
			num ^= BJCJGFONDCH.GetHashCode();
		}
		if (CLNMPJFHLOM == AEIEBAFOIBP.Macro)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void LPPKEJLDFIF()
	{
		CLNMPJFHLOM = AEIEBAFOIBP.None;
		OHFEHAPNGJM = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EGAONPKPNEH FAGMGGJEEDO)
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
	public void MergeFrom(EGAONPKPNEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			switch (FAGMGGJEEDO.OPDOCCMGEPB)
			{
			case AEIEBAFOIBP.Instruction:
				BJCJGFONDCH = FAGMGGJEEDO.BJCJGFONDCH;
				break;
			case AEIEBAFOIBP.Macro:
				ABNGALLPOIF = FAGMGGJEEDO.ABNGALLPOIF;
				break;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGAONPKPNEH()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CLNMPJFHLOM == AEIEBAFOIBP.Instruction)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(BJCJGFONDCH);
		}
		if (CLNMPJFHLOM == AEIEBAFOIBP.Macro)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGAONPKPNEH);
	}
}
