using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NKOEEBKFJNI : IMessage<NKOEEBKFJNI>, IMessage, IEquatable<NKOEEBKFJNI>, IDeepCloneable<NKOEEBKFJNI>, IBufferMessage
{
	public enum JMIAEKJCJBI
	{
		None,
		StagePreparation,
		StageDeployment,
		StageInBattle,
		StageSettlement
	}

	private static readonly MessageParser<NKOEEBKFJNI> MMNJJHHIGGP = new MessageParser<NKOEEBKFJNI>(() => new NKOEEBKFJNI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EEFFECCHHEB = 1;

	public const int FDFJPEJLPOO = 2;

	public const int GAIHJAGKEAI = 3;

	public const int KOPKCDFPMNI = 4;

	private object MCFCNFNPLLM;

	private JMIAEKJCJBI IANGBFJCAIH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKOEEBKFJNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBFNANBHEOA FPGOJHDNEIK
	{
		get
		{
			if (IANGBFJCAIH != JMIAEKJCJBI.StagePreparation)
			{
				return null;
			}
			return (PBFNANBHEOA)MCFCNFNPLLM;
		}
		set
		{
			MCFCNFNPLLM = value;
			IANGBFJCAIH = ((value != null) ? JMIAEKJCJBI.StagePreparation : JMIAEKJCJBI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEDPFLCFPHB KAGICEFEBOO
	{
		get
		{
			if (IANGBFJCAIH != JMIAEKJCJBI.StageDeployment)
			{
				return null;
			}
			return (OEDPFLCFPHB)MCFCNFNPLLM;
		}
		set
		{
			MCFCNFNPLLM = value;
			IANGBFJCAIH = ((value != null) ? JMIAEKJCJBI.StageDeployment : JMIAEKJCJBI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PAKAMKNBBDJ CKKALJIGPOE
	{
		get
		{
			if (IANGBFJCAIH != JMIAEKJCJBI.StageInBattle)
			{
				return null;
			}
			return (PAKAMKNBBDJ)MCFCNFNPLLM;
		}
		set
		{
			MCFCNFNPLLM = value;
			IANGBFJCAIH = ((value != null) ? JMIAEKJCJBI.StageInBattle : JMIAEKJCJBI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EJHKKAEBLPL CFLAIJOMBHL
	{
		get
		{
			if (IANGBFJCAIH != JMIAEKJCJBI.StageSettlement)
			{
				return null;
			}
			return (EJHKKAEBLPL)MCFCNFNPLLM;
		}
		set
		{
			MCFCNFNPLLM = value;
			IANGBFJCAIH = ((value != null) ? JMIAEKJCJBI.StageSettlement : JMIAEKJCJBI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMIAEKJCJBI LBOIFADGOIA => IANGBFJCAIH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKOEEBKFJNI(NKOEEBKFJNI FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.LBOIFADGOIA)
		{
		case JMIAEKJCJBI.StagePreparation:
			FPGOJHDNEIK = FAGMGGJEEDO.FPGOJHDNEIK.Clone();
			break;
		case JMIAEKJCJBI.StageDeployment:
			KAGICEFEBOO = FAGMGGJEEDO.KAGICEFEBOO.Clone();
			break;
		case JMIAEKJCJBI.StageInBattle:
			CKKALJIGPOE = FAGMGGJEEDO.CKKALJIGPOE.Clone();
			break;
		case JMIAEKJCJBI.StageSettlement:
			CFLAIJOMBHL = FAGMGGJEEDO.CFLAIJOMBHL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKOEEBKFJNI()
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
			{
				PBFNANBHEOA pBFNANBHEOA = new PBFNANBHEOA();
				if (IANGBFJCAIH == JMIAEKJCJBI.StagePreparation)
				{
					pBFNANBHEOA.MergeFrom(FPGOJHDNEIK);
				}
				NJLELAOLJLP.ReadMessage(pBFNANBHEOA);
				FPGOJHDNEIK = pBFNANBHEOA;
				break;
			}
			case 18u:
			{
				OEDPFLCFPHB oEDPFLCFPHB = new OEDPFLCFPHB();
				if (IANGBFJCAIH == JMIAEKJCJBI.StageDeployment)
				{
					oEDPFLCFPHB.MergeFrom(KAGICEFEBOO);
				}
				NJLELAOLJLP.ReadMessage(oEDPFLCFPHB);
				KAGICEFEBOO = oEDPFLCFPHB;
				break;
			}
			case 26u:
			{
				PAKAMKNBBDJ pAKAMKNBBDJ = new PAKAMKNBBDJ();
				if (IANGBFJCAIH == JMIAEKJCJBI.StageInBattle)
				{
					pAKAMKNBBDJ.MergeFrom(CKKALJIGPOE);
				}
				NJLELAOLJLP.ReadMessage(pAKAMKNBBDJ);
				CKKALJIGPOE = pAKAMKNBBDJ;
				break;
			}
			case 34u:
			{
				EJHKKAEBLPL eJHKKAEBLPL = new EJHKKAEBLPL();
				if (IANGBFJCAIH == JMIAEKJCJBI.StageSettlement)
				{
					eJHKKAEBLPL.MergeFrom(CFLAIJOMBHL);
				}
				NJLELAOLJLP.ReadMessage(eJHKKAEBLPL);
				CFLAIJOMBHL = eJHKKAEBLPL;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NKOEEBKFJNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.LBOIFADGOIA)
		{
		case JMIAEKJCJBI.StagePreparation:
			if (FPGOJHDNEIK == null)
			{
				FPGOJHDNEIK = new PBFNANBHEOA();
			}
			FPGOJHDNEIK.MergeFrom(FAGMGGJEEDO.FPGOJHDNEIK);
			break;
		case JMIAEKJCJBI.StageDeployment:
			if (KAGICEFEBOO == null)
			{
				KAGICEFEBOO = new OEDPFLCFPHB();
			}
			KAGICEFEBOO.MergeFrom(FAGMGGJEEDO.KAGICEFEBOO);
			break;
		case JMIAEKJCJBI.StageInBattle:
			if (CKKALJIGPOE == null)
			{
				CKKALJIGPOE = new PAKAMKNBBDJ();
			}
			CKKALJIGPOE.MergeFrom(FAGMGGJEEDO.CKKALJIGPOE);
			break;
		case JMIAEKJCJBI.StageSettlement:
			if (CFLAIJOMBHL == null)
			{
				CFLAIJOMBHL = new EJHKKAEBLPL();
			}
			CFLAIJOMBHL.MergeFrom(FAGMGGJEEDO.CFLAIJOMBHL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IANGBFJCAIH == JMIAEKJCJBI.StagePreparation)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FPGOJHDNEIK);
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageDeployment)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KAGICEFEBOO);
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageInBattle)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CKKALJIGPOE);
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageSettlement)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CFLAIJOMBHL);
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
		return Equals(FAGMGGJEEDO as NKOEEBKFJNI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKOEEBKFJNI Clone()
	{
		return new NKOEEBKFJNI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NKOEEBKFJNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FPGOJHDNEIK, FAGMGGJEEDO.FPGOJHDNEIK))
		{
			return false;
		}
		if (!object.Equals(KAGICEFEBOO, FAGMGGJEEDO.KAGICEFEBOO))
		{
			return false;
		}
		if (!object.Equals(CKKALJIGPOE, FAGMGGJEEDO.CKKALJIGPOE))
		{
			return false;
		}
		if (!object.Equals(CFLAIJOMBHL, FAGMGGJEEDO.CFLAIJOMBHL))
		{
			return false;
		}
		if (LBOIFADGOIA != FAGMGGJEEDO.LBOIFADGOIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void GCFMPHEDEHP()
	{
		IANGBFJCAIH = JMIAEKJCJBI.None;
		MCFCNFNPLLM = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IANGBFJCAIH == JMIAEKJCJBI.StagePreparation)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FPGOJHDNEIK);
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageDeployment)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KAGICEFEBOO);
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageInBattle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKKALJIGPOE);
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageSettlement)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CFLAIJOMBHL);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (IANGBFJCAIH == JMIAEKJCJBI.StagePreparation)
		{
			num ^= FPGOJHDNEIK.GetHashCode();
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageDeployment)
		{
			num ^= KAGICEFEBOO.GetHashCode();
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageInBattle)
		{
			num ^= CKKALJIGPOE.GetHashCode();
		}
		if (IANGBFJCAIH == JMIAEKJCJBI.StageSettlement)
		{
			num ^= CFLAIJOMBHL.GetHashCode();
		}
		num ^= (int)IANGBFJCAIH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
