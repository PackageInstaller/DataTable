using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HCCDCKNOLEH : IMessage<HCCDCKNOLEH>, IMessage, IEquatable<HCCDCKNOLEH>, IDeepCloneable<HCCDCKNOLEH>, IBufferMessage
{
	public enum MGNOKAMHBEC
	{
		None,
		Grass,
		FullRoom,
		Door,
		DynCover,
		Floor
	}

	private static readonly MessageParser<HCCDCKNOLEH> MMNJJHHIGGP = new MessageParser<HCCDCKNOLEH>(() => new HCCDCKNOLEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHEKKEJGEGB = 1;

	public const int LOMBIEONGIL = 2;

	public const int JLHBEAPOFIL = 3;

	public const int FKIBLHKONII = 4;

	public const int EFLBKAHDBEI = 5;

	private object GIBNBHGLICC;

	private MGNOKAMHBEC CDLLPPJMNFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HCCDCKNOLEH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(54);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFLAEGEBFHF NOPFNEDFCMP
	{
		get
		{
			if (CDLLPPJMNFA != MGNOKAMHBEC.Grass)
			{
				return null;
			}
			return (FFLAEGEBFHF)GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
			CDLLPPJMNFA = ((value != null) ? MGNOKAMHBEC.Grass : MGNOKAMHBEC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJDBKPMGBJN CDLPOFLEKGF
	{
		get
		{
			if (CDLLPPJMNFA != MGNOKAMHBEC.FullRoom)
			{
				return null;
			}
			return (LJDBKPMGBJN)GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
			CDLLPPJMNFA = ((value != null) ? MGNOKAMHBEC.FullRoom : MGNOKAMHBEC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFFGMNOKIBI KOFMCJNAFIL
	{
		get
		{
			if (CDLLPPJMNFA != MGNOKAMHBEC.Door)
			{
				return null;
			}
			return (IFFGMNOKIBI)GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
			CDLLPPJMNFA = ((value != null) ? MGNOKAMHBEC.Door : MGNOKAMHBEC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HANNAPEEPKO EEDLFGEFBID
	{
		get
		{
			if (CDLLPPJMNFA != MGNOKAMHBEC.DynCover)
			{
				return null;
			}
			return (HANNAPEEPKO)GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
			CDLLPPJMNFA = ((value != null) ? MGNOKAMHBEC.DynCover : MGNOKAMHBEC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBNKKJBIDDI MLFAJAPNCIG
	{
		get
		{
			if (CDLLPPJMNFA != MGNOKAMHBEC.Floor)
			{
				return null;
			}
			return (EBNKKJBIDDI)GIBNBHGLICC;
		}
		set
		{
			GIBNBHGLICC = value;
			CDLLPPJMNFA = ((value != null) ? MGNOKAMHBEC.Floor : MGNOKAMHBEC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGNOKAMHBEC AEALHBNDCJL => CDLLPPJMNFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCCDCKNOLEH()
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
	public HCCDCKNOLEH Clone()
	{
		return new HCCDCKNOLEH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCCDCKNOLEH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CDLLPPJMNFA == MGNOKAMHBEC.Grass)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOPFNEDFCMP);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.FullRoom)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDLPOFLEKGF);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.Door)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOFMCJNAFIL);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.DynCover)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEDLFGEFBID);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.Floor)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MLFAJAPNCIG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			case 10u:
			{
				FFLAEGEBFHF fFLAEGEBFHF = new FFLAEGEBFHF();
				if (CDLLPPJMNFA == MGNOKAMHBEC.Grass)
				{
					fFLAEGEBFHF.MergeFrom(NOPFNEDFCMP);
				}
				NJLELAOLJLP.ReadMessage(fFLAEGEBFHF);
				NOPFNEDFCMP = fFLAEGEBFHF;
				break;
			}
			case 18u:
			{
				LJDBKPMGBJN lJDBKPMGBJN = new LJDBKPMGBJN();
				if (CDLLPPJMNFA == MGNOKAMHBEC.FullRoom)
				{
					lJDBKPMGBJN.MergeFrom(CDLPOFLEKGF);
				}
				NJLELAOLJLP.ReadMessage(lJDBKPMGBJN);
				CDLPOFLEKGF = lJDBKPMGBJN;
				break;
			}
			case 26u:
			{
				IFFGMNOKIBI iFFGMNOKIBI = new IFFGMNOKIBI();
				if (CDLLPPJMNFA == MGNOKAMHBEC.Door)
				{
					iFFGMNOKIBI.MergeFrom(KOFMCJNAFIL);
				}
				NJLELAOLJLP.ReadMessage(iFFGMNOKIBI);
				KOFMCJNAFIL = iFFGMNOKIBI;
				break;
			}
			case 34u:
			{
				HANNAPEEPKO hANNAPEEPKO = new HANNAPEEPKO();
				if (CDLLPPJMNFA == MGNOKAMHBEC.DynCover)
				{
					hANNAPEEPKO.MergeFrom(EEDLFGEFBID);
				}
				NJLELAOLJLP.ReadMessage(hANNAPEEPKO);
				EEDLFGEFBID = hANNAPEEPKO;
				break;
			}
			case 42u:
			{
				EBNKKJBIDDI eBNKKJBIDDI = new EBNKKJBIDDI();
				if (CDLLPPJMNFA == MGNOKAMHBEC.Floor)
				{
					eBNKKJBIDDI.MergeFrom(MLFAJAPNCIG);
				}
				NJLELAOLJLP.ReadMessage(eBNKKJBIDDI);
				MLFAJAPNCIG = eBNKKJBIDDI;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HCCDCKNOLEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NOPFNEDFCMP, FAGMGGJEEDO.NOPFNEDFCMP))
		{
			return false;
		}
		if (!object.Equals(CDLPOFLEKGF, FAGMGGJEEDO.CDLPOFLEKGF))
		{
			return false;
		}
		if (!object.Equals(KOFMCJNAFIL, FAGMGGJEEDO.KOFMCJNAFIL))
		{
			return false;
		}
		if (!object.Equals(EEDLFGEFBID, FAGMGGJEEDO.EEDLFGEFBID))
		{
			return false;
		}
		if (!object.Equals(MLFAJAPNCIG, FAGMGGJEEDO.MLFAJAPNCIG))
		{
			return false;
		}
		if (AEALHBNDCJL != FAGMGGJEEDO.AEALHBNDCJL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HCCDCKNOLEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.AEALHBNDCJL)
		{
		case MGNOKAMHBEC.Grass:
			if (NOPFNEDFCMP == null)
			{
				NOPFNEDFCMP = new FFLAEGEBFHF();
			}
			NOPFNEDFCMP.MergeFrom(FAGMGGJEEDO.NOPFNEDFCMP);
			break;
		case MGNOKAMHBEC.FullRoom:
			if (CDLPOFLEKGF == null)
			{
				CDLPOFLEKGF = new LJDBKPMGBJN();
			}
			CDLPOFLEKGF.MergeFrom(FAGMGGJEEDO.CDLPOFLEKGF);
			break;
		case MGNOKAMHBEC.Door:
			if (KOFMCJNAFIL == null)
			{
				KOFMCJNAFIL = new IFFGMNOKIBI();
			}
			KOFMCJNAFIL.MergeFrom(FAGMGGJEEDO.KOFMCJNAFIL);
			break;
		case MGNOKAMHBEC.DynCover:
			if (EEDLFGEFBID == null)
			{
				EEDLFGEFBID = new HANNAPEEPKO();
			}
			EEDLFGEFBID.MergeFrom(FAGMGGJEEDO.EEDLFGEFBID);
			break;
		case MGNOKAMHBEC.Floor:
			if (MLFAJAPNCIG == null)
			{
				MLFAJAPNCIG = new EBNKKJBIDDI();
			}
			MLFAJAPNCIG.MergeFrom(FAGMGGJEEDO.MLFAJAPNCIG);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CDLLPPJMNFA == MGNOKAMHBEC.Grass)
		{
			num ^= NOPFNEDFCMP.GetHashCode();
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.FullRoom)
		{
			num ^= CDLPOFLEKGF.GetHashCode();
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.Door)
		{
			num ^= KOFMCJNAFIL.GetHashCode();
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.DynCover)
		{
			num ^= EEDLFGEFBID.GetHashCode();
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.Floor)
		{
			num ^= MLFAJAPNCIG.GetHashCode();
		}
		num ^= (int)CDLLPPJMNFA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public HCCDCKNOLEH(HCCDCKNOLEH FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.AEALHBNDCJL)
		{
		case MGNOKAMHBEC.Grass:
			NOPFNEDFCMP = FAGMGGJEEDO.NOPFNEDFCMP.Clone();
			break;
		case MGNOKAMHBEC.FullRoom:
			CDLPOFLEKGF = FAGMGGJEEDO.CDLPOFLEKGF.Clone();
			break;
		case MGNOKAMHBEC.Door:
			KOFMCJNAFIL = FAGMGGJEEDO.KOFMCJNAFIL.Clone();
			break;
		case MGNOKAMHBEC.DynCover:
			EEDLFGEFBID = FAGMGGJEEDO.EEDLFGEFBID.Clone();
			break;
		case MGNOKAMHBEC.Floor:
			MLFAJAPNCIG = FAGMGGJEEDO.MLFAJAPNCIG.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void HOIKJGHADEJ()
	{
		CDLLPPJMNFA = MGNOKAMHBEC.None;
		GIBNBHGLICC = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CDLLPPJMNFA == MGNOKAMHBEC.Grass)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NOPFNEDFCMP);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.FullRoom)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CDLPOFLEKGF);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.Door)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KOFMCJNAFIL);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.DynCover)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(EEDLFGEFBID);
		}
		if (CDLLPPJMNFA == MGNOKAMHBEC.Floor)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MLFAJAPNCIG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
