using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class PHCBDNNIPBO : IMessage<PHCBDNNIPBO>, IMessage, IEquatable<PHCBDNNIPBO>, IDeepCloneable<PHCBDNNIPBO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PHCBDNNIPBO> MMNJJHHIGGP = new MessageParser<PHCBDNNIPBO>(() => new PHCBDNNIPBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDELAJOIECE = 2;

	private PBBBMHBJDKK BFPNPOCNICF;

	public const int JKDIFLCEFCE = 3;

	private DFGKALDILPN AJCAOLCPKLJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PHCBDNNIPBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBBBMHBJDKK FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFGKALDILPN BDFOCHGIHLA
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

	public uint KGGCAEPMFHB()
	{
		return 12432u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHCBDNNIPBO()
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
		return Equals(FAGMGGJEEDO as PHCBDNNIPBO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PHCBDNNIPBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BFPNPOCNICF != null)
		{
			if (BFPNPOCNICF == null)
			{
				FFAHJOPCPBL = new PBBBMHBJDKK();
			}
			FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
		}
		if (FAGMGGJEEDO.AJCAOLCPKLJ != null)
		{
			if (AJCAOLCPKLJ == null)
			{
				BDFOCHGIHLA = new DFGKALDILPN();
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
	public int CalculateSize()
	{
		int num = 0;
		if (BFPNPOCNICF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFPNPOCNICF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
		}
		if (AJCAOLCPKLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BDFOCHGIHLA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHCBDNNIPBO Clone()
	{
		return new PHCBDNNIPBO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PHCBDNNIPBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
		{
			return false;
		}
		if (!object.Equals(BDFOCHGIHLA, FAGMGGJEEDO.BDFOCHGIHLA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BFPNPOCNICF != null)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHCBDNNIPBO(PHCBDNNIPBO FAGMGGJEEDO)
		: this()
	{
		BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
		AJCAOLCPKLJ = ((FAGMGGJEEDO.AJCAOLCPKLJ != null) ? FAGMGGJEEDO.AJCAOLCPKLJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 18u:
				if (BFPNPOCNICF == null)
				{
					FFAHJOPCPBL = new PBBBMHBJDKK();
				}
				NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
				break;
			case 26u:
				if (AJCAOLCPKLJ == null)
				{
					BDFOCHGIHLA = new DFGKALDILPN();
				}
				NJLELAOLJLP.ReadMessage(BDFOCHGIHLA);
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
}
