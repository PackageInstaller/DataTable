using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JBDEAEIHEAO : IMessage<JBDEAEIHEAO>, IMessage, IEquatable<JBDEAEIHEAO>, IDeepCloneable<JBDEAEIHEAO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JBDEAEIHEAO> MMNJJHHIGGP = new MessageParser<JBDEAEIHEAO>(() => new JBDEAEIHEAO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int NIJOIAFJJHO = 2;

	private bool CJLLPMHLOMO;

	public const int KMEKHIJCFFI = 3;

	private OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD CFBKIGCEBBL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JBDEAEIHEAO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(55);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JICBBPKPFFC
	{
		get
		{
			return CJLLPMHLOMO;
		}
		set
		{
			CJLLPMHLOMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD BJLHMOBMAMJ
	{
		get
		{
			return CFBKIGCEBBL;
		}
		set
		{
			CFBKIGCEBBL = value;
		}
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				JICBBPKPFFC = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				if (CFBKIGCEBBL == null)
				{
					BJLHMOBMAMJ = new OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD();
				}
				NJLELAOLJLP.ReadMessage(BJLHMOBMAMJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (JICBBPKPFFC)
		{
			num += 2;
		}
		if (CFBKIGCEBBL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJLHMOBMAMJ);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (JICBBPKPFFC)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JICBBPKPFFC);
		}
		if (CFBKIGCEBBL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BJLHMOBMAMJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBDEAEIHEAO(JBDEAEIHEAO FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		CJLLPMHLOMO = FAGMGGJEEDO.CJLLPMHLOMO;
		CFBKIGCEBBL = ((FAGMGGJEEDO.CFBKIGCEBBL != null) ? FAGMGGJEEDO.CFBKIGCEBBL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JBDEAEIHEAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (JICBBPKPFFC != FAGMGGJEEDO.JICBBPKPFFC)
		{
			return false;
		}
		if (!object.Equals(BJLHMOBMAMJ, FAGMGGJEEDO.BJLHMOBMAMJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JBDEAEIHEAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.JICBBPKPFFC)
		{
			JICBBPKPFFC = FAGMGGJEEDO.JICBBPKPFFC;
		}
		if (FAGMGGJEEDO.CFBKIGCEBBL != null)
		{
			if (CFBKIGCEBBL == null)
			{
				BJLHMOBMAMJ = new OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD();
			}
			BJLHMOBMAMJ.MergeFrom(FAGMGGJEEDO.BJLHMOBMAMJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBDEAEIHEAO()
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
		return Equals(FAGMGGJEEDO as JBDEAEIHEAO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBDEAEIHEAO Clone()
	{
		return new JBDEAEIHEAO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (JICBBPKPFFC)
		{
			num ^= JICBBPKPFFC.GetHashCode();
		}
		if (CFBKIGCEBBL != null)
		{
			num ^= BJLHMOBMAMJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10597u;
	}
}
