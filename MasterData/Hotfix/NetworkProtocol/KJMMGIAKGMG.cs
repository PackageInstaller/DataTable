using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KJMMGIAKGMG : IMessage<KJMMGIAKGMG>, IMessage, IEquatable<KJMMGIAKGMG>, IDeepCloneable<KJMMGIAKGMG>, IBufferMessage, DJNHOCIIBMF
{
	public enum GBADGHGELGH
	{
		None = 0,
		CandyCatchData = 3,
		CardFlipData = 4,
		AuditionData = 5,
		DoodleJumpData = 6,
		MotorcycleData = 7,
		ButtGameData = 8,
		IwannaData = 9
	}

	private static readonly MessageParser<KJMMGIAKGMG> MMNJJHHIGGP = new MessageParser<KJMMGIAKGMG>(() => new KJMMGIAKGMG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int KKCODGOKNFC = 2;

	private uint MBCKKJCEDDP;

	public const int CKJDPONBPBP = 3;

	public const int CIGBCEJADIC = 4;

	public const int JOKNKANINMI = 5;

	public const int DIMOEJOOFEK = 6;

	public const int PBNOEEIHKAL = 7;

	public const int HMFBGAFEEAK = 8;

	public const int HCGAKBDANIK = 9;

	private object LOMMLHFDEBO;

	private GBADGHGELGH DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KJMMGIAKGMG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(103);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HGECGHMPGJA
	{
		get
		{
			return MBCKKJCEDDP;
		}
		set
		{
			MBCKKJCEDDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HODKCDNNKCG FIPLAJEDBHI
	{
		get
		{
			if (DGEAHCNOAON != GBADGHGELGH.CandyCatchData)
			{
				return null;
			}
			return (HODKCDNNKCG)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GBADGHGELGH.CandyCatchData : GBADGHGELGH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIJEFKJBKGI EOPPDDPFHHN
	{
		get
		{
			if (DGEAHCNOAON != GBADGHGELGH.CardFlipData)
			{
				return null;
			}
			return (BIJEFKJBKGI)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GBADGHGELGH.CardFlipData : GBADGHGELGH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENEJONPGABA ADNMMIMKBPN
	{
		get
		{
			if (DGEAHCNOAON != GBADGHGELGH.AuditionData)
			{
				return null;
			}
			return (ENEJONPGABA)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GBADGHGELGH.AuditionData : GBADGHGELGH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NADKGKNANCF JOMMEMPMIIO
	{
		get
		{
			if (DGEAHCNOAON != GBADGHGELGH.DoodleJumpData)
			{
				return null;
			}
			return (NADKGKNANCF)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GBADGHGELGH.DoodleJumpData : GBADGHGELGH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBBFEFKBNKJ IDCIIJFKKNA
	{
		get
		{
			if (DGEAHCNOAON != GBADGHGELGH.MotorcycleData)
			{
				return null;
			}
			return (GBBFEFKBNKJ)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GBADGHGELGH.MotorcycleData : GBADGHGELGH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOPHNMLEBBA DMCEFHHALJA
	{
		get
		{
			if (DGEAHCNOAON != GBADGHGELGH.ButtGameData)
			{
				return null;
			}
			return (KOPHNMLEBBA)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GBADGHGELGH.ButtGameData : GBADGHGELGH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIAHKIGFFHI MJFIOCHAODO
	{
		get
		{
			if (DGEAHCNOAON != GBADGHGELGH.IwannaData)
			{
				return null;
			}
			return (PIAHKIGFFHI)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? GBADGHGELGH.IwannaData : GBADGHGELGH.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBADGHGELGH MHGAGAFGKIJ => DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJMMGIAKGMG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGECGHMPGJA);
		}
		if (DGEAHCNOAON == GBADGHGELGH.CandyCatchData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FIPLAJEDBHI);
		}
		if (DGEAHCNOAON == GBADGHGELGH.CardFlipData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOPPDDPFHHN);
		}
		if (DGEAHCNOAON == GBADGHGELGH.AuditionData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ADNMMIMKBPN);
		}
		if (DGEAHCNOAON == GBADGHGELGH.DoodleJumpData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JOMMEMPMIIO);
		}
		if (DGEAHCNOAON == GBADGHGELGH.MotorcycleData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IDCIIJFKKNA);
		}
		if (DGEAHCNOAON == GBADGHGELGH.ButtGameData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DMCEFHHALJA);
		}
		if (DGEAHCNOAON == GBADGHGELGH.IwannaData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJFIOCHAODO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (HGECGHMPGJA != 0)
		{
			num ^= HGECGHMPGJA.GetHashCode();
		}
		if (DGEAHCNOAON == GBADGHGELGH.CandyCatchData)
		{
			num ^= FIPLAJEDBHI.GetHashCode();
		}
		if (DGEAHCNOAON == GBADGHGELGH.CardFlipData)
		{
			num ^= EOPPDDPFHHN.GetHashCode();
		}
		if (DGEAHCNOAON == GBADGHGELGH.AuditionData)
		{
			num ^= ADNMMIMKBPN.GetHashCode();
		}
		if (DGEAHCNOAON == GBADGHGELGH.DoodleJumpData)
		{
			num ^= JOMMEMPMIIO.GetHashCode();
		}
		if (DGEAHCNOAON == GBADGHGELGH.MotorcycleData)
		{
			num ^= IDCIIJFKKNA.GetHashCode();
		}
		if (DGEAHCNOAON == GBADGHGELGH.ButtGameData)
		{
			num ^= DMCEFHHALJA.GetHashCode();
		}
		if (DGEAHCNOAON == GBADGHGELGH.IwannaData)
		{
			num ^= MJFIOCHAODO.GetHashCode();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJMMGIAKGMG Clone()
	{
		return new KJMMGIAKGMG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJMMGIAKGMG()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = GBADGHGELGH.None;
		LOMMLHFDEBO = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KJMMGIAKGMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.HGECGHMPGJA != 0)
		{
			HGECGHMPGJA = FAGMGGJEEDO.HGECGHMPGJA;
		}
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case GBADGHGELGH.CandyCatchData:
			if (FIPLAJEDBHI == null)
			{
				FIPLAJEDBHI = new HODKCDNNKCG();
			}
			FIPLAJEDBHI.MergeFrom(FAGMGGJEEDO.FIPLAJEDBHI);
			break;
		case GBADGHGELGH.CardFlipData:
			if (EOPPDDPFHHN == null)
			{
				EOPPDDPFHHN = new BIJEFKJBKGI();
			}
			EOPPDDPFHHN.MergeFrom(FAGMGGJEEDO.EOPPDDPFHHN);
			break;
		case GBADGHGELGH.AuditionData:
			if (ADNMMIMKBPN == null)
			{
				ADNMMIMKBPN = new ENEJONPGABA();
			}
			ADNMMIMKBPN.MergeFrom(FAGMGGJEEDO.ADNMMIMKBPN);
			break;
		case GBADGHGELGH.DoodleJumpData:
			if (JOMMEMPMIIO == null)
			{
				JOMMEMPMIIO = new NADKGKNANCF();
			}
			JOMMEMPMIIO.MergeFrom(FAGMGGJEEDO.JOMMEMPMIIO);
			break;
		case GBADGHGELGH.MotorcycleData:
			if (IDCIIJFKKNA == null)
			{
				IDCIIJFKKNA = new GBBFEFKBNKJ();
			}
			IDCIIJFKKNA.MergeFrom(FAGMGGJEEDO.IDCIIJFKKNA);
			break;
		case GBADGHGELGH.ButtGameData:
			if (DMCEFHHALJA == null)
			{
				DMCEFHHALJA = new KOPHNMLEBBA();
			}
			DMCEFHHALJA.MergeFrom(FAGMGGJEEDO.DMCEFHHALJA);
			break;
		case GBADGHGELGH.IwannaData:
			if (MJFIOCHAODO == null)
			{
				MJFIOCHAODO = new PIAHKIGFFHI();
			}
			MJFIOCHAODO.MergeFrom(FAGMGGJEEDO.MJFIOCHAODO);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGECGHMPGJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
			{
				HODKCDNNKCG hODKCDNNKCG = new HODKCDNNKCG();
				if (DGEAHCNOAON == GBADGHGELGH.CandyCatchData)
				{
					hODKCDNNKCG.MergeFrom(FIPLAJEDBHI);
				}
				NJLELAOLJLP.ReadMessage(hODKCDNNKCG);
				FIPLAJEDBHI = hODKCDNNKCG;
				break;
			}
			case 34u:
			{
				BIJEFKJBKGI bIJEFKJBKGI = new BIJEFKJBKGI();
				if (DGEAHCNOAON == GBADGHGELGH.CardFlipData)
				{
					bIJEFKJBKGI.MergeFrom(EOPPDDPFHHN);
				}
				NJLELAOLJLP.ReadMessage(bIJEFKJBKGI);
				EOPPDDPFHHN = bIJEFKJBKGI;
				break;
			}
			case 42u:
			{
				ENEJONPGABA eNEJONPGABA = new ENEJONPGABA();
				if (DGEAHCNOAON == GBADGHGELGH.AuditionData)
				{
					eNEJONPGABA.MergeFrom(ADNMMIMKBPN);
				}
				NJLELAOLJLP.ReadMessage(eNEJONPGABA);
				ADNMMIMKBPN = eNEJONPGABA;
				break;
			}
			case 50u:
			{
				NADKGKNANCF nADKGKNANCF = new NADKGKNANCF();
				if (DGEAHCNOAON == GBADGHGELGH.DoodleJumpData)
				{
					nADKGKNANCF.MergeFrom(JOMMEMPMIIO);
				}
				NJLELAOLJLP.ReadMessage(nADKGKNANCF);
				JOMMEMPMIIO = nADKGKNANCF;
				break;
			}
			case 58u:
			{
				GBBFEFKBNKJ gBBFEFKBNKJ = new GBBFEFKBNKJ();
				if (DGEAHCNOAON == GBADGHGELGH.MotorcycleData)
				{
					gBBFEFKBNKJ.MergeFrom(IDCIIJFKKNA);
				}
				NJLELAOLJLP.ReadMessage(gBBFEFKBNKJ);
				IDCIIJFKKNA = gBBFEFKBNKJ;
				break;
			}
			case 66u:
			{
				KOPHNMLEBBA kOPHNMLEBBA = new KOPHNMLEBBA();
				if (DGEAHCNOAON == GBADGHGELGH.ButtGameData)
				{
					kOPHNMLEBBA.MergeFrom(DMCEFHHALJA);
				}
				NJLELAOLJLP.ReadMessage(kOPHNMLEBBA);
				DMCEFHHALJA = kOPHNMLEBBA;
				break;
			}
			case 74u:
			{
				PIAHKIGFFHI pIAHKIGFFHI = new PIAHKIGFFHI();
				if (DGEAHCNOAON == GBADGHGELGH.IwannaData)
				{
					pIAHKIGFFHI.MergeFrom(MJFIOCHAODO);
				}
				NJLELAOLJLP.ReadMessage(pIAHKIGFFHI);
				MJFIOCHAODO = pIAHKIGFFHI;
				break;
			}
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23251u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KJMMGIAKGMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (HGECGHMPGJA != FAGMGGJEEDO.HGECGHMPGJA)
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
		if (!object.Equals(ADNMMIMKBPN, FAGMGGJEEDO.ADNMMIMKBPN))
		{
			return false;
		}
		if (!object.Equals(JOMMEMPMIIO, FAGMGGJEEDO.JOMMEMPMIIO))
		{
			return false;
		}
		if (!object.Equals(IDCIIJFKKNA, FAGMGGJEEDO.IDCIIJFKKNA))
		{
			return false;
		}
		if (!object.Equals(DMCEFHHALJA, FAGMGGJEEDO.DMCEFHHALJA))
		{
			return false;
		}
		if (!object.Equals(MJFIOCHAODO, FAGMGGJEEDO.MJFIOCHAODO))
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
	public KJMMGIAKGMG(KJMMGIAKGMG FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MBCKKJCEDDP = FAGMGGJEEDO.MBCKKJCEDDP;
		switch (FAGMGGJEEDO.MHGAGAFGKIJ)
		{
		case GBADGHGELGH.CandyCatchData:
			FIPLAJEDBHI = FAGMGGJEEDO.FIPLAJEDBHI.Clone();
			break;
		case GBADGHGELGH.CardFlipData:
			EOPPDDPFHHN = FAGMGGJEEDO.EOPPDDPFHHN.Clone();
			break;
		case GBADGHGELGH.AuditionData:
			ADNMMIMKBPN = FAGMGGJEEDO.ADNMMIMKBPN.Clone();
			break;
		case GBADGHGELGH.DoodleJumpData:
			JOMMEMPMIIO = FAGMGGJEEDO.JOMMEMPMIIO.Clone();
			break;
		case GBADGHGELGH.MotorcycleData:
			IDCIIJFKKNA = FAGMGGJEEDO.IDCIIJFKKNA.Clone();
			break;
		case GBADGHGELGH.ButtGameData:
			DMCEFHHALJA = FAGMGGJEEDO.DMCEFHHALJA.Clone();
			break;
		case GBADGHGELGH.IwannaData:
			MJFIOCHAODO = FAGMGGJEEDO.MJFIOCHAODO.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGECGHMPGJA);
		}
		if (DGEAHCNOAON == GBADGHGELGH.CandyCatchData)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FIPLAJEDBHI);
		}
		if (DGEAHCNOAON == GBADGHGELGH.CardFlipData)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(EOPPDDPFHHN);
		}
		if (DGEAHCNOAON == GBADGHGELGH.AuditionData)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ADNMMIMKBPN);
		}
		if (DGEAHCNOAON == GBADGHGELGH.DoodleJumpData)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(JOMMEMPMIIO);
		}
		if (DGEAHCNOAON == GBADGHGELGH.MotorcycleData)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(IDCIIJFKKNA);
		}
		if (DGEAHCNOAON == GBADGHGELGH.ButtGameData)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(DMCEFHHALJA);
		}
		if (DGEAHCNOAON == GBADGHGELGH.IwannaData)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MJFIOCHAODO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
