using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CFLMOPCJBCC : IMessage<CFLMOPCJBCC>, IMessage, IEquatable<CFLMOPCJBCC>, IDeepCloneable<CFLMOPCJBCC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CFLMOPCJBCC> MMNJJHHIGGP = new MessageParser<CFLMOPCJBCC>(() => new CFLMOPCJBCC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DFPOHCEMPHL = 1;

	private AACKFODDAAE IKKOELLJELJ;

	public const int MBKDANLEPDK = 2;

	private DKBBELAICIO GCMIOPOCHGH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CFLMOPCJBCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AACKFODDAAE PPENAMBEDPK
	{
		get
		{
			return IKKOELLJELJ;
		}
		set
		{
			IKKOELLJELJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKBBELAICIO NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFLMOPCJBCC(CFLMOPCJBCC FAGMGGJEEDO)
		: this()
	{
		IKKOELLJELJ = ((FAGMGGJEEDO.IKKOELLJELJ != null) ? FAGMGGJEEDO.IKKOELLJELJ.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFLMOPCJBCC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CFLMOPCJBCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IKKOELLJELJ != null)
		{
			if (IKKOELLJELJ == null)
			{
				PPENAMBEDPK = new AACKFODDAAE();
			}
			PPENAMBEDPK.MergeFrom(FAGMGGJEEDO.PPENAMBEDPK);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != DKBBELAICIO.Temp)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IKKOELLJELJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PPENAMBEDPK);
		}
		if (NLCEOGLCJCH != DKBBELAICIO.Temp)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				if (IKKOELLJELJ == null)
				{
					PPENAMBEDPK = new AACKFODDAAE();
				}
				NJLELAOLJLP.ReadMessage(PPENAMBEDPK);
				break;
			case 16u:
				NLCEOGLCJCH = (DKBBELAICIO)NJLELAOLJLP.ReadEnum();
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
	public bool Equals(CFLMOPCJBCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PPENAMBEDPK, FAGMGGJEEDO.PPENAMBEDPK))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IKKOELLJELJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PPENAMBEDPK);
		}
		if (NLCEOGLCJCH != DKBBELAICIO.Temp)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKKOELLJELJ != null)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		if (NLCEOGLCJCH != DKBBELAICIO.Temp)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10213u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFLMOPCJBCC Clone()
	{
		return new CFLMOPCJBCC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFLMOPCJBCC()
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
}
