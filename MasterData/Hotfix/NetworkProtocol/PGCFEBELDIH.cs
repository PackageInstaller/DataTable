using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PGCFEBELDIH : IMessage<PGCFEBELDIH>, IMessage, IEquatable<PGCFEBELDIH>, IDeepCloneable<PGCFEBELDIH>, IBufferMessage, DJNHOCIIBMF
{
	public enum MLPIKLIGICN
	{
		None = 0,
		CandyCatchData = 2,
		CardFlipData = 3
	}

	private static readonly MessageParser<PGCFEBELDIH> MMNJJHHIGGP = new MessageParser<PGCFEBELDIH>(() => new PGCFEBELDIH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int CKJDPONBPBP = 2;

	public const int CIGBCEJADIC = 3;

	private object LOMMLHFDEBO;

	private MLPIKLIGICN DGEAHCNOAON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PGCFEBELDIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(141);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HODKCDNNKCG FIPLAJEDBHI
	{
		get
		{
			if (DGEAHCNOAON != MLPIKLIGICN.CandyCatchData)
			{
				return null;
			}
			return (HODKCDNNKCG)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? MLPIKLIGICN.CandyCatchData : MLPIKLIGICN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIJEFKJBKGI EOPPDDPFHHN
	{
		get
		{
			if (DGEAHCNOAON != MLPIKLIGICN.CardFlipData)
			{
				return null;
			}
			return (BIJEFKJBKGI)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? MLPIKLIGICN.CardFlipData : MLPIKLIGICN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLPIKLIGICN MHGAGAFGKIJ => DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (DGEAHCNOAON == MLPIKLIGICN.CandyCatchData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FIPLAJEDBHI);
		}
		if (DGEAHCNOAON == MLPIKLIGICN.CardFlipData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOPPDDPFHHN);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = MLPIKLIGICN.None;
		LOMMLHFDEBO = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGCFEBELDIH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (DGEAHCNOAON == MLPIKLIGICN.CandyCatchData)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FIPLAJEDBHI);
		}
		if (DGEAHCNOAON == MLPIKLIGICN.CardFlipData)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EOPPDDPFHHN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PGCFEBELDIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case MLPIKLIGICN.CandyCatchData:
			if (FIPLAJEDBHI == null)
			{
				FIPLAJEDBHI = new HODKCDNNKCG();
			}
			FIPLAJEDBHI.MergeFrom(FAGMGGJEEDO.FIPLAJEDBHI);
			break;
		case MLPIKLIGICN.CardFlipData:
			if (EOPPDDPFHHN == null)
			{
				EOPPDDPFHHN = new BIJEFKJBKGI();
			}
			EOPPDDPFHHN.MergeFrom(FAGMGGJEEDO.EOPPDDPFHHN);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 22323u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGCFEBELDIH()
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				HODKCDNNKCG hODKCDNNKCG = new HODKCDNNKCG();
				if (DGEAHCNOAON == MLPIKLIGICN.CandyCatchData)
				{
					hODKCDNNKCG.MergeFrom(FIPLAJEDBHI);
				}
				NJLELAOLJLP.ReadMessage(hODKCDNNKCG);
				FIPLAJEDBHI = hODKCDNNKCG;
				break;
			}
			case 26u:
			{
				BIJEFKJBKGI bIJEFKJBKGI = new BIJEFKJBKGI();
				if (DGEAHCNOAON == MLPIKLIGICN.CardFlipData)
				{
					bIJEFKJBKGI.MergeFrom(EOPPDDPFHHN);
				}
				NJLELAOLJLP.ReadMessage(bIJEFKJBKGI);
				EOPPDDPFHHN = bIJEFKJBKGI;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGCFEBELDIH Clone()
	{
		return new PGCFEBELDIH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PGCFEBELDIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (!object.Equals(FIPLAJEDBHI, FAGMGGJEEDO.FIPLAJEDBHI))
		{
			return false;
		}
		if (!object.Equals(EOPPDDPFHHN, FAGMGGJEEDO.EOPPDDPFHHN))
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
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (DGEAHCNOAON == MLPIKLIGICN.CandyCatchData)
		{
			num ^= FIPLAJEDBHI.GetHashCode();
		}
		if (DGEAHCNOAON == MLPIKLIGICN.CardFlipData)
		{
			num ^= EOPPDDPFHHN.GetHashCode();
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
	public PGCFEBELDIH(PGCFEBELDIH FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case MLPIKLIGICN.CandyCatchData:
			FIPLAJEDBHI = FAGMGGJEEDO.FIPLAJEDBHI.Clone();
			break;
		case MLPIKLIGICN.CardFlipData:
			EOPPDDPFHHN = FAGMGGJEEDO.EOPPDDPFHHN.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
