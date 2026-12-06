using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PFENPFPGIPD : IMessage<PFENPFPGIPD>, IMessage, IEquatable<PFENPFPGIPD>, IDeepCloneable<PFENPFPGIPD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PFENPFPGIPD> MMNJJHHIGGP = new MessageParser<PFENPFPGIPD>(() => new PFENPFPGIPD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKEPHDBOPEL = 1;

	private COIMHEHBECD FJDIFANANLM;

	public const int JKDIFLCEFCE = 2;

	private JJELOGJDPAI AJCAOLCPKLJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PFENPFPGIPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COIMHEHBECD APKFNMNKKLD
	{
		get
		{
			return FJDIFANANLM;
		}
		set
		{
			FJDIFANANLM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJELOGJDPAI BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFENPFPGIPD()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (FJDIFANANLM != null)
		{
			num ^= APKFNMNKKLD.GetHashCode();
		}
		if (AJCAOLCPKLJ != null)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PFENPFPGIPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(APKFNMNKKLD, FAGMGGJEEDO.APKFNMNKKLD))
		{
			return false;
		}
		if (!object.Equals(BDFOCHGIHLA, FAGMGGJEEDO.BDFOCHGIHLA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 20513u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PFENPFPGIPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FJDIFANANLM != null)
		{
			if (FJDIFANANLM == null)
			{
				APKFNMNKKLD = new COIMHEHBECD();
			}
			APKFNMNKKLD.MergeFrom(FAGMGGJEEDO.APKFNMNKKLD);
		}
		if (FAGMGGJEEDO.AJCAOLCPKLJ != null)
		{
			if (AJCAOLCPKLJ == null)
			{
				BDFOCHGIHLA = new JJELOGJDPAI();
			}
			BDFOCHGIHLA.MergeFrom(FAGMGGJEEDO.BDFOCHGIHLA);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFENPFPGIPD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FJDIFANANLM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(APKFNMNKKLD);
		}
		if (AJCAOLCPKLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BDFOCHGIHLA);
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
		if (FJDIFANANLM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(APKFNMNKKLD);
		}
		if (AJCAOLCPKLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDFOCHGIHLA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFENPFPGIPD Clone()
	{
		return new PFENPFPGIPD(this);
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
				if (FJDIFANANLM == null)
				{
					APKFNMNKKLD = new COIMHEHBECD();
				}
				NJLELAOLJLP.ReadMessage(APKFNMNKKLD);
				break;
			case 18u:
				if (AJCAOLCPKLJ == null)
				{
					BDFOCHGIHLA = new JJELOGJDPAI();
				}
				NJLELAOLJLP.ReadMessage(BDFOCHGIHLA);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFENPFPGIPD(PFENPFPGIPD FAGMGGJEEDO)
		: this()
	{
		FJDIFANANLM = ((FAGMGGJEEDO.FJDIFANANLM != null) ? FAGMGGJEEDO.FJDIFANANLM.Clone() : null);
		AJCAOLCPKLJ = ((FAGMGGJEEDO.AJCAOLCPKLJ != null) ? FAGMGGJEEDO.AJCAOLCPKLJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
