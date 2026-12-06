using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JKILAGLGFNL : IMessage<JKILAGLGFNL>, IMessage, IEquatable<JKILAGLGFNL>, IDeepCloneable<JKILAGLGFNL>, IBufferMessage
{
	private static readonly MessageParser<JKILAGLGFNL> MMNJJHHIGGP = new MessageParser<JKILAGLGFNL>(() => new JKILAGLGFNL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OBNKNLGINFG = 1;

	private bool NLFLFOHDMDE;

	public const int DDJCADKAMGA = 2;

	private bool FENBICNPAFL;

	public const int NGBOFDILLIN = 3;

	private bool NFMDLPCNLBC;

	public const int FDENOOCPPOJ = 4;

	private bool COGDAJOPJKI;

	public const int DOOBCMMNEGD = 5;

	private bool GECJFGCMPJG;

	public const int PJGCKGLKMHH = 6;

	private bool EPGOHOFOEBM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JKILAGLGFNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FLIMNDALHLG
	{
		get
		{
			return NLFLFOHDMDE;
		}
		set
		{
			NLFLFOHDMDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LIONACBJFNJ
	{
		get
		{
			return FENBICNPAFL;
		}
		set
		{
			FENBICNPAFL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AOMIPLHIMGG
	{
		get
		{
			return NFMDLPCNLBC;
		}
		set
		{
			NFMDLPCNLBC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LKKGNEKHLEE
	{
		get
		{
			return COGDAJOPJKI;
		}
		set
		{
			COGDAJOPJKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IAOOMKHPKAL
	{
		get
		{
			return GECJFGCMPJG;
		}
		set
		{
			GECJFGCMPJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GBCNPCHKCBF
	{
		get
		{
			return EPGOHOFOEBM;
		}
		set
		{
			EPGOHOFOEBM = value;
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
	public bool Equals(JKILAGLGFNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FLIMNDALHLG != FAGMGGJEEDO.FLIMNDALHLG)
		{
			return false;
		}
		if (LIONACBJFNJ != FAGMGGJEEDO.LIONACBJFNJ)
		{
			return false;
		}
		if (AOMIPLHIMGG != FAGMGGJEEDO.AOMIPLHIMGG)
		{
			return false;
		}
		if (LKKGNEKHLEE != FAGMGGJEEDO.LKKGNEKHLEE)
		{
			return false;
		}
		if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
		{
			return false;
		}
		if (GBCNPCHKCBF != FAGMGGJEEDO.GBCNPCHKCBF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FLIMNDALHLG)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(FLIMNDALHLG);
		}
		if (LIONACBJFNJ)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LIONACBJFNJ);
		}
		if (AOMIPLHIMGG)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(AOMIPLHIMGG);
		}
		if (LKKGNEKHLEE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LKKGNEKHLEE);
		}
		if (IAOOMKHPKAL)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(IAOOMKHPKAL);
		}
		if (GBCNPCHKCBF)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(GBCNPCHKCBF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JKILAGLGFNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FLIMNDALHLG)
			{
				FLIMNDALHLG = FAGMGGJEEDO.FLIMNDALHLG;
			}
			if (FAGMGGJEEDO.LIONACBJFNJ)
			{
				LIONACBJFNJ = FAGMGGJEEDO.LIONACBJFNJ;
			}
			if (FAGMGGJEEDO.AOMIPLHIMGG)
			{
				AOMIPLHIMGG = FAGMGGJEEDO.AOMIPLHIMGG;
			}
			if (FAGMGGJEEDO.LKKGNEKHLEE)
			{
				LKKGNEKHLEE = FAGMGGJEEDO.LKKGNEKHLEE;
			}
			if (FAGMGGJEEDO.IAOOMKHPKAL)
			{
				IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
			}
			if (FAGMGGJEEDO.GBCNPCHKCBF)
			{
				GBCNPCHKCBF = FAGMGGJEEDO.GBCNPCHKCBF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKILAGLGFNL()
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
	public int CalculateSize()
	{
		int num = 0;
		if (FLIMNDALHLG)
		{
			num += 2;
		}
		if (LIONACBJFNJ)
		{
			num += 2;
		}
		if (AOMIPLHIMGG)
		{
			num += 2;
		}
		if (LKKGNEKHLEE)
		{
			num += 2;
		}
		if (IAOOMKHPKAL)
		{
			num += 2;
		}
		if (GBCNPCHKCBF)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				FLIMNDALHLG = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				LIONACBJFNJ = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				AOMIPLHIMGG = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				LKKGNEKHLEE = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				IAOOMKHPKAL = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				GBCNPCHKCBF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		if (FLIMNDALHLG)
		{
			num ^= FLIMNDALHLG.GetHashCode();
		}
		if (LIONACBJFNJ)
		{
			num ^= LIONACBJFNJ.GetHashCode();
		}
		if (AOMIPLHIMGG)
		{
			num ^= AOMIPLHIMGG.GetHashCode();
		}
		if (LKKGNEKHLEE)
		{
			num ^= LKKGNEKHLEE.GetHashCode();
		}
		if (IAOOMKHPKAL)
		{
			num ^= IAOOMKHPKAL.GetHashCode();
		}
		if (GBCNPCHKCBF)
		{
			num ^= GBCNPCHKCBF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKILAGLGFNL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKILAGLGFNL Clone()
	{
		return new JKILAGLGFNL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKILAGLGFNL(JKILAGLGFNL FAGMGGJEEDO)
		: this()
	{
		NLFLFOHDMDE = FAGMGGJEEDO.NLFLFOHDMDE;
		FENBICNPAFL = FAGMGGJEEDO.FENBICNPAFL;
		NFMDLPCNLBC = FAGMGGJEEDO.NFMDLPCNLBC;
		COGDAJOPJKI = FAGMGGJEEDO.COGDAJOPJKI;
		GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
		EPGOHOFOEBM = FAGMGGJEEDO.EPGOHOFOEBM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
