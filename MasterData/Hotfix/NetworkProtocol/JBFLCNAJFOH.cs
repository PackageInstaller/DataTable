using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JBFLCNAJFOH : IMessage<JBFLCNAJFOH>, IMessage, IEquatable<JBFLCNAJFOH>, IDeepCloneable<JBFLCNAJFOH>, IBufferMessage
{
	public enum OHPAGKHNFCL
	{
		None = 0,
		MandatoryTurnRole = 100,
		RoundInfo = 101,
		BossAITimeline = 102,
		BossAIData = 103,
		RoundLimitRemaining = 104,
		AchievementState = 105,
		DelaySkillState = 106,
		LineGenerationState = 107,
		AiStrategyInfo = 108
	}

	private static readonly MessageParser<JBFLCNAJFOH> MMNJJHHIGGP = new MessageParser<JBFLCNAJFOH>(() => new JBFLCNAJFOH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DPBGGLFLLOI = 100;

	public const int ODOKLNJDOMN = 101;

	public const int COPFDMDECKP = 102;

	public const int FIOGHANGBBK = 103;

	public const int AGHLLFIFEHA = 104;

	public const int IPEMAPNMOIP = 105;

	public const int IOFDFCFHPIM = 106;

	public const int CGFLMDBDPOJ = 107;

	public const int DBJNNNACEJA = 108;

	private object IFGEKNPHOLG;

	private OHPAGKHNFCL NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JBFLCNAJFOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEBJOJHMGPJ OKKOBIGLBFL
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.MandatoryTurnRole)
			{
				return null;
			}
			return (PEBJOJHMGPJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.MandatoryTurnRole : OHPAGKHNFCL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEKHDHMPLHP EMJLFHOMIFE
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.RoundInfo)
			{
				return null;
			}
			return (IEKHDHMPLHP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.RoundInfo : OHPAGKHNFCL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIDDKICFGBB CKCNPMCNHDH
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.BossAITimeline)
			{
				return null;
			}
			return (AIDDKICFGBB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.BossAITimeline : OHPAGKHNFCL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LNJKDHNGOAE AIEHKKJEKEH
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.BossAIData)
			{
				return null;
			}
			return (LNJKDHNGOAE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.BossAIData : OHPAGKHNFCL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NHMELMGLPEA KGHBGPBBENL
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.RoundLimitRemaining)
			{
				return null;
			}
			return (NHMELMGLPEA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.RoundLimitRemaining : OHPAGKHNFCL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OKIBBNOBNBB KJLGBBIBNEC
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.AchievementState)
			{
				return null;
			}
			return (OKIBBNOBNBB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.AchievementState : OHPAGKHNFCL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOPCBAFCPHG JEKNJDPPHDG
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.DelaySkillState)
			{
				return null;
			}
			return (DOPCBAFCPHG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.DelaySkillState : OHPAGKHNFCL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNGJHCFFDNH MGCCJJDNCEI
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.LineGenerationState)
			{
				return null;
			}
			return (MNGJHCFFDNH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.LineGenerationState : OHPAGKHNFCL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKKPIPELHJE AMPECMIIJOK
	{
		get
		{
			if (NFMKFPDAPIK != OHPAGKHNFCL.AiStrategyInfo)
			{
				return null;
			}
			return (MKKPIPELHJE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OHPAGKHNFCL.AiStrategyInfo : OHPAGKHNFCL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHPAGKHNFCL BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBFLCNAJFOH(JBFLCNAJFOH FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case OHPAGKHNFCL.MandatoryTurnRole:
			OKKOBIGLBFL = FAGMGGJEEDO.OKKOBIGLBFL.Clone();
			break;
		case OHPAGKHNFCL.RoundInfo:
			EMJLFHOMIFE = FAGMGGJEEDO.EMJLFHOMIFE.Clone();
			break;
		case OHPAGKHNFCL.BossAITimeline:
			CKCNPMCNHDH = FAGMGGJEEDO.CKCNPMCNHDH.Clone();
			break;
		case OHPAGKHNFCL.BossAIData:
			AIEHKKJEKEH = FAGMGGJEEDO.AIEHKKJEKEH.Clone();
			break;
		case OHPAGKHNFCL.RoundLimitRemaining:
			KGHBGPBBENL = FAGMGGJEEDO.KGHBGPBBENL.Clone();
			break;
		case OHPAGKHNFCL.AchievementState:
			KJLGBBIBNEC = FAGMGGJEEDO.KJLGBBIBNEC.Clone();
			break;
		case OHPAGKHNFCL.DelaySkillState:
			JEKNJDPPHDG = FAGMGGJEEDO.JEKNJDPPHDG.Clone();
			break;
		case OHPAGKHNFCL.LineGenerationState:
			MGCCJJDNCEI = FAGMGGJEEDO.MGCCJJDNCEI.Clone();
			break;
		case OHPAGKHNFCL.AiStrategyInfo:
			AMPECMIIJOK = FAGMGGJEEDO.AMPECMIIJOK.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBFLCNAJFOH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JBFLCNAJFOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(OKKOBIGLBFL, FAGMGGJEEDO.OKKOBIGLBFL))
		{
			return false;
		}
		if (!object.Equals(EMJLFHOMIFE, FAGMGGJEEDO.EMJLFHOMIFE))
		{
			return false;
		}
		if (!object.Equals(CKCNPMCNHDH, FAGMGGJEEDO.CKCNPMCNHDH))
		{
			return false;
		}
		if (!object.Equals(AIEHKKJEKEH, FAGMGGJEEDO.AIEHKKJEKEH))
		{
			return false;
		}
		if (!object.Equals(KGHBGPBBENL, FAGMGGJEEDO.KGHBGPBBENL))
		{
			return false;
		}
		if (!object.Equals(KJLGBBIBNEC, FAGMGGJEEDO.KJLGBBIBNEC))
		{
			return false;
		}
		if (!object.Equals(JEKNJDPPHDG, FAGMGGJEEDO.JEKNJDPPHDG))
		{
			return false;
		}
		if (!object.Equals(MGCCJJDNCEI, FAGMGGJEEDO.MGCCJJDNCEI))
		{
			return false;
		}
		if (!object.Equals(AMPECMIIJOK, FAGMGGJEEDO.AMPECMIIJOK))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = OHPAGKHNFCL.None;
		IFGEKNPHOLG = null;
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
			case 802u:
			{
				PEBJOJHMGPJ pEBJOJHMGPJ = new PEBJOJHMGPJ();
				if (NFMKFPDAPIK == OHPAGKHNFCL.MandatoryTurnRole)
				{
					pEBJOJHMGPJ.MergeFrom(OKKOBIGLBFL);
				}
				NJLELAOLJLP.ReadMessage(pEBJOJHMGPJ);
				OKKOBIGLBFL = pEBJOJHMGPJ;
				break;
			}
			case 810u:
			{
				IEKHDHMPLHP iEKHDHMPLHP = new IEKHDHMPLHP();
				if (NFMKFPDAPIK == OHPAGKHNFCL.RoundInfo)
				{
					iEKHDHMPLHP.MergeFrom(EMJLFHOMIFE);
				}
				NJLELAOLJLP.ReadMessage(iEKHDHMPLHP);
				EMJLFHOMIFE = iEKHDHMPLHP;
				break;
			}
			case 818u:
			{
				AIDDKICFGBB aIDDKICFGBB = new AIDDKICFGBB();
				if (NFMKFPDAPIK == OHPAGKHNFCL.BossAITimeline)
				{
					aIDDKICFGBB.MergeFrom(CKCNPMCNHDH);
				}
				NJLELAOLJLP.ReadMessage(aIDDKICFGBB);
				CKCNPMCNHDH = aIDDKICFGBB;
				break;
			}
			case 826u:
			{
				LNJKDHNGOAE lNJKDHNGOAE = new LNJKDHNGOAE();
				if (NFMKFPDAPIK == OHPAGKHNFCL.BossAIData)
				{
					lNJKDHNGOAE.MergeFrom(AIEHKKJEKEH);
				}
				NJLELAOLJLP.ReadMessage(lNJKDHNGOAE);
				AIEHKKJEKEH = lNJKDHNGOAE;
				break;
			}
			case 834u:
			{
				NHMELMGLPEA nHMELMGLPEA = new NHMELMGLPEA();
				if (NFMKFPDAPIK == OHPAGKHNFCL.RoundLimitRemaining)
				{
					nHMELMGLPEA.MergeFrom(KGHBGPBBENL);
				}
				NJLELAOLJLP.ReadMessage(nHMELMGLPEA);
				KGHBGPBBENL = nHMELMGLPEA;
				break;
			}
			case 842u:
			{
				OKIBBNOBNBB oKIBBNOBNBB = new OKIBBNOBNBB();
				if (NFMKFPDAPIK == OHPAGKHNFCL.AchievementState)
				{
					oKIBBNOBNBB.MergeFrom(KJLGBBIBNEC);
				}
				NJLELAOLJLP.ReadMessage(oKIBBNOBNBB);
				KJLGBBIBNEC = oKIBBNOBNBB;
				break;
			}
			case 850u:
			{
				DOPCBAFCPHG dOPCBAFCPHG = new DOPCBAFCPHG();
				if (NFMKFPDAPIK == OHPAGKHNFCL.DelaySkillState)
				{
					dOPCBAFCPHG.MergeFrom(JEKNJDPPHDG);
				}
				NJLELAOLJLP.ReadMessage(dOPCBAFCPHG);
				JEKNJDPPHDG = dOPCBAFCPHG;
				break;
			}
			case 858u:
			{
				MNGJHCFFDNH mNGJHCFFDNH = new MNGJHCFFDNH();
				if (NFMKFPDAPIK == OHPAGKHNFCL.LineGenerationState)
				{
					mNGJHCFFDNH.MergeFrom(MGCCJJDNCEI);
				}
				NJLELAOLJLP.ReadMessage(mNGJHCFFDNH);
				MGCCJJDNCEI = mNGJHCFFDNH;
				break;
			}
			case 866u:
			{
				MKKPIPELHJE mKKPIPELHJE = new MKKPIPELHJE();
				if (NFMKFPDAPIK == OHPAGKHNFCL.AiStrategyInfo)
				{
					mKKPIPELHJE.MergeFrom(AMPECMIIJOK);
				}
				NJLELAOLJLP.ReadMessage(mKKPIPELHJE);
				AMPECMIIJOK = mKKPIPELHJE;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFMKFPDAPIK == OHPAGKHNFCL.MandatoryTurnRole)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(OKKOBIGLBFL);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.RoundInfo)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(EMJLFHOMIFE);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.BossAITimeline)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(CKCNPMCNHDH);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.BossAIData)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(AIEHKKJEKEH);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.RoundLimitRemaining)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(KGHBGPBBENL);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.AchievementState)
		{
			PIDKCNDGKEF.WriteRawTag(202, 6);
			PIDKCNDGKEF.WriteMessage(KJLGBBIBNEC);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.DelaySkillState)
		{
			PIDKCNDGKEF.WriteRawTag(210, 6);
			PIDKCNDGKEF.WriteMessage(JEKNJDPPHDG);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.LineGenerationState)
		{
			PIDKCNDGKEF.WriteRawTag(218, 6);
			PIDKCNDGKEF.WriteMessage(MGCCJJDNCEI);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.AiStrategyInfo)
		{
			PIDKCNDGKEF.WriteRawTag(226, 6);
			PIDKCNDGKEF.WriteMessage(AMPECMIIJOK);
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
		if (NFMKFPDAPIK == OHPAGKHNFCL.MandatoryTurnRole)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OKKOBIGLBFL);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.RoundInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EMJLFHOMIFE);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.BossAITimeline)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CKCNPMCNHDH);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.BossAIData)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AIEHKKJEKEH);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.RoundLimitRemaining)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KGHBGPBBENL);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.AchievementState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KJLGBBIBNEC);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.DelaySkillState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JEKNJDPPHDG);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.LineGenerationState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MGCCJJDNCEI);
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.AiStrategyInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AMPECMIIJOK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBFLCNAJFOH Clone()
	{
		return new JBFLCNAJFOH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFMKFPDAPIK == OHPAGKHNFCL.MandatoryTurnRole)
		{
			num ^= OKKOBIGLBFL.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.RoundInfo)
		{
			num ^= EMJLFHOMIFE.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.BossAITimeline)
		{
			num ^= CKCNPMCNHDH.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.BossAIData)
		{
			num ^= AIEHKKJEKEH.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.RoundLimitRemaining)
		{
			num ^= KGHBGPBBENL.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.AchievementState)
		{
			num ^= KJLGBBIBNEC.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.DelaySkillState)
		{
			num ^= JEKNJDPPHDG.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.LineGenerationState)
		{
			num ^= MGCCJJDNCEI.GetHashCode();
		}
		if (NFMKFPDAPIK == OHPAGKHNFCL.AiStrategyInfo)
		{
			num ^= AMPECMIIJOK.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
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
	public JBFLCNAJFOH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JBFLCNAJFOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case OHPAGKHNFCL.MandatoryTurnRole:
			if (OKKOBIGLBFL == null)
			{
				OKKOBIGLBFL = new PEBJOJHMGPJ();
			}
			OKKOBIGLBFL.MergeFrom(FAGMGGJEEDO.OKKOBIGLBFL);
			break;
		case OHPAGKHNFCL.RoundInfo:
			if (EMJLFHOMIFE == null)
			{
				EMJLFHOMIFE = new IEKHDHMPLHP();
			}
			EMJLFHOMIFE.MergeFrom(FAGMGGJEEDO.EMJLFHOMIFE);
			break;
		case OHPAGKHNFCL.BossAITimeline:
			if (CKCNPMCNHDH == null)
			{
				CKCNPMCNHDH = new AIDDKICFGBB();
			}
			CKCNPMCNHDH.MergeFrom(FAGMGGJEEDO.CKCNPMCNHDH);
			break;
		case OHPAGKHNFCL.BossAIData:
			if (AIEHKKJEKEH == null)
			{
				AIEHKKJEKEH = new LNJKDHNGOAE();
			}
			AIEHKKJEKEH.MergeFrom(FAGMGGJEEDO.AIEHKKJEKEH);
			break;
		case OHPAGKHNFCL.RoundLimitRemaining:
			if (KGHBGPBBENL == null)
			{
				KGHBGPBBENL = new NHMELMGLPEA();
			}
			KGHBGPBBENL.MergeFrom(FAGMGGJEEDO.KGHBGPBBENL);
			break;
		case OHPAGKHNFCL.AchievementState:
			if (KJLGBBIBNEC == null)
			{
				KJLGBBIBNEC = new OKIBBNOBNBB();
			}
			KJLGBBIBNEC.MergeFrom(FAGMGGJEEDO.KJLGBBIBNEC);
			break;
		case OHPAGKHNFCL.DelaySkillState:
			if (JEKNJDPPHDG == null)
			{
				JEKNJDPPHDG = new DOPCBAFCPHG();
			}
			JEKNJDPPHDG.MergeFrom(FAGMGGJEEDO.JEKNJDPPHDG);
			break;
		case OHPAGKHNFCL.LineGenerationState:
			if (MGCCJJDNCEI == null)
			{
				MGCCJJDNCEI = new MNGJHCFFDNH();
			}
			MGCCJJDNCEI.MergeFrom(FAGMGGJEEDO.MGCCJJDNCEI);
			break;
		case OHPAGKHNFCL.AiStrategyInfo:
			if (AMPECMIIJOK == null)
			{
				AMPECMIIJOK = new MKKPIPELHJE();
			}
			AMPECMIIJOK.MergeFrom(FAGMGGJEEDO.AMPECMIIJOK);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
