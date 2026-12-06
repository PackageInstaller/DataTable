using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FAHEJJFHEDH : IMessage<FAHEJJFHEDH>, IMessage, IEquatable<FAHEJJFHEDH>, IDeepCloneable<FAHEJJFHEDH>, IBufferMessage, DJNHOCIIBMF
{
	public enum JNEOLKFADAD
	{
		None = 0,
		LobbyFitnessAvgWatch = 2
	}

	private static readonly MessageParser<FAHEJJFHEDH> MMNJJHHIGGP = new MessageParser<FAHEJJFHEDH>(() => new FAHEJJFHEDH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DAECCEJLGBO GCMIOPOCHGH;

	public const int MEKFFIOENCM = 2;

	private object LOMMLHFDEBO;

	private JNEOLKFADAD DGEAHCNOAON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FAHEJJFHEDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(8);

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
	public GLELPPMIPFO JNNLBDGFFEO
	{
		get
		{
			if (DGEAHCNOAON != JNEOLKFADAD.LobbyFitnessAvgWatch)
			{
				return null;
			}
			return (GLELPPMIPFO)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? JNEOLKFADAD.LobbyFitnessAvgWatch : JNEOLKFADAD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNEOLKFADAD MHGAGAFGKIJ => DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAHEJJFHEDH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAHEJJFHEDH(FAHEJJFHEDH FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JNEOLKFADAD jNEOLKFADAD = FAGMGGJEEDO.MHGAGAFGKIJ;
		if (jNEOLKFADAD == JNEOLKFADAD.LobbyFitnessAvgWatch)
		{
			JNNLBDGFFEO = FAGMGGJEEDO.JNNLBDGFFEO.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAHEJJFHEDH()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (DGEAHCNOAON == JNEOLKFADAD.LobbyFitnessAvgWatch)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JNNLBDGFFEO);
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
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (DGEAHCNOAON == JNEOLKFADAD.LobbyFitnessAvgWatch)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JNNLBDGFFEO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 29708u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FAHEJJFHEDH FAGMGGJEEDO)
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
		if (!object.Equals(JNNLBDGFFEO, FAGMGGJEEDO.JNNLBDGFFEO))
		{
			return false;
		}
		if (MHGAGAFGKIJ != FAGMGGJEEDO.MHGAGAFGKIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAHEJJFHEDH Clone()
	{
		return new FAHEJJFHEDH(this);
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
		if (DGEAHCNOAON == JNEOLKFADAD.LobbyFitnessAvgWatch)
		{
			num ^= JNNLBDGFFEO.GetHashCode();
		}
		num ^= (int)DGEAHCNOAON;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 8u:
				NLCEOGLCJCH = (DAECCEJLGBO)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
			{
				GLELPPMIPFO gLELPPMIPFO = new GLELPPMIPFO();
				if (DGEAHCNOAON == JNEOLKFADAD.LobbyFitnessAvgWatch)
				{
					gLELPPMIPFO.MergeFrom(JNNLBDGFFEO);
				}
				NJLELAOLJLP.ReadMessage(gLELPPMIPFO);
				JNNLBDGFFEO = gLELPPMIPFO;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FAHEJJFHEDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		JNEOLKFADAD jNEOLKFADAD = FAGMGGJEEDO.MHGAGAFGKIJ;
		if (jNEOLKFADAD == JNEOLKFADAD.LobbyFitnessAvgWatch)
		{
			if (JNNLBDGFFEO == null)
			{
				JNNLBDGFFEO = new GLELPPMIPFO();
			}
			JNNLBDGFFEO.MergeFrom(FAGMGGJEEDO.JNNLBDGFFEO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = JNEOLKFADAD.None;
		LOMMLHFDEBO = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
