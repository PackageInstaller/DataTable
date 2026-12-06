using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PIAFEAIJNEP : IMessage<PIAFEAIJNEP>, IMessage, IEquatable<PIAFEAIJNEP>, IDeepCloneable<PIAFEAIJNEP>, IBufferMessage, DJNHOCIIBMF
{
	public enum DPAOOIDFMFD
	{
		None = 0,
		LobbyButtGameInfo = 2,
		LobbyFitnessGameInfo = 3
	}

	private static readonly MessageParser<PIAFEAIJNEP> MMNJJHHIGGP = new MessageParser<PIAFEAIJNEP>(() => new PIAFEAIJNEP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DAECCEJLGBO GCMIOPOCHGH;

	public const int IAFGMMPLNIA = 2;

	public const int BOJCDOCKEOL = 3;

	private object LOMMLHFDEBO;

	private DPAOOIDFMFD DGEAHCNOAON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PIAFEAIJNEP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(1);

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
	public OOLOPGGKGLC BKGCMKDGOLP
	{
		get
		{
			if (DGEAHCNOAON != DPAOOIDFMFD.LobbyButtGameInfo)
			{
				return null;
			}
			return (OOLOPGGKGLC)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? DPAOOIDFMFD.LobbyButtGameInfo : DPAOOIDFMFD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFMEMLIJDBO MMKCIDKDIEC
	{
		get
		{
			if (DGEAHCNOAON != DPAOOIDFMFD.LobbyFitnessGameInfo)
			{
				return null;
			}
			return (CFMEMLIJDBO)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? DPAOOIDFMFD.LobbyFitnessGameInfo : DPAOOIDFMFD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPAOOIDFMFD MHGAGAFGKIJ => DGEAHCNOAON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (DGEAHCNOAON == DPAOOIDFMFD.LobbyButtGameInfo)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BKGCMKDGOLP);
		}
		if (DGEAHCNOAON == DPAOOIDFMFD.LobbyFitnessGameInfo)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MMKCIDKDIEC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DGEAHCNOAON == DPAOOIDFMFD.LobbyButtGameInfo)
		{
			num ^= BKGCMKDGOLP.GetHashCode();
		}
		if (DGEAHCNOAON == DPAOOIDFMFD.LobbyFitnessGameInfo)
		{
			num ^= MMKCIDKDIEC.GetHashCode();
		}
		num ^= (int)DGEAHCNOAON;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIAFEAIJNEP()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIAFEAIJNEP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = DPAOOIDFMFD.None;
		LOMMLHFDEBO = null;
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

	public uint KGGCAEPMFHB()
	{
		return 29701u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIAFEAIJNEP Clone()
	{
		return new PIAFEAIJNEP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PIAFEAIJNEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case DPAOOIDFMFD.LobbyButtGameInfo:
			if (BKGCMKDGOLP == null)
			{
				BKGCMKDGOLP = new OOLOPGGKGLC();
			}
			BKGCMKDGOLP.MergeFrom(FAGMGGJEEDO.BKGCMKDGOLP);
			break;
		case DPAOOIDFMFD.LobbyFitnessGameInfo:
			if (MMKCIDKDIEC == null)
			{
				MMKCIDKDIEC = new CFMEMLIJDBO();
			}
			MMKCIDKDIEC.MergeFrom(FAGMGGJEEDO.MMKCIDKDIEC);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OOLOPGGKGLC oOLOPGGKGLC = new OOLOPGGKGLC();
				if (DGEAHCNOAON == DPAOOIDFMFD.LobbyButtGameInfo)
				{
					oOLOPGGKGLC.MergeFrom(BKGCMKDGOLP);
				}
				NJLELAOLJLP.ReadMessage(oOLOPGGKGLC);
				BKGCMKDGOLP = oOLOPGGKGLC;
				break;
			}
			case 26u:
			{
				CFMEMLIJDBO cFMEMLIJDBO = new CFMEMLIJDBO();
				if (DGEAHCNOAON == DPAOOIDFMFD.LobbyFitnessGameInfo)
				{
					cFMEMLIJDBO.MergeFrom(MMKCIDKDIEC);
				}
				NJLELAOLJLP.ReadMessage(cFMEMLIJDBO);
				MMKCIDKDIEC = cFMEMLIJDBO;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PIAFEAIJNEP FAGMGGJEEDO)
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
		if (!object.Equals(BKGCMKDGOLP, FAGMGGJEEDO.BKGCMKDGOLP))
		{
			return false;
		}
		if (!object.Equals(MMKCIDKDIEC, FAGMGGJEEDO.MMKCIDKDIEC))
		{
			return false;
		}
		if (MHGAGAFGKIJ != FAGMGGJEEDO.MHGAGAFGKIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIAFEAIJNEP(PIAFEAIJNEP FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case DPAOOIDFMFD.LobbyButtGameInfo:
			BKGCMKDGOLP = FAGMGGJEEDO.BKGCMKDGOLP.Clone();
			break;
		case DPAOOIDFMFD.LobbyFitnessGameInfo:
			MMKCIDKDIEC = FAGMGGJEEDO.MMKCIDKDIEC.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (DGEAHCNOAON == DPAOOIDFMFD.LobbyButtGameInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKGCMKDGOLP);
		}
		if (DGEAHCNOAON == DPAOOIDFMFD.LobbyFitnessGameInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMKCIDKDIEC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
