using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LBBGOHIPNDA : IMessage<LBBGOHIPNDA>, IMessage, IEquatable<LBBGOHIPNDA>, IDeepCloneable<LBBGOHIPNDA>, IBufferMessage, DJNHOCIIBMF
{
	public enum ACMPJFOHNCB
	{
		None = 0,
		LobbyButtGameClaimUltimateRewards = 2,
		LobbyFitnessGameClaimUltimateRewards = 3
	}

	private static readonly MessageParser<LBBGOHIPNDA> MMNJJHHIGGP = new MessageParser<LBBGOHIPNDA>(() => new LBBGOHIPNDA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DAECCEJLGBO GCMIOPOCHGH;

	public const int LOOBCDDJKLD = 2;

	public const int DKFCHOOOMFJ = 3;

	private object LNKCDGOHMNB;

	private ACMPJFOHNCB LFLKDBJBKEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LBBGOHIPNDA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(7);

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
			if (LFLKDBJBKEG != ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards)
			{
				return null;
			}
			return (FDHHBLNLOPF)LNKCDGOHMNB;
		}
		set
		{
			LNKCDGOHMNB = value;
			LFLKDBJBKEG = ((value != null) ? ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards : ACMPJFOHNCB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHIIHACFJBF PBCJPPFBKBO
	{
		get
		{
			if (LFLKDBJBKEG != ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards)
			{
				return null;
			}
			return (IHIIHACFJBF)LNKCDGOHMNB;
		}
		set
		{
			LNKCDGOHMNB = value;
			LFLKDBJBKEG = ((value != null) ? ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards : ACMPJFOHNCB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ACMPJFOHNCB JMHNNIEGMCL => LFLKDBJBKEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LBBGOHIPNDA FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public LBBGOHIPNDA Clone()
	{
		return new LBBGOHIPNDA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void BIEOAMAFJHO()
	{
		LFLKDBJBKEG = ACMPJFOHNCB.None;
		LNKCDGOHMNB = null;
	}

	public uint KGGCAEPMFHB()
	{
		return 29707u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LBBGOHIPNDA FAGMGGJEEDO)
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
		case ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards:
			if (HCILACBCNEI == null)
			{
				HCILACBCNEI = new FDHHBLNLOPF();
			}
			HCILACBCNEI.MergeFrom(FAGMGGJEEDO.HCILACBCNEI);
			break;
		case ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards:
			if (PBCJPPFBKBO == null)
			{
				PBCJPPFBKBO = new IHIIHACFJBF();
			}
			PBCJPPFBKBO.MergeFrom(FAGMGGJEEDO.PBCJPPFBKBO);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards)
		{
			num ^= HCILACBCNEI.GetHashCode();
		}
		if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBBGOHIPNDA()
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
				if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards)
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
				if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards)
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
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HCILACBCNEI);
		}
		if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PBCJPPFBKBO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HCILACBCNEI);
		}
		if (LFLKDBJBKEG == ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards)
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
	public LBBGOHIPNDA(LBBGOHIPNDA FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		switch (FAGMGGJEEDO.JMHNNIEGMCL)
		{
		case ACMPJFOHNCB.LobbyButtGameClaimUltimateRewards:
			HCILACBCNEI = FAGMGGJEEDO.HCILACBCNEI.Clone();
			break;
		case ACMPJFOHNCB.LobbyFitnessGameClaimUltimateRewards:
			PBCJPPFBKBO = FAGMGGJEEDO.PBCJPPFBKBO.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBBGOHIPNDA);
	}
}
