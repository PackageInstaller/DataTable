using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NEDJJPBICCH : IMessage<NEDJJPBICCH>, IMessage, IEquatable<NEDJJPBICCH>, IDeepCloneable<NEDJJPBICCH>, IBufferMessage, DJNHOCIIBMF
{
	public enum EGKNCFJONBK
	{
		None = 0,
		LobbyButtGameClaimUltimateRewards = 2,
		LobbyFitnessGameClaimUltimateRewards = 3
	}

	private static readonly MessageParser<NEDJJPBICCH> MMNJJHHIGGP = new MessageParser<NEDJJPBICCH>(() => new NEDJJPBICCH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DAECCEJLGBO GCMIOPOCHGH;

	public const int LOOBCDDJKLD = 2;

	public const int DKFCHOOOMFJ = 3;

	private object LNKCDGOHMNB;

	private EGKNCFJONBK LFLKDBJBKEG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NEDJJPBICCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAECCEJLGBO NLCEOGLCJCH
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDHHBLNLOPF HCILACBCNEI
	{
		get
		{
			if (LFLKDBJBKEG != EGKNCFJONBK.LobbyButtGameClaimUltimateRewards)
			{
				return null;
			}
			return (FDHHBLNLOPF)LNKCDGOHMNB;
		}
		set
		{
			LNKCDGOHMNB = value;
			LFLKDBJBKEG = ((value != null) ? EGKNCFJONBK.LobbyButtGameClaimUltimateRewards : EGKNCFJONBK.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHIIHACFJBF PBCJPPFBKBO
	{
		get
		{
			if (LFLKDBJBKEG != EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards)
			{
				return null;
			}
			return (IHIIHACFJBF)LNKCDGOHMNB;
		}
		set
		{
			LNKCDGOHMNB = value;
			LFLKDBJBKEG = ((value != null) ? EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards : EGKNCFJONBK.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGKNCFJONBK JMHNNIEGMCL => LFLKDBJBKEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void BIEOAMAFJHO()
	{
		LFLKDBJBKEG = EGKNCFJONBK.None;
		LNKCDGOHMNB = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NEDJJPBICCH()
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
	public bool Equals(NEDJJPBICCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(HCILACBCNEI, FAGMGGJEEDO.HCILACBCNEI))
		{
			return false;
		}
		if (!object.Equals(PBCJPPFBKBO, FAGMGGJEEDO.PBCJPPFBKBO))
		{
			return false;
		}
		if (JMHNNIEGMCL != FAGMGGJEEDO.JMHNNIEGMCL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NEDJJPBICCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		switch (FAGMGGJEEDO.JMHNNIEGMCL)
		{
		case EGKNCFJONBK.LobbyButtGameClaimUltimateRewards:
			if (HCILACBCNEI == null)
			{
				HCILACBCNEI = new FDHHBLNLOPF();
			}
			HCILACBCNEI.MergeFrom(FAGMGGJEEDO.HCILACBCNEI);
			break;
		case EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards:
			if (PBCJPPFBKBO == null)
			{
				PBCJPPFBKBO = new IHIIHACFJBF();
			}
			PBCJPPFBKBO.MergeFrom(FAGMGGJEEDO.PBCJPPFBKBO);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (LFLKDBJBKEG == EGKNCFJONBK.LobbyButtGameClaimUltimateRewards)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HCILACBCNEI);
		}
		if (LFLKDBJBKEG == EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PBCJPPFBKBO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29706u;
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
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (LFLKDBJBKEG == EGKNCFJONBK.LobbyButtGameClaimUltimateRewards)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HCILACBCNEI);
		}
		if (LFLKDBJBKEG == EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PBCJPPFBKBO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEDJJPBICCH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LFLKDBJBKEG == EGKNCFJONBK.LobbyButtGameClaimUltimateRewards)
		{
			num ^= HCILACBCNEI.GetHashCode();
		}
		if (LFLKDBJBKEG == EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards)
		{
			num ^= PBCJPPFBKBO.GetHashCode();
		}
		num ^= (int)LFLKDBJBKEG;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				NLCEOGLCJCH = (DAECCEJLGBO)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
			{
				FDHHBLNLOPF fDHHBLNLOPF = new FDHHBLNLOPF();
				if (LFLKDBJBKEG == EGKNCFJONBK.LobbyButtGameClaimUltimateRewards)
				{
					fDHHBLNLOPF.MergeFrom(HCILACBCNEI);
				}
				NJLELAOLJLP.ReadMessage(fDHHBLNLOPF);
				HCILACBCNEI = fDHHBLNLOPF;
				break;
			}
			case 26u:
			{
				IHIIHACFJBF iHIIHACFJBF = new IHIIHACFJBF();
				if (LFLKDBJBKEG == EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards)
				{
					iHIIHACFJBF.MergeFrom(PBCJPPFBKBO);
				}
				NJLELAOLJLP.ReadMessage(iHIIHACFJBF);
				PBCJPPFBKBO = iHIIHACFJBF;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEDJJPBICCH Clone()
	{
		return new NEDJJPBICCH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEDJJPBICCH(NEDJJPBICCH FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		switch (FAGMGGJEEDO.JMHNNIEGMCL)
		{
		case EGKNCFJONBK.LobbyButtGameClaimUltimateRewards:
			HCILACBCNEI = FAGMGGJEEDO.HCILACBCNEI.Clone();
			break;
		case EGKNCFJONBK.LobbyFitnessGameClaimUltimateRewards:
			PBCJPPFBKBO = FAGMGGJEEDO.PBCJPPFBKBO.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
