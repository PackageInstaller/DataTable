using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;
using ProtoObject;

public sealed class DJBBBHPAODO : IMessage<DJBBBHPAODO>, IMessage, IEquatable<DJBBBHPAODO>, IDeepCloneable<DJBBBHPAODO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DJBBBHPAODO> MMNJJHHIGGP = new MessageParser<DJBBBHPAODO>(() => new DJBBBHPAODO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKDIFLCEFCE = 1;

	private PGAKLIGGILP AJCAOLCPKLJ;

	public const int FIHPDABJPAK = 2;

	private SLGInfo NNJLFMFDMGK;

	public const int MJOJOCCODOF = 3;

	private StageBattle OKCIGEFNANL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DJBBBHPAODO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProtoCsmsg.DarkZoneReflection.Descriptor.MessageTypes.get_Item(85);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGAKLIGGILP BDFOCHGIHLA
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public SLGInfo IMBBDCEDKKC
	{
		get
		{
			return NNJLFMFDMGK;
		}
		set
		{
			NNJLFMFDMGK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageBattle MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJBBBHPAODO()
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
				if (AJCAOLCPKLJ == null)
				{
					BDFOCHGIHLA = new PGAKLIGGILP();
				}
				NJLELAOLJLP.ReadMessage(BDFOCHGIHLA);
				break;
			case 18u:
				if (NNJLFMFDMGK == null)
				{
					IMBBDCEDKKC = new SLGInfo();
				}
				NJLELAOLJLP.ReadMessage(IMBBDCEDKKC);
				break;
			case 26u:
				if (OKCIGEFNANL == null)
				{
					MKFKIGOPDGB = new StageBattle();
				}
				NJLELAOLJLP.ReadMessage(MKFKIGOPDGB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJBBBHPAODO(DJBBBHPAODO FAGMGGJEEDO)
		: this()
	{
		AJCAOLCPKLJ = ((FAGMGGJEEDO.AJCAOLCPKLJ != null) ? FAGMGGJEEDO.AJCAOLCPKLJ.Clone() : null);
		NNJLFMFDMGK = ((FAGMGGJEEDO.NNJLFMFDMGK != null) ? FAGMGGJEEDO.NNJLFMFDMGK.Clone() : null);
		OKCIGEFNANL = ((FAGMGGJEEDO.OKCIGEFNANL != null) ? FAGMGGJEEDO.OKCIGEFNANL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AJCAOLCPKLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDFOCHGIHLA);
		}
		if (NNJLFMFDMGK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IMBBDCEDKKC);
		}
		if (OKCIGEFNANL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MKFKIGOPDGB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AJCAOLCPKLJ != null)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (NNJLFMFDMGK != null)
		{
			num ^= IMBBDCEDKKC.GetHashCode();
		}
		if (OKCIGEFNANL != null)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DJBBBHPAODO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BDFOCHGIHLA, FAGMGGJEEDO.BDFOCHGIHLA))
		{
			return false;
		}
		if (!object.Equals(IMBBDCEDKKC, FAGMGGJEEDO.IMBBDCEDKKC))
		{
			return false;
		}
		if (!object.Equals(MKFKIGOPDGB, FAGMGGJEEDO.MKFKIGOPDGB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AJCAOLCPKLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BDFOCHGIHLA);
		}
		if (NNJLFMFDMGK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IMBBDCEDKKC);
		}
		if (OKCIGEFNANL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MKFKIGOPDGB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20035u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DJBBBHPAODO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AJCAOLCPKLJ != null)
		{
			if (AJCAOLCPKLJ == null)
			{
				BDFOCHGIHLA = new PGAKLIGGILP();
			}
			BDFOCHGIHLA.MergeFrom(FAGMGGJEEDO.BDFOCHGIHLA);
		}
		if (FAGMGGJEEDO.NNJLFMFDMGK != null)
		{
			if (NNJLFMFDMGK == null)
			{
				IMBBDCEDKKC = new SLGInfo();
			}
			IMBBDCEDKKC.MergeFrom(FAGMGGJEEDO.IMBBDCEDKKC);
		}
		if (FAGMGGJEEDO.OKCIGEFNANL != null)
		{
			if (OKCIGEFNANL == null)
			{
				MKFKIGOPDGB = new StageBattle();
			}
			MKFKIGOPDGB.MergeFrom(FAGMGGJEEDO.MKFKIGOPDGB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJBBBHPAODO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJBBBHPAODO Clone()
	{
		return new DJBBBHPAODO(this);
	}
}
