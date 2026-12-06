using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HGLGKEONNKK : IMessage<HGLGKEONNKK>, IMessage, IEquatable<HGLGKEONNKK>, IDeepCloneable<HGLGKEONNKK>, IBufferMessage, DJNHOCIIBMF
{
	public enum EFOINOPNCAE
	{
		None,
		Instruction,
		Macro
	}

	private static readonly MessageParser<HGLGKEONNKK> MMNJJHHIGGP = new MessageParser<HGLGKEONNKK>(() => new HGLGKEONNKK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFIDDGKOIJC = 1;

	public const int GLLHNLGFADL = 2;

	private object OHFEHAPNGJM;

	private EFOINOPNCAE CLNMPJFHLOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HGLGKEONNKK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GmReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BJCJGFONDCH
	{
		get
		{
			if (CLNMPJFHLOM != EFOINOPNCAE.Instruction)
			{
				return "";
			}
			return (string)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = ProtoPreconditions.CheckNotNull(value, "value");
			CLNMPJFHLOM = EFOINOPNCAE.Instruction;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABNGALLPOIF
	{
		get
		{
			if (CLNMPJFHLOM != EFOINOPNCAE.Macro)
			{
				return 0u;
			}
			return (uint)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = EFOINOPNCAE.Macro;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFOINOPNCAE OPDOCCMGEPB => CLNMPJFHLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CLNMPJFHLOM == EFOINOPNCAE.Instruction)
		{
			num ^= BJCJGFONDCH.GetHashCode();
		}
		if (CLNMPJFHLOM == EFOINOPNCAE.Macro)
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
		return 10054u;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HGLGKEONNKK FAGMGGJEEDO)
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
	public HGLGKEONNKK()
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
	public void LPPKEJLDFIF()
	{
		CLNMPJFHLOM = EFOINOPNCAE.None;
		OHFEHAPNGJM = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CLNMPJFHLOM == EFOINOPNCAE.Instruction)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJCJGFONDCH);
		}
		if (CLNMPJFHLOM == EFOINOPNCAE.Macro)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CLNMPJFHLOM == EFOINOPNCAE.Instruction)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(BJCJGFONDCH);
		}
		if (CLNMPJFHLOM == EFOINOPNCAE.Macro)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ABNGALLPOIF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGLGKEONNKK(HGLGKEONNKK FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case EFOINOPNCAE.Instruction:
			BJCJGFONDCH = FAGMGGJEEDO.BJCJGFONDCH;
			break;
		case EFOINOPNCAE.Macro:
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGLGKEONNKK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGLGKEONNKK Clone()
	{
		return new HGLGKEONNKK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HGLGKEONNKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			switch (FAGMGGJEEDO.OPDOCCMGEPB)
			{
			case EFOINOPNCAE.Instruction:
				BJCJGFONDCH = FAGMGGJEEDO.BJCJGFONDCH;
				break;
			case EFOINOPNCAE.Macro:
				ABNGALLPOIF = FAGMGGJEEDO.ABNGALLPOIF;
				break;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
