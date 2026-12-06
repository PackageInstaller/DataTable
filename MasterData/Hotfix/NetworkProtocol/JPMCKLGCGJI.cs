using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JPMCKLGCGJI : IMessage<JPMCKLGCGJI>, IMessage, IEquatable<JPMCKLGCGJI>, IDeepCloneable<JPMCKLGCGJI>, IBufferMessage
{
	public enum HABAEPBOPBM
	{
		None = 0,
		EventCutSceneShow = 100,
		EventGuideMask = 101,
		EventGuidePPT = 102,
		EventPlayEnemyTimeline = 103,
		EventNewGunPPTShow = 104,
		EventNewEnemyShow = 105,
		EventStoryStageJump = 106,
		EventLineGeneratorControl = 107,
		EventLineGeneration = 109,
		EventTriggerIgnitionDevice = 110,
		EventPlayInteractiveObject = 111,
		EventSpawnEnemyGroup = 112,
		EventSpawnWarning = 115,
		EventSpawnWarningStop = 116,
		EventStrongHoldLook = 117,
		EventExtraBonusView = 119,
		EventStoryStageAutoFight = 120,
		EventStaticEnemySkillShowEvent = 121,
		EventBattleTacticSkill = 122,
		EventHighLightProperty = 123,
		EventSub2MainSpawnWarning = 124,
		RemoveSpawnWarningByActorId = 125,
		InterruptEvent = 126,
		SubfieldDelaySkillWarning = 127,
		SubfieldEnemySpawnShow = 128,
		SubfieldDelaySkillShow = 129
	}

	private static readonly MessageParser<JPMCKLGCGJI> MMNJJHHIGGP = new MessageParser<JPMCKLGCGJI>(() => new JPMCKLGCGJI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFGHCIIPFNJ = 1;

	private uint LHDAJFJDNGB;

	public const int PJFOJPFPACA = 2;

	private uint CNMFGFIBJJE;

	public const int LEMDFCAFEIO = 100;

	public const int ENAHIOHPLCO = 101;

	public const int LKJJNDOMDLD = 102;

	public const int HKEPEAMFMKL = 103;

	public const int ILAJNHOIOLE = 104;

	public const int MMPHEACMJBH = 105;

	public const int MOJCEKJHHBM = 106;

	public const int AKAHGFMALCB = 107;

	public const int IMOLDMBGLDG = 109;

	public const int EGKHDBPKMAD = 110;

	public const int FJBHGFABPBD = 111;

	public const int PLEPALEDJHK = 112;

	public const int HBCOELOIHAJ = 115;

	public const int GNEPPLJAPPE = 116;

	public const int GHFLKONJAAC = 117;

	public const int FAONBDDLGOI = 119;

	public const int IHNLAPLOAGC = 120;

	public const int CGKNHKEMFMO = 121;

	public const int CMGDLKNDBKD = 122;

	public const int IIKCCGNONGE = 123;

	public const int MJDLJGCCENE = 124;

	public const int AKDOKLPEPEG = 125;

	public const int CKHCCHLELMG = 126;

	public const int AGDHDMGCKFE = 127;

	public const int MACKLLELIDP = 128;

	public const int LEPOJGPMMPP = 129;

	private object IFGEKNPHOLG;

	private HABAEPBOPBM NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JPMCKLGCGJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ECMLJLBICPK.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FDGBMNHFJAL
	{
		get
		{
			return LHDAJFJDNGB;
		}
		set
		{
			LHDAJFJDNGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BNFMIPDHKBK
	{
		get
		{
			return CNMFGFIBJJE;
		}
		set
		{
			CNMFGFIBJJE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDINBJMKMFM ILBPFFIDGOH
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventCutSceneShow)
			{
				return null;
			}
			return (GDINBJMKMFM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventCutSceneShow : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJJLDJDGAAO FNPAPLPLMPK
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventGuideMask)
			{
				return null;
			}
			return (FJJLDJDGAAO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventGuideMask : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALCHGKNLBOJ GOPDONHMOEG
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventGuidePPT)
			{
				return null;
			}
			return (ALCHGKNLBOJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventGuidePPT : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNEOPGHFKKL IOMIPHOBBNB
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventPlayEnemyTimeline)
			{
				return null;
			}
			return (PNEOPGHFKKL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventPlayEnemyTimeline : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDHFKDEEIEN JNFFIGOHHLB
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventNewGunPPTShow)
			{
				return null;
			}
			return (MDHFKDEEIEN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventNewGunPPTShow : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPLKGPBJFCO PBPDLNOBECO
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventNewEnemyShow)
			{
				return null;
			}
			return (JPLKGPBJFCO)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventNewEnemyShow : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHJPFHNAMAG JKFOANAHOCB
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventStoryStageJump)
			{
				return null;
			}
			return (HHJPFHNAMAG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventStoryStageJump : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BDMDKCGDKJN FOHCKKGGHND
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventLineGeneratorControl)
			{
				return null;
			}
			return (BDMDKCGDKJN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventLineGeneratorControl : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHGKIMDFMLJ JJMIMBIMHGI
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventLineGeneration)
			{
				return null;
			}
			return (DHGKIMDFMLJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventLineGeneration : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJMHBFGNMH MOHLBMLIOCK
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventTriggerIgnitionDevice)
			{
				return null;
			}
			return (JBJMHBFGNMH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventTriggerIgnitionDevice : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCJOBKJPFEE JKCLPEDMFJK
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventPlayInteractiveObject)
			{
				return null;
			}
			return (HCJOBKJPFEE)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventPlayInteractiveObject : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIACKOMFEFG ODFDDHOJFIH
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventSpawnEnemyGroup)
			{
				return null;
			}
			return (NIACKOMFEFG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventSpawnEnemyGroup : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJDDKFKPHME CONJCLPJDFE
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventSpawnWarning)
			{
				return null;
			}
			return (IJDDKFKPHME)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventSpawnWarning : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OAFCDFGOPFI GOLEANHCAKL
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventSpawnWarningStop)
			{
				return null;
			}
			return (OAFCDFGOPFI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventSpawnWarningStop : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFCFLBDMHEJ EKNHKHKIPIC
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventStrongHoldLook)
			{
				return null;
			}
			return (FFCFLBDMHEJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventStrongHoldLook : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKHBMHHHIIN FJPOMHFONIJ
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventExtraBonusView)
			{
				return null;
			}
			return (KKHBMHHHIIN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventExtraBonusView : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NNNMOJFELCI MEJJILKPHBF
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventStoryStageAutoFight)
			{
				return null;
			}
			return (NNNMOJFELCI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventStoryStageAutoFight : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNGMJBPNEIF JMLFMJGHAOO
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventStaticEnemySkillShowEvent)
			{
				return null;
			}
			return (FNGMJBPNEIF)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventStaticEnemySkillShowEvent : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCDKNGFJNDC IBEALODPKHL
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventBattleTacticSkill)
			{
				return null;
			}
			return (HCDKNGFJNDC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventBattleTacticSkill : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMNNHBFEPMD CDJPAHDHFHO
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventHighLightProperty)
			{
				return null;
			}
			return (MMNNHBFEPMD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventHighLightProperty : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKFNCLDMCCN JLCLINICOCA
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.EventSub2MainSpawnWarning)
			{
				return null;
			}
			return (AKFNCLDMCCN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.EventSub2MainSpawnWarning : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DECNIGIPLPA NCKPBCOKGMD
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.RemoveSpawnWarningByActorId)
			{
				return null;
			}
			return (DECNIGIPLPA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.RemoveSpawnWarningByActorId : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEHDBDFIOLD DGFMBIPIKJP
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.InterruptEvent)
			{
				return null;
			}
			return (OEHDBDFIOLD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.InterruptEvent : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AMBLDGIAOAI FAJMGDAMHEM
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.SubfieldDelaySkillWarning)
			{
				return null;
			}
			return (AMBLDGIAOAI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.SubfieldDelaySkillWarning : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAJJJJPAIGA EOCBOAHDNHD
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.SubfieldEnemySpawnShow)
			{
				return null;
			}
			return (EAJJJJPAIGA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.SubfieldEnemySpawnShow : HABAEPBOPBM.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IILOCCNPMOA ALFKPBDNOPI
	{
		get
		{
			if (NFMKFPDAPIK != HABAEPBOPBM.SubfieldDelaySkillShow)
			{
				return null;
			}
			return (IILOCCNPMOA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? HABAEPBOPBM.SubfieldDelaySkillShow : HABAEPBOPBM.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HABAEPBOPBM BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = HABAEPBOPBM.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				FDGBMNHFJAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BNFMIPDHKBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 802u:
			{
				GDINBJMKMFM gDINBJMKMFM = new GDINBJMKMFM();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventCutSceneShow)
				{
					gDINBJMKMFM.MergeFrom(ILBPFFIDGOH);
				}
				NJLELAOLJLP.ReadMessage(gDINBJMKMFM);
				ILBPFFIDGOH = gDINBJMKMFM;
				break;
			}
			case 810u:
			{
				FJJLDJDGAAO fJJLDJDGAAO = new FJJLDJDGAAO();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventGuideMask)
				{
					fJJLDJDGAAO.MergeFrom(FNPAPLPLMPK);
				}
				NJLELAOLJLP.ReadMessage(fJJLDJDGAAO);
				FNPAPLPLMPK = fJJLDJDGAAO;
				break;
			}
			case 818u:
			{
				ALCHGKNLBOJ aLCHGKNLBOJ = new ALCHGKNLBOJ();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventGuidePPT)
				{
					aLCHGKNLBOJ.MergeFrom(GOPDONHMOEG);
				}
				NJLELAOLJLP.ReadMessage(aLCHGKNLBOJ);
				GOPDONHMOEG = aLCHGKNLBOJ;
				break;
			}
			case 826u:
			{
				PNEOPGHFKKL pNEOPGHFKKL = new PNEOPGHFKKL();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayEnemyTimeline)
				{
					pNEOPGHFKKL.MergeFrom(IOMIPHOBBNB);
				}
				NJLELAOLJLP.ReadMessage(pNEOPGHFKKL);
				IOMIPHOBBNB = pNEOPGHFKKL;
				break;
			}
			case 834u:
			{
				MDHFKDEEIEN mDHFKDEEIEN = new MDHFKDEEIEN();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventNewGunPPTShow)
				{
					mDHFKDEEIEN.MergeFrom(JNFFIGOHHLB);
				}
				NJLELAOLJLP.ReadMessage(mDHFKDEEIEN);
				JNFFIGOHHLB = mDHFKDEEIEN;
				break;
			}
			case 842u:
			{
				JPLKGPBJFCO jPLKGPBJFCO = new JPLKGPBJFCO();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventNewEnemyShow)
				{
					jPLKGPBJFCO.MergeFrom(PBPDLNOBECO);
				}
				NJLELAOLJLP.ReadMessage(jPLKGPBJFCO);
				PBPDLNOBECO = jPLKGPBJFCO;
				break;
			}
			case 850u:
			{
				HHJPFHNAMAG hHJPFHNAMAG = new HHJPFHNAMAG();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageJump)
				{
					hHJPFHNAMAG.MergeFrom(JKFOANAHOCB);
				}
				NJLELAOLJLP.ReadMessage(hHJPFHNAMAG);
				JKFOANAHOCB = hHJPFHNAMAG;
				break;
			}
			case 858u:
			{
				BDMDKCGDKJN bDMDKCGDKJN = new BDMDKCGDKJN();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneratorControl)
				{
					bDMDKCGDKJN.MergeFrom(FOHCKKGGHND);
				}
				NJLELAOLJLP.ReadMessage(bDMDKCGDKJN);
				FOHCKKGGHND = bDMDKCGDKJN;
				break;
			}
			case 874u:
			{
				DHGKIMDFMLJ dHGKIMDFMLJ = new DHGKIMDFMLJ();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneration)
				{
					dHGKIMDFMLJ.MergeFrom(JJMIMBIMHGI);
				}
				NJLELAOLJLP.ReadMessage(dHGKIMDFMLJ);
				JJMIMBIMHGI = dHGKIMDFMLJ;
				break;
			}
			case 882u:
			{
				JBJMHBFGNMH jBJMHBFGNMH = new JBJMHBFGNMH();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventTriggerIgnitionDevice)
				{
					jBJMHBFGNMH.MergeFrom(MOHLBMLIOCK);
				}
				NJLELAOLJLP.ReadMessage(jBJMHBFGNMH);
				MOHLBMLIOCK = jBJMHBFGNMH;
				break;
			}
			case 890u:
			{
				HCJOBKJPFEE hCJOBKJPFEE = new HCJOBKJPFEE();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayInteractiveObject)
				{
					hCJOBKJPFEE.MergeFrom(JKCLPEDMFJK);
				}
				NJLELAOLJLP.ReadMessage(hCJOBKJPFEE);
				JKCLPEDMFJK = hCJOBKJPFEE;
				break;
			}
			case 898u:
			{
				NIACKOMFEFG nIACKOMFEFG = new NIACKOMFEFG();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnEnemyGroup)
				{
					nIACKOMFEFG.MergeFrom(ODFDDHOJFIH);
				}
				NJLELAOLJLP.ReadMessage(nIACKOMFEFG);
				ODFDDHOJFIH = nIACKOMFEFG;
				break;
			}
			case 922u:
			{
				IJDDKFKPHME iJDDKFKPHME = new IJDDKFKPHME();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarning)
				{
					iJDDKFKPHME.MergeFrom(CONJCLPJDFE);
				}
				NJLELAOLJLP.ReadMessage(iJDDKFKPHME);
				CONJCLPJDFE = iJDDKFKPHME;
				break;
			}
			case 930u:
			{
				OAFCDFGOPFI oAFCDFGOPFI = new OAFCDFGOPFI();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarningStop)
				{
					oAFCDFGOPFI.MergeFrom(GOLEANHCAKL);
				}
				NJLELAOLJLP.ReadMessage(oAFCDFGOPFI);
				GOLEANHCAKL = oAFCDFGOPFI;
				break;
			}
			case 938u:
			{
				FFCFLBDMHEJ fFCFLBDMHEJ = new FFCFLBDMHEJ();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventStrongHoldLook)
				{
					fFCFLBDMHEJ.MergeFrom(EKNHKHKIPIC);
				}
				NJLELAOLJLP.ReadMessage(fFCFLBDMHEJ);
				EKNHKHKIPIC = fFCFLBDMHEJ;
				break;
			}
			case 954u:
			{
				KKHBMHHHIIN kKHBMHHHIIN = new KKHBMHHHIIN();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventExtraBonusView)
				{
					kKHBMHHHIIN.MergeFrom(FJPOMHFONIJ);
				}
				NJLELAOLJLP.ReadMessage(kKHBMHHHIIN);
				FJPOMHFONIJ = kKHBMHHHIIN;
				break;
			}
			case 962u:
			{
				NNNMOJFELCI nNNMOJFELCI = new NNNMOJFELCI();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageAutoFight)
				{
					nNNMOJFELCI.MergeFrom(MEJJILKPHBF);
				}
				NJLELAOLJLP.ReadMessage(nNNMOJFELCI);
				MEJJILKPHBF = nNNMOJFELCI;
				break;
			}
			case 970u:
			{
				FNGMJBPNEIF fNGMJBPNEIF = new FNGMJBPNEIF();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventStaticEnemySkillShowEvent)
				{
					fNGMJBPNEIF.MergeFrom(JMLFMJGHAOO);
				}
				NJLELAOLJLP.ReadMessage(fNGMJBPNEIF);
				JMLFMJGHAOO = fNGMJBPNEIF;
				break;
			}
			case 978u:
			{
				HCDKNGFJNDC hCDKNGFJNDC = new HCDKNGFJNDC();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventBattleTacticSkill)
				{
					hCDKNGFJNDC.MergeFrom(IBEALODPKHL);
				}
				NJLELAOLJLP.ReadMessage(hCDKNGFJNDC);
				IBEALODPKHL = hCDKNGFJNDC;
				break;
			}
			case 986u:
			{
				MMNNHBFEPMD mMNNHBFEPMD = new MMNNHBFEPMD();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventHighLightProperty)
				{
					mMNNHBFEPMD.MergeFrom(CDJPAHDHFHO);
				}
				NJLELAOLJLP.ReadMessage(mMNNHBFEPMD);
				CDJPAHDHFHO = mMNNHBFEPMD;
				break;
			}
			case 994u:
			{
				AKFNCLDMCCN aKFNCLDMCCN = new AKFNCLDMCCN();
				if (NFMKFPDAPIK == HABAEPBOPBM.EventSub2MainSpawnWarning)
				{
					aKFNCLDMCCN.MergeFrom(JLCLINICOCA);
				}
				NJLELAOLJLP.ReadMessage(aKFNCLDMCCN);
				JLCLINICOCA = aKFNCLDMCCN;
				break;
			}
			case 1002u:
			{
				DECNIGIPLPA dECNIGIPLPA = new DECNIGIPLPA();
				if (NFMKFPDAPIK == HABAEPBOPBM.RemoveSpawnWarningByActorId)
				{
					dECNIGIPLPA.MergeFrom(NCKPBCOKGMD);
				}
				NJLELAOLJLP.ReadMessage(dECNIGIPLPA);
				NCKPBCOKGMD = dECNIGIPLPA;
				break;
			}
			case 1010u:
			{
				OEHDBDFIOLD oEHDBDFIOLD = new OEHDBDFIOLD();
				if (NFMKFPDAPIK == HABAEPBOPBM.InterruptEvent)
				{
					oEHDBDFIOLD.MergeFrom(DGFMBIPIKJP);
				}
				NJLELAOLJLP.ReadMessage(oEHDBDFIOLD);
				DGFMBIPIKJP = oEHDBDFIOLD;
				break;
			}
			case 1018u:
			{
				AMBLDGIAOAI aMBLDGIAOAI = new AMBLDGIAOAI();
				if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillWarning)
				{
					aMBLDGIAOAI.MergeFrom(FAJMGDAMHEM);
				}
				NJLELAOLJLP.ReadMessage(aMBLDGIAOAI);
				FAJMGDAMHEM = aMBLDGIAOAI;
				break;
			}
			case 1026u:
			{
				EAJJJJPAIGA eAJJJJPAIGA = new EAJJJJPAIGA();
				if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldEnemySpawnShow)
				{
					eAJJJJPAIGA.MergeFrom(EOCBOAHDNHD);
				}
				NJLELAOLJLP.ReadMessage(eAJJJJPAIGA);
				EOCBOAHDNHD = eAJJJJPAIGA;
				break;
			}
			case 1034u:
			{
				IILOCCNPMOA iILOCCNPMOA = new IILOCCNPMOA();
				if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillShow)
				{
					iILOCCNPMOA.MergeFrom(ALFKPBDNOPI);
				}
				NJLELAOLJLP.ReadMessage(iILOCCNPMOA);
				ALFKPBDNOPI = iILOCCNPMOA;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPMCKLGCGJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FDGBMNHFJAL != FAGMGGJEEDO.FDGBMNHFJAL)
		{
			return false;
		}
		if (BNFMIPDHKBK != FAGMGGJEEDO.BNFMIPDHKBK)
		{
			return false;
		}
		if (!object.Equals(ILBPFFIDGOH, FAGMGGJEEDO.ILBPFFIDGOH))
		{
			return false;
		}
		if (!object.Equals(FNPAPLPLMPK, FAGMGGJEEDO.FNPAPLPLMPK))
		{
			return false;
		}
		if (!object.Equals(GOPDONHMOEG, FAGMGGJEEDO.GOPDONHMOEG))
		{
			return false;
		}
		if (!object.Equals(IOMIPHOBBNB, FAGMGGJEEDO.IOMIPHOBBNB))
		{
			return false;
		}
		if (!object.Equals(JNFFIGOHHLB, FAGMGGJEEDO.JNFFIGOHHLB))
		{
			return false;
		}
		if (!object.Equals(PBPDLNOBECO, FAGMGGJEEDO.PBPDLNOBECO))
		{
			return false;
		}
		if (!object.Equals(JKFOANAHOCB, FAGMGGJEEDO.JKFOANAHOCB))
		{
			return false;
		}
		if (!object.Equals(FOHCKKGGHND, FAGMGGJEEDO.FOHCKKGGHND))
		{
			return false;
		}
		if (!object.Equals(JJMIMBIMHGI, FAGMGGJEEDO.JJMIMBIMHGI))
		{
			return false;
		}
		if (!object.Equals(MOHLBMLIOCK, FAGMGGJEEDO.MOHLBMLIOCK))
		{
			return false;
		}
		if (!object.Equals(JKCLPEDMFJK, FAGMGGJEEDO.JKCLPEDMFJK))
		{
			return false;
		}
		if (!object.Equals(ODFDDHOJFIH, FAGMGGJEEDO.ODFDDHOJFIH))
		{
			return false;
		}
		if (!object.Equals(CONJCLPJDFE, FAGMGGJEEDO.CONJCLPJDFE))
		{
			return false;
		}
		if (!object.Equals(GOLEANHCAKL, FAGMGGJEEDO.GOLEANHCAKL))
		{
			return false;
		}
		if (!object.Equals(EKNHKHKIPIC, FAGMGGJEEDO.EKNHKHKIPIC))
		{
			return false;
		}
		if (!object.Equals(FJPOMHFONIJ, FAGMGGJEEDO.FJPOMHFONIJ))
		{
			return false;
		}
		if (!object.Equals(MEJJILKPHBF, FAGMGGJEEDO.MEJJILKPHBF))
		{
			return false;
		}
		if (!object.Equals(JMLFMJGHAOO, FAGMGGJEEDO.JMLFMJGHAOO))
		{
			return false;
		}
		if (!object.Equals(IBEALODPKHL, FAGMGGJEEDO.IBEALODPKHL))
		{
			return false;
		}
		if (!object.Equals(CDJPAHDHFHO, FAGMGGJEEDO.CDJPAHDHFHO))
		{
			return false;
		}
		if (!object.Equals(JLCLINICOCA, FAGMGGJEEDO.JLCLINICOCA))
		{
			return false;
		}
		if (!object.Equals(NCKPBCOKGMD, FAGMGGJEEDO.NCKPBCOKGMD))
		{
			return false;
		}
		if (!object.Equals(DGFMBIPIKJP, FAGMGGJEEDO.DGFMBIPIKJP))
		{
			return false;
		}
		if (!object.Equals(FAJMGDAMHEM, FAGMGGJEEDO.FAJMGDAMHEM))
		{
			return false;
		}
		if (!object.Equals(EOCBOAHDNHD, FAGMGGJEEDO.EOCBOAHDNHD))
		{
			return false;
		}
		if (!object.Equals(ALFKPBDNOPI, FAGMGGJEEDO.ALFKPBDNOPI))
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
	public JPMCKLGCGJI()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FDGBMNHFJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FDGBMNHFJAL);
		}
		if (BNFMIPDHKBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BNFMIPDHKBK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventCutSceneShow)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(ILBPFFIDGOH);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventGuideMask)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(FNPAPLPLMPK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventGuidePPT)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(GOPDONHMOEG);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayEnemyTimeline)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(IOMIPHOBBNB);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventNewGunPPTShow)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(JNFFIGOHHLB);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventNewEnemyShow)
		{
			PIDKCNDGKEF.WriteRawTag(202, 6);
			PIDKCNDGKEF.WriteMessage(PBPDLNOBECO);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageJump)
		{
			PIDKCNDGKEF.WriteRawTag(210, 6);
			PIDKCNDGKEF.WriteMessage(JKFOANAHOCB);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneratorControl)
		{
			PIDKCNDGKEF.WriteRawTag(218, 6);
			PIDKCNDGKEF.WriteMessage(FOHCKKGGHND);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneration)
		{
			PIDKCNDGKEF.WriteRawTag(234, 6);
			PIDKCNDGKEF.WriteMessage(JJMIMBIMHGI);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventTriggerIgnitionDevice)
		{
			PIDKCNDGKEF.WriteRawTag(242, 6);
			PIDKCNDGKEF.WriteMessage(MOHLBMLIOCK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayInteractiveObject)
		{
			PIDKCNDGKEF.WriteRawTag(250, 6);
			PIDKCNDGKEF.WriteMessage(JKCLPEDMFJK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnEnemyGroup)
		{
			PIDKCNDGKEF.WriteRawTag(130, 7);
			PIDKCNDGKEF.WriteMessage(ODFDDHOJFIH);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarning)
		{
			PIDKCNDGKEF.WriteRawTag(154, 7);
			PIDKCNDGKEF.WriteMessage(CONJCLPJDFE);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarningStop)
		{
			PIDKCNDGKEF.WriteRawTag(162, 7);
			PIDKCNDGKEF.WriteMessage(GOLEANHCAKL);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStrongHoldLook)
		{
			PIDKCNDGKEF.WriteRawTag(170, 7);
			PIDKCNDGKEF.WriteMessage(EKNHKHKIPIC);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventExtraBonusView)
		{
			PIDKCNDGKEF.WriteRawTag(186, 7);
			PIDKCNDGKEF.WriteMessage(FJPOMHFONIJ);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageAutoFight)
		{
			PIDKCNDGKEF.WriteRawTag(194, 7);
			PIDKCNDGKEF.WriteMessage(MEJJILKPHBF);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStaticEnemySkillShowEvent)
		{
			PIDKCNDGKEF.WriteRawTag(202, 7);
			PIDKCNDGKEF.WriteMessage(JMLFMJGHAOO);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventBattleTacticSkill)
		{
			PIDKCNDGKEF.WriteRawTag(210, 7);
			PIDKCNDGKEF.WriteMessage(IBEALODPKHL);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventHighLightProperty)
		{
			PIDKCNDGKEF.WriteRawTag(218, 7);
			PIDKCNDGKEF.WriteMessage(CDJPAHDHFHO);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSub2MainSpawnWarning)
		{
			PIDKCNDGKEF.WriteRawTag(226, 7);
			PIDKCNDGKEF.WriteMessage(JLCLINICOCA);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.RemoveSpawnWarningByActorId)
		{
			PIDKCNDGKEF.WriteRawTag(234, 7);
			PIDKCNDGKEF.WriteMessage(NCKPBCOKGMD);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.InterruptEvent)
		{
			PIDKCNDGKEF.WriteRawTag(242, 7);
			PIDKCNDGKEF.WriteMessage(DGFMBIPIKJP);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillWarning)
		{
			PIDKCNDGKEF.WriteRawTag(250, 7);
			PIDKCNDGKEF.WriteMessage(FAJMGDAMHEM);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldEnemySpawnShow)
		{
			PIDKCNDGKEF.WriteRawTag(130, 8);
			PIDKCNDGKEF.WriteMessage(EOCBOAHDNHD);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillShow)
		{
			PIDKCNDGKEF.WriteRawTag(138, 8);
			PIDKCNDGKEF.WriteMessage(ALFKPBDNOPI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FDGBMNHFJAL != 0)
		{
			num ^= FDGBMNHFJAL.GetHashCode();
		}
		if (BNFMIPDHKBK != 0)
		{
			num ^= BNFMIPDHKBK.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventCutSceneShow)
		{
			num ^= ILBPFFIDGOH.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventGuideMask)
		{
			num ^= FNPAPLPLMPK.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventGuidePPT)
		{
			num ^= GOPDONHMOEG.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayEnemyTimeline)
		{
			num ^= IOMIPHOBBNB.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventNewGunPPTShow)
		{
			num ^= JNFFIGOHHLB.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventNewEnemyShow)
		{
			num ^= PBPDLNOBECO.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageJump)
		{
			num ^= JKFOANAHOCB.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneratorControl)
		{
			num ^= FOHCKKGGHND.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneration)
		{
			num ^= JJMIMBIMHGI.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventTriggerIgnitionDevice)
		{
			num ^= MOHLBMLIOCK.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayInteractiveObject)
		{
			num ^= JKCLPEDMFJK.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnEnemyGroup)
		{
			num ^= ODFDDHOJFIH.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarning)
		{
			num ^= CONJCLPJDFE.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarningStop)
		{
			num ^= GOLEANHCAKL.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStrongHoldLook)
		{
			num ^= EKNHKHKIPIC.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventExtraBonusView)
		{
			num ^= FJPOMHFONIJ.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageAutoFight)
		{
			num ^= MEJJILKPHBF.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStaticEnemySkillShowEvent)
		{
			num ^= JMLFMJGHAOO.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventBattleTacticSkill)
		{
			num ^= IBEALODPKHL.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventHighLightProperty)
		{
			num ^= CDJPAHDHFHO.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSub2MainSpawnWarning)
		{
			num ^= JLCLINICOCA.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.RemoveSpawnWarningByActorId)
		{
			num ^= NCKPBCOKGMD.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.InterruptEvent)
		{
			num ^= DGFMBIPIKJP.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillWarning)
		{
			num ^= FAJMGDAMHEM.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldEnemySpawnShow)
		{
			num ^= EOCBOAHDNHD.GetHashCode();
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillShow)
		{
			num ^= ALFKPBDNOPI.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JPMCKLGCGJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FDGBMNHFJAL != 0)
		{
			FDGBMNHFJAL = FAGMGGJEEDO.FDGBMNHFJAL;
		}
		if (FAGMGGJEEDO.BNFMIPDHKBK != 0)
		{
			BNFMIPDHKBK = FAGMGGJEEDO.BNFMIPDHKBK;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case HABAEPBOPBM.EventCutSceneShow:
			if (ILBPFFIDGOH == null)
			{
				ILBPFFIDGOH = new GDINBJMKMFM();
			}
			ILBPFFIDGOH.MergeFrom(FAGMGGJEEDO.ILBPFFIDGOH);
			break;
		case HABAEPBOPBM.EventGuideMask:
			if (FNPAPLPLMPK == null)
			{
				FNPAPLPLMPK = new FJJLDJDGAAO();
			}
			FNPAPLPLMPK.MergeFrom(FAGMGGJEEDO.FNPAPLPLMPK);
			break;
		case HABAEPBOPBM.EventGuidePPT:
			if (GOPDONHMOEG == null)
			{
				GOPDONHMOEG = new ALCHGKNLBOJ();
			}
			GOPDONHMOEG.MergeFrom(FAGMGGJEEDO.GOPDONHMOEG);
			break;
		case HABAEPBOPBM.EventPlayEnemyTimeline:
			if (IOMIPHOBBNB == null)
			{
				IOMIPHOBBNB = new PNEOPGHFKKL();
			}
			IOMIPHOBBNB.MergeFrom(FAGMGGJEEDO.IOMIPHOBBNB);
			break;
		case HABAEPBOPBM.EventNewGunPPTShow:
			if (JNFFIGOHHLB == null)
			{
				JNFFIGOHHLB = new MDHFKDEEIEN();
			}
			JNFFIGOHHLB.MergeFrom(FAGMGGJEEDO.JNFFIGOHHLB);
			break;
		case HABAEPBOPBM.EventNewEnemyShow:
			if (PBPDLNOBECO == null)
			{
				PBPDLNOBECO = new JPLKGPBJFCO();
			}
			PBPDLNOBECO.MergeFrom(FAGMGGJEEDO.PBPDLNOBECO);
			break;
		case HABAEPBOPBM.EventStoryStageJump:
			if (JKFOANAHOCB == null)
			{
				JKFOANAHOCB = new HHJPFHNAMAG();
			}
			JKFOANAHOCB.MergeFrom(FAGMGGJEEDO.JKFOANAHOCB);
			break;
		case HABAEPBOPBM.EventLineGeneratorControl:
			if (FOHCKKGGHND == null)
			{
				FOHCKKGGHND = new BDMDKCGDKJN();
			}
			FOHCKKGGHND.MergeFrom(FAGMGGJEEDO.FOHCKKGGHND);
			break;
		case HABAEPBOPBM.EventLineGeneration:
			if (JJMIMBIMHGI == null)
			{
				JJMIMBIMHGI = new DHGKIMDFMLJ();
			}
			JJMIMBIMHGI.MergeFrom(FAGMGGJEEDO.JJMIMBIMHGI);
			break;
		case HABAEPBOPBM.EventTriggerIgnitionDevice:
			if (MOHLBMLIOCK == null)
			{
				MOHLBMLIOCK = new JBJMHBFGNMH();
			}
			MOHLBMLIOCK.MergeFrom(FAGMGGJEEDO.MOHLBMLIOCK);
			break;
		case HABAEPBOPBM.EventPlayInteractiveObject:
			if (JKCLPEDMFJK == null)
			{
				JKCLPEDMFJK = new HCJOBKJPFEE();
			}
			JKCLPEDMFJK.MergeFrom(FAGMGGJEEDO.JKCLPEDMFJK);
			break;
		case HABAEPBOPBM.EventSpawnEnemyGroup:
			if (ODFDDHOJFIH == null)
			{
				ODFDDHOJFIH = new NIACKOMFEFG();
			}
			ODFDDHOJFIH.MergeFrom(FAGMGGJEEDO.ODFDDHOJFIH);
			break;
		case HABAEPBOPBM.EventSpawnWarning:
			if (CONJCLPJDFE == null)
			{
				CONJCLPJDFE = new IJDDKFKPHME();
			}
			CONJCLPJDFE.MergeFrom(FAGMGGJEEDO.CONJCLPJDFE);
			break;
		case HABAEPBOPBM.EventSpawnWarningStop:
			if (GOLEANHCAKL == null)
			{
				GOLEANHCAKL = new OAFCDFGOPFI();
			}
			GOLEANHCAKL.MergeFrom(FAGMGGJEEDO.GOLEANHCAKL);
			break;
		case HABAEPBOPBM.EventStrongHoldLook:
			if (EKNHKHKIPIC == null)
			{
				EKNHKHKIPIC = new FFCFLBDMHEJ();
			}
			EKNHKHKIPIC.MergeFrom(FAGMGGJEEDO.EKNHKHKIPIC);
			break;
		case HABAEPBOPBM.EventExtraBonusView:
			if (FJPOMHFONIJ == null)
			{
				FJPOMHFONIJ = new KKHBMHHHIIN();
			}
			FJPOMHFONIJ.MergeFrom(FAGMGGJEEDO.FJPOMHFONIJ);
			break;
		case HABAEPBOPBM.EventStoryStageAutoFight:
			if (MEJJILKPHBF == null)
			{
				MEJJILKPHBF = new NNNMOJFELCI();
			}
			MEJJILKPHBF.MergeFrom(FAGMGGJEEDO.MEJJILKPHBF);
			break;
		case HABAEPBOPBM.EventStaticEnemySkillShowEvent:
			if (JMLFMJGHAOO == null)
			{
				JMLFMJGHAOO = new FNGMJBPNEIF();
			}
			JMLFMJGHAOO.MergeFrom(FAGMGGJEEDO.JMLFMJGHAOO);
			break;
		case HABAEPBOPBM.EventBattleTacticSkill:
			if (IBEALODPKHL == null)
			{
				IBEALODPKHL = new HCDKNGFJNDC();
			}
			IBEALODPKHL.MergeFrom(FAGMGGJEEDO.IBEALODPKHL);
			break;
		case HABAEPBOPBM.EventHighLightProperty:
			if (CDJPAHDHFHO == null)
			{
				CDJPAHDHFHO = new MMNNHBFEPMD();
			}
			CDJPAHDHFHO.MergeFrom(FAGMGGJEEDO.CDJPAHDHFHO);
			break;
		case HABAEPBOPBM.EventSub2MainSpawnWarning:
			if (JLCLINICOCA == null)
			{
				JLCLINICOCA = new AKFNCLDMCCN();
			}
			JLCLINICOCA.MergeFrom(FAGMGGJEEDO.JLCLINICOCA);
			break;
		case HABAEPBOPBM.RemoveSpawnWarningByActorId:
			if (NCKPBCOKGMD == null)
			{
				NCKPBCOKGMD = new DECNIGIPLPA();
			}
			NCKPBCOKGMD.MergeFrom(FAGMGGJEEDO.NCKPBCOKGMD);
			break;
		case HABAEPBOPBM.InterruptEvent:
			if (DGFMBIPIKJP == null)
			{
				DGFMBIPIKJP = new OEHDBDFIOLD();
			}
			DGFMBIPIKJP.MergeFrom(FAGMGGJEEDO.DGFMBIPIKJP);
			break;
		case HABAEPBOPBM.SubfieldDelaySkillWarning:
			if (FAJMGDAMHEM == null)
			{
				FAJMGDAMHEM = new AMBLDGIAOAI();
			}
			FAJMGDAMHEM.MergeFrom(FAGMGGJEEDO.FAJMGDAMHEM);
			break;
		case HABAEPBOPBM.SubfieldEnemySpawnShow:
			if (EOCBOAHDNHD == null)
			{
				EOCBOAHDNHD = new EAJJJJPAIGA();
			}
			EOCBOAHDNHD.MergeFrom(FAGMGGJEEDO.EOCBOAHDNHD);
			break;
		case HABAEPBOPBM.SubfieldDelaySkillShow:
			if (ALFKPBDNOPI == null)
			{
				ALFKPBDNOPI = new IILOCCNPMOA();
			}
			ALFKPBDNOPI.MergeFrom(FAGMGGJEEDO.ALFKPBDNOPI);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPMCKLGCGJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FDGBMNHFJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGBMNHFJAL);
		}
		if (BNFMIPDHKBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNFMIPDHKBK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventCutSceneShow)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ILBPFFIDGOH);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventGuideMask)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FNPAPLPLMPK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventGuidePPT)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GOPDONHMOEG);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayEnemyTimeline)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IOMIPHOBBNB);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventNewGunPPTShow)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JNFFIGOHHLB);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventNewEnemyShow)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PBPDLNOBECO);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageJump)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JKFOANAHOCB);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneratorControl)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FOHCKKGGHND);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventLineGeneration)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JJMIMBIMHGI);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventTriggerIgnitionDevice)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MOHLBMLIOCK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventPlayInteractiveObject)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JKCLPEDMFJK);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnEnemyGroup)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ODFDDHOJFIH);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarning)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CONJCLPJDFE);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSpawnWarningStop)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GOLEANHCAKL);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStrongHoldLook)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EKNHKHKIPIC);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventExtraBonusView)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FJPOMHFONIJ);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStoryStageAutoFight)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MEJJILKPHBF);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventStaticEnemySkillShowEvent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JMLFMJGHAOO);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventBattleTacticSkill)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IBEALODPKHL);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventHighLightProperty)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CDJPAHDHFHO);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.EventSub2MainSpawnWarning)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JLCLINICOCA);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.RemoveSpawnWarningByActorId)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NCKPBCOKGMD);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.InterruptEvent)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DGFMBIPIKJP);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillWarning)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FAJMGDAMHEM);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldEnemySpawnShow)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EOCBOAHDNHD);
		}
		if (NFMKFPDAPIK == HABAEPBOPBM.SubfieldDelaySkillShow)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ALFKPBDNOPI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPMCKLGCGJI Clone()
	{
		return new JPMCKLGCGJI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPMCKLGCGJI(JPMCKLGCGJI FAGMGGJEEDO)
		: this()
	{
		LHDAJFJDNGB = FAGMGGJEEDO.LHDAJFJDNGB;
		CNMFGFIBJJE = FAGMGGJEEDO.CNMFGFIBJJE;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case HABAEPBOPBM.EventCutSceneShow:
			ILBPFFIDGOH = FAGMGGJEEDO.ILBPFFIDGOH.Clone();
			break;
		case HABAEPBOPBM.EventGuideMask:
			FNPAPLPLMPK = FAGMGGJEEDO.FNPAPLPLMPK.Clone();
			break;
		case HABAEPBOPBM.EventGuidePPT:
			GOPDONHMOEG = FAGMGGJEEDO.GOPDONHMOEG.Clone();
			break;
		case HABAEPBOPBM.EventPlayEnemyTimeline:
			IOMIPHOBBNB = FAGMGGJEEDO.IOMIPHOBBNB.Clone();
			break;
		case HABAEPBOPBM.EventNewGunPPTShow:
			JNFFIGOHHLB = FAGMGGJEEDO.JNFFIGOHHLB.Clone();
			break;
		case HABAEPBOPBM.EventNewEnemyShow:
			PBPDLNOBECO = FAGMGGJEEDO.PBPDLNOBECO.Clone();
			break;
		case HABAEPBOPBM.EventStoryStageJump:
			JKFOANAHOCB = FAGMGGJEEDO.JKFOANAHOCB.Clone();
			break;
		case HABAEPBOPBM.EventLineGeneratorControl:
			FOHCKKGGHND = FAGMGGJEEDO.FOHCKKGGHND.Clone();
			break;
		case HABAEPBOPBM.EventLineGeneration:
			JJMIMBIMHGI = FAGMGGJEEDO.JJMIMBIMHGI.Clone();
			break;
		case HABAEPBOPBM.EventTriggerIgnitionDevice:
			MOHLBMLIOCK = FAGMGGJEEDO.MOHLBMLIOCK.Clone();
			break;
		case HABAEPBOPBM.EventPlayInteractiveObject:
			JKCLPEDMFJK = FAGMGGJEEDO.JKCLPEDMFJK.Clone();
			break;
		case HABAEPBOPBM.EventSpawnEnemyGroup:
			ODFDDHOJFIH = FAGMGGJEEDO.ODFDDHOJFIH.Clone();
			break;
		case HABAEPBOPBM.EventSpawnWarning:
			CONJCLPJDFE = FAGMGGJEEDO.CONJCLPJDFE.Clone();
			break;
		case HABAEPBOPBM.EventSpawnWarningStop:
			GOLEANHCAKL = FAGMGGJEEDO.GOLEANHCAKL.Clone();
			break;
		case HABAEPBOPBM.EventStrongHoldLook:
			EKNHKHKIPIC = FAGMGGJEEDO.EKNHKHKIPIC.Clone();
			break;
		case HABAEPBOPBM.EventExtraBonusView:
			FJPOMHFONIJ = FAGMGGJEEDO.FJPOMHFONIJ.Clone();
			break;
		case HABAEPBOPBM.EventStoryStageAutoFight:
			MEJJILKPHBF = FAGMGGJEEDO.MEJJILKPHBF.Clone();
			break;
		case HABAEPBOPBM.EventStaticEnemySkillShowEvent:
			JMLFMJGHAOO = FAGMGGJEEDO.JMLFMJGHAOO.Clone();
			break;
		case HABAEPBOPBM.EventBattleTacticSkill:
			IBEALODPKHL = FAGMGGJEEDO.IBEALODPKHL.Clone();
			break;
		case HABAEPBOPBM.EventHighLightProperty:
			CDJPAHDHFHO = FAGMGGJEEDO.CDJPAHDHFHO.Clone();
			break;
		case HABAEPBOPBM.EventSub2MainSpawnWarning:
			JLCLINICOCA = FAGMGGJEEDO.JLCLINICOCA.Clone();
			break;
		case HABAEPBOPBM.RemoveSpawnWarningByActorId:
			NCKPBCOKGMD = FAGMGGJEEDO.NCKPBCOKGMD.Clone();
			break;
		case HABAEPBOPBM.InterruptEvent:
			DGFMBIPIKJP = FAGMGGJEEDO.DGFMBIPIKJP.Clone();
			break;
		case HABAEPBOPBM.SubfieldDelaySkillWarning:
			FAJMGDAMHEM = FAGMGGJEEDO.FAJMGDAMHEM.Clone();
			break;
		case HABAEPBOPBM.SubfieldEnemySpawnShow:
			EOCBOAHDNHD = FAGMGGJEEDO.EOCBOAHDNHD.Clone();
			break;
		case HABAEPBOPBM.SubfieldDelaySkillShow:
			ALFKPBDNOPI = FAGMGGJEEDO.ALFKPBDNOPI.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
